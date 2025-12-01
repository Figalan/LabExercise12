namespace LabExercise12
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;
        private TextBox textBox1;
        private Button button1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(200, 120);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(581, 104);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(360, 275);
            button1.Name = "button1";
            button1.Size = new Size(260, 55);
            button1.TabIndex = 1;
            button1.Text = "Create";
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(962, 510);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "FrmLab1";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
