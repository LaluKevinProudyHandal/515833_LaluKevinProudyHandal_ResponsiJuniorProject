namespace ProyekJunproTIF
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAppName = new Label();
            gbDataDeveloper = new GroupBox();
            cmbKontrak = new ComboBox();
            cmbProyek = new ComboBox();
            txbNamaDev = new TextBox();
            lblStatusKontrak = new Label();
            lblPilihProyek = new Label();
            lblNamaDev = new Label();
            label2 = new Label();
            lblLogo = new Label();
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            tbBug = new TextBox();
            tbFitur = new TextBox();
            label3 = new Label();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox2 = new GroupBox();
            dgvPerforma = new DataGridView();
            gbDataDeveloper.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).BeginInit();
            SuspendLayout();
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.Location = new Point(487, 29);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(234, 65);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "DevTrack";
            // 
            // gbDataDeveloper
            // 
            gbDataDeveloper.Controls.Add(cmbKontrak);
            gbDataDeveloper.Controls.Add(cmbProyek);
            gbDataDeveloper.Controls.Add(txbNamaDev);
            gbDataDeveloper.Controls.Add(lblStatusKontrak);
            gbDataDeveloper.Controls.Add(lblPilihProyek);
            gbDataDeveloper.Controls.Add(lblNamaDev);
            gbDataDeveloper.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbDataDeveloper.Location = new Point(87, 127);
            gbDataDeveloper.Name = "gbDataDeveloper";
            gbDataDeveloper.Size = new Size(415, 152);
            gbDataDeveloper.TabIndex = 1;
            gbDataDeveloper.TabStop = false;
            gbDataDeveloper.Text = "Data Developer";
            // 
            // cmbKontrak
            // 
            cmbKontrak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKontrak.FormattingEnabled = true;
            cmbKontrak.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            cmbKontrak.Location = new Point(156, 109);
            cmbKontrak.Name = "cmbKontrak";
            cmbKontrak.Size = new Size(223, 29);
            cmbKontrak.TabIndex = 5;
            // 
            // cmbProyek
            // 
            cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Items.AddRange(new object[] { "Web Company Profile", "Sistem Parkir QR", "IoT Agriculture App", "E-Commerce Startup", "AI Fraud Detection" });
            cmbProyek.Location = new Point(156, 69);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(223, 29);
            cmbProyek.TabIndex = 4;
            // 
            // txbNamaDev
            // 
            txbNamaDev.Location = new Point(156, 34);
            txbNamaDev.Name = "txbNamaDev";
            txbNamaDev.Size = new Size(223, 29);
            txbNamaDev.TabIndex = 3;
            // 
            // lblStatusKontrak
            // 
            lblStatusKontrak.AutoSize = true;
            lblStatusKontrak.Location = new Point(23, 112);
            lblStatusKontrak.Name = "lblStatusKontrak";
            lblStatusKontrak.Size = new Size(117, 21);
            lblStatusKontrak.TabIndex = 2;
            lblStatusKontrak.Text = "Status Kontrak :";
            // 
            // lblPilihProyek
            // 
            lblPilihProyek.AutoSize = true;
            lblPilihProyek.Location = new Point(41, 75);
            lblPilihProyek.Name = "lblPilihProyek";
            lblPilihProyek.Size = new Size(99, 21);
            lblPilihProyek.TabIndex = 1;
            lblPilihProyek.Text = "Pilih Proyek :";
            // 
            // lblNamaDev
            // 
            lblNamaDev.AutoSize = true;
            lblNamaDev.Location = new Point(6, 37);
            lblNamaDev.Name = "lblNamaDev";
            lblNamaDev.Size = new Size(134, 21);
            lblNamaDev.TabIndex = 0;
            lblNamaDev.Text = "Nama Developer :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(424, 94);
            label2.Name = "label2";
            label2.Size = new Size(356, 30);
            label2.TabIndex = 2;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.Location = new Point(87, 64);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(77, 21);
            lblLogo.TabIndex = 3;
            lblLogo.Text = "DevTrack";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(tbBug);
            groupBox1.Controls.Add(tbFitur);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(529, 127);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(523, 152);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Kinerja";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(292, 90);
            label5.Name = "label5";
            label5.Size = new Size(219, 21);
            label5.TabIndex = 5;
            label5.Text = "(Jumlah Bug yang Ditemukan)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(289, 43);
            label4.Name = "label4";
            label4.Size = new Size(222, 21);
            label4.TabIndex = 4;
            label4.Text = "(Jumlah Fitur yang Dikerjakan)";
            // 
            // tbBug
            // 
            tbBug.Location = new Point(156, 87);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(121, 29);
            tbBug.TabIndex = 3;
            // 
            // tbFitur
            // 
            tbFitur.Location = new Point(156, 40);
            tbFitur.Name = "tbFitur";
            tbFitur.Size = new Size(121, 29);
            tbFitur.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 87);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 1;
            label3.Text = "Jumlah Bug :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 43);
            label1.Name = "label1";
            label1.Size = new Size(101, 21);
            label1.TabIndex = 0;
            label1.Text = "Fitur Selesai :";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(87, 297);
            button1.Name = "button1";
            button1.Size = new Size(301, 45);
            button1.TabIndex = 5;
            button1.Text = "Insert";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(420, 297);
            button2.Name = "button2";
            button2.Size = new Size(301, 45);
            button2.TabIndex = 6;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(751, 297);
            button3.Name = "button3";
            button3.Size = new Size(301, 45);
            button3.TabIndex = 7;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvPerforma);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(87, 364);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(965, 205);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Daftar Performa Tim";
            // 
            // dgvPerforma
            // 
            dgvPerforma.AllowUserToAddRows = false;
            dgvPerforma.AllowUserToDeleteRows = false;
            dgvPerforma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPerforma.Location = new Point(6, 28);
            dgvPerforma.Name = "dgvPerforma";
            dgvPerforma.ReadOnly = true;
            dgvPerforma.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerforma.Size = new Size(953, 171);
            dgvPerforma.TabIndex = 0;
            dgvPerforma.CellClick += dgvPerforma_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1208, 617);
            Controls.Add(groupBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox1);
            Controls.Add(lblLogo);
            Controls.Add(label2);
            Controls.Add(gbDataDeveloper);
            Controls.Add(lblAppName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DevTrack - Developer Performance Tracker";
            gbDataDeveloper.ResumeLayout(false);
            gbDataDeveloper.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPerforma).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppName;
        private GroupBox gbDataDeveloper;
        private Label label2;
        private Label lblLogo;
        private Label lblNamaDev;
        private ComboBox cmbProyek;
        private TextBox txbNamaDev;
        private Label lblStatusKontrak;
        private Label lblPilihProyek;
        private ComboBox cmbKontrak;
        private GroupBox groupBox1;
        private Label label3;
        private Label label1;
        private Label label5;
        private Label label4;
        private TextBox tbBug;
        private TextBox tbFitur;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox2;
        private DataGridView dgvPerforma;
    }
}