namespace GezegenPostacilari.Arayuz;

// Harita yönlerinin sabit kuzey, batı, doğu ve güney karşılıklarını gösterir.
internal sealed class YonPusulasi : Control
{
    public YonPusulasi()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = Color.White;
        AccessibleName = "Yön pusulası: N Kuzey, W Batı, E Doğu, S Güney";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int merkezX = Width / 2;
        int merkezY = Height / 2;
        using Pen halka = new Pen(Color.FromArgb(222, 230, 241), 2);
        using SolidBrush kuzey = new SolidBrush(Color.FromArgb(36, 91, 176));
        using SolidBrush guney = new SolidBrush(Color.FromArgb(163, 184, 215));
        e.Graphics.DrawEllipse(halka, merkezX - 34, merkezY - 34, 68, 68);
        e.Graphics.FillPolygon(kuzey, new Point[] { new Point(merkezX, merkezY - 28),
            new Point(merkezX - 10, merkezY + 4), new Point(merkezX + 10, merkezY + 4) });
        e.Graphics.FillPolygon(guney, new Point[] { new Point(merkezX, merkezY + 28),
            new Point(merkezX - 10, merkezY + 4), new Point(merkezX + 10, merkezY + 4) });
        using Font yazi = new Font("Segoe UI", 10, FontStyle.Bold);
        TextFormatFlags hizalama = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(e.Graphics, "N · Kuzey", yazi, new Rectangle(merkezX - 48, merkezY - 61, 96, 23), Color.FromArgb(36, 91, 176), hizalama);
        TextRenderer.DrawText(e.Graphics, "S · Güney", yazi, new Rectangle(merkezX - 48, merkezY + 38, 96, 23), Color.SlateGray, hizalama);
        TextRenderer.DrawText(e.Graphics, "W\nBatı", Font, new Rectangle(merkezX - 100, merkezY - 22, 60, 44), Color.SlateGray, hizalama);
        TextRenderer.DrawText(e.Graphics, "E\nDoğu", Font, new Rectangle(merkezX + 40, merkezY - 22, 60, 44), Color.SlateGray, hizalama);
    }
}
