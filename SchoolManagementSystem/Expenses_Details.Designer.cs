namespace SchoolManagementSystem
{
    partial class Expenses_Details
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Expenses_Details));
            this.Btn_Add_Student = new System.Windows.Forms.Button();
            this.btnSearchExpenses = new System.Windows.Forms.Button();
            this.Employeesearchtxt = new System.Windows.Forms.TextBox();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.Btn_Print = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Student_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_BOD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Gender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Student_Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Delete_Student = new System.Windows.Forms.Button();
            this.Btn_Update_Student = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Print_btn = new System.Windows.Forms.Button();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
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
            this.Btn_Add_Student.TabIndex = 19;
            this.Btn_Add_Student.Text = "Add New Expences";
            this.Btn_Add_Student.UseVisualStyleBackColor = false;
            this.Btn_Add_Student.Click += new System.EventHandler(this.Btn_Add_Student_Click);
            // 
            // btnSearchExpenses
            // 
            this.btnSearchExpenses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchExpenses.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchExpenses.FlatAppearance.BorderSize = 0;
            this.btnSearchExpenses.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnSearchExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchExpenses.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchExpenses.ForeColor = System.Drawing.Color.White;
            this.btnSearchExpenses.Location = new System.Drawing.Point(1207, 50);
            this.btnSearchExpenses.Name = "btnSearchExpenses";
            this.btnSearchExpenses.Size = new System.Drawing.Size(115, 45);
            this.btnSearchExpenses.TabIndex = 29;
            this.btnSearchExpenses.Text = "Search";
            this.btnSearchExpenses.UseVisualStyleBackColor = false;
            this.btnSearchExpenses.Click += new System.EventHandler(this.btnSearchExpenses_Click);
            // 
            // Employeesearchtxt
            // 
            this.Employeesearchtxt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Employeesearchtxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Employeesearchtxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Employeesearchtxt.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Employeesearchtxt.Location = new System.Drawing.Point(892, 50);
            this.Employeesearchtxt.Multiline = true;
            this.Employeesearchtxt.Name = "Employeesearchtxt";
            this.Employeesearchtxt.Size = new System.Drawing.Size(319, 45);
            this.Employeesearchtxt.TabIndex = 30;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel7.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel7.Location = new System.Drawing.Point(5, 625);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1318, 5);
            this.panel7.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(714, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 23);
            this.label2.TabIndex = 31;
            this.label2.Text = "Seach By Name:";
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel5.Location = new System.Drawing.Point(3, 168);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1322, 5);
            this.panel5.TabIndex = 27;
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
            this.Btn_Print.TabIndex = 26;
            this.Btn_Print.Text = "Delete";
            this.Btn_Print.UseVisualStyleBackColor = false;
            this.Btn_Print.Click += new System.EventHandler(this.Btn_Print_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(5, 630);
            this.panel3.TabIndex = 3;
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
            this.label1.Size = new System.Drawing.Size(214, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Expences Details";
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.Controls.Add(this.dataGridView1);
            this.panel6.Location = new System.Drawing.Point(5, 171);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1317, 456);
            this.panel6.TabIndex = 28;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Student_ID,
            this.Student_Name,
            this.Student_BOD,
            this.Student_Gender,
            this.Student_Phone});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1317, 456);
            this.dataGridView1.TabIndex = 0;
            // 
            // Student_ID
            // 
            this.Student_ID.DataPropertyName = "id";
            this.Student_ID.HeaderText = "Expences Type";
            this.Student_ID.Name = "Student_ID";
            this.Student_ID.ReadOnly = true;
            this.Student_ID.Width = 250;
            // 
            // Student_Name
            // 
            this.Student_Name.DataPropertyName = "name";
            this.Student_Name.HeaderText = "Name";
            this.Student_Name.Name = "Student_Name";
            this.Student_Name.ReadOnly = true;
            this.Student_Name.Width = 250;
            // 
            // Student_BOD
            // 
            this.Student_BOD.HeaderText = "Date";
            this.Student_BOD.Name = "Student_BOD";
            this.Student_BOD.ReadOnly = true;
            this.Student_BOD.Width = 250;
            // 
            // Student_Gender
            // 
            this.Student_Gender.HeaderText = "Description";
            this.Student_Gender.Name = "Student_Gender";
            this.Student_Gender.ReadOnly = true;
            this.Student_Gender.Width = 250;
            // 
            // Student_Phone
            // 
            this.Student_Phone.HeaderText = "Amount";
            this.Student_Phone.Name = "Student_Phone";
            this.Student_Phone.ReadOnly = true;
            this.Student_Phone.Width = 250;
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
            this.btn_Delete_Student.TabIndex = 25;
            this.btn_Delete_Student.Text = "Expences Reports";
            this.btn_Delete_Student.UseVisualStyleBackColor = false;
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
            this.Btn_Update_Student.TabIndex = 24;
            this.Btn_Update_Student.Text = "Update Expences";
            this.Btn_Update_Student.UseVisualStyleBackColor = false;
            
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(0, 50);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(5, 580);
            this.panel4.TabIndex = 23;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(28)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1323, 50);
            this.panel1.TabIndex = 21;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1323, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 630);
            this.panel2.TabIndex = 22;
            // 
            // Print_btn
            // 
            this.Print_btn.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Print_btn.FlatAppearance.BorderSize = 0;
            this.Print_btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.Print_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Print_btn.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Print_btn.Location = new System.Drawing.Point(841, 117);
            this.Print_btn.Name = "Print_btn";
            this.Print_btn.Size = new System.Drawing.Size(115, 45);
            this.Print_btn.TabIndex = 32;
            this.Print_btn.Text = "Print";
            this.Print_btn.UseVisualStyleBackColor = false;
            this.Print_btn.Click += new System.EventHandler(this.Print_btn_Click);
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
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // Expenses_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1328, 630);
            this.Controls.Add(this.Print_btn);
            this.Controls.Add(this.Btn_Add_Student);
            this.Controls.Add(this.btnSearchExpenses);
            this.Controls.Add(this.Employeesearchtxt);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.Btn_Print);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.btn_Delete_Student);
            this.Controls.Add(this.Btn_Update_Student);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "Expenses_Details";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Expenses_Details";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_Add_Student;
        private System.Windows.Forms.Button btnSearchExpenses;
        private System.Windows.Forms.TextBox Employeesearchtxt;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button Btn_Print;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel6;
        public System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_Delete_Student;
        private System.Windows.Forms.Button Btn_Update_Student;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_BOD;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Gender;
        private System.Windows.Forms.DataGridViewTextBoxColumn Student_Phone;
        private System.Windows.Forms.Button Print_btn;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}