using System.Drawing.Drawing2D;
using FileManager.Models;

namespace FileManager.Helpers;

public class DriveCard : Panel
{
    private DriveData _drive;

    public DriveData Drive
    {
        get { return _drive; }
    }

    public DriveCard(DriveData drive, int width)
    {
        _drive = drive;
        Size = new Size(width, 100);
        Margin = new Padding(0, 0, 0, 8);
        Cursor = Cursors.Hand;
        DoubleBuffered = true;     // يمنع الرعشة وقت الرسم
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // نسبة المستخدم من 0 إلى 1
        double ratio = 0;
        if (_drive.Total > 0)
            ratio = (double)_drive.Used / _drive.Total;

        // لو الدرايف قارب يمتلئ اللون أحمر، غير كده بنفسجي
        Color accent = Color.FromArgb(124, 58, 237);
        if (ratio >= 0.9) accent = Color.FromArgb(220, 38, 38);

        Color gray = Color.FromArgb(229, 231, 235);
        Color dark = Color.FromArgb(55, 65, 81);

        // 1) خلفية الكارت
        Rectangle cardRect = new Rectangle(0, 0, Width - 1, Height - 1);
        SolidBrush cardBrush = new SolidBrush(Color.FromArgb(249, 250, 251));
        Pen cardPen = new Pen(gray);
        g.FillRectangle(cardBrush, cardRect);
        g.DrawRectangle(cardPen, cardRect);

        // 2) الدونات: دايرة رمادية وفوقها قوس ملوّن بنسبة المستخدم
        Rectangle donut = new Rectangle(16, 14, 52, 52);
        Pen backPen = new Pen(gray, 8);
        g.DrawEllipse(backPen, donut);

        float sweep = (float)(360 * ratio);
        if (sweep >= 1)
        {
            if (sweep > 359.9f) sweep = 359.9f;
            Pen usedPen = new Pen(accent, 8);
            g.DrawArc(usedPen, donut, -90, sweep);    // -90 يعني نبدأ من فوق
            usedPen.Dispose();
        }

        // النسبة المئوية في نص الدونات
        Font percentFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        TextRenderer.DrawText(g, Math.Round(ratio * 100) + "%", percentFont, donut, dark,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // 3) النصوص
        string title = _drive.Label == "" ? _drive.TypeName : _drive.Label;
        Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        Font textFont = new Font("Segoe UI", 9F);
        int textWidth = Width - 90;

        TextRenderer.DrawText(g, title + " (" + _drive.Name.TrimEnd('\\') + ")", titleFont,
            new Rectangle(82, 12, textWidth, 20), dark, TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, "Used: " + FileHelper.FormatSize(_drive.Used), textFont,
            new Rectangle(82, 36, textWidth, 18), Color.Gray, TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, "Free: " + FileHelper.FormatSize(_drive.Free) + " of " + FileHelper.FormatSize(_drive.Total), textFont,
            new Rectangle(82, 54, textWidth, 18), Color.Gray, TextFormatFlags.EndEllipsis);

        // 4) شريط الاستخدام تحت
        int barX = 16;
        int barY = 80;
        int barWidth = Width - 33;
        SolidBrush barBack = new SolidBrush(gray);
        SolidBrush barUsed = new SolidBrush(accent);
        g.FillRectangle(barBack, barX, barY, barWidth, 10);
        g.FillRectangle(barUsed, barX, barY, (int)(barWidth * ratio), 10);

        // تنظيف الأدوات
        cardBrush.Dispose(); cardPen.Dispose(); backPen.Dispose();
        percentFont.Dispose(); titleFont.Dispose(); textFont.Dispose();
        barBack.Dispose(); barUsed.Dispose();
    }
}