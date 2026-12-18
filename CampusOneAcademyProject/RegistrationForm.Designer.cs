namespace CampusOneAcademyProject
{
    partial class RegistrationForm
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
            this.lblRegNo = new System.Windows.Forms.Label();
            this.cmbRegNo = new System.Windows.Forms.ComboBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblHomePhone = new System.Windows.Forms.Label();
            this.lblParentName = new System.Windows.Forms.Label();
            this.txtHomePhone = new System.Windows.Forms.TextBox();
            this.txtParentName = new System.Windows.Forms.TextBox();
            this.lblNIC = new System.Windows.Forms.Label();
            this.txtNIC = new System.Windows.Forms.TextBox();
            this.lblContacatNo = new System.Windows.Forms.Label();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lnkLogout = new System.Windows.Forms.LinkLabel();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.grpBoxStudentsRegistration = new System.Windows.Forms.GroupBox();
            this.grpBoxParentDetails = new System.Windows.Forms.GroupBox();
            this.grpBoxContactDetails = new System.Windows.Forms.GroupBox();
            this.txtMobilePhone = new System.Windows.Forms.TextBox();
            this.lblMobilePhone = new System.Windows.Forms.Label();
            this.grpBoxBasicDet = new System.Windows.Forms.GroupBox();
            this.txtCourse = new System.Windows.Forms.TextBox();
            this.lblCourse = new System.Windows.Forms.Label();
            this.grpBoxStudentsRegistration.SuspendLayout();
            this.grpBoxParentDetails.SuspendLayout();
            this.grpBoxContactDetails.SuspendLayout();
            this.grpBoxBasicDet.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblRegNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.lblRegNo.Location = new System.Drawing.Point(58, 35);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(67, 23);
            this.lblRegNo.TabIndex = 0;
            this.lblRegNo.Text = "Reg No";
            // 
            // cmbRegNo
            // 
            this.cmbRegNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.cmbRegNo.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.cmbRegNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.cmbRegNo.FormattingEnabled = true;
            this.cmbRegNo.Location = new System.Drawing.Point(203, 35);
            this.cmbRegNo.Name = "cmbRegNo";
            this.cmbRegNo.Size = new System.Drawing.Size(121, 31);
            this.cmbRegNo.TabIndex = 1;
            this.cmbRegNo.SelectedIndexChanged += new System.EventHandler(this.cmbBox1_SelectedIndexChanged);
            this.cmbRegNo.TextChanged += new System.EventHandler(this.cmbRegNo_TextChanged);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(27, 54);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(92, 23);
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Text = "First Name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtFirstName.Location = new System.Drawing.Point(170, 54);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(432, 30);
            this.txtFirstName.TabIndex = 3;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblLastName.Location = new System.Drawing.Point(27, 99);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(91, 23);
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "Last Name";
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtLastName.Location = new System.Drawing.Point(172, 99);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(430, 30);
            this.txtLastName.TabIndex = 5;
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblDateOfBirth.Location = new System.Drawing.Point(27, 144);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(107, 23);
            this.lblDateOfBirth.TabIndex = 6;
            this.lblDateOfBirth.Text = "Date of Birth";
            // 
            // dtpDOB
            // 
            this.dtpDOB.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDOB.Location = new System.Drawing.Point(172, 144);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(332, 30);
            this.dtpDOB.TabIndex = 7;
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblGender.Location = new System.Drawing.Point(27, 185);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(66, 23);
            this.lblGender.TabIndex = 8;
            this.lblGender.Text = "Gender";
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.rdoMale.Location = new System.Drawing.Point(172, 185);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(68, 27);
            this.rdoMale.TabIndex = 9;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Male";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // rdoFemale
            // 
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.rdoFemale.Location = new System.Drawing.Point(346, 185);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(85, 27);
            this.rdoFemale.TabIndex = 10;
            this.rdoFemale.TabStop = true;
            this.rdoFemale.Text = "Female";
            this.rdoFemale.UseVisualStyleBackColor = true;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblAddress.Location = new System.Drawing.Point(27, 53);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(70, 23);
            this.lblAddress.TabIndex = 12;
            this.lblAddress.Text = "Address";
            this.lblAddress.Click += new System.EventHandler(this.txtAddress_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblEmail.Location = new System.Drawing.Point(27, 133);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 23);
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Email";
            this.lblEmail.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtAddress.Location = new System.Drawing.Point(172, 53);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(430, 74);
            this.txtAddress.TabIndex = 13;
            this.txtAddress.TextChanged += new System.EventHandler(this.txtAddress_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtEmail.Location = new System.Drawing.Point(172, 133);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(430, 30);
            this.txtEmail.TabIndex = 14;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // lblHomePhone
            // 
            this.lblHomePhone.AutoSize = true;
            this.lblHomePhone.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblHomePhone.Location = new System.Drawing.Point(333, 178);
            this.lblHomePhone.Name = "lblHomePhone";
            this.lblHomePhone.Size = new System.Drawing.Size(110, 23);
            this.lblHomePhone.TabIndex = 15;
            this.lblHomePhone.Text = "Home Phone";
            // 
            // lblParentName
            // 
            this.lblParentName.AutoSize = true;
            this.lblParentName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblParentName.Location = new System.Drawing.Point(27, 47);
            this.lblParentName.Name = "lblParentName";
            this.lblParentName.Size = new System.Drawing.Size(110, 23);
            this.lblParentName.TabIndex = 16;
            this.lblParentName.Text = "Parent Name";
            // 
            // txtHomePhone
            // 
            this.txtHomePhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtHomePhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHomePhone.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtHomePhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtHomePhone.Location = new System.Drawing.Point(449, 178);
            this.txtHomePhone.MaxLength = 10;
            this.txtHomePhone.Name = "txtHomePhone";
            this.txtHomePhone.Size = new System.Drawing.Size(155, 30);
            this.txtHomePhone.TabIndex = 17;
            // 
            // txtParentName
            // 
            this.txtParentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtParentName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtParentName.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtParentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtParentName.Location = new System.Drawing.Point(170, 47);
            this.txtParentName.Name = "txtParentName";
            this.txtParentName.Size = new System.Drawing.Size(432, 30);
            this.txtParentName.TabIndex = 18;
            this.txtParentName.TextChanged += new System.EventHandler(this.txtParentName_TextChanged);
            // 
            // lblNIC
            // 
            this.lblNIC.AutoSize = true;
            this.lblNIC.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblNIC.Location = new System.Drawing.Point(27, 87);
            this.lblNIC.Name = "lblNIC";
            this.lblNIC.Size = new System.Drawing.Size(39, 23);
            this.lblNIC.TabIndex = 19;
            this.lblNIC.Text = "NIC";
            // 
            // txtNIC
            // 
            this.txtNIC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtNIC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNIC.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtNIC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtNIC.Location = new System.Drawing.Point(170, 87);
            this.txtNIC.MaxLength = 12;
            this.txtNIC.Name = "txtNIC";
            this.txtNIC.Size = new System.Drawing.Size(179, 30);
            this.txtNIC.TabIndex = 20;
            // 
            // lblContacatNo
            // 
            this.lblContacatNo.AutoSize = true;
            this.lblContacatNo.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblContacatNo.Location = new System.Drawing.Point(27, 128);
            this.lblContacatNo.Name = "lblContacatNo";
            this.lblContacatNo.Size = new System.Drawing.Size(98, 23);
            this.lblContacatNo.TabIndex = 21;
            this.lblContacatNo.Text = "Contact No";
            // 
            // txtContactNo
            // 
            this.txtContactNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtContactNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContactNo.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtContactNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtContactNo.Location = new System.Drawing.Point(170, 128);
            this.txtContactNo.MaxLength = 10;
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(179, 30);
            this.txtContactNo.TabIndex = 22;
            this.txtContactNo.TextChanged += new System.EventHandler(this.txtContactNo_TextChanged);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(49, 781);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 38);
            this.btnRegister.TabIndex = 23;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(560, 781);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 38);
            this.btnClear.TabIndex = 24;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(389, 782);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 38);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(137)))), ((int)(((byte)(110)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(221, 782);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 38);
            this.btnUpdate.TabIndex = 26;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lnkLogout
            // 
            this.lnkLogout.AutoSize = true;
            this.lnkLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(204)))), ((int)(((byte)(183)))));
            this.lnkLogout.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lnkLogout.Location = new System.Drawing.Point(37, 835);
            this.lnkLogout.Name = "lnkLogout";
            this.lnkLogout.Size = new System.Drawing.Size(72, 25);
            this.lnkLogout.TabIndex = 27;
            this.lnkLogout.TabStop = true;
            this.lnkLogout.Text = "Logout";
            this.lnkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(204)))), ((int)(((byte)(183)))));
            this.lnkExit.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lnkExit.Location = new System.Drawing.Point(641, 835);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(44, 25);
            this.lnkExit.TabIndex = 28;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // grpBoxStudentsRegistration
            // 
            this.grpBoxStudentsRegistration.Controls.Add(this.grpBoxParentDetails);
            this.grpBoxStudentsRegistration.Controls.Add(this.lnkExit);
            this.grpBoxStudentsRegistration.Controls.Add(this.grpBoxContactDetails);
            this.grpBoxStudentsRegistration.Controls.Add(this.lnkLogout);
            this.grpBoxStudentsRegistration.Controls.Add(this.grpBoxBasicDet);
            this.grpBoxStudentsRegistration.Controls.Add(this.btnClear);
            this.grpBoxStudentsRegistration.Controls.Add(this.btnDelete);
            this.grpBoxStudentsRegistration.Controls.Add(this.btnUpdate);
            this.grpBoxStudentsRegistration.Controls.Add(this.lblRegNo);
            this.grpBoxStudentsRegistration.Controls.Add(this.cmbRegNo);
            this.grpBoxStudentsRegistration.Controls.Add(this.btnRegister);
            this.grpBoxStudentsRegistration.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxStudentsRegistration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxStudentsRegistration.Location = new System.Drawing.Point(45, 12);
            this.grpBoxStudentsRegistration.Name = "grpBoxStudentsRegistration";
            this.grpBoxStudentsRegistration.Size = new System.Drawing.Size(706, 872);
            this.grpBoxStudentsRegistration.TabIndex = 29;
            this.grpBoxStudentsRegistration.TabStop = false;
            this.grpBoxStudentsRegistration.Text = "Students Registration";
            // 
            // grpBoxParentDetails
            // 
            this.grpBoxParentDetails.Controls.Add(this.lblParentName);
            this.grpBoxParentDetails.Controls.Add(this.txtParentName);
            this.grpBoxParentDetails.Controls.Add(this.lblNIC);
            this.grpBoxParentDetails.Controls.Add(this.txtNIC);
            this.grpBoxParentDetails.Controls.Add(this.txtContactNo);
            this.grpBoxParentDetails.Controls.Add(this.lblContacatNo);
            this.grpBoxParentDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.grpBoxParentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxParentDetails.Location = new System.Drawing.Point(31, 597);
            this.grpBoxParentDetails.Name = "grpBoxParentDetails";
            this.grpBoxParentDetails.Size = new System.Drawing.Size(643, 178);
            this.grpBoxParentDetails.TabIndex = 24;
            this.grpBoxParentDetails.TabStop = false;
            this.grpBoxParentDetails.Text = "Parent Details";
            // 
            // grpBoxContactDetails
            // 
            this.grpBoxContactDetails.Controls.Add(this.txtMobilePhone);
            this.grpBoxContactDetails.Controls.Add(this.lblMobilePhone);
            this.grpBoxContactDetails.Controls.Add(this.lblAddress);
            this.grpBoxContactDetails.Controls.Add(this.txtAddress);
            this.grpBoxContactDetails.Controls.Add(this.lblEmail);
            this.grpBoxContactDetails.Controls.Add(this.txtEmail);
            this.grpBoxContactDetails.Controls.Add(this.lblHomePhone);
            this.grpBoxContactDetails.Controls.Add(this.txtHomePhone);
            this.grpBoxContactDetails.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.grpBoxContactDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxContactDetails.Location = new System.Drawing.Point(31, 362);
            this.grpBoxContactDetails.Name = "grpBoxContactDetails";
            this.grpBoxContactDetails.Size = new System.Drawing.Size(643, 229);
            this.grpBoxContactDetails.TabIndex = 23;
            this.grpBoxContactDetails.TabStop = false;
            this.grpBoxContactDetails.Text = "Contact Details";
            // 
            // txtMobilePhone
            // 
            this.txtMobilePhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtMobilePhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMobilePhone.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtMobilePhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtMobilePhone.Location = new System.Drawing.Point(170, 178);
            this.txtMobilePhone.MaxLength = 10;
            this.txtMobilePhone.Name = "txtMobilePhone";
            this.txtMobilePhone.Size = new System.Drawing.Size(150, 30);
            this.txtMobilePhone.TabIndex = 24;
            // 
            // lblMobilePhone
            // 
            this.lblMobilePhone.AutoSize = true;
            this.lblMobilePhone.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblMobilePhone.Location = new System.Drawing.Point(27, 178);
            this.lblMobilePhone.Name = "lblMobilePhone";
            this.lblMobilePhone.Size = new System.Drawing.Size(116, 23);
            this.lblMobilePhone.TabIndex = 18;
            this.lblMobilePhone.Text = "Mobile Phone";
            // 
            // grpBoxBasicDet
            // 
            this.grpBoxBasicDet.Controls.Add(this.txtCourse);
            this.grpBoxBasicDet.Controls.Add(this.lblCourse);
            this.grpBoxBasicDet.Controls.Add(this.lblFirstName);
            this.grpBoxBasicDet.Controls.Add(this.txtFirstName);
            this.grpBoxBasicDet.Controls.Add(this.lblLastName);
            this.grpBoxBasicDet.Controls.Add(this.txtLastName);
            this.grpBoxBasicDet.Controls.Add(this.lblDateOfBirth);
            this.grpBoxBasicDet.Controls.Add(this.dtpDOB);
            this.grpBoxBasicDet.Controls.Add(this.lblGender);
            this.grpBoxBasicDet.Controls.Add(this.rdoMale);
            this.grpBoxBasicDet.Controls.Add(this.rdoFemale);
            this.grpBoxBasicDet.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxBasicDet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.grpBoxBasicDet.Location = new System.Drawing.Point(31, 73);
            this.grpBoxBasicDet.Name = "grpBoxBasicDet";
            this.grpBoxBasicDet.Size = new System.Drawing.Size(643, 283);
            this.grpBoxBasicDet.TabIndex = 2;
            this.grpBoxBasicDet.TabStop = false;
            this.grpBoxBasicDet.Text = "Basic Details";
            // 
            // txtCourse
            // 
            this.txtCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(248)))));
            this.txtCourse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(64)))), ((int)(((byte)(37)))));
            this.txtCourse.Location = new System.Drawing.Point(172, 226);
            this.txtCourse.Name = "txtCourse";
            this.txtCourse.Size = new System.Drawing.Size(430, 30);
            this.txtCourse.TabIndex = 12;
            // 
            // lblCourse
            // 
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.lblCourse.Location = new System.Drawing.Point(27, 226);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(63, 23);
            this.lblCourse.TabIndex = 11;
            this.lblCourse.Text = "Course";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(800, 896);
            this.Controls.Add(this.grpBoxStudentsRegistration);
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.grpBoxStudentsRegistration.ResumeLayout(false);
            this.grpBoxStudentsRegistration.PerformLayout();
            this.grpBoxParentDetails.ResumeLayout(false);
            this.grpBoxParentDetails.PerformLayout();
            this.grpBoxContactDetails.ResumeLayout(false);
            this.grpBoxContactDetails.PerformLayout();
            this.grpBoxBasicDet.ResumeLayout(false);
            this.grpBoxBasicDet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.ComboBox cmbRegNo;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblHomePhone;
        private System.Windows.Forms.Label lblParentName;
        private System.Windows.Forms.TextBox txtHomePhone;
        private System.Windows.Forms.TextBox txtParentName;
        private System.Windows.Forms.Label lblNIC;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.Label lblContacatNo;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.LinkLabel lnkLogout;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.GroupBox grpBoxStudentsRegistration;
        private System.Windows.Forms.GroupBox grpBoxBasicDet;
        private System.Windows.Forms.GroupBox grpBoxContactDetails;
        private System.Windows.Forms.Label lblMobilePhone;
        private System.Windows.Forms.TextBox txtMobilePhone;
        private System.Windows.Forms.GroupBox grpBoxParentDetails;
        private System.Windows.Forms.TextBox txtCourse;
        private System.Windows.Forms.Label lblCourse;
    }
}