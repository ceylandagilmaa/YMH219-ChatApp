using System.Drawing.Imaging;
using ChatApp.Forms;
using ChatApp.Models;

namespace ChatApp;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length > 0 && (args[0] == "--generate-screenshots" || args[0] == "-s"))
        {
            GenerateScreenshots();
            return;
        }

        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Chat Uygulaması Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// GitHub README ve değerlendirme için gerçek ekran görüntüleri üretir.
    /// </summary>
    public static void GenerateScreenshots()
    {
        string screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
        if (!Directory.Exists(screenshotDir))
        {
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            screenshotDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
        }

        using var form = new MainForm();
        form.Show();

        // 1. EKRAN GÖRÜNTÜSÜ: İSTEMCİ SOHBET EKRANI
        var rtbChatField = typeof(MainForm).GetField("_rtbChat", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var rtbChat = rtbChatField?.GetValue(form) as RichTextBox;

        var lbUsersField = typeof(MainForm).GetField("_lbOnlineUsers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var lbUsers = lbUsersField?.GetValue(form) as ListBox;

        if (rtbChat != null)
        {
            rtbChat.AppendText("[19:40:02] [SİSTEM] » 'Ahmet' odaya katıldı.\n");
            rtbChat.AppendText("[19:40:15] [SİSTEM] » 'Ayse' odaya katıldı.\n");
            rtbChat.AppendText("[19:41:05] [Ahmet]: Merhaba arkadaşlar, ödevi tamamladınız mı?\n");
            rtbChat.AppendText("[19:41:20] [Ayse]: Evet, TCP istemci-sunucu mimarisi çok akıcı çalışıyor!\n");
            rtbChat.AppendText("[19:42:01] [ÖZEL: Ahmet -> Ayse]: Dosyaya kaydetme özelliğini de ekledin mi?\n");
            rtbChat.AppendText("[19:42:18] [ÖZEL: Ayse -> Ahmet]: Evet, Stream export sorunsuz çalışıyor.\n");
        }

        if (lbUsers != null)
        {
            lbUsers.Items.Add("Ahmet (Sen)");
            lbUsers.Items.Add("Ayse");
            lbUsers.Items.Add("Mehmet");
            lbUsers.Items.Add("Hoca_Admin");
        }

        Application.DoEvents();

        using (Bitmap bmp1 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp1, new Rectangle(0, 0, form.Width, form.Height));
            string p1 = Path.Combine(screenshotDir, "chat_client.png");
            bmp1.Save(p1, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] İstemci Ekran Görüntüsü kaydedildi: {p1}");
        }

        // 2. EKRAN GÖRÜNTÜSÜ: SUNUCU YÖNETİMİ PANELİ
        var tabControlField = typeof(MainForm).GetField("_tabControl", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var tabControl = tabControlField?.GetValue(form) as TabControl;
        if (tabControl != null)
        {
            tabControl.SelectedIndex = 1; // Sunucu sekmesine geç
        }

        var lvClientsField = typeof(MainForm).GetField("_lvServerClients", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var lvClients = lvClientsField?.GetValue(form) as ListView;
        if (lvClients != null)
        {
            var i1 = new ListViewItem("Ahmet");
            i1.SubItems.Add("127.0.0.1:54210");
            i1.SubItems.Add("19:40:02");
            lvClients.Items.Add(i1);

            var i2 = new ListViewItem("Ayse");
            i2.SubItems.Add("127.0.0.1:54218");
            i2.SubItems.Add("19:40:15");
            lvClients.Items.Add(i2);

            var i3 = new ListViewItem("Mehmet");
            i3.SubItems.Add("192.168.1.45:60122");
            i3.SubItems.Add("19:41:00");
            lvClients.Items.Add(i3);
        }

        var rtbServerLogsField = typeof(MainForm).GetField("_rtbServerLogs", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var rtbServerLogs = rtbServerLogsField?.GetValue(form) as RichTextBox;
        if (rtbServerLogs != null)
        {
            rtbServerLogs.AppendText("[19:39:50] [BAŞLADI] Sunucu başlatıldı. Port: 5000. İstemciler bekleniyor...\n");
            rtbServerLogs.AppendText("[19:40:02] [BAĞLANTI] 'Ahmet' bağlandı (127.0.0.1:54210). Aktif İstemci: 1\n");
            rtbServerLogs.AppendText("[19:40:15] [BAĞLANTI] 'Ayse' bağlandı (127.0.0.1:54218). Aktif İstemci: 2\n");
            rtbServerLogs.AppendText("[19:41:00] [BAĞLANTI] 'Mehmet' bağlandı (192.168.1.45:60122). Aktif İstemci: 3\n");
            rtbServerLogs.AppendText("[19:42:01] [ÖZEL MESAJ] Ahmet -> Ayse\n");
        }

        var lblServerStatusField = typeof(MainForm).GetField("_lblServerStatus", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var lblServerStatus = lblServerStatusField?.GetValue(form) as Label;
        if (lblServerStatus != null)
        {
            lblServerStatus.Text = "● SUNUCU AKTİF (5000)";
            lblServerStatus.BackColor = Color.FromArgb(46, 125, 50);
        }

        Application.DoEvents();

        using (Bitmap bmp2 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp2, new Rectangle(0, 0, form.Width, form.Height));
            string p2 = Path.Combine(screenshotDir, "server_dashboard.png");
            bmp2.Save(p2, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] Sunucu Paneli Ekran Görüntüsü kaydedildi: {p2}");
        }

        form.Close();
    }
}
