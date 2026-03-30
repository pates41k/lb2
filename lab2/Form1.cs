using System;
using System.Linq;
using System.Windows.Forms;

namespace lab2
{
    public partial class Form1 : Form
    {
        private Polynomial p1;
        private Polynomial p2;

        public Form1()
        {
            InitializeComponent();
        }

        private Polynomial ParsePolynomial(string input)
        {
            string[] parts = input.Split(new char[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double[] coeffs = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                coeffs[i] = Convert.ToDouble(parts[i]);
            }

            return new Polynomial(parts.Length - 1, coeffs);
        }

        private void UpdateCounter()
        {
            lblCount.Text = "Кількість створених об'єктів: " + Polynomial.ObjectCount;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                p1 = ParsePolynomial(tbPoly1.Text);
                p2 = ParsePolynomial(tbPoly2.Text);

                lblResult.Text = "P1 = " + p1.ToString() + Environment.NewLine +
                                 "P2 = " + p2.ToString();

                UpdateCounter();
            }
            catch
            {
                MessageBox.Show("Помилка введення коефіцієнтів!");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Polynomial sum = p1 + p2;
                lblResult.Text = "P1 + P2 = " + sum.ToString();
                UpdateCounter();
            }
            catch
            {
                MessageBox.Show("Спочатку створіть многочлени!");
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                Polynomial diff = p1 - p2;
                lblResult.Text = "P1 - P2 = " + diff.ToString();
                UpdateCounter();
            }
            catch
            {
                MessageBox.Show("Спочатку створіть многочлени!");
            }
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                Polynomial prod = p1 * p2;
                lblResult.Text = "P1 * P2 = " + prod.ToString();
                UpdateCounter();
            }
            catch
            {
                MessageBox.Show("Спочатку створіть многочлени!");
            }
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(tbX.Text);
                double value1 = p1.Evaluate(x);
                double value2 = p2.Evaluate(x);

                lblResult.Text = $"P1({x}) = {value1:F3}" + Environment.NewLine +
                                 $"P2({x}) = {value2:F3}";
            }
            catch
            {
                MessageBox.Show("Помилка! Перевірте введення x або многочленів.");
            }
        }
    }
}