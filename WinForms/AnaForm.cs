using GezegenPostacilari.Commands;
using GezegenPostacilari.Models;
using GezegenPostacilari.Parsers;
using GezegenPostacilari.Robots;
using GezegenPostacilari.Simulation;
using GezegenPostacilari.Terrains;

namespace GezegenPostacilari.Arayuz;

// Dosya seçimini, komut ilerlemesini ve simülasyon görünümünü yönetir.
public sealed class AnaForm : Form
{
    private readonly TextBox haritaYolu = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly TextBox komutYolu = new TextBox { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly HaritaPaneli haritaPaneli = new HaritaPaneli();
    private readonly ListBox komutListesi = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly DataGridView robotTablosu = new DataGridView
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };
    private readonly Label durum = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TextBox sonuc = new TextBox { Dock = DockStyle.Fill, Multiline = true,
        ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false };
    private readonly Button adim = new Button { Text = "Sonraki komut", AutoSize = true };
    private readonly Button oynat = new Button { Text = "Otomatik çalıştır", AutoSize = true };
    private readonly Button duraklat = new Button { Text = "Duraklat", AutoSize = true };
    private readonly System.Windows.Forms.Timer zamanlayici = new System.Windows.Forms.Timer { Interval = 650 };
    private Simulasyon? simulasyon;
    private List<Komut> komutlar = new List<Komut>();
    private int komutSirasi;
    private string yuklenenHarita = string.Empty;
    private string yuklenenKomut = string.Empty;

