using System.Drawing;
using ChatApp.Models;
using ChatApp.Network;
using ChatApp.Services;

namespace ChatApp.Forms;

/// <summary>
/// İstemci ve Sunucu işlevlerini barındıran ana sohbet penceresi (Windows Forms).
/// Asenkron ağ iletişimi (async/await) ve thread-safe UI güncellemelerini yönetir.
/// </summary>
public class MainForm : Form
{
    private readonly IChatClient _client;
    private readonly IChatServer _server;
    private readonly ChatHistoryService _historyService;
    private readonly List<ChatMessage> _messageHistory = new();

    // Sekmeler
    private TabControl _tabControl = null!;
    private TabPage _tabClient = null!;
    private TabPage _tabServer = null!;

    // İstemci Bileşenleri
    private TextBox _txtServerIp = null!;
    private TextBox _txtServerPort = null!;
    private TextBox _txtUsername = null!;
    private Button _btnConnect = null!;
    private Button _btnDisconnect = null!;
    private Button _btnExportHistory = null!;

    private RichTextBox _rtbChat = null!;
    private ListBox _lbOnlineUsers = null!;
    private TextBox _txtMessageInput = null!;
    private Button _btnSend = null!;

    // Sunucu Bileşenleri
    private TextBox _txtListenPort = null!;
    private Button _btnStartServer = null!;
    private Button _btnStopServer = null!;
    private Label _lblServerStatus = null!;
    private ListView _lvServerClients = null!;
    private RichTextBox _rtbServerLogs = null!;

    public MainForm()
    {
        _client = new ChatClient();
        _server = new ChatServer();
        _historyService = new ChatHistoryService();

        InitializeComponent();
        SetupClientEvents();
        SetupServerEvents();
    }

    private void InitializeComponent()
    {
        Text = "YMH219 - İstemci/Sunucu Chat Uygulaması (TCP/IP)";
        ClientSize = new Size(920, 640);
        MinimumSize = new Size(860, 580);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        _tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };

        // 1. SEKME: İSTEMCİ (SOHBET ODASI)
        _tabClient = new TabPage("💬 Sohbet Odası (İstemci)");
        _tabClient.BackColor = Color.FromArgb(245, 247, 250);
        BuildClientTab();
        _tabControl.TabPages.Add(_tabClient);

        // 2. SEKME: SUNUCU YÖNETİMİ
        _tabServer = new TabPage("🖥️ Sunucu Yönetimi (Server Dashboard)");
        _tabServer.BackColor = Color.FromArgb(245, 247, 250);
        BuildServerTab();
        _tabControl.TabPages.Add(_tabServer);

