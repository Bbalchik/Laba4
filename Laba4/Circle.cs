using System.Drawing;
using System.Windows.Forms;

class Circle : Figure
{
    private int radius;

    public Circle(Form form, int x, int y, int radius)
        : base(form, x, y)
    {
        this.radius = radius;
    }

    public override void DrawBlack()
    {
        Graphics g = form.CreateGraphics();
        g.FillEllipse(Brushes.Black,
            x - radius, y - radius,
            radius * 2, radius * 2);
    }

    public override void HideDrawingBackGround()
    {
        Graphics g = form.CreateGraphics();
        g.FillEllipse(
            new SolidBrush(form.BackColor),
            x - radius, y - radius,
            radius * 2, radius * 2);
    }
}
