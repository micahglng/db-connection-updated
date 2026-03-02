namespace ACT1A_MICAH
{
    partial class RegisterStudent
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            txtAge = new TextBox();
            btnSaveRecord = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(133, 48);
            label1.Name = "label1";
            label1.Size = new Size(261, 20);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(95, 84);
            label2.Name = "label2";
            label2.Size = new Size(79, 17);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(97, 118);
            label3.Name = "label3";
            label3.Size = new Size(77, 17);
            label3.TabIndex = 2;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(124, 152);
            label4.Name = "label4";
            label4.Size = new Size(50, 17);
            label4.TabIndex = 3;
            label4.Text = "Course";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(117, 184);
            label5.Name = "label5";
            label5.Size = new Size(57, 17);
            label5.TabIndex = 4;
            label5.Text = "Section:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(133, 222);
            label6.Name = "label6";
            label6.Size = new Size(36, 17);
            label6.TabIndex = 5;
            label6.Text = "Age:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F);
            txtFirstName.Location = new Point(190, 83);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(215, 27);
            txtFirstName.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11.25F);
            txtLastName.Location = new Point(190, 116);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(215, 27);
            txtLastName.TabIndex = 7;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 11.25F);
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(190, 149);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(215, 28);
            cbCourse.TabIndex = 8;
            cbCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 11.25F);
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(190, 183);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(215, 28);
            cbSection.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 11.25F);
            txtAge.Location = new Point(190, 217);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(215, 27);
            txtAge.TabIndex = 10;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveRecord.Location = new Point(190, 250);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(215, 44);
            btnSaveRecord.TabIndex = 11;
            btnSaveRecord.Text = "SAVE RECORD";
            btnSaveRecord.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 422);
            Controls.Add(btnSaveRecord);
            Controls.Add(txtAge);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private TextBox txtAge;
        private Button btnSaveRecord;
    }
}