namespace rejestrator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nameTextBox = new TextBox();
            lastnameTextBox = new TextBox();
            emailTextBox = new TextBox();
            groupBox = new GroupBox();
            femaleRadioButton = new RadioButton();
            maleRadioButton = new RadioButton();
            regulaminCheckBox = new CheckBox();
            registerButton = new Button();
            groupBox.SuspendLayout();
            SuspendLayout();
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(149, 56);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.PlaceholderText = "Imię";
            nameTextBox.Size = new Size(468, 23);
            nameTextBox.TabIndex = 0;
            // 
            // lastnameTextBox
            // 
            lastnameTextBox.Location = new Point(149, 121);
            lastnameTextBox.Name = "lastnameTextBox";
            lastnameTextBox.PlaceholderText = "Nazwisko";
            lastnameTextBox.Size = new Size(468, 23);
            lastnameTextBox.TabIndex = 1;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(149, 192);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "Email";
            emailTextBox.Size = new Size(468, 23);
            emailTextBox.TabIndex = 2;
            emailTextBox.TextChanged += emailTextBox_TextChanged;
            // 
            // groupBox
            // 
            groupBox.Controls.Add(femaleRadioButton);
            groupBox.Controls.Add(maleRadioButton);
            groupBox.Location = new Point(149, 248);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(468, 56);
            groupBox.TabIndex = 3;
            groupBox.TabStop = false;
            groupBox.Text = "groupBox1";
            groupBox.Enter += groupBox1_Enter;
            // 
            // femaleRadioButton
            // 
            femaleRadioButton.AutoSize = true;
            femaleRadioButton.Location = new Point(310, 22);
            femaleRadioButton.Name = "femaleRadioButton";
            femaleRadioButton.Size = new Size(65, 19);
            femaleRadioButton.TabIndex = 5;
            femaleRadioButton.TabStop = true;
            femaleRadioButton.Text = "Kobieta";
            femaleRadioButton.UseVisualStyleBackColor = true;
            femaleRadioButton.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // maleRadioButton
            // 
            maleRadioButton.AutoSize = true;
            maleRadioButton.Location = new Point(6, 31);
            maleRadioButton.Name = "maleRadioButton";
            maleRadioButton.Size = new Size(92, 19);
            maleRadioButton.TabIndex = 4;
            maleRadioButton.TabStop = true;
            maleRadioButton.Text = "Męższczyzna";
            maleRadioButton.UseVisualStyleBackColor = true;
            // 
            // regulaminCheckBox
            // 
            regulaminCheckBox.AutoSize = true;
            regulaminCheckBox.Location = new Point(150, 323);
            regulaminCheckBox.Name = "regulaminCheckBox";
            regulaminCheckBox.Size = new Size(151, 19);
            regulaminCheckBox.TabIndex = 4;
            regulaminCheckBox.Text = "Akceptacja Regulaminu";
            regulaminCheckBox.UseVisualStyleBackColor = true;
            regulaminCheckBox.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // registerButton
            // 
            registerButton.Enabled = false;
            registerButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            registerButton.Location = new Point(281, 372);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(208, 36);
            registerButton.TabIndex = 5;
            registerButton.Text = "Zarejestruj";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(registerButton);
            Controls.Add(regulaminCheckBox);
            Controls.Add(groupBox);
            Controls.Add(emailTextBox);
            Controls.Add(lastnameTextBox);
            Controls.Add(nameTextBox);
            Name = "Form1";
            Text = "Form1";
            groupBox.ResumeLayout(false);
            groupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox nameTextBox;
        private TextBox lastnameTextBox;
        private TextBox emailTextBox;
        private GroupBox groupBox;
        private RadioButton femaleRadioButton;
        private RadioButton maleRadioButton;
        private CheckBox regulaminCheckBox;
        private Button registerButton;
    }
}
