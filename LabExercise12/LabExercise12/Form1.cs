using System;
using System.IO;
using System.Windows.Forms;

namespace LabExercise12
{
    public partial class Form1 : Form
    {
        public static string SetFileName = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
            this.Hide();

            string getInput = textBox1.Text;

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, SetFileName + ".txt")))
            {
                outputFile.WriteLine(getInput);
            }
        }
    }
}
