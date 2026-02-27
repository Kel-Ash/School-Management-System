namespace SchoolManagementSystem
{
    partial class Student_Registration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student_Registration));
            this.Btn_Add_Student = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.Btn_Update_Student = new System.Windows.Forms.Button();
            this.btn_Delete_Student = new System.Windows.Forms.Button();
            this.Btn_Print = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Student_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_BOD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Gender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Section = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Father_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Father_Occupation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Father_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Father_Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Mother_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Mother_Occupation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Mother_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Mother_Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Guardian_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Guardian_Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Guardian_Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel7 = new System.Windows.Forms.Panel();
            this.studentsearchtxt = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_Add_Student
            // 
            this.Btn_Add_Student.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_Add_Student.FlatAppearance.BorderSize = 0;
            this.Btn_Add_Student.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.Btn_Add_Student.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Add_Student.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Add_Student.Location = new System.Drawing.Point(14, 117);
            this.Btn_Add_Student.Name = "Btn_Add_Student";
            this.Btn_Add_Student.Size = new System.Drawing.Size(216, 45);
            this.Btn_Add_Student.TabIndex = 0;
            this.Btn_Add_Student.Text = "Add New Student";
            this.Btn_Add_Student.UseVisualStyleBackColor = false;
            this.Btn_Add_Student.Click += new System.EventHandler(this.Btn_Add_Student_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1321, 50);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(567, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Student Details";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1316, 50);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 564);
            this.panel2.TabIndex = 2;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(5, 564);
            this.panel3.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(0, 50);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(5, 564);
            this.panel4.TabIndex = 4;
            // 
            // Btn_Update_Student
            // 
            this.Btn_Update_Student.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_Update_Student.FlatAppearance.BorderSize = 0;
            this.Btn_Update_Student.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.Btn_Update_Student.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Update_Student.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Update_Student.Location = new System.Drawing.Point(246, 117);
            this.Btn_Update_Student.Name = "Btn_Update_Student";
            this.Btn_Update_Student.Size = new System.Drawing.Size(216, 45);
            this.Btn_Update_Student.TabIndex = 5;
            this.Btn_Update_Student.Text = "Update Student";
            this.Btn_Update_Student.UseVisualStyleBackColor = false;
            this.Btn_Update_Student.Click += new System.EventHandler(this.Btn_Update_Student_Click);
            // 
            // btn_Delete_Student
            // 
            this.btn_Delete_Student.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btn_Delete_Student.FlatAppearance.BorderSize = 0;
            this.btn_Delete_Student.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btn_Delete_Student.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete_Student.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete_Student.Location = new System.Drawing.Point(479, 117);
            this.btn_Delete_Student.Name = "btn_Delete_Student";
            this.btn_Delete_Student.Size = new System.Drawing.Size(216, 45);
            this.btn_Delete_Student.TabIndex = 6;
            this.btn_Delete_Student.Text = "Delete ";
            this.btn_Delete_Student.UseVisualStyleBackColor = false;
            this.btn_Delete_Student.Click += new System.EventHandler(this.btn_Delete_Student_Click);
            // 
            // Btn_Print
            // 
            this.Btn_Print.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_Print.FlatAppearance.BorderSize = 0;
            this.Btn_Print.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.Btn_Print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Print.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Print.Location = new System.Drawing.Point(711, 117);
            this.Btn_Print.Name = "Btn_Print";
            this.Btn_Print.Size = new System.Drawing.Size(115, 45);
            this.Btn_Print.TabIndex = 7;
            this.Btn_Print.Text = "Print";
            this.Btn_Print.UseVisualStyleBackColor = false;
            this.Btn_Print.Click += new System.EventHandler(this.Btn_Print_Click);
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel5.Location = new System.Drawing.Point(3, 168);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1315, 5);
            this.panel5.TabIndex = 8;
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.Controls.Add(this.dataGridView1);
            this.panel6.Location = new System.Drawing.Point(12, 179);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1297, 423);
            this.panel6.TabIndex = 9;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Student_ID,
            this.Student_Name,
            this.Student_BOD,
            this.Student_Gender,
            this.Student_Phone,
            this.Student_Email,
            this.Student_Section,
            this.Student_Father_Name,
            this.Student_Father_Occupation,
            this.Student_Father_Email,
            this.Student_Father_Phone,
            this.Student_Mother_Name,
            this.Student_Mother_Occupation,
            this.Student_Mother_Email,
            this.Student_Mother_Number,
            this.Student_Guardian_Name,
            this.Student_Guardian_Number,
            this.Student_Guardian_Email});
            this.dataGridView1.Location = new System.Drawing.Point(3, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1291, 417);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Student_ID
            // 
            this.Student_ID.DataPropertyName = "id";
            this.Student_ID.FillWeight = 144.2308F;
            this.Student_ID.HeaderText = "StudentID";
            this.Student_ID.Name = "Student_ID";
            this.Student_ID.ReadOnly = true;
            // 
            // Student_Name
            // 
            this.Student_Name.DataPropertyName = "name";
            this.Student_Name.FillWeight = 135.9087F;
            this.Student_Name.HeaderText = "Name";
            this.Student_Name.Name = "Student_Name";
            this.Student_Name.ReadOnly = true;
            this.Student_Name.Width = 94;
            // 
            // Student_BOD
            // 
            this.Student_BOD.FillWeight = 128.2534F;
            this.Student_BOD.HeaderText = "BOD";
            this.Student_BOD.Name = "Student_BOD";
            this.Student_BOD.ReadOnly = true;
            this.Student_BOD.Width = 89;
            // 
            // Student_Gender
            // 
            this.Student_Gender.FillWeight = 121.2116F;
            this.Student_Gender.HeaderText = "Gender";
            this.Student_Gender.Name = "Student_Gender";
            this.Student_Gender.ReadOnly = true;
            this.Student_Gender.Width = 84;
            // 
            // Student_Phone
            // 
            this.Student_Phone.FillWeight = 114.734F;
            this.Student_Phone.HeaderText = "Contact";
            this.Student_Phone.Name = "Student_Phone";
            this.Student_Phone.ReadOnly = true;
            this.Student_Phone.Width = 80;
            // 
            // Student_Email
            // 
            this.Student_Email.FillWeight = 108.7755F;
            this.Student_Email.HeaderText = "Address";
            this.Student_Email.Name = "Student_Email";
            this.Student_Email.ReadOnly = true;
            this.Student_Email.Width = 75;
            // 
            // Student_Section
            // 
            this.Student_Section.FillWeight = 103.2944F;
            this.Student_Section.HeaderText = "Grade";
            this.Student_Section.Name = "Student_Section";
            this.Student_Section.ReadOnly = true;
            this.Student_Section.Width = 72;
            // 
            // Student_Father_Name
            // 
            this.Student_Father_Name.FillWeight = 147.3786F;
            this.Student_Father_Name.HeaderText = "Father Name";
            this.Student_Father_Name.Name = "Student_Father_Name";
            this.Student_Father_Name.ReadOnly = true;
            this.Student_Father_Name.Width = 150;
            // 
            // Student_Father_Occupation
            // 
            this.Student_Father_Occupation.FillWeight = 134.5172F;
            this.Student_Father_Occupation.HeaderText = "Father_Occupation";
            this.Student_Father_Occupation.Name = "Student_Father_Occupation";
            this.Student_Father_Occupation.ReadOnly = true;
            this.Student_Father_Occupation.Width = 150;
            // 
            // Student_Father_Email
            // 
            this.Student_Father_Email.FillWeight = 82.13439F;
            this.Student_Father_Email.HeaderText = "Address";
            this.Student_Father_Email.Name = "Student_Father_Email";
            this.Student_Father_Email.ReadOnly = true;
            // 
            // Student_Father_Phone
            // 
            this.Student_Father_Phone.FillWeight = 78.78799F;
            this.Student_Father_Phone.HeaderText = "Contact";
            this.Student_Father_Phone.Name = "Student_Father_Phone";
            this.Student_Father_Phone.ReadOnly = true;
            // 
            // Student_Mother_Name
            // 
            this.Student_Mother_Name.FillWeight = 113.5646F;
            this.Student_Mother_Name.HeaderText = "Mother Name";
            this.Student_Mother_Name.Name = "Student_Mother_Name";
            this.Student_Mother_Name.ReadOnly = true;
            this.Student_Mother_Name.Width = 150;
            // 
            // Student_Mother_Occupation
            // 
            this.Student_Mother_Occupation.FillWeight = 69.84488F;
            this.Student_Mother_Occupation.HeaderText = "Occupation";
            this.Student_Mother_Occupation.Name = "Student_Mother_Occupation";
            this.Student_Mother_Occupation.ReadOnly = true;
            // 
            // Student_Mother_Email
            // 
            this.Student_Mother_Email.FillWeight = 67.48321F;
            this.Student_Mother_Email.HeaderText = "Address";
            this.Student_Mother_Email.Name = "Student_Mother_Email";
            this.Student_Mother_Email.ReadOnly = true;
            // 
            // Student_Mother_Number
            // 
            this.Student_Mother_Number.FillWeight = 65.31078F;
            this.Student_Mother_Number.HeaderText = "Contact";
            this.Student_Mother_Number.Name = "Student_Mother_Number";
            this.Student_Mother_Number.ReadOnly = true;
            // 
            // Student_Guardian_Name
            // 
            this.Student_Guardian_Name.FillWeight = 63.31242F;
            this.Student_Guardian_Name.HeaderText = "Guardian";
            this.Student_Guardian_Name.Name = "Student_Guardian_Name";
            this.Student_Guardian_Name.ReadOnly = true;
            // 
            // Student_Guardian_Number
            // 
            this.Student_Guardian_Number.FillWeight = 61.47421F;
            this.Student_Guardian_Number.HeaderText = "Contact";
            this.Student_Guardian_Number.Name = "Student_Guardian_Number";
            this.Student_Guardian_Number.ReadOnly = true;
            // 
            // Student_Guardian_Email
            // 
            this.Student_Guardian_Email.FillWeight = 59.78326F;
            this.Student_Guardian_Email.HeaderText = "Address";
            this.Student_Guardian_Email.Name = "Student_Guardian_Email";
            this.Student_Guardian_Email.ReadOnly = true;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel7.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel7.Location = new System.Drawing.Point(5, 609);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1311, 5);
            this.panel7.TabIndex = 1;
            // 
            // studentsearchtxt
            // 
            this.studentsearchtxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.studentsearchtxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.studentsearchtxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.studentsearchtxt.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentsearchtxt.Location = new System.Drawing.Point(886, 50);
            this.studentsearchtxt.Multiline = true;
            this.studentsearchtxt.Name = "studentsearchtxt";
            this.studentsearchtxt.Size = new System.Drawing.Size(319, 45);
            this.studentsearchtxt.TabIndex = 17;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(1201, 50);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(115, 45);
            this.btnSearch.TabIndex = 14;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(645, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 23);
            this.label2.TabIndex = 18;
            this.label2.Text = "Seach By ID or Name:";
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage_1);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // Student_Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1321, 614);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.studentsearchtxt);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.Btn_Print);
            this.Controls.Add(this.btn_Delete_Student);
            this.Controls.Add(this.Btn_Update_Student);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Btn_Add_Student);
            this.Name = "Student_Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Student Registration Login";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_Add_Student;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button Btn_Update_Student;
        private System.Windows.Forms.Button btn_Delete_Student;
        private System.Windows.Forms.Button Btn_Print;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TextBox studentsearchtxt;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_BOD;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Gender;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Section;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Father_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Father_Occupation;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Father_Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Father_Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Mother_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Mother_Occupation;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Mother_Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Mother_Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Guardian_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Guardian_Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Guardian_Email;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        public System.Windows.Forms.DataGridView dataGridView1;
    }
}