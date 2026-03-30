using System;
using System.Windows.Forms;

namespace WinFormsApp2

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            int price = 0;

            if (radioMargarita.Checked) price = 150;
            else if (radioPepperoni.Checked) price = 180;
            else if (radioHawaii.Checked) price = 170;
            else if (radioBBQ.Checked) price = 200;
            else
            {
                MessageBox.Show("Оберіть сорт піци!");
                return;
            }

            int count = (int)numCount.Value;
            double sum = price * count;

            if (count > 20)
                sum *= 0.9; // 10% знижка

            textResult.Text = $"Сума замовлення: {sum} грн";
        }
    }
}