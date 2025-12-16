using System.Threading;
using System.Windows.Forms;

abstract class Figure
{
    protected int x;
    protected int y;
    protected Form form;

    protected Figure(Form form, int x, int y)
    {
        this.form = form;
        this.x = x;
        this.y = y;
    }

    public abstract void DrawBlack();
    public abstract void HideDrawingBackGround();

    public void MoveRight()
    {
        for (int i = 0; i < 100; i++)
        {
            DrawBlack();
            Thread.Sleep(100);
            HideDrawingBackGround();
            x += 5;
        }
    }
}
