namespace CampusOneAcademyProject
{
    partial class Payments_Form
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
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.grpBoxPaymentManagement = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpBoxPaymentDetails = new System.Windows.Forms.GroupBox();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.txtBoxCourseFee = new System.Windows.Forms.TextBox();
            this.txtBoxAmountPaid = new System.Windows.Forms.TextBox();
            this.txtBoxBalance = new System.Windows.Forms.TextBox();
            this.txtBoxPaymentStatus = new System.Windows.Forms.TextBox();
            this.lblCourseFee = new System.Windows.Forms.Label();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.grpBoxStudentDetails = new System.Windows.Forms.GroupBox();
            this.txtBoxCourse = new System.Windows.Forms.TextBox();
            this.cmbBoxRegNo = new System.Windows.Forms.ComboBox();
            this.txtBoxStudentName = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.grpBoxPaymentManagement.SuspendLayout();
            this.grpBoxPaymentDetails.SuspendLayout();
            this.grpBoxStudentDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPayments
            // 
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayments.Location = new System.Drawing.Point(41, 599);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.RowHeadersWidth = 51;
            this.dgvPayments.RowTemplate.Height = 24;
            this.dgvPayments.Size = new System.Drawing.Size(667, 127);
            this.dgvPayments.TabIndex = 0;
            // 
            // grpBoxPaymentManagement
            // 
            this.grpBoxPaymentManagement.Controls.Add(this.btnClear);
            this.grpBoxPaymentManagement.Controls.Add(this.btnDelete);
            this.grpBoxPaymentManagement.Controls.Add(this.btnUpdate);
            this.grpBoxPaymentManagement.Controls.Add(this.btnSearch);
            this.grpBoxPaymentManagement.Controls.Add(this.btnSave);
            this.grpBoxPaymentManagement.Controls.Add(this.grpBoxPaymentDetails);
            this.grpBoxPaymentManagement.Controls.Add(this.grpBoxStudentDetails);
            this.grpBoxPaymentManagement.Controls.Add(this.dgvPayments);
            this.grpBoxPaymentManagement.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxPaymentManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxPaymentManagement.Location = new System.Drawing.Point(24, 24);
            this.grpBoxPaymentManagement.Name = "grpBoxPaymentManagement";
            this.grpBoxPaymentManagement.Size = new System.Drawing.Size(750, 768);
            this.grpBoxPaymentManagement.TabIndex = 1;
            this.grpBoxPaymentManagement.TabStop = false;
            this.grpBoxPaymentManagement.Text = "Payments Management";
            this.grpBoxPaymentManagement.Enter += new System.EventHandler(this.grpBoxPaymentManagement_Enter);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(620, 545);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(88, 37);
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
            this.btnDelete.Location = new System.Drawing.Point(481, 545);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(91, 37);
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
            this.btnUpdate.Location = new System.Drawing.Point(330, 545);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(104, 37);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(186, 545);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(96, 37);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(41, 545);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 37);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpBoxPaymentDetails
            // 
            this.grpBoxPaymentDetails.Controls.Add(this.dtpPaymentDate);
            this.grpBoxPaymentDetails.Controls.Add(this.txtBoxCourseFee);
            this.grpBoxPaymentDetails.Controls.Add(this.txtBoxAmountPaid);
            this.grpBoxPaymentDetails.Controls.Add(this.txtBoxBalance);
            this.grpBoxPaymentDetails.Controls.Add(this.txtBoxPaymentStatus);
            this.grpBoxPaymentDetails.Controls.Add(this.lblCourseFee);
            this.grpBoxPaymentDetails.Controls.Add(this.lblAmountPaid);
            this.grpBoxPaymentDetails.Controls.Add(this.lblPaymentDate);
            this.grpBoxPaymentDetails.Controls.Add(this.lblBalance);
            this.grpBoxPaymentDetails.Controls.Add(this.lblPaymentStatus);
            this.grpBoxPaymentDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxPaymentDetails.Location = new System.Drawing.Point(41, 244);
            this.grpBoxPaymentDetails.Name = "grpBoxPaymentDetails";
            this.grpBoxPaymentDetails.Size = new System.Drawing.Size(667, 279);
            this.grpBoxPaymentDetails.TabIndex = 2;
            this.grpBoxPaymentDetails.TabStop = false;
            this.grpBoxPaymentDetails.Text = "Payment Details";
            this.grpBoxPaymentDetails.Enter += new System.EventHandler(this.grpBoxPaymentDetails_Enter);
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.dtpPaymentDate.Location = new System.Drawing.Point(167, 131);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(322, 30);
            this.dtpPaymentDate.TabIndex = 7;
            this.dtpPaymentDate.ValueChanged += new System.EventHandler(this.dtpPaymentDate_ValueChanged);
            // 
            // txtBoxCourseFee
            // 
            this.txtBoxCourseFee.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxCourseFee.Location = new System.Drawing.Point(167, 41);
            this.txtBoxCourseFee.Name = "txtBoxCourseFee";
            this.txtBoxCourseFee.Size = new System.Drawing.Size(455, 30);
            this.txtBoxCourseFee.TabIndex = 3;
            this.txtBoxCourseFee.TextChanged += new System.EventHandler(this.txtBoxCourseFee_TextChanged);
            // 
            // txtBoxAmountPaid
            // 
            this.txtBoxAmountPaid.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxAmountPaid.Location = new System.Drawing.Point(167, 90);
            this.txtBoxAmountPaid.Name = "txtBoxAmountPaid";
            this.txtBoxAmountPaid.Size = new System.Drawing.Size(455, 30);
            this.txtBoxAmountPaid.TabIndex = 4;
            this.txtBoxAmountPaid.TextChanged += new System.EventHandler(this.txtBoxAmountPaid_TextChanged);
            // 
            // txtBoxBalance
            // 
            this.txtBoxBalance.BackColor = System.Drawing.Color.White;
            this.txtBoxBalance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxBalance.Location = new System.Drawing.Point(167, 172);
            this.txtBoxBalance.Name = "txtBoxBalance";
            this.txtBoxBalance.ReadOnly = true;
            this.txtBoxBalance.Size = new System.Drawing.Size(455, 30);
            this.txtBoxBalance.TabIndex = 5;
            // 
            // txtBoxPaymentStatus
            // 
            this.txtBoxPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxPaymentStatus.Location = new System.Drawing.Point(167, 223);
            this.txtBoxPaymentStatus.Name = "txtBoxPaymentStatus";
            this.txtBoxPaymentStatus.Size = new System.Drawing.Size(455, 30);
            this.txtBoxPaymentStatus.TabIndex = 6;
            // 
            // lblCourseFee
            // 
            this.lblCourseFee.AutoSize = true;
            this.lblCourseFee.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblCourseFee.Location = new System.Drawing.Point(26, 41);
            this.lblCourseFee.Name = "lblCourseFee";
            this.lblCourseFee.Size = new System.Drawing.Size(94, 23);
            this.lblCourseFee.TabIndex = 2;
            this.lblCourseFee.Text = "Course Fee";
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblAmountPaid.Location = new System.Drawing.Point(26, 90);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(109, 23);
            this.lblAmountPaid.TabIndex = 3;
            this.lblAmountPaid.Text = "Amount Paid";
            this.lblAmountPaid.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblPaymentDate.Location = new System.Drawing.Point(26, 131);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(117, 23);
            this.lblPaymentDate.TabIndex = 4;
            this.lblPaymentDate.Text = "Payment Date";
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblBalance.Location = new System.Drawing.Point(26, 172);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(69, 23);
            this.lblBalance.TabIndex = 5;
            this.lblBalance.Text = "Balance";
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblPaymentStatus.Location = new System.Drawing.Point(26, 223);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(127, 23);
            this.lblPaymentStatus.TabIndex = 6;
            this.lblPaymentStatus.Text = "Payment Status";
            // 
            // grpBoxStudentDetails
            // 
            this.grpBoxStudentDetails.Controls.Add(this.txtBoxCourse);
            this.grpBoxStudentDetails.Controls.Add(this.cmbBoxRegNo);
            this.grpBoxStudentDetails.Controls.Add(this.txtBoxStudentName);
            this.grpBoxStudentDetails.Controls.Add(this.lblCourse);
            this.grpBoxStudentDetails.Controls.Add(this.lblRegNo);
            this.grpBoxStudentDetails.Controls.Add(this.lblStudentName);
            this.grpBoxStudentDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxStudentDetails.Location = new System.Drawing.Point(41, 47);
            this.grpBoxStudentDetails.Name = "grpBoxStudentDetails";
            this.grpBoxStudentDetails.Size = new System.Drawing.Size(667, 158);
            this.grpBoxStudentDetails.TabIndex = 1;
            this.grpBoxStudentDetails.TabStop = false;
            this.grpBoxStudentDetails.Text = "Student Details";
            this.grpBoxStudentDetails.Enter += new System.EventHandler(this.grpBoxStudentDetails_Enter);
            // 
            // txtBoxCourse
            // 
            this.txtBoxCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxCourse.Location = new System.Drawing.Point(167, 109);
            this.txtBoxCourse.Name = "txtBoxCourse";
            this.txtBoxCourse.Size = new System.Drawing.Size(455, 30);
            this.txtBoxCourse.TabIndex = 4;
            this.txtBoxCourse.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cmbBoxRegNo
            // 
            this.cmbBoxRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBoxRegNo.FormattingEnabled = true;
            this.cmbBoxRegNo.Location = new System.Drawing.Point(167, 34);
            this.cmbBoxRegNo.Name = "cmbBoxRegNo";
            this.cmbBoxRegNo.Size = new System.Drawing.Size(84, 31);
            this.cmbBoxRegNo.TabIndex = 3;
            this.cmbBoxRegNo.SelectedIndexChanged += new System.EventHandler(this.cmbBoxRegNo_SelectedIndexChanged);
            // 
            // txtBoxStudentName
            // 
            this.txtBoxStudentName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtBoxStudentName.Location = new System.Drawing.Point(167, 73);
            this.txtBoxStudentName.Name = "txtBoxStudentName";
            this.txtBoxStudentName.Size = new System.Drawing.Size(455, 30);
            this.txtBoxStudentName.TabIndex = 2;
            this.txtBoxStudentName.TextChanged += new System.EventHandler(this.txtBoxStudentName_TextChanged);
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblCourse.Location = new System.Drawing.Point(26, 108);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(63, 23);
            this.lblCourse.TabIndex = 1;
            this.lblCourse.Text = "Course";
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(26, 34);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(67, 23);
            this.lblRegNo.TabIndex = 0;
            this.lblRegNo.Text = "Reg No";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblStudentName.Location = new System.Drawing.Point(26, 73);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(120, 23);
            this.lblStudentName.TabIndex = 0;
            this.lblStudentName.Text = "Student Name";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(657, 799);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 40);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Payments_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(800, 847);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.grpBoxPaymentManagement);
            this.Name = "Payments_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payments_Form";
            this.Load += new System.EventHandler(this.Payments_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.grpBoxPaymentManagement.ResumeLayout(false);
            this.grpBoxPaymentDetails.ResumeLayout(false);
            this.grpBoxPaymentDetails.PerformLayout();
            this.grpBoxStudentDetails.ResumeLayout(false);
            this.grpBoxStudentDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.GroupBox grpBoxPaymentManagement;
        private System.Windows.Forms.GroupBox grpBoxPaymentDetails;
        private System.Windows.Forms.GroupBox grpBoxStudentDetails;
        private System.Windows.Forms.Label lblCourseFee;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtBoxCourseFee;
        private System.Windows.Forms.TextBox txtBoxAmountPaid;
        private System.Windows.Forms.TextBox txtBoxBalance;
        private System.Windows.Forms.TextBox txtBoxPaymentStatus;
        private System.Windows.Forms.TextBox txtBoxStudentName;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.ComboBox cmbBoxRegNo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.TextBox txtBoxCourse;
    }
}