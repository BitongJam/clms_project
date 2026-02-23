namespace clms_student_application
{
	partial class Form_confirmLogout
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
            this.Button_yes = new System.Windows.Forms.Button();
            this.Button_no = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Button_yes
            // 
            this.Button_yes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(46)))));
            this.Button_yes.FlatAppearance.BorderSize = 0;
            this.Button_yes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Button_yes.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Button_yes.Location = new System.Drawing.Point(24, 13);
            this.Button_yes.Name = "Button_yes";
            this.Button_yes.Size = new System.Drawing.Size(129, 25);
            this.Button_yes.TabIndex = 0;
            this.Button_yes.Text = "Yes";
            this.Button_yes.UseVisualStyleBackColor = false;
            this.Button_yes.Click += new System.EventHandler(this.Button_yes_Click);
            // 
            // Button_no
            // 
            this.Button_no.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(46)))));
            this.Button_no.FlatAppearance.BorderSize = 0;
            this.Button_no.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Button_no.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Button_no.Location = new System.Drawing.Point(175, 13);
            this.Button_no.Name = "Button_no";
            this.Button_no.Size = new System.Drawing.Size(129, 25);
            this.Button_no.TabIndex = 1;
            this.Button_no.Text = "No";
            this.Button_no.UseVisualStyleBackColor = false;
            this.Button_no.Click += new System.EventHandler(this.Button_no_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(27, 35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(280, 70);
            this.panel1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Are you sure you want to logout?";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SlateGray;
            this.panel2.Controls.Add(this.Button_no);
            this.panel2.Controls.Add(this.Button_yes);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 120);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(333, 52);
            this.panel2.TabIndex = 3;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(333, 172);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form3";
            this.Text = "Form3";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button Button_yes;
		private System.Windows.Forms.Button Button_no;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel panel2;
	}
}