        Controls.Add(_tabControl);
    }

    #region İstemci (Client) Arayüzü Tasarımı

    private void BuildClientTab()
    {
        // Üst Bağlantı Çubuğu
        Panel topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.FromArgb(238, 242, 246),
            Padding = new Padding(10)
        };

        Label lblIp = new Label { Text = "Sunucu IP:", Location = new Point(10, 20), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        _txtServerIp = new TextBox { Text = "127.0.0.1", Location = new Point(85, 17), Width = 100, Font = new Font("Segoe UI", 9.5f) };

        Label lblPort = new Label { Text = "Port:", Location = new Point(195, 20), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        _txtServerPort = new TextBox { Text = "5000", Location = new Point(235, 17), Width = 55, Font = new Font("Segoe UI", 9.5f) };

        Label lblUser = new Label { Text = "Kullanıcı Adı:", Location = new Point(300, 20), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        _txtUsername = new TextBox { Text = $"Ogrenci_{new Random().Next(10, 99)}", Location = new Point(390, 17), Width = 110, Font = new Font("Segoe UI", 9.5f) };

        _btnConnect = new Button
        {
            Text = "🔌 Bağlan",
            Location = new Point(515, 14),
            Size = new Size(95, 32),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        _btnDisconnect = new Button
        {
            Text = "❌ Ayrıl",
            Location = new Point(615, 14),
            Size = new Size(85, 32),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled = false,
            Cursor = Cursors.Hand
        };

        _btnExportHistory = new Button
        {
            Text = "💾 Geçmişi Kaydet",
            Location = new Point(705, 14),
            Size = new Size(130, 32),
            BackColor = Color.FromArgb(21, 101, 192),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        topBar.Controls.AddRange(new Control[] { lblIp, _txtServerIp, lblPort, _txtServerPort, lblUser, _txtUsername, _btnConnect, _btnDisconnect, _btnExportHistory });
        _tabClient.Controls.Add(topBar);

        // Alt Mesaj Gönderme Çubuğu
        Panel bottomBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            BackColor = Color.FromArgb(238, 242, 246),
            Padding = new Padding(12)
        };

        _txtMessageInput = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f),
            PlaceholderText = "Mesajınızı yazın ve Enter'a basın... (Özel mesaj için: /w <kullanıcı> <mesaj>)"
        };

        _btnSend = new Button
        {
            Text = "Gönder ✈",
            Dock = DockStyle.Right,
            Width = 110,
            BackColor = Color.FromArgb(25, 118, 210),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        bottomBar.Controls.Add(_txtMessageInput);
        bottomBar.Controls.Add(_btnSend);
        _tabClient.Controls.Add(bottomBar);

        // Sağ Taraf: Çevrimiçi Kullanıcılar
        GroupBox gbUsers = new GroupBox
        {
            Text = "👥 Çevrimiçi Kişiler",
            Dock = DockStyle.Right,
            Width = 200,
            Padding = new Padding(8),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _lbOnlineUsers = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f),
            IntegralHeight = false
        };
        gbUsers.Controls.Add(_lbOnlineUsers);
        _tabClient.Controls.Add(gbUsers);

        // Orta: Sohbet Geçmişi
        _rtbChat = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.White,
            Font = new Font("Consolas", 10f),
            BorderStyle = BorderStyle.None
        };
        _tabClient.Controls.Add(_rtbChat);
    }

    #endregion

    #region Sunucu (Server) Arayüzü Tasarımı

    private void BuildServerTab()
    {
        // Üst Sunucu Kontrol Çubuğu
        Panel topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(12)
        };

        Label lblPort = new Label { Text = "Dinlenecek Port:", Location = new Point(15, 20), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        _txtListenPort = new TextBox { Text = "5000", Location = new Point(140, 17), Width = 70, Font = new Font("Segoe UI", 9.5f) };

        _btnStartServer = new Button
        {
            Text = "▶ Sunucuyu Başlat",
            Location = new Point(225, 14),
            Size = new Size(145, 34),
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        _btnStopServer = new Button
        {
            Text = "⏹ Sunucuyu Durdur",
            Location = new Point(380, 14),
            Size = new Size(150, 34),
            BackColor = Color.FromArgb(198, 40, 40),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Enabled = false,
            Cursor = Cursors.Hand
        };

        _lblServerStatus = new Label
        {
            Text = "● SUNUCU KAPALI",
            ForeColor = Color.White,
            BackColor = Color.FromArgb(198, 40, 40),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(170, 34),
            Location = new Point(ClientSize.Width - 210, 14),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        topBar.Controls.AddRange(new Control[] { lblPort, _txtListenPort, _btnStartServer, _btnStopServer, _lblServerStatus });
        _tabServer.Controls.Add(topBar);

        // Sol: Bağlı İstemciler Tablosu
        GroupBox gbClients = new GroupBox
        {
            Text = "📋 Bağlı İstemciler (Clients)",
            Dock = DockStyle.Left,
            Width = 360,
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _lvServerClients = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            Font = new Font("Segoe UI", 9f)
        };
        _lvServerClients.Columns.Add("Kullanıcı Adı", 120);
        _lvServerClients.Columns.Add("IP / Port", 130);
        _lvServerClients.Columns.Add("Bağlantı Saati", 90);
        gbClients.Controls.Add(_lvServerClients);
        _tabServer.Controls.Add(gbClients);

        // Sağ: Sunucu Olay Günlüğü (Logs)
        GroupBox gbLogs = new GroupBox
        {
            Text = "📜 Sunucu Olay Günlüğü (Server Logs)",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _rtbServerLogs = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.FromArgb(20, 24, 30),
            ForeColor = Color.FromArgb(178, 235, 242),
            Font = new Font("Consolas", 9.5f),
            BorderStyle = BorderStyle.None
        };
        gbLogs.Controls.Add(_rtbServerLogs);
        _tabServer.Controls.Add(gbLogs);
    }

    #endregion

    #region Olaylar ve Ağ Mantığı

    private void SetupClientEvents()
    {
        _btnConnect.Click += async (s, e) =>
        {
            string ip = _txtServerIp.Text.Trim();
            if (!int.TryParse(_txtServerPort.Text.Trim(), out int port))
            {
                MessageBox.Show("Lütfen geçerli bir port numarası giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string user = _txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnConnect.Enabled = false;
            try
            {
                await _client.ConnectAsync(ip, port, user);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucuya bağlanılamadı:\n{ex.Message}", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _btnConnect.Enabled = true;
            }
        };

        _btnDisconnect.Click += async (s, e) =>
        {
            await _client.DisconnectAsync();
        };

        _btnSend.Click += async (s, e) => await SendCurrentMessageAsync();
        _txtMessageInput.KeyDown += async (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendCurrentMessageAsync();
            }
        };

        _btnExportHistory.Click += (s, e) => ExportChatHistory();

        // Çevrimiçi kullanıcıya çift tıklayınca fısıldama şablonu oluştur
        _lbOnlineUsers.DoubleClick += (s, e) =>
        {
            if (_lbOnlineUsers.SelectedItem is string target && !target.Equals(_client.Username, StringComparison.OrdinalIgnoreCase))
            {
                _txtMessageInput.Text = $"/w {target} ";
                _txtMessageInput.Focus();
                _txtMessageInput.SelectionStart = _txtMessageInput.Text.Length;
            }
        };

        // İstemci Ağ Geri Bildirimleri
        _client.OnConnectionStatusChanged += isConnected =>
        {
            Invoke(() =>
            {
                _btnConnect.Enabled = !isConnected;
                _btnDisconnect.Enabled = isConnected;
                _txtUsername.ReadOnly = isConnected;
                _txtServerIp.ReadOnly = isConnected;
                _txtServerPort.ReadOnly = isConnected;
            });
        };

        _client.OnMessageReceived += msg =>
        {
            Invoke(() =>
            {
                _messageHistory.Add(msg);
                AppendChatMessage(msg);
            });
        };

        _client.OnUserListUpdated += users =>
        {
            Invoke(() =>
            {
                _lbOnlineUsers.Items.Clear();
                foreach (var u in users)
                {
                    string suffix = u.Equals(_client.Username, StringComparison.OrdinalIgnoreCase) ? " (Sen)" : "";
                    _lbOnlineUsers.Items.Add($"{u}{suffix}");
                }
            });
        };

        _client.OnStatusMessage += status =>
        {
            Invoke(() =>
            {
                AppendLogLine($"[BİLGİ] {status}", Color.FromArgb(100, 116, 139));
            });
        };
    }

    private void SetupServerEvents()
    {
        _btnStartServer.Click += async (s, e) =>
        {
            if (!int.TryParse(_txtListenPort.Text.Trim(), out int port))
            {
                MessageBox.Show("Geçerli bir port giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _server.StartAsync(port);
                _btnStartServer.Enabled = false;
                _btnStopServer.Enabled = true;
                _lblServerStatus.Text = $"● SUNUCU AKTİF ({port})";
                _lblServerStatus.BackColor = Color.FromArgb(46, 125, 50);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        _btnStopServer.Click += async (s, e) =>
        {
            await _server.StopAsync();
            _btnStartServer.Enabled = true;
            _btnStopServer.Enabled = false;
            _lblServerStatus.Text = "● SUNUCU KAPALI";
            _lblServerStatus.BackColor = Color.FromArgb(198, 40, 40);
            _lvServerClients.Items.Clear();
        };

        _server.OnServerLog += log =>
        {
            Invoke(() =>
            {
                _rtbServerLogs.AppendText(log + Environment.NewLine);
                _rtbServerLogs.ScrollToCaret();
            });
        };

        _server.OnClientConnected += client =>
        {
            Invoke(() =>
            {
                ListViewItem item = new ListViewItem(client.Username);
                item.SubItems.Add(client.RemoteEndPoint);
                item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));
                item.Tag = client.Username;
                _lvServerClients.Items.Add(item);
            });
        };

        _server.OnClientDisconnected += username =>
        {
            Invoke(() =>
            {
                for (int i = _lvServerClients.Items.Count - 1; i >= 0; i--)
                {
                    if (_lvServerClients.Items[i].Tag?.ToString() == username)
                    {
                        _lvServerClients.Items.RemoveAt(i);
                    }
                }
            });
        };
    }

    private async Task SendCurrentMessageAsync()
    {
        string text = _txtMessageInput.Text.Trim();
        if (string.IsNullOrEmpty(text)) return;

        if (!_client.IsConnected)
        {
            MessageBox.Show("Mesaj göndermek için önce sunucuya bağlanmalısınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // Özel mesaj kontrolü: /w hedefKullanici mesaj
            if (text.StartsWith("/w ", StringComparison.OrdinalIgnoreCase))
            {
                var parts = text.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    string target = parts[1];
                    string secret = parts[2];
                    await _client.SendPrivateMessageAsync(target, secret);
                    _txtMessageInput.Clear();
                    return;
                }
            }

            // Normal genel mesaj
            await _client.SendMessageAsync(text);
            _txtMessageInput.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mesaj gönderilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AppendChatMessage(ChatMessage msg)
    {
        Color color = msg.Type switch
        {
            MessageType.Join => Color.FromArgb(46, 125, 50),
            MessageType.Leave => Color.FromArgb(198, 40, 40),
            MessageType.Private => Color.FromArgb(156, 39, 176), // Mor özel mesaj
            MessageType.System => Color.FromArgb(239, 108, 0),
            _ => msg.Sender.Equals(_client.Username, StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(21, 101, 192) : Color.FromArgb(33, 33, 33)
        };

        AppendLogLine(msg.ToDisplayString(), color);
    }

    private void AppendLogLine(string text, Color color)
    {
        _rtbChat.SelectionStart = _rtbChat.TextLength;
        _rtbChat.SelectionLength = 0;
        _rtbChat.SelectionColor = color;
        _rtbChat.AppendText(text + Environment.NewLine);
        _rtbChat.SelectionColor = _rtbChat.ForeColor;
        _rtbChat.ScrollToCaret();
    }

    private void ExportChatHistory()
    {
        if (_messageHistory.Count == 0)
        {
            MessageBox.Show("Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"ChatHistory_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
            Title = "Sohbet Geçmişini Kaydet"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _historyService.ExportHistory(sfd.FileName, _messageHistory, _client.Username);
                MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    #endregion
}
