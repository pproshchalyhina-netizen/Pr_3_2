namespace WinFormsApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.radioMargarita = new System.Windows.Forms.RadioButton();
            this.radioPepperoni = new System.Windows.Forms.RadioButton();
            this.radioHawaii = new System.Windows.Forms.RadioButton();
            this.radioBBQ = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.textResult = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.SuspendLayout();

            // Radio Buttons
            this.radioMargarita.Text = "Маргарита — 150 грн";
            this.radioMargarita.Location = new System.Drawing.Point(30, 30);

            this.radioPepperoni.Text = "Пепероні — 180 грн";
            this.radioPepperoni.Location = new System.Drawing.Point(30, 60);

            this.radioHawaii.Text = "Гавайська — 170 грн";
            this.radioHawaii.Location = new System.Drawing.Point(30, 90);

            this.radioBBQ.Text = "BBQ — 200 грн";
            this.radioBBQ.Location = new System.Drawing.Point(30, 120);

            // Label
            this.label1.Text = "Кількість піц:";
            this.label1.Location = new System.Drawing.Point(30, 160);

            // NumericUpDown
            this.numCount.Location = new System.Drawing.Point(150, 160);
            this.numCount.Minimum = 1;
            this.numCount.Maximum = 100;

            // Button
            this.buttonCalc.Text = "Розрахувати";
            this.buttonCalc.Location = new System.Drawing.Point(30, 200);
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);

            // Output
            this.textResult.Location = new System.Drawing.Point(30, 250);
            this.textResult.Multiline = true;
            this.textResult.Size = new System.Drawing.Size(250, 120);

            // Form Settings
            this.ClientSize = new System.Drawing.Size(350, 400);
            this.Controls.Add(this.radioMargarita);
            this.Controls.Add(this.radioPepperoni);
            this.Controls.Add(this.radioHawaii);
            this.Controls.Add(this.radioBBQ);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numCount);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.textResult);

            this.Text = "Замовлення піци (RadioButton)";

            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton radioMargarita;
        private System.Windows.Forms.RadioButton radioPepperoni;
        private System.Windows.Forms.RadioButton radioHawaii;
        private System.Windows.Forms.RadioButton radioBBQ;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.TextBox textResult;
    }
}