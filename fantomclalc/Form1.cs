using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fantomclalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtBroj1.TextChanged += (s, e) => { ValidateNumber(txtBroj1); UpdateFeedback(); };
            txtBroj2.TextChanged += (s, e) => { ValidateNumber(txtBroj2); UpdateFeedback(); };
            txtOp.TextChanged += (s, e) => { ValidateOperator(txtOp); UpdateFeedback(); }; ;
        }

        private void ValidateNumber(ValidatedTextBox tb)
        {
            bool ok = double.TryParse(tb.Text, out _);
            tb.IsValid = ok;
            tb.BackColor = ok ? Color.Honeydew : Color.MistyRose; 
            tb.Invalidate();
        }

        private void ValidateOperator(ValidatedTextBox tb)
        {
            string op = tb.Text.Trim();
            bool ok = op == "+" || op == "-" || op == "*" || op == "/";
            tb.IsValid = ok;
            tb.BackColor = ok ? Color.Honeydew : Color.MistyRose;
            tb.Invalidate();
        }
        private void UpdateFeedback()
        {
            string feedback = "";

            if (!txtBroj1.IsValid)
                feedback += "Broj 1 nije valjan.\n";
            if (!txtBroj2.IsValid)
                feedback += "Broj 2 nije valjan.\n";
            if (!txtOp.IsValid)
                feedback += "Operator nije valjan (+, -, *, /).\n";

            label1.Text = string.IsNullOrEmpty(feedback) ? "Unos je validan." : feedback;
        }

        private void txtBroj1_TextChanged(object sender, EventArgs e) => ValidateNumber(txtBroj1);
        private void txtBroj2_TextChanged(object sender, EventArgs e) => ValidateNumber(txtBroj2);
        private void txtOp_TextChanged(object sender, EventArgs e) => ValidateOperator(txtOp);

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // validacija prije računanja
            ValidateNumber(txtBroj1);
            ValidateNumber(txtBroj2);
            ValidateOperator(txtOp);
            UpdateFeedback();

            if (!txtBroj1.IsValid || !txtBroj2.IsValid || !txtOp.IsValid)
                return;

            double b1 = double.Parse(txtBroj1.Text);
            double b2 = double.Parse(txtBroj2.Text);
            string op = txtOp.Text.Trim();
            double result = 0;

            if (op == "/" && b2 == 0)
            {
                txtBroj2.IsValid = false;
                txtBroj2.BackColor = Color.MistyRose;
                txtBroj2.Invalidate();
                label1.Text = "Greška: dijeljenje s nulom!";
                return;
            }

            switch (op)
            {
                case "+": result = b1 + b2; break;
                case "-": result = b1 - b2; break;
                case "*": result = b1 * b2; break;
                case "/": result = b1 / b2; break;
            }

            label1.Text = "Rezultat: " + result.ToString();
        }
    }
}
