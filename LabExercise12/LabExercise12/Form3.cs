using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabExercise12
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = @"C:\Users\Public\Documents\RegistrationData.txt";

            string data =
                        "Student No.: " + txtStudentNo.Text + Environment.NewLine +
                        "Full Name: " + txtLastName.Text + " " + txtFirstName.Text + " " + txtMI.Text + Environment.NewLine +
                        "Program: " + cmbProgram.Text + Environment.NewLine +
                        "Gender: " + cmbGender.Text + Environment.NewLine +
                        "Age: " + txtAge.Text + Environment.NewLine +
                        "Birthday: " + dtpBirthday.Text + Environment.NewLine +
                        "Contact No.: " + txtContact.Text + Environment.NewLine;

            File.WriteAllText(path, data);
            MessageBox.Show("Registration saved to file!");

            this.Close();
        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
