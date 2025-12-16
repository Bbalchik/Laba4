using System;
using System.Windows.Forms;
using System.Drawing;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        Figure c = new Circle(this, 50, 100, 30);
        Figure s = new Square(this, 50, 200, 50);
        Figure r = new Rhomb(this, 50, 300, 60, 40);

        c.MoveRight();
        s.MoveRight();
        r.MoveRight();
    }
}
