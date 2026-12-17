using DevExpress.XtraEditors;
using WinFormsApp1.Ai;

namespace WinFormsApp1.Forms
{
    /// <summary>
    /// Yapay zekâ asistanı penceresi. Kullanıcı doğal dille komut yazar ("salondaki lambayı %50 yap"),
    /// asistan cihazları kontrol eder veya enerji önerisi verir. Ana ekranla birlikte açık kalabilir;
    /// cihazlar değişince <see cref="DataChanged"/> olayı ile ana ekran yenilenir.
    /// </summary>
    public class AssistantForm : XtraForm
    {
        private readonly IAiAssistant _assistant;

        private readonly MemoEdit _history = new();
        private readonly TextEdit _input = new();
        private readonly SimpleButton _btnSend = new();
        private readonly SimpleButton _btnAdvice = new();
        private readonly SimpleButton _btnClear = new();
        private readonly MarqueeProgressBarControl _progress = new();
        private readonly LabelControl _hint = new();

        private CancellationTokenSource? _cts;

        /// <summary>Asistan bir cihazı değiştirdiğinde tetiklenir.</summary>
        public event EventHandler? DataChanged;

        public AssistantForm(IAiAssistant assistant)
        {
            _assistant = assistant;
            BuildLayout();
            AppendSystem("Merhaba! Cihazlarınızı yazarak kontrol edebilirsiniz. Örnek: " +
                         "\"Salondaki lambayı %40 yap\", \"Yatak odası termostatını 24 dereceye ayarla\", " +
                         "\"Mutfakta açık cihaz var mı?\"");

            if (!ClaudeAssistant.HasApiKey())
                AppendSystem("Uyarı: ANTHROPIC_API_KEY ortam değişkeni bulunamadı. Asistanı kullanmak için " +
                             "README'deki \"Yapay zekâ asistanı\" adımlarını uygulayın.");
        }

        private void BuildLayout()
        {
            Text = "Akıllı Asistan";
            Size = new Size(620, 560);
            MinimumSize = new Size(480, 400);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            IconOptions.SvgImage = DevExpress.Images.ImageResourceCache.Default.GetSvgImage(
                "svgimages/icon%20builder/actions_comment.svg");

            _history.Properties.ReadOnly = true;
            _history.Properties.ScrollBars = ScrollBars.Vertical;
            _history.Properties.WordWrap = true;
            _history.Dock = DockStyle.Fill;

            _input.Properties.NullValuePrompt = "Bir komut yazın ve Enter'a basın...";
            _input.Properties.MaxLength = 500;
            _input.Dock = DockStyle.Fill;
            _input.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _ = SendAsync();
                }
            };

            _btnSend.Text = "Gönder";
            _btnSend.Width = 90;
            _btnSend.Dock = DockStyle.Right;
            _btnSend.Click += (_, _) => _ = SendAsync();

            _btnAdvice.Text = "Enerji Önerisi Al";
            _btnAdvice.Width = 140;
            _btnAdvice.Click += (_, _) => _ = AdviceAsync();

            _btnClear.Text = "Sohbeti Temizle";
            _btnClear.Width = 130;
            _btnClear.Click += (_, _) =>
            {
                _assistant.Reset();
                _history.Text = string.Empty;
                AppendSystem("Sohbet temizlendi.");
            };

            _progress.Properties.Stopped = true;
            _progress.Width = 160;
            _progress.Visible = false;

            _hint.Text = "Asistan düşünüyor...";
            _hint.Visible = false;

            var inputRow = new PanelControl { Dock = DockStyle.Bottom, Height = 34, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            inputRow.Controls.Add(_input);
            inputRow.Controls.Add(new PanelControl { Dock = DockStyle.Right, Width = 6, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            inputRow.Controls.Add(_btnSend);

            var toolRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(0, 2, 0, 0) };
            toolRow.Controls.AddRange(new Control[] { _btnAdvice, _btnClear, _progress, _hint });

            var root = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            root.Controls.Add(_history);
            root.Controls.Add(new PanelControl { Dock = DockStyle.Bottom, Height = 8, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
            root.Controls.Add(inputRow);
            root.Controls.Add(toolRow);
            Controls.Add(root);

            Shown += (_, _) => _input.Focus();
        }

        private async Task SendAsync()
        {
            string text = _input.Text.Trim();
            if (text.Length == 0 || _cts is not null)
                return;

            _input.Text = string.Empty;
            Append("Siz", text);
            await RunAsync(token => _assistant.AskAsync(text, token));
        }

        /// <summary>Ana ekrandaki "Enerji Önerisi" düğmesi için dışarıdan tetikleme.</summary>
        public Task RequestAdviceAsync() => AdviceAsync();

        private async Task AdviceAsync()
        {
            if (_cts is not null)
                return;

            Append("Siz", "Enerji tasarrufu önerisi");
            await RunAsync(token => _assistant.GetEnergyAdviceAsync(token));
        }

        /// <summary>İsteği arka planda yürütür; bu sırada düğmeler kilitlenir ve ilerleme gösterilir.</summary>
        private async Task RunAsync(Func<CancellationToken, Task<AssistantReply>> call)
        {
            _cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            SetBusy(true);
            try
            {
                AssistantReply reply = await call(_cts.Token);
                foreach (string action in reply.Actions)
                    AppendSystem("✔ " + action);
                Append("Asistan", string.IsNullOrWhiteSpace(reply.Text) ? "(Yanıt yok)" : reply.Text);

                if (reply.DataChanged)
                    DataChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (AiUnavailableException ex)
            {
                AppendSystem("Hata: " + ex.Message);
            }
            catch (OperationCanceledException)
            {
                AppendSystem("İstek zaman aşımına uğradı veya iptal edildi.");
            }
            catch (Exception ex)
            {
                AppendSystem("Beklenmeyen hata: " + ex.Message);
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                if (!IsDisposed)
                {
                    SetBusy(false);
                    _input.Focus();
                }
            }
        }

        private void SetBusy(bool busy)
        {
            _btnSend.Enabled = _btnAdvice.Enabled = _btnClear.Enabled = _input.Enabled = !busy;
            _progress.Visible = _hint.Visible = busy;
            _progress.Properties.Stopped = !busy;
        }

        private void Append(string who, string text) =>
            AppendLine($"{who} ({DateTime.Now:HH:mm}):{Environment.NewLine}{text}");

        private void AppendSystem(string text) => AppendLine($"— {text}");

        private void AppendLine(string block)
        {
            if (IsDisposed)
                return;
            _history.Text += (_history.Text.Length > 0 ? Environment.NewLine + Environment.NewLine : string.Empty)
                             + block.Replace("\n", Environment.NewLine).Replace("\r\r", "\r");
            _history.SelectionStart = _history.Text.Length;
            _history.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            base.OnFormClosing(e);
        }
    }
}
