using System.Drawing;
using System.Windows.Forms;

class Square : Figure
{
    private int sideLength;

    public Square(Form form, int x, int y, int sideLength)
        : base(form, x, y)
    {
        this.sideLength = sideLength;
    }

    public override void DrawBlack()
    {
        Graphics g = form.CreateGraphics();
        g.FillRectangle(Brushes.Black,
            x - sideLength / 2,
            y - sideLength / 2,
            sideLength, sideLength);
    }

    public override void HideDrawingBackGround()
    {
        Graphics g = form.CreateGraphics();
        g.FillRectangle(
            new SolidBrush(form.BackColor),
            x - sideLength / 2,
            y - sideLength / 2,
            sideLength, sideLength);
    }
}
