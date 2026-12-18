using GezegenPostacilari.Models;
using GezegenPostacilari.Robots;
using GezegenPostacilari.Simulation;

namespace GezegenPostacilari.Arayuz;

// Haritayı ve robotları kaydırılabilir renkli hücreler olarak gösterir.
internal sealed class HaritaPaneli : ScrollableControl
{
    private const int Kenar = 30;
    private int hucre = 48;
    private bool yerlesimYenileniyor;
    private Simulasyon? simulasyon;

    public HaritaPaneli()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AutoScroll = true;
        BackColor = Color.FromArgb(242, 245, 249);
        Dock = DockStyle.Fill;
        AccessibleName = "Gezegen haritası";
    }

    public void Goster(Simulasyon? yeniSimulasyon)
    {
        simulasyon = yeniSimulasyon;
        YerlesimiYenile();
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        YerlesimiYenile();
    }

    private void YerlesimiYenile()
    {
        if (yerlesimYenileniyor) return;
        yerlesimYenileniyor = true;
        try
        {
            if (simulasyon is null)
            {
                AutoScrollMinSize = Size.Empty;
                return;
            }
            int genislik = Math.Max(1, Width - 2 * Kenar - SystemInformation.VerticalScrollBarWidth);
            int yukseklik = Math.Max(1, Height - 2 * Kenar - SystemInformation.HorizontalScrollBarHeight);
            hucre = Math.Clamp(Math.Min(genislik / simulasyon.Harita.Genislik,
                yukseklik / simulasyon.Harita.Yukseklik), 28, 120);
            AutoScrollMinSize = new Size(checked(simulasyon.Harita.Genislik * hucre + Kenar * 2),
                checked(simulasyon.Harita.Yukseklik * hucre + Kenar * 2));
            Invalidate();
        }
        finally
        {
            yerlesimYenileniyor = false;
        }
    }

    internal static Color ZeminRengi(char sembol) => sembol switch
    {
        'T' => Color.FromArgb(247, 211, 141),
        'K' => Color.FromArgb(185, 191, 203),
        '~' => Color.FromArgb(132, 201, 189),
        'I' => Color.FromArgb(184, 226, 250),
        'X' => Color.FromArgb(78, 88, 106),
        'H' => Color.FromArgb(157, 221, 165),
        'B' => Color.FromArgb(196, 176, 144),
        _ => Color.White
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (simulasyon is null)
        {
            TextRenderer.DrawText(e.Graphics, "Bir örnek aç veya dosyalarını seçip Yükle'ye bas.",
                Font, ClientRectangle, Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        int solKenar = Math.Max(Kenar, (ClientSize.Width - simulasyon.Harita.Genislik * hucre) / 2);
        int ustKenar = Math.Max(Kenar, (ClientSize.Height - simulasyon.Harita.Yukseklik * hucre) / 2);
        int baslangicX = Math.Max(0, (-AutoScrollPosition.X - solKenar) / hucre);
        int baslangicY = Math.Max(0, (-AutoScrollPosition.Y - ustKenar) / hucre);
        int sonX = Math.Min(simulasyon.Harita.Genislik, baslangicX + Width / hucre + 2);
        int sonY = Math.Min(simulasyon.Harita.Yukseklik, baslangicY + Height / hucre + 2);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using Font robotYazisi = new Font("Segoe UI", Math.Clamp(hucre * 0.20f, 8f, 19f), FontStyle.Bold);
        using Pen cerceve = new Pen(Color.FromArgb(215, 223, 234));
        Dictionary<(int, int), Robot> robotlar = simulasyon.Robotlar
            .Where(robot => robot.Durum != RobotDurumu.TESLIM)
            .ToDictionary(robot => (robot.Konum.X, robot.Konum.Y));
        for (int satir = baslangicY; satir < sonY; satir++)
        {
            for (int sutun = baslangicX; sutun < sonX; sutun++)
            {
                int sol = solKenar + sutun * hucre + AutoScrollPosition.X;
                int ust = ustKenar + satir * hucre + AutoScrollPosition.Y;
                Rectangle alan = new Rectangle(sol + 2, ust + 2, hucre - 4, hucre - 4);
                char sembol = simulasyon.Harita.HucreGetir(sutun, satir);
                using SolidBrush firca = new SolidBrush(ZeminRengi(sembol));
                e.Graphics.FillRectangle(firca, alan);
                e.Graphics.DrawRectangle(cerceve, alan);
                TextRenderer.DrawText(e.Graphics, sembol.ToString(), Font, alan,
                    sembol == 'X' ? Color.White : Color.FromArgb(65, 75, 90),
                    TextFormatFlags.Right | TextFormatFlags.Bottom);
                if (robotlar.TryGetValue((sutun, satir), out Robot? robot))
                {
                    int cap = Math.Max(20, (int)(hucre * 0.70));
                    Rectangle robotAlani = new Rectangle(sol + (hucre - cap) / 2, ust + (hucre - cap) / 2 - 2, cap, cap);
                    using SolidBrush robotFircasi = new SolidBrush(robot.Durum == RobotDurumu.ENERJISIZ
                        ? Color.Firebrick : Color.FromArgb(35, 74, 150));
                    e.Graphics.FillEllipse(robotFircasi, robotAlani);
                    string yon = robot.Yon switch { Yon.N => "↑", Yon.E => "→", Yon.S => "↓", Yon.W => "←", _ => "?" };
                    TextRenderer.DrawText(e.Graphics, $"{robot.Numara}{yon}", robotYazisi, robotAlani,
                        Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                if (satir == baslangicY)
                    TextRenderer.DrawText(e.Graphics, sutun.ToString(), Font,
                        new Rectangle(sol, Math.Max(0, ustKenar + AutoScrollPosition.Y - 24), hucre, 22),
                        Color.SlateGray, TextFormatFlags.HorizontalCenter);
            }
            TextRenderer.DrawText(e.Graphics, satir.ToString(), Font,
                new Rectangle(Math.Max(0, solKenar + AutoScrollPosition.X - 28),
                    ustKenar + satir * hucre + AutoScrollPosition.Y, 25, hucre), Color.SlateGray,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
    }
}
