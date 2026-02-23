
namespace clms_v1_05_03_20
{
    partial class Form_AdminAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if ( disposing && ( components != null ) )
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_AdminAccount));
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelClose = new System.Windows.Forms.Label();
            this.labelClose_form = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.button_changePass = new System.Windows.Forms.Button();
            this.button_personalInfo = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(220)))), ((int)(((byte)(224)))));
            this.panel2.Location = new System.Drawing.Point(0, 38);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(882, 2);
            this.panel2.TabIndex = 21;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.labelClose);
            this.panel1.Controls.Add(this.labelClose_form);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(882, 40);
            this.panel1.TabIndex = 20;
            // 
            // labelClose
            // 
            this.labelClose.AutoSize = true;
            this.labelClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.labelClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            this.labelClose.Location = new System.Drawing.Point(815, 6);
            this.labelClose.Name = "labelClose";
            this.labelClose.Size = new System.Drawing.Size(36, 13);
            this.labelClose.TabIndex = 10;
            this.labelClose.Text = "Back";
            this.labelClose.Visible = false;
            // 
            // labelClose_form
            // 
            this.labelClose_form.AutoSize = true;
            this.labelClose_form.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelClose_form.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose_form.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(150)))), ((int)(((byte)(174)))));
            this.labelClose_form.Image = ((System.Drawing.Image)(resources.GetObject("labelClose_form.Image")));
            this.labelClose_form.Location = new System.Drawing.Point(854, 3);
            this.labelClose_form.Name = "labelClose_form";
            this.labelClose_form.Size = new System.Drawing.Size(25, 24);
            this.labelClose_form.TabIndex = 9;
            this.labelClose_form.Text = "   ";
            this.labelClose_form.Click += new System.EventHandler(this.labelClose_login_form_Click);
            this.labelClose_form.MouseEnter += new System.EventHandler(this.labelCloseMouseEnter);
            this.labelClose_form.MouseLeave += new System.EventHandler(this.labelCloseMouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(8, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADMIN ACCOUNT";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(220)))), ((int)(((byte)(224)))));
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Location = new System.Drawing.Point(12, 53);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(857, 565);
            this.panel3.TabIndex = 33;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.button_changePass);
            this.panel4.Controls.Add(this.button_personalInfo);
            this.panel4.Location = new System.Drawing.Point(2, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(853, 561);
            this.panel4.TabIndex = 34;
            // 
            // button_changePass
            // 
            this.button_changePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_changePass.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.button_changePass.FlatAppearance.BorderSize = 0;
            this.button_changePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_changePass.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_changePass.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_changePass.Location = new System.Drawing.Point(259, 275);
            this.button_changePass.Name = "button_changePass";
            this.button_changePass.Size = new System.Drawing.Size(317, 35);
            this.button_changePass.TabIndex = 24;
            this.button_changePass.Text = "Manage Password";
            this.button_changePass.UseVisualStyleBackColor = false;
            this.button_changePass.Click += new System.EventHandler(this.button_changePass_Click);
            // 
            // button_personalInfo
            // 
            this.button_personalInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_personalInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.button_personalInfo.FlatAppearance.BorderSize = 0;
            this.button_personalInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_personalInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_personalInfo.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_personalInfo.Location = new System.Drawing.Point(259, 234);
            this.button_personalInfo.Name = "button_personalInfo";
            this.button_personalInfo.Size = new System.Drawing.Size(317, 35);
            this.button_personalInfo.TabIndex = 23;
            this.button_personalInfo.Text = "Manage Personal Information";
            this.button_personalInfo.UseVisualStyleBackColor = false;
            this.button_personalInfo.Click += new System.EventHandler(this.button_updateAccnt_Click);
            // 
            // Form_AdminAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(882, 631);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_AdminAccount";
            this.Text = "Form_AdminAccount";
            this.Load += new System.EventHandler(this.Form_AdminAccount_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelClose;
        private System.Windows.Forms.Label labelClose_form;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button_changePass;
        private System.Windows.Forms.Button button_personalInfo;
    }
}