    public AnaForm()
    {
        Text = "Gezegen Postacıları";
        ClientSize = new Size(1180, 820);
        MinimumSize = new Size(980, 730);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(243, 246, 251);
        TableLayoutPanel ana = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 7 };
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
        ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        Controls.Add(ana);
        ana.Controls.Add(new Label { Text = "GEZEGEN POSTACILARI   /   Görev kontrol merkezi",
            Dock = DockStyle.Fill, Font = new Font("Segoe UI", 18, FontStyle.Bold),
            BackColor = Color.FromArgb(25, 44, 76), ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0) });
        TableLayoutPanel dosyalar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
        dosyalar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
        dosyalar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        dosyalar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        dosyalar.Controls.Add(new Label { Text = "Harita", AutoSize = true }, 0, 0);
        dosyalar.Controls.Add(haritaYolu, 1, 0);
        dosyalar.Controls.Add(Dugme("Harita seç", () => DosyaSec(haritaYolu)), 2, 0);
        dosyalar.Controls.Add(new Label { Text = "Komutlar", AutoSize = true }, 0, 1);
        dosyalar.Controls.Add(komutYolu, 1, 1);
        dosyalar.Controls.Add(Dugme("Komut seç", () => DosyaSec(komutYolu)), 2, 1);
        ana.Controls.Add(dosyalar);
        FlowLayoutPanel islemler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        islemler.Controls.Add(Dugme("Yükle", () => Yukle(haritaYolu.Text, komutYolu.Text)));
        islemler.Controls.Add(Dugme("Standart örnek", () => OrnekAc(false)));
        islemler.Controls.Add(Dugme("Hibrit örnek", () => OrnekAc(true)));
        islemler.Controls.Add(Dugme("Baştan başlat", () => Yukle(yuklenenHarita, yuklenenKomut)));
        islemler.Controls.Add(adim);
        islemler.Controls.Add(oynat);
        islemler.Controls.Add(duraklat);
        foreach (Button dugme in islemler.Controls.OfType<Button>())
            DugmeBicimlendir(dugme, dugme == adim || dugme == oynat);
        ana.Controls.Add(islemler);
        TableLayoutPanel orta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        orta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        orta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        orta.Controls.Add(haritaPaneli);
        GroupBox komutKutusu = new GroupBox { Text = "Komutlar • seçili satır sıradaki", Dock = DockStyle.Fill };
        komutKutusu.Controls.Add(komutListesi);
        TableLayoutPanel yanPanel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        yanPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
        yanPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        yanPanel.Controls.Add(new YonPusulasi());
        yanPanel.Controls.Add(komutKutusu);
        orta.Controls.Add(yanPanel);
        ana.Controls.Add(orta);
        FlowLayoutPanel aciklamalar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
        foreach (Zemin zemin in ZeminFabrikasi.KayitlariGetir())
            aciklamalar.Controls.Add(new Label { Text = $"{zemin.Sembol}  {ZeminAdi(zemin)}",
                AutoSize = true, BackColor = HaritaPaneli.ZeminRengi(zemin.Sembol),
                ForeColor = zemin.Sembol == 'X' ? Color.White : Color.Black, Padding = new Padding(4), Margin = new Padding(2) });
        ana.Controls.Add(aciklamalar);
        TabControl sekmeler = new TabControl { Dock = DockStyle.Fill };
        TabPage robotSekmesi = new TabPage("Robot durumları");
        TabPage sonucSekmesi = new TabPage("Sonuç metni");
        robotSekmesi.Controls.Add(robotTablosu);
        sonucSekmesi.Controls.Add(sonuc);
        sekmeler.TabPages.Add(robotSekmesi);
        sekmeler.TabPages.Add(sonucSekmesi);
        ana.Controls.Add(sekmeler);
        ana.Controls.Add(durum);
        foreach (string sutun in new[] { "Robot", "Gövde", "X", "Y", "Yön", "Enerji", "Durum" })
            robotTablosu.Columns.Add(sutun, sutun);
        robotTablosu.EnableHeadersVisualStyles = false;
        robotTablosu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 62, 95);
        robotTablosu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        robotTablosu.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        robotTablosu.ColumnHeadersHeight = 30;
        robotTablosu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        robotTablosu.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 233, 252);
        robotTablosu.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 44, 76);
        robotTablosu.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 252);
        robotTablosu.GridColor = Color.FromArgb(228, 234, 243);
        robotTablosu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        robotTablosu.RowTemplate.Height = 27;
        komutListesi.BorderStyle = BorderStyle.None;
        komutListesi.BackColor = Color.White;
        durum.BackColor = Color.FromArgb(25, 44, 76);
        durum.ForeColor = Color.White;
        durum.Padding = new Padding(10, 0, 0, 0);
        adim.Click += (_, _) => Ilerle();
        oynat.Click += (_, _) => { zamanlayici.Start(); GorunumuYenile(); };
        duraklat.Click += (_, _) => { zamanlayici.Stop(); GorunumuYenile(); };
        zamanlayici.Tick += (_, _) => Ilerle();
        Shown += (_, _) => OrnekAc(false);
    }

    private static Button Dugme(string metin, Action islem)
    {
        Button dugme = new Button { Text = metin, AutoSize = true, Height = 31 };
        DugmeBicimlendir(dugme, false);
        dugme.Click += (_, _) => islem();
        return dugme;
    }

    private static void DugmeBicimlendir(Button dugme, bool oncelikli)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = 1;
        dugme.FlatAppearance.BorderColor = Color.FromArgb(205, 216, 233);
        dugme.BackColor = oncelikli ? Color.FromArgb(36, 91, 176) : Color.White;
        dugme.ForeColor = oncelikli ? Color.White : Color.FromArgb(40, 62, 95);
        dugme.Padding = new Padding(4, 2, 4, 2);
        dugme.Cursor = Cursors.Hand;
    }

    private static string ZeminAdi(Zemin zemin) => zemin.Sembol switch
    {
        '.' => "Düz zemin", 'T' => "Toz fırtınası", 'K' => "Kraterli kaya",
        '~' => "Metan gölü", 'I' => "Buz", 'X' => "Engel",
        'H' => "Teslim rampası", 'B' => "Bataklık", _ => zemin.GetType().Name
    };

    private void DosyaSec(TextBox hedef)
    {
        zamanlayici.Stop();
        using OpenFileDialog secici = new OpenFileDialog { Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*", CheckFileExists = true };
        if (secici.ShowDialog(this) == DialogResult.OK)
        {
            hedef.Text = secici.FileName;
            simulasyon = null;
            komutlar.Clear();
            komutListesi.Items.Clear();
            komutSirasi = 0;
        }
        GorunumuYenile();
    }

    private void OrnekAc(bool hibrit)
    {
        string veri = Path.Combine(AppContext.BaseDirectory, "TestData");
        Yukle(Path.Combine(veri, hibrit ? "harita_gun7.txt" : "harita.txt"),
            Path.Combine(veri, hibrit ? "komutlar_gun7.txt" : "komutlar.txt"));
    }

    private void Yukle(string haritaDosyasi, string komutDosyasi)
    {
        zamanlayici.Stop();
        simulasyon = null;
        komutlar.Clear();
        komutListesi.Items.Clear();
        komutSirasi = 0;
        haritaYolu.Text = haritaDosyasi;
        komutYolu.Text = komutDosyasi;
        try
        {
            HaritaVerisi veri = new HaritaOkuyucu().Oku(haritaDosyasi);
            List<Komut> yeniKomutlar = new KomutOkuyucu().Oku(komutDosyasi);
            if (veri.Harita.Genislik > (int.MaxValue - 60) / 120 ||
                veri.Harita.Yukseklik > (int.MaxValue - 60) / 120)
                throw new ArgumentException("Harita boyutu görsel gösterim sınırını aşıyor.");
            simulasyon = new Simulasyon(veri.Harita, veri.Robotlar);
            komutlar = yeniKomutlar;
            yuklenenHarita = haritaDosyasi;
            yuklenenKomut = komutDosyasi;
            foreach (Komut komut in komutlar)
                komutListesi.Items.Add(komut switch
                {
                    IleriKomutu ileri => $"ILERI {ileri.AdimSayisi}",
                    SagKomutu => "SAG", SolKomutu => "SOL", _ => komut.GetType().Name
                });
        }
        catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException ||
            hata is ArgumentException || hata is FormatException)
        {
            MessageBox.Show(this, hata.Message, "Dosya yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        GorunumuYenile();
    }

    private void Ilerle()
    {
        if (simulasyon is null || komutSirasi >= komutlar.Count) return;
        simulasyon.Calistir(new Komut[] { komutlar[komutSirasi] });
        komutSirasi++;
        if (komutSirasi == komutlar.Count) zamanlayici.Stop();
        GorunumuYenile();
    }

    private void GorunumuYenile()
    {
        bool devamEdebilir = simulasyon is not null && komutSirasi < komutlar.Count;
        adim.Enabled = devamEdebilir && !zamanlayici.Enabled;
        oynat.Enabled = devamEdebilir && !zamanlayici.Enabled;
        duraklat.Enabled = zamanlayici.Enabled;
        komutListesi.SelectedIndex = devamEdebilir ? komutSirasi : -1;
        haritaPaneli.Goster(simulasyon);
        robotTablosu.Rows.Clear();
        if (simulasyon is null)
        {
            durum.Text = "Harita ve komut dosyalarını seçip Yükle'ye bas.";
            sonuc.Clear();
            return;
        }
        List<string> satirlar = new List<string>();
        foreach (Robot robot in simulasyon.Robotlar.OrderBy(robot => robot.Numara))
        {
            int satirNo = robotTablosu.Rows.Add(robot.Numara, robot.Govde.Ad, robot.Konum.X, robot.Konum.Y,
                robot.Yon, robot.Enerji, robot.Durum);
            DataGridViewCell durumHucresi = robotTablosu.Rows[satirNo].Cells[6];
            durumHucresi.Style.ForeColor = robot.Durum switch
            {
                RobotDurumu.TESLIM => Color.SeaGreen,
                RobotDurumu.ENERJISIZ => Color.Firebrick,
                _ => Color.FromArgb(36, 91, 176)
            };
            satirlar.Add($"ROBOT {robot.Numara} {robot.Govde.Ad} KONUM {robot.Konum.X} {robot.Konum.Y} YON {robot.Yon} ENERJI {robot.Enerji} DURUM {robot.Durum}");
        }
        int teslim = simulasyon.Robotlar.Count(robot => robot.Durum == RobotDurumu.TESLIM);
        long enerji = simulasyon.Robotlar.Sum(robot => (long)robot.Enerji);
        satirlar.Add($"TESLIM {teslim}");
        satirlar.Add($"KALAN_ENERJI {enerji}");
        sonuc.Lines = satirlar.ToArray();
        durum.Text = $"Komut {komutSirasi}/{komutlar.Count}  •  Teslim {teslim}/{simulasyon.Robotlar.Count}  •  Kalan enerji {enerji}  •  " +
            (devamEdebilir ? (zamanlayici.Enabled ? "Çalışıyor" : "Hazır / duraklatıldı") : "Komutlar tamamlandı");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) zamanlayici.Dispose();
        base.Dispose(disposing);
    }
}
