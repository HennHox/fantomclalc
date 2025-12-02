using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fantomclalc
{
    public class ValidatedTextBox : TextBox
    {
        public bool IsValid { get; set; } = true;

        public ValidatedTextBox()
        {
            this.BorderStyle = BorderStyle.None;
            this.Padding = new Padding(3);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 0x000F || m.Msg == 0x000133) // WM_PAINT | WM_NCPAINT
            {
                using (Graphics g = this.CreateGraphics())
                {
                    Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

                    Color borderColor = IsValid ? Color.Green : Color.Red;

                    using (Pen p = new Pen(borderColor, 2))
                    {
                        p.DashStyle = DashStyle.Dash;
                        g.DrawRectangle(p, rect);
                    }
                }
            }
        }
    }
}