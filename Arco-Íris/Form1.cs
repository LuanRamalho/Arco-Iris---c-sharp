using System.Drawing;
using System.Windows.Forms;

public partial class RainbowForm : Form
{
    public RainbowForm()
    {
        this.Text = "Arco-íris Gráfico";
        this.Width = 600;
        this.Height = 400;
        this.DoubleBuffered = true; // Evita cintilação ao redimensionar
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Cores clássicas do arco-íris
        Color[] colors = {
            Color.Red,
            Color.Orange,
            Color.Yellow,
            Color.Green,
            Color.Blue,
            Color.Indigo,
            Color.Violet,
            this.BackColor // "Corta" o centro para criar o efeito de arco
        };

        int centerX = 50;
        int centerY = 100;
        int baseWidth = 500;
        int baseHeight = 500;
        int thickness = 30;

        // Desenha círculos preenchidos decrescentes
        for (int i = 0; i < colors.Length; i++)
        {
            int offset = i * thickness;
            using (Brush brush = new SolidBrush(colors[i]))
            {
                g.FillEllipse(brush, 
                    centerX + offset, 
                    centerY + offset, 
                    baseWidth - (offset * 2), 
                    baseHeight - (offset * 2));
            }
        }
    }
}