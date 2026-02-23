namespace clms_v1_05_03_20
{
	partial class Form_AddDepartment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_AddDepartment));
            this.textBox_DepartmentName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button_cofirm = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelClose = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.labelClose_login_form = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_DepartmentName
            // 
            this.textBox_DepartmentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_DepartmentName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_DepartmentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DepartmentName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_DepartmentName.Location = new System.Drawing.Point(21, 96);
            this.textBox_DepartmentName.Multiline = true;
            this.textBox_DepartmentName.Name = "textBox_DepartmentName";
            this.textBox_DepartmentName.Size = new System.Drawing.Size(367, 27);
            this.textBox_DepartmentName.TabIndex = 0;
            this.textBox_DepartmentName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_DepartmentName_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(18, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Department Name:";
            // 
            // button_cofirm
            // 
            this.button_cofirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_cofirm.FlatAppearance.BorderSize = 0;
            this.button_cofirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cofirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_cofirm.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_cofirm.Image = ((System.Drawing.Image)(resources.GetObject("button_cofirm.Image")));
            this.button_cofirm.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_cofirm.Location = new System.Drawing.Point(129, 172);
            this.button_cofirm.Name = "button_cofirm";
            this.button_cofirm.Size = new System.Drawing.Size(167, 30);
            this.button_cofirm.TabIndex = 34;
            this.button_cofirm.Text = "Save";
            this.button_cofirm.UseVisualStyleBackColor = false;
            this.button_cofirm.Click += new System.EventHandler(this.button_cofirm_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.labelClose);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.labelClose_login_form);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(412, 40);
            this.panel1.TabIndex = 3;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // labelClose
            // 
            this.labelClose.AutoSize = true;
            this.labelClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.labelClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            this.labelClose.Location = new System.Drawing.Point(343, 9);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(38, 13);
            this.labelClose.TabIndex = 35;
            this.labelClose.Text = "Close";
            this.labelClose.Visible = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel3.Location = new System.Drawing.Point(0, 38);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(412, 2);
            this.panel3.TabIndex = 34;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Location = new System.Drawing.Point(9, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "ADDING DEPARTMENT";
            // 
            // labelClose_login_form
            // 
            this.labelClose_login_form.AutoSize = true;
            this.labelClose_login_form.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelClose_login_form.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose_login_form.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(150)))), ((int)(((byte)(174)))));
            this.labelClose_login_form.Image = ((System.Drawing.Image)(resources.GetObject("labelClose_login_form.Image")));
            this.labelClose_login_form.Location = new System.Drawing.Point(389, 3);
            this.labelClose_login_form.Name = "labelClose_login_form";
            this.labelClose_login_form.Size = new System.Drawing.Size(20, 24);
            this.labelClose_login_form.TabIndex = 8;
            this.labelClose_login_form.Text = "  ";
            this.labelClose_login_form.Click += new System.EventHandler(this.labelClose_login_form_Click);
            this.labelClose_login_form.MouseEnter += new System.EventHandler(this.labelCloseMouseEnter);
            this.labelClose_login_form.MouseLeave += new System.EventHandler(this.labelCloseMouseLeave);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel2.Location = new System.Drawing.Point(21, 164);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(367, 2);
            this.panel2.TabIndex = 33;
            // 
            // Form_AddDepartment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(412, 214);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.textBox_DepartmentName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_cofirm);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_AddDepartment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UM-ICT CLMS add new department";
            this.TopMost = true;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox textBox_DepartmentName;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button_cofirm;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelClose_login_form;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelClose;
    }
}