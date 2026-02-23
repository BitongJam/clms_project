namespace clms_v1_05_03_20
{
    partial class form_meetingSchedule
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_meetingSchedule));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.button_cancelMeeting = new System.Windows.Forms.Button();
            this.button_addMeetingSched = new System.Windows.Forms.Button();
            this.comboBox_filter = new System.Windows.Forms.ComboBox();
            this.textBox_search = new System.Windows.Forms.TextBox();
            this.dataGridView_meetingSchedule = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelClose = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelClose_login_form = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.button_manage = new System.Windows.Forms.Button();
            this.button_cancel = new System.Windows.Forms.Button();
            this.timer_refresh = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_meetingSchedule)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(8, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "MEETING SCHEDULE";
            // 
            // button_cancelMeeting
            // 
            this.button_cancelMeeting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_cancelMeeting.FlatAppearance.BorderSize = 0;
            this.button_cancelMeeting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cancelMeeting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_cancelMeeting.ForeColor = System.Drawing.Color.White;
            this.button_cancelMeeting.Image = ((System.Drawing.Image)(resources.GetObject("button_cancelMeeting.Image")));
            this.button_cancelMeeting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_cancelMeeting.Location = new System.Drawing.Point(154, 589);
            this.button_cancelMeeting.Name = "button_cancelMeeting";
            this.button_cancelMeeting.Size = new System.Drawing.Size(140, 30);
            this.button_cancelMeeting.TabIndex = 11;
            this.button_cancelMeeting.Text = "Cancel Meeting";
            this.button_cancelMeeting.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_cancelMeeting.UseVisualStyleBackColor = false;
            this.button_cancelMeeting.Click += new System.EventHandler(this.button_cancelMeeting_Click);
            // 
            // button_addMeetingSched
            // 
            this.button_addMeetingSched.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.button_addMeetingSched.FlatAppearance.BorderSize = 0;
            this.button_addMeetingSched.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_addMeetingSched.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_addMeetingSched.ForeColor = System.Drawing.Color.White;
            this.button_addMeetingSched.Image = ((System.Drawing.Image)(resources.GetObject("button_addMeetingSched.Image")));
            this.button_addMeetingSched.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_addMeetingSched.Location = new System.Drawing.Point(29, 590);
            this.button_addMeetingSched.Name = "button_addMeetingSched";
            this.button_addMeetingSched.Size = new System.Drawing.Size(110, 30);
            this.button_addMeetingSched.TabIndex = 10;
            this.button_addMeetingSched.Text = "Add";
            this.button_addMeetingSched.UseVisualStyleBackColor = false;
            this.button_addMeetingSched.Click += new System.EventHandler(this.button3_Click);
            // 
            // comboBox_filter
            // 
            this.comboBox_filter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.comboBox_filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_filter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox_filter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_filter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.comboBox_filter.FormattingEnabled = true;
            this.comboBox_filter.Location = new System.Drawing.Point(754, 60);
            this.comboBox_filter.Name = "comboBox_filter";
            this.comboBox_filter.Size = new System.Drawing.Size(116, 24);
            this.comboBox_filter.TabIndex = 9;
            this.comboBox_filter.SelectedIndexChanged += new System.EventHandler(this.comboBox_filter_SelectedIndexChanged);
            // 
            // textBox_search
            // 
            this.textBox_search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.textBox_search.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.textBox_search.Location = new System.Drawing.Point(12, 60);
            this.textBox_search.Multiline = true;
            this.textBox_search.Name = "textBox_search";
            this.textBox_search.Size = new System.Drawing.Size(190, 23);
            this.textBox_search.TabIndex = 8;
            this.textBox_search.TextChanged += new System.EventHandler(this.textBox_search_TextChanged);
            // 
            // dataGridView_meetingSchedule
            // 
            this.dataGridView_meetingSchedule.AllowUserToAddRows = false;
            this.dataGridView_meetingSchedule.AllowUserToDeleteRows = false;
            this.dataGridView_meetingSchedule.AllowUserToResizeColumns = false;
            this.dataGridView_meetingSchedule.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.dataGridView_meetingSchedule.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_meetingSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_meetingSchedule.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_meetingSchedule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_meetingSchedule.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView_meetingSchedule.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_meetingSchedule.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_meetingSchedule.ColumnHeadersHeight = 44;
            this.dataGridView_meetingSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(86)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_meetingSchedule.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView_meetingSchedule.EnableHeadersVisualStyles = false;
            this.dataGridView_meetingSchedule.Location = new System.Drawing.Point(12, 97);
            this.dataGridView_meetingSchedule.MultiSelect = false;
            this.dataGridView_meetingSchedule.Name = "dataGridView_meetingSchedule";
            this.dataGridView_meetingSchedule.ReadOnly = true;
            this.dataGridView_meetingSchedule.RowHeadersVisible = false;
            this.dataGridView_meetingSchedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_meetingSchedule.Size = new System.Drawing.Size(858, 478);
            this.dataGridView_meetingSchedule.TabIndex = 7;
            this.dataGridView_meetingSchedule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_meetingSchedule_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.labelClose);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.labelClose_login_form);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(882, 40);
            this.panel1.TabIndex = 12;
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
            this.labelClose.TabIndex = 20;
            this.labelClose.Text = "Back";
            this.labelClose.Visible = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(220)))), ((int)(((byte)(224)))));
            this.panel3.Location = new System.Drawing.Point(0, 38);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(882, 1);
            this.panel3.TabIndex = 19;
            // 
            // labelClose_login_form
            // 
            this.labelClose_login_form.AutoSize = true;
            this.labelClose_login_form.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelClose_login_form.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelClose_login_form.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(150)))), ((int)(((byte)(174)))));
            this.labelClose_login_form.Image = ((System.Drawing.Image)(resources.GetObject("labelClose_login_form.Image")));
            this.labelClose_login_form.Location = new System.Drawing.Point(854, 3);
            this.labelClose_login_form.Name = "labelClose_login_form";
            this.labelClose_login_form.Size = new System.Drawing.Size(25, 24);
            this.labelClose_login_form.TabIndex = 9;
            this.labelClose_login_form.Text = "   ";
            this.labelClose_login_form.Click += new System.EventHandler(this.labelClose_login_form_Click);
            this.labelClose_login_form.MouseEnter += new System.EventHandler(this.labelCloseMouseEnter);
            this.labelClose_login_form.MouseLeave += new System.EventHandler(this.labelCloseMouseLeave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label2.Location = new System.Drawing.Point(208, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Search";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.label3.Location = new System.Drawing.Point(711, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 16);
            this.label3.TabIndex = 14;
            this.label3.Text = "Filter:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(220)))), ((int)(((byte)(224)))));
            this.panel2.Location = new System.Drawing.Point(11, 581);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(859, 1);
            this.panel2.TabIndex = 15;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(220)))), ((int)(((byte)(224)))));
            this.panel4.Location = new System.Drawing.Point(12, 89);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(859, 1);
            this.panel4.TabIndex = 16;
            // 
            // button_manage
            // 
            this.button_manage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(50)))), ((int)(((byte)(86)))));
            this.button_manage.FlatAppearance.BorderSize = 0;
            this.button_manage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_manage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_manage.ForeColor = System.Drawing.Color.White;
            this.button_manage.Image = ((System.Drawing.Image)(resources.GetObject("button_manage.Image")));
            this.button_manage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_manage.Location = new System.Drawing.Point(553, 589);
            this.button_manage.Name = "button_manage";
            this.button_manage.Size = new System.Drawing.Size(198, 30);
            this.button_manage.TabIndex = 42;
            this.button_manage.Text = "Manage Meeting Schedule";
            this.button_manage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button_manage.UseVisualStyleBackColor = false;
            this.button_manage.Visible = false;
            this.button_manage.Click += new System.EventHandler(this.button_manage_Click);
            // 
            // button_cancel
            // 
            this.button_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(50)))), ((int)(((byte)(86)))));
            this.button_cancel.FlatAppearance.BorderSize = 0;
            this.button_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_cancel.ForeColor = System.Drawing.Color.White;
            this.button_cancel.Image = ((System.Drawing.Image)(resources.GetObject("button_cancel.Image")));
            this.button_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_cancel.Location = new System.Drawing.Point(760, 589);
            this.button_cancel.Name = "button_cancel";
            this.button_cancel.Size = new System.Drawing.Size(110, 30);
            this.button_cancel.TabIndex = 44;
            this.button_cancel.Text = "  Cancel";
            this.button_cancel.UseVisualStyleBackColor = false;
            this.button_cancel.Visible = false;
            this.button_cancel.Click += new System.EventHandler(this.button_cancel_Click);
            // 
            // timer_refresh
            // 
            this.timer_refresh.Interval = 1000;
            this.timer_refresh.Tick += new System.EventHandler(this.timer_refresh_Tick);
            // 
            // form_meetingSchedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(882, 631);
            this.Controls.Add(this.button_cancel);
            this.Controls.Add(this.button_manage);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button_cancelMeeting);
            this.Controls.Add(this.button_addMeetingSched);
            this.Controls.Add(this.comboBox_filter);
            this.Controls.Add(this.textBox_search);
            this.Controls.Add(this.dataGridView_meetingSchedule);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "form_meetingSchedule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "form_meetingSchedule";
            this.Load += new System.EventHandler(this.form_meetingSchedule_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_meetingSchedule)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button_cancelMeeting;
		private System.Windows.Forms.Button button_addMeetingSched;
		private System.Windows.Forms.ComboBox comboBox_filter;
		private System.Windows.Forms.TextBox textBox_search;
		private System.Windows.Forms.DataGridView dataGridView_meetingSchedule;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelClose_login_form;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labelClose;
        private System.Windows.Forms.Button button_manage;
        private System.Windows.Forms.Button button_cancel;
        private System.Windows.Forms.Timer timer_refresh;
    }
}