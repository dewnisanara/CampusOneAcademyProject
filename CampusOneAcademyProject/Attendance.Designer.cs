namespace CampusOneAcademyProject
{
    partial class Attendance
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
            this.grpBoxAttendanceManagement = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.grpBoxAttendanceDetails = new System.Windows.Forms.GroupBox();
            this.cmbBoxAttendance = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblAttendance = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.grpBoxStudentDetails = new System.Windows.Forms.GroupBox();
            this.txtBoxCourse = new System.Windows.Forms.TextBox();
            this.cmbBoxRegNo = new System.Windows.Forms.ComboBox();
            this.txtBoxStudentName = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpBoxAttendanceManagement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grpBoxAttendanceDetails.SuspendLayout();
            this.grpBoxStudentDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxAttendanceManagement
            // 
            this.grpBoxAttendanceManagement.Controls.Add(this.btnClear);
            this.grpBoxAttendanceManagement.Controls.Add(this.btnDelete);
            this.grpBoxAttendanceManagement.Controls.Add(this.btnUpdate);
            this.grpBoxAttendanceManagement.Controls.Add(this.btnSave);
            this.grpBoxAttendanceManagement.Controls.Add(this.btnSearch);
            this.grpBoxAttendanceManagement.Controls.Add(this.dataGridView1);
            this.grpBoxAttendanceManagement.Controls.Add(this.grpBoxAttendanceDetails);
            this.grpBoxAttendanceManagement.Controls.Add(this.grpBoxStudentDetails);
            this.grpBoxAttendanceManagement.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxAttendanceManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxAttendanceManagement.Location = new System.Drawing.Point(21, 21);
            this.grpBoxAttendanceManagement.Name = "grpBoxAttendanceManagement";
            this.grpBoxAttendanceManagement.Size = new System.Drawing.Size(755, 625);
            this.grpBoxAttendanceManagement.TabIndex = 0;
            this.grpBoxAttendanceManagement.TabStop = false;
            this.grpBoxAttendanceManagement.Text = "Attendance Management";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(621, 416);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(93, 32);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(479, 416);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(91, 32);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(332, 416);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(91, 32);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(187, 416);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 32);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(42, 416);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(97, 32);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(42, 465);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(672, 117);
            this.dataGridView1.TabIndex = 2;
            // 
            // grpBoxAttendanceDetails
            // 
            this.grpBoxAttendanceDetails.Controls.Add(this.cmbBoxAttendance);
            this.grpBoxAttendanceDetails.Controls.Add(this.dtpDate);
            this.grpBoxAttendanceDetails.Controls.Add(this.lblAttendance);
            this.grpBoxAttendanceDetails.Controls.Add(this.lblDate);
            this.grpBoxAttendanceDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxAttendanceDetails.Location = new System.Drawing.Point(42, 254);
            this.grpBoxAttendanceDetails.Name = "grpBoxAttendanceDetails";
            this.grpBoxAttendanceDetails.Size = new System.Drawing.Size(672, 146);
            this.grpBoxAttendanceDetails.TabIndex = 1;
            this.grpBoxAttendanceDetails.TabStop = false;
            this.grpBoxAttendanceDetails.Text = "Attendance Details";
            // 
            // cmbBoxAttendance
            // 
            this.cmbBoxAttendance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.cmbBoxAttendance.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBoxAttendance.FormattingEnabled = true;
            this.cmbBoxAttendance.Location = new System.Drawing.Point(171, 89);
            this.cmbBoxAttendance.Name = "cmbBoxAttendance";
            this.cmbBoxAttendance.Size = new System.Drawing.Size(191, 31);
            this.cmbBoxAttendance.TabIndex = 7;
            this.cmbBoxAttendance.Text = "Select Attendance";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Location = new System.Drawing.Point(171, 46);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(326, 30);
            this.dtpDate.TabIndex = 6;
            // 
            // lblAttendance
            // 
            this.lblAttendance.AutoSize = true;
            this.lblAttendance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblAttendance.Location = new System.Drawing.Point(51, 89);
            this.lblAttendance.Name = "lblAttendance";
            this.lblAttendance.Size = new System.Drawing.Size(98, 23);
            this.lblAttendance.TabIndex = 4;
            this.lblAttendance.Text = "Attendance";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblDate.Location = new System.Drawing.Point(51, 46);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(46, 23);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date";
            // 
            // grpBoxStudentDetails
            // 
            this.grpBoxStudentDetails.Controls.Add(this.txtBoxCourse);
            this.grpBoxStudentDetails.Controls.Add(this.cmbBoxRegNo);
            this.grpBoxStudentDetails.Controls.Add(this.txtBoxStudentName);
            this.grpBoxStudentDetails.Controls.Add(this.lblCourse);
            this.grpBoxStudentDetails.Controls.Add(this.lblStudentName);
            this.grpBoxStudentDetails.Controls.Add(this.lblRegNo);
            this.grpBoxStudentDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxStudentDetails.Location = new System.Drawing.Point(42, 43);
            this.grpBoxStudentDetails.Name = "grpBoxStudentDetails";
            this.grpBoxStudentDetails.Size = new System.Drawing.Size(672, 185);
            this.grpBoxStudentDetails.TabIndex = 0;
            this.grpBoxStudentDetails.TabStop = false;
            this.grpBoxStudentDetails.Text = "Student Details";
            this.grpBoxStudentDetails.Enter += new System.EventHandler(this.grpBoxStudentDetails_Enter);
            // 
            // txtBoxCourse
            // 
            this.txtBoxCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtBoxCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxCourse.Location = new System.Drawing.Point(171, 140);
            this.txtBoxCourse.Name = "txtBoxCourse";
            this.txtBoxCourse.Size = new System.Drawing.Size(445, 30);
            this.txtBoxCourse.TabIndex = 5;
            // 
            // cmbBoxRegNo
            // 
            this.cmbBoxRegNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.cmbBoxRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBoxRegNo.FormattingEnabled = true;
            this.cmbBoxRegNo.Location = new System.Drawing.Point(171, 47);
            this.cmbBoxRegNo.Name = "cmbBoxRegNo";
            this.cmbBoxRegNo.Size = new System.Drawing.Size(121, 31);
            this.cmbBoxRegNo.TabIndex = 4;
            this.cmbBoxRegNo.SelectedIndexChanged += new System.EventHandler(this.cmbBoxRegNo_SelectedIndexChanged);
            this.cmbBoxRegNo.TextChanged += new System.EventHandler(this.cmbBoxRegNo_TextChanged);
            // 
            // txtBoxStudentName
            // 
            this.txtBoxStudentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtBoxStudentName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxStudentName.Location = new System.Drawing.Point(171, 91);
            this.txtBoxStudentName.Multiline = true;
            this.txtBoxStudentName.Name = "txtBoxStudentName";
            this.txtBoxStudentName.Size = new System.Drawing.Size(445, 30);
            this.txtBoxStudentName.TabIndex = 3;
            this.txtBoxStudentName.TextChanged += new System.EventHandler(this.txtBoxStudentName_TextChanged);
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblCourse.Location = new System.Drawing.Point(51, 140);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(63, 23);
            this.lblCourse.TabIndex = 2;
            this.lblCourse.Text = "Course";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblStudentName.Location = new System.Drawing.Point(51, 91);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(120, 23);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Student Name";
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(51, 47);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(67, 23);
            this.lblRegNo.TabIndex = 0;
            this.lblRegNo.Text = "Reg No";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(660, 668);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 35);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Attendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(800, 728);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.grpBoxAttendanceManagement);
            this.Name = "Attendance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Attendance";
            this.Load += new System.EventHandler(this.Attendance_Load);
            this.grpBoxAttendanceManagement.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grpBoxAttendanceDetails.ResumeLayout(false);
            this.grpBoxAttendanceDetails.PerformLayout();
            this.grpBoxStudentDetails.ResumeLayout(false);
            this.grpBoxStudentDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxAttendanceManagement;
        private System.Windows.Forms.GroupBox grpBoxAttendanceDetails;
        private System.Windows.Forms.GroupBox grpBoxStudentDetails;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblAttendance;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtBoxStudentName;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbBoxRegNo;
        private System.Windows.Forms.TextBox txtBoxCourse;
        private System.Windows.Forms.ComboBox cmbBoxAttendance;
    }
}