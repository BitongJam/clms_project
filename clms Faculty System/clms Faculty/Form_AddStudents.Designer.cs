namespace clms_Faculty
{
	partial class Form_AddStudents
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_AddStudents));
            this.dataGridView_addstudent = new System.Windows.Forms.DataGridView();
            this.Column_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox_stuedentid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_fullname = new System.Windows.Forms.TextBox();
            this.button_add = new System.Windows.Forms.Button();
            this.button_confirm = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel_manual = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.linkLabel_import = new System.Windows.Forms.LinkLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelClose = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label_close = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label27 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button_remove = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel_import = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_import_directory = new System.Windows.Forms.TextBox();
            this.textBox_import_sheet = new System.Windows.Forms.TextBox();
            this.button_choosefile = new System.Windows.Forms.Button();
            this.button_loadexcel = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_addstudent)).BeginInit();
            this.panel_manual.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel11.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel_import.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView_addstudent
            // 
            this.dataGridView_addstudent.AllowUserToAddRows = false;
            this.dataGridView_addstudent.AllowUserToDeleteRows = false;
            this.dataGridView_addstudent.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.dataGridView_addstudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView_addstudent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_addstudent.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_addstudent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_addstudent.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView_addstudent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_addstudent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView_addstudent.ColumnHeadersHeight = 44;
            this.dataGridView_addstudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView_addstudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_id,
            this.Column_name});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_addstudent.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView_addstudent.EnableHeadersVisualStyles = false;
            this.dataGridView_addstudent.Location = new System.Drawing.Point(6, 6);
            this.dataGridView_addstudent.MultiSelect = false;
            this.dataGridView_addstudent.Name = "dataGridView_addstudent";
            this.dataGridView_addstudent.ReadOnly = true;
            this.dataGridView_addstudent.RowHeadersVisible = false;
            this.dataGridView_addstudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_addstudent.Size = new System.Drawing.Size(744, 218);
            this.dataGridView_addstudent.TabIndex = 0;
            this.dataGridView_addstudent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_addstudent_CellClick);
            // 
            // Column_id
            // 
            this.Column_id.HeaderText = "ID";
            this.Column_id.Name = "Column_id";
            this.Column_id.ReadOnly = true;
            // 
            // Column_name
            // 
            this.Column_name.HeaderText = "Name";
            this.Column_name.Name = "Column_name";
            this.Column_name.ReadOnly = true;
            // 
            // textBox_stuedentid
            // 
            this.textBox_stuedentid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_stuedentid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_stuedentid.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_stuedentid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_stuedentid.Location = new System.Drawing.Point(87, 35);
            this.textBox_stuedentid.Multiline = true;
            this.textBox_stuedentid.Name = "textBox_stuedentid";
            this.textBox_stuedentid.Size = new System.Drawing.Size(154, 23);
            this.textBox_stuedentid.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(1, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Student ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Location = new System.Drawing.Point(8, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Full Name: ";
            // 
            // textBox_fullname
            // 
            this.textBox_fullname.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_fullname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_fullname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_fullname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_fullname.Location = new System.Drawing.Point(87, 66);
            this.textBox_fullname.Multiline = true;
            this.textBox_fullname.Name = "textBox_fullname";
            this.textBox_fullname.Size = new System.Drawing.Size(393, 23);
            this.textBox_fullname.TabIndex = 3;
            this.textBox_fullname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_fullname_KeyPress);
            // 
            // button_add
            // 
            this.button_add.BackColor = System.Drawing.Color.White;
            this.button_add.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_add.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_add.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_add.Image = ((System.Drawing.Image)(resources.GetObject("button_add.Image")));
            this.button_add.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_add.Location = new System.Drawing.Point(633, 108);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(110, 30);
            this.button_add.TabIndex = 6;
            this.button_add.Text = "Add";
            this.button_add.UseVisualStyleBackColor = false;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // button_confirm
            // 
            this.button_confirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_confirm.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_confirm.FlatAppearance.BorderSize = 0;
            this.button_confirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_confirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_confirm.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_confirm.Image = ((System.Drawing.Image)(resources.GetObject("button_confirm.Image")));
            this.button_confirm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_confirm.Location = new System.Drawing.Point(655, 473);
            this.button_confirm.Name = "button_confirm";
            this.button_confirm.Size = new System.Drawing.Size(110, 30);
            this.button_confirm.TabIndex = 7;
            this.button_confirm.Text = "Save";
            this.button_confirm.UseVisualStyleBackColor = false;
            this.button_confirm.Click += new System.EventHandler(this.button_confirm_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel_manual
            // 
            this.panel_manual.BackColor = System.Drawing.Color.Transparent;
            this.panel_manual.Controls.Add(this.label13);
            this.panel_manual.Controls.Add(this.linkLabel_import);
            this.panel_manual.Controls.Add(this.button_add);
            this.panel_manual.Controls.Add(this.label2);
            this.panel_manual.Controls.Add(this.textBox_fullname);
            this.panel_manual.Controls.Add(this.label1);
            this.panel_manual.Controls.Add(this.textBox_stuedentid);
            this.panel_manual.Location = new System.Drawing.Point(12, 6);
            this.panel_manual.Name = "panel_manual";
            this.panel_manual.Size = new System.Drawing.Size(753, 141);
            this.panel_manual.TabIndex = 8;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label13.Location = new System.Drawing.Point(1, -3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(122, 18);
            this.label13.TabIndex = 34;
            this.label13.Text = "Student Details";
            // 
            // linkLabel_import
            // 
            this.linkLabel_import.AutoSize = true;
            this.linkLabel_import.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_import.Image = ((System.Drawing.Image)(resources.GetObject("linkLabel_import.Image")));
            this.linkLabel_import.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.linkLabel_import.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.linkLabel_import.Location = new System.Drawing.Point(550, 116);
            this.linkLabel_import.Name = "linkLabel_import";
            this.linkLabel_import.Size = new System.Drawing.Size(73, 15);
            this.linkLabel_import.TabIndex = 15;
            this.linkLabel_import.TabStop = true;
            this.linkLabel_import.Text = "     IMPORT";
            this.linkLabel_import.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.linkLabel_import.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_import_LinkClicked);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.labelClose);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label_close);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(777, 40);
            this.panel3.TabIndex = 9;
            // 
            // labelClose
            // 
            this.labelClose.AutoSize = true;
            this.labelClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.labelClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            this.labelClose.Location = new System.Drawing.Point(705, 9);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(38, 13);
            this.labelClose.TabIndex = 31;
            this.labelClose.Text = "Close";
            this.labelClose.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label8.Location = new System.Drawing.Point(3, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 15);
            this.label8.TabIndex = 15;
            this.label8.Text = "ADD STUDENTS";
            // 
            // label_close
            // 
            this.label_close.AutoSize = true;
            this.label_close.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_close.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(150)))), ((int)(((byte)(174)))));
            this.label_close.Image = ((System.Drawing.Image)(resources.GetObject("label_close.Image")));
            this.label_close.Location = new System.Drawing.Point(749, 3);
            this.label_close.Name = "label_close";
            this.label_close.Size = new System.Drawing.Size(25, 24);
            this.label_close.TabIndex = 1;
            this.label_close.Text = "   ";
            this.label_close.Click += new System.EventHandler(this.label_close_Click);
            this.label_close.MouseEnter += new System.EventHandler(this.labelCloseMouseEnter);
            this.label_close.MouseLeave += new System.EventHandler(this.labelCloseMouseLeave);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel11);
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.button_remove);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.button_confirm);
            this.panel1.Controls.Add(this.panel_manual);
            this.panel1.Controls.Add(this.panel_import);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(777, 515);
            this.panel1.TabIndex = 10;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.panel11.Controls.Add(this.label27);
            this.panel11.Location = new System.Drawing.Point(12, 161);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(753, 25);
            this.panel11.TabIndex = 65;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label27.Location = new System.Drawing.Point(4, 4);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(167, 18);
            this.label27.TabIndex = 14;
            this.label27.Text = "Students to be added";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel7.Location = new System.Drawing.Point(12, 153);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(757, 2);
            this.panel7.TabIndex = 11;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel6.Location = new System.Drawing.Point(3, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(777, 2);
            this.panel6.TabIndex = 11;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel5.Location = new System.Drawing.Point(12, 465);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(753, 2);
            this.panel5.TabIndex = 10;
            // 
            // button_remove
            // 
            this.button_remove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_remove.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button_remove.FlatAppearance.BorderSize = 0;
            this.button_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_remove.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_remove.Image = ((System.Drawing.Image)(resources.GetObject("button_remove.Image")));
            this.button_remove.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_remove.Location = new System.Drawing.Point(539, 473);
            this.button_remove.Name = "button_remove";
            this.button_remove.Size = new System.Drawing.Size(110, 30);
            this.button_remove.TabIndex = 8;
            this.button_remove.Text = "Remove";
            this.button_remove.UseVisualStyleBackColor = false;
            this.button_remove.Click += new System.EventHandler(this.button_remove_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dataGridView_addstudent);
            this.panel4.Location = new System.Drawing.Point(12, 186);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(753, 273);
            this.panel4.TabIndex = 9;
            // 
            // panel_import
            // 
            this.panel_import.BackColor = System.Drawing.Color.Transparent;
            this.panel_import.Controls.Add(this.label6);
            this.panel_import.Controls.Add(this.label7);
            this.panel_import.Controls.Add(this.textBox_import_directory);
            this.panel_import.Controls.Add(this.textBox_import_sheet);
            this.panel_import.Controls.Add(this.button_choosefile);
            this.panel_import.Controls.Add(this.button_loadexcel);
            this.panel_import.Controls.Add(this.label5);
            this.panel_import.Controls.Add(this.linkLabel1);
            this.panel_import.Location = new System.Drawing.Point(12, 6);
            this.panel_import.Name = "panel_import";
            this.panel_import.Size = new System.Drawing.Size(753, 141);
            this.panel_import.TabIndex = 35;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label6.Location = new System.Drawing.Point(26, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 18);
            this.label6.TabIndex = 40;
            this.label6.Text = "Sheet:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label7.Location = new System.Drawing.Point(8, 39);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 18);
            this.label7.TabIndex = 39;
            this.label7.Text = "Directory";
            // 
            // textBox_import_directory
            // 
            this.textBox_import_directory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_import_directory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_import_directory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_import_directory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_import_directory.Location = new System.Drawing.Point(87, 39);
            this.textBox_import_directory.Multiline = true;
            this.textBox_import_directory.Name = "textBox_import_directory";
            this.textBox_import_directory.ReadOnly = true;
            this.textBox_import_directory.Size = new System.Drawing.Size(510, 23);
            this.textBox_import_directory.TabIndex = 35;
            // 
            // textBox_import_sheet
            // 
            this.textBox_import_sheet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_import_sheet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_import_sheet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_import_sheet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_import_sheet.Location = new System.Drawing.Point(87, 70);
            this.textBox_import_sheet.Multiline = true;
            this.textBox_import_sheet.Name = "textBox_import_sheet";
            this.textBox_import_sheet.Size = new System.Drawing.Size(510, 23);
            this.textBox_import_sheet.TabIndex = 37;
            // 
            // button_choosefile
            // 
            this.button_choosefile.BackColor = System.Drawing.Color.White;
            this.button_choosefile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_choosefile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_choosefile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_choosefile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_choosefile.Image = ((System.Drawing.Image)(resources.GetObject("button_choosefile.Image")));
            this.button_choosefile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_choosefile.Location = new System.Drawing.Point(611, 37);
            this.button_choosefile.Name = "button_choosefile";
            this.button_choosefile.Size = new System.Drawing.Size(120, 30);
            this.button_choosefile.TabIndex = 36;
            this.button_choosefile.Text = "Choose File";
            this.button_choosefile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_choosefile.UseVisualStyleBackColor = false;
            this.button_choosefile.Click += new System.EventHandler(this.button_choosefile_Click);
            // 
            // button_loadexcel
            // 
            this.button_loadexcel.BackColor = System.Drawing.Color.White;
            this.button_loadexcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_loadexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_loadexcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_loadexcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_loadexcel.Image = ((System.Drawing.Image)(resources.GetObject("button_loadexcel.Image")));
            this.button_loadexcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_loadexcel.Location = new System.Drawing.Point(611, 72);
            this.button_loadexcel.Name = "button_loadexcel";
            this.button_loadexcel.Size = new System.Drawing.Size(120, 30);
            this.button_loadexcel.TabIndex = 38;
            this.button_loadexcel.Text = "Load Excel";
            this.button_loadexcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_loadexcel.UseVisualStyleBackColor = false;
            this.button_loadexcel.Click += new System.EventHandler(this.button_loadexcel_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label5.Location = new System.Drawing.Point(1, -3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 18);
            this.label5.TabIndex = 34;
            this.label5.Text = "Import Student";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Image = ((System.Drawing.Image)(resources.GetObject("linkLabel1.Image")));
            this.linkLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.linkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.linkLabel1.Location = new System.Drawing.Point(658, 116);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(69, 15);
            this.linkLabel1.TabIndex = 15;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "     Manual";
            this.linkLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // Form_AddStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(777, 555);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_AddStudents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_ManageStudents";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_AddStudents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_addstudent)).EndInit();
            this.panel_manual.ResumeLayout(false);
            this.panel_manual.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel_import.ResumeLayout(false);
            this.panel_import.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dataGridView_addstudent;
		private System.Windows.Forms.TextBox textBox_stuedentid;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBox_fullname;
		private System.Windows.Forms.Button button_add;
		private System.Windows.Forms.Button button_confirm;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.Panel panel_manual;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label_close;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.LinkLabel linkLabel_import;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_name;
        private System.Windows.Forms.Button button_remove;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label labelClose;
        private System.Windows.Forms.Panel panel_import;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_import_directory;
        private System.Windows.Forms.TextBox textBox_import_sheet;
        private System.Windows.Forms.Button button_choosefile;
        private System.Windows.Forms.Button button_loadexcel;
    }
}