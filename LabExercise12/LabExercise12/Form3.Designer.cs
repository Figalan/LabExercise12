namespace LabExercise12
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtStudentNo = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            txtFirstName = new TextBox();
            txtMI = new TextBox();
            txtContact = new TextBox();
            cmbProgram = new ComboBox();
            cmbGender = new ComboBox();
            dtpBirthday = new DateTimePicker();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(360, 317);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Register";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 92);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 1;
            label1.Text = "Student No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 133);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 2;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 177);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 3;
            label3.Text = "Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 230);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 4;
            label4.Text = "Birthday";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(459, 92);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 5;
            label5.Text = "Program";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(445, 133);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 6;
            label6.Text = "First Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(674, 133);
            label7.Name = "label7";
            label7.Size = new Size(32, 20);
            label7.TabIndex = 7;
            label7.Text = "M.I.";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(468, 177);
            label8.Name = "label8";
            label8.Size = new Size(57, 20);
            label8.TabIndex = 8;
            label8.Text = "Gender";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(438, 230);
            label9.Name = "label9";
            label9.Size = new Size(87, 20);
            label9.TabIndex = 9;
            label9.Text = "Contact No.";
            // 
            // txtStudentNo
            // 
            txtStudentNo.Location = new Point(168, 85);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(226, 27);
            txtStudentNo.TabIndex = 10;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(168, 126);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(226, 27);
            txtLastName.TabIndex = 11;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(168, 170);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(125, 27);
            txtAge.TabIndex = 12;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(531, 126);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(137, 27);
            txtFirstName.TabIndex = 13;
            // 
            // txtMI
            // 
            txtMI.Location = new Point(712, 126);
            txtMI.Name = "txtMI";
            txtMI.Size = new Size(54, 27);
            txtMI.TabIndex = 14;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(531, 223);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(175, 27);
            txtContact.TabIndex = 15;
            // 
            // cmbProgram
            // 
            cmbProgram.Font = new Font("Segoe UI", 7F);
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Items.AddRange(new object[] { "Bachelor of Science in Computer Science (BSCS)", "Bachelor of Science in Information Technology (BSIT)", "Bachelor of Science in Business Administration (BSBA)", "Bachelor of Science in Accounting Information System (BSAIS)", "Bachelor of Science in Accountancy (BSA)", "Bachelor of Science in Hospitality Management (BSHM)", "Bachelor of Arts in Communication (BACOMM)", "Bachelor of Multimedia Arts (BMMA)", "Bachelor of Science in Tourism Management (BSTM)" });
            cmbProgram.Location = new Point(531, 89);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(263, 23);
            cmbProgram.TabIndex = 16;
            cmbProgram.SelectedIndexChanged += cmbProgram_SelectedIndexChanged;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(531, 169);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(157, 28);
            cmbGender.TabIndex = 17;
            cmbGender.Items.AddRange(new object[] {
                "Male",
                "Female",
                "Other" });
            // 
            // dtpBirthday
            // 
            dtpBirthday.Location = new Point(168, 223);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(250, 27);
            dtpBirthday.TabIndex = 18;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpBirthday);
            Controls.Add(cmbGender);
            Controls.Add(cmbProgram);
            Controls.Add(txtContact);
            Controls.Add(txtMI);
            Controls.Add(txtFirstName);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtStudentNo);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form3";
            Text = "FrmRegistration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtStudentNo;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtFirstName;
        private TextBox txtMI;
        private TextBox txtContact;
        private ComboBox cmbProgram;
        private ComboBox cmbGender;
        private DateTimePicker dtpBirthday;
    }
}