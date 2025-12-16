using System.Drawing;
using System.Windows.Forms;

class Rhomb : Figure
{
    private int h;
    private int v;

    public Rhomb(Form form, int x, int y, int h, int v)
        : base(form, x, y)
    {
        this.h = h;
        this.v = v;
    }

    public override void DrawBlack()
    {
        Graphics g = form.CreateGraphics();
        Point[] p =
        {
            new Point(x, y - v / 2),
            new Point(x + h / 2, y),
            new Point(x, y + v / 2),
            new Point(x - h / 2, y)
        };
        g.FillPolygon(Brushes.Black, p);
    }

    public override void HideDrawingBackGround()
    {
        Graphics g = form.CreateGraphics();
        Point[] p =
        {
            new Point(x, y - v / 2),
            new Point(x + h / 2, y),
            new Point(x, y + v / 2),
            new Point(x - h / 2, y)
        };
        g.FillPolygon(ne
