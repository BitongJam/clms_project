namespace clms_Faculty
{
	partial class Form_ImportStudents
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_ImportStudents));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.textBox_import_directory = new System.Windows.Forms.TextBox();
            this.button_choosefile = new System.Windows.Forms.Button();
            this.textBox_import_sheet = new System.Windows.Forms.TextBox();
            this.button_loadexcel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView_importedexcel = new System.Windows.Forms.DataGridView();
            this.button_confirm = new System.Windows.Forms.Button();
            this.button_cancel = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label_close = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.label27 = new System.Windows.Forms.Label();
            this.labelClose = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_importedexcel)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel11.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_import_directory
            // 
            this.textBox_import_directory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_import_directory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_import_directory.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_import_directory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_import_directory.Location = new System.Drawing.Point(77, 13);
            this.textBox_import_directory.Multiline = true;
            this.textBox_import_directory.Name = "textBox_import_directory";
            this.textBox_import_directory.ReadOnly = true;
            this.textBox_import_directory.Size = new System.Drawing.Size(553, 23);
            this.textBox_import_directory.TabIndex = 0;
            // 
            // button_choosefile
            // 
            this.button_choosefile.BackColor = System.Drawing.Color.White;
            this.button_choosefile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_choosefile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_choosefile.Font = new System.Drawing.Font("Roboto Medium", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_choosefile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_choosefile.Image = ((System.Drawing.Image)(resources.GetObject("button_choosefile.Image")));
            this.button_choosefile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_choosefile.Location = new System.Drawing.Point(640, 11);
            this.button_choosefile.Name = "button_choosefile";
            this.button_choosefile.Size = new System.Drawing.Size(120, 30);
            this.button_choosefile.TabIndex = 2;
            this.button_choosefile.Text = "Choose File";
            this.button_choosefile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_choosefile.UseVisualStyleBackColor = false;
            this.button_choosefile.Click += new System.EventHandler(this.button_choosefile_Click);
            // 
            // textBox_import_sheet
            // 
            this.textBox_import_sheet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_import_sheet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_import_sheet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_import_sheet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_import_sheet.Location = new System.Drawing.Point(77, 44);
            this.textBox_import_sheet.Multiline = true;
            this.textBox_import_sheet.Name = "textBox_import_sheet";
            this.textBox_import_sheet.Size = new System.Drawing.Size(553, 23);
            this.textBox_import_sheet.TabIndex = 3;
            // 
            // button_loadexcel
            // 
            this.button_loadexcel.BackColor = System.Drawing.Color.White;
            this.button_loadexcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_loadexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_loadexcel.Font = new System.Drawing.Font("Roboto Medium", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_loadexcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_loadexcel.Image = ((System.Drawing.Image)(resources.GetObject("button_loadexcel.Image")));
            this.button_loadexcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_loadexcel.Location = new System.Drawing.Point(640, 47);
            this.button_loadexcel.Name = "button_loadexcel";
            this.button_loadexcel.Size = new System.Drawing.Size(120, 30);
            this.button_loadexcel.TabIndex = 4;
            this.button_loadexcel.Text = "Load Excel";
            this.button_loadexcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_loadexcel.UseVisualStyleBackColor = false;
            this.button_loadexcel.Click += new System.EventHandler(this.button_loadexcel_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textBox_import_directory);
            this.panel1.Controls.Add(this.textBox_import_sheet);
            this.panel1.Controls.Add(this.button_choosefile);
            this.panel1.Controls.Add(this.button_loadexcel);
            this.panel1.Location = new System.Drawing.Point(6, 46);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(766, 88);
            this.panel1.TabIndex = 5;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel4.Location = new System.Drawing.Point(6, 129);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(766, 2);
            this.panel4.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label5.Location = new System.Drawing.Point(15, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "Sheet:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Location = new System.Drawing.Point(6, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "Directory";
            // 
            // dataGridView_importedexcel
            // 
            this.dataGridView_importedexcel.AllowUserToAddRows = false;
            this.dataGridView_importedexcel.AllowUserToDeleteRows = false;
            this.dataGridView_importedexcel.AllowUserToResizeRows = false;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.dataGridView_importedexcel.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dataGridView_importedexcel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_importedexcel.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_importedexcel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_importedexcel.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView_importedexcel.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Roboto", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_importedexcel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dataGridView_importedexcel.ColumnHeadersHeight = 44;
            this.dataGridView_importedexcel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Roboto", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_importedexcel.DefaultCellStyle = dataGridViewCellStyle15;
            this.dataGridView_importedexcel.EnableHeadersVisualStyles = false;
            this.dataGridView_importedexcel.Location = new System.Drawing.Point(5, 171);
            this.dataGridView_importedexcel.Name = "dataGridView_importedexcel";
            this.dataGridView_importedexcel.ReadOnly = true;
            this.dataGridView_importedexcel.RowHeadersVisible = false;
            this.dataGridView_importedexcel.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_importedexcel.Size = new System.Drawing.Size(766, 328);
            this.dataGridView_importedexcel.TabIndex = 6;
            // 
            // button_confirm
            // 
            this.button_confirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_confirm.FlatAppearance.BorderSize = 0;
            this.button_confirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_confirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_confirm.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_confirm.Image = ((System.Drawing.Image)(resources.GetObject("button_confirm.Image")));
            this.button_confirm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_confirm.Location = new System.Drawing.Point(661, 513);
            this.button_confirm.Name = "button_confirm";
            this.button_confirm.Size = new System.Drawing.Size(110, 30);
            this.button_confirm.TabIndex = 7;
            this.button_confirm.Text = "Save";
            this.button_confirm.UseVisualStyleBackColor = false;
            this.button_confirm.Click += new System.EventHandler(this.button_confirm_Click);
            // 
            // button_cancel
            // 
            this.button_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_cancel.FlatAppearance.BorderSize = 0;
            this.button_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_cancel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_cancel.Image = ((System.Drawing.Image)(resources.GetObject("button_cancel.Image")));
            this.button_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_cancel.Location = new System.Drawing.Point(545, 513);
            this.button_cancel.Name = "button_cancel";
            this.button_cancel.Size = new System.Drawing.Size(110, 30);
            this.button_cancel.TabIndex = 8;
            this.button_cancel.Text = "Cancel";
            this.button_cancel.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.labelClose);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label_close);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(777, 40);
            this.panel2.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Import Class List";
            // 
            // label_close
            // 
            this.label_close.AutoSize = true;
            this.label_close.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_close.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(150)))), ((int)(((byte)(174)))));
            this.label_close.Image = ((System.Drawing.Image)(resources.GetObject("label_close.Image")));
            this.label_close.Location = new System.Drawing.Point(752, 5);
            this.label_close.Name = "label_close";
            this.label_close.Size = new System.Drawing.Size(20, 24);
            this.label_close.TabIndex = 1;
            this.label_close.Text = "  ";
            this.label_close.Click += new System.EventHandler(this.label_close_Click);
            this.label_close.MouseEnter += new System.EventHandler(this.label_close_MouseEnter);
            this.label_close.MouseLeave += new System.EventHandler(this.label_close_MouseLeave);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel3.Location = new System.Drawing.Point(6, 505);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(766, 2);
            this.panel3.TabIndex = 10;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel5.Location = new System.Drawing.Point(0, 38);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(777, 2);
            this.panel5.TabIndex = 12;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.panel11.Controls.Add(this.label27);
            this.panel11.Location = new System.Drawing.Point(5, 140);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(766, 25);
            this.panel11.TabIndex = 66;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label27.Location = new System.Drawing.Point(4, 4);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(171, 18);
            this.label27.TabIndex = 14;
            this.label27.Text = "Class list to be added";
            // 
            // labelClose
            // 
            this.labelClose.AutoSize = true;
            this.labelClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.labelClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            this.labelClose.Location = new System.Drawing.Point(708, 10);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(38, 13);
            this.labelClose.TabIndex = 32;
            this.labelClose.Text = "Close";
            this.labelClose.Visible = false;
            // 
            // Form_ImportStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(777, 555);
            this.Controls.Add(this.panel11);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.button_cancel);
            this.Controls.Add(this.button_confirm);
            this.Controls.Add(this.dataGridView_importedexcel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_ImportStudents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_ImportStudents";
            this.TopMost = true;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_importedexcel)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel11.ResumeLayout(false);
            this.panel11.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TextBox textBox_import_directory;
		private System.Windows.Forms.Button button_choosefile;
		private System.Windows.Forms.TextBox textBox_import_sheet;
		private System.Windows.Forms.Button button_loadexcel;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.DataGridView dataGridView_importedexcel;
		private System.Windows.Forms.Button button_confirm;
		private System.Windows.Forms.Button button_cancel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label_close;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label labelClose;
    }
}