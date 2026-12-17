namespace ResponsiA
{
    partial class Form1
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
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblDataDev = new System.Windows.Forms.Label();
            this.lblNamaDev = new System.Windows.Forms.Label();
            this.lblPilihProyek = new System.Windows.Forms.Label();
            this.lblStatusKontrak = new System.Windows.Forms.Label();
            this.lblDataKinerja = new System.Windows.Forms.Label();
            this.lblFiturSelesai = new System.Windows.Forms.Label();
            this.lblJumlahBUg = new System.Windows.Forms.Label();
            this.tbNamaDev = new System.Windows.Forms.TextBox();
            this.tbFiturSelesai = new System.Windows.Forms.TextBox();
            this.tbJmlBug = new System.Windows.Forms.TextBox();
            this.cbPilihProyek = new System.Windows.Forms.ComboBox();
            this.cbStatusKontrak = new System.Windows.Forms.ComboBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblPerforma = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblDescFitur = new System.Windows.Forms.Label();
            this.lblDescBug = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Location = new System.Drawing.Point(348, 23);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(82, 13);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Penggajian App";
            this.lblJudul.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(299, 36);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(189, 13);
            this.lblDesc.TabIndex = 1;
            this.lblDesc.Text = "Developer Team Performance Tracker";
            // 
            // lblDataDev
            // 
            this.lblDataDev.AutoSize = true;
            this.lblDataDev.Location = new System.Drawing.Point(65, 67);
            this.lblDataDev.Name = "lblDataDev";
            this.lblDataDev.Size = new System.Drawing.Size(104, 13);
            this.lblDataDev.TabIndex = 2;
            this.lblDataDev.Text = "DATA DEVELOPER";
            // 
            // lblNamaDev
            // 
            this.lblNamaDev.AutoSize = true;
            this.lblNamaDev.Location = new System.Drawing.Point(79, 86);
            this.lblNamaDev.Name = "lblNamaDev";
            this.lblNamaDev.Size = new System.Drawing.Size(90, 13);
            this.lblNamaDev.TabIndex = 3;
            this.lblNamaDev.Text = "Nama Developer:";
            // 
            // lblPilihProyek
            // 
            this.lblPilihProyek.AutoSize = true;
            this.lblPilihProyek.Location = new System.Drawing.Point(79, 115);
            this.lblPilihProyek.Name = "lblPilihProyek";
            this.lblPilihProyek.Size = new System.Drawing.Size(65, 13);
            this.lblPilihProyek.TabIndex = 4;
            this.lblPilihProyek.Text = "Pilih Proyek:";
            // 
            // lblStatusKontrak
            // 
            this.lblStatusKontrak.AutoSize = true;
            this.lblStatusKontrak.Location = new System.Drawing.Point(79, 143);
            this.lblStatusKontrak.Name = "lblStatusKontrak";
            this.lblStatusKontrak.Size = new System.Drawing.Size(80, 13);
            this.lblStatusKontrak.TabIndex = 5;
            this.lblStatusKontrak.Text = "Status Kontrak:";
            // 
            // lblDataKinerja
            // 
            this.lblDataKinerja.AutoSize = true;
            this.lblDataKinerja.Location = new System.Drawing.Point(65, 166);
            this.lblDataKinerja.Name = "lblDataKinerja";
            this.lblDataKinerja.Size = new System.Drawing.Size(84, 13);
            this.lblDataKinerja.TabIndex = 6;
            this.lblDataKinerja.Text = "DATA KINERJA";
            // 
            // lblFiturSelesai
            // 
            this.lblFiturSelesai.AutoSize = true;
            this.lblFiturSelesai.Location = new System.Drawing.Point(79, 188);
            this.lblFiturSelesai.Name = "lblFiturSelesai";
            this.lblFiturSelesai.Size = new System.Drawing.Size(67, 13);
            this.lblFiturSelesai.TabIndex = 7;
            this.lblFiturSelesai.Text = "Fitur Selesai:";
            // 
            // lblJumlahBUg
            // 
            this.lblJumlahBUg.AutoSize = true;
            this.lblJumlahBUg.Location = new System.Drawing.Point(79, 212);
            this.lblJumlahBUg.Name = "lblJumlahBUg";
            this.lblJumlahBUg.Size = new System.Drawing.Size(65, 13);
            this.lblJumlahBUg.TabIndex = 8;
            this.lblJumlahBUg.Text = "Jumlah Bug:";
            // 
            // tbNamaDev
            // 
            this.tbNamaDev.Location = new System.Drawing.Point(175, 83);
            this.tbNamaDev.Name = "tbNamaDev";
            this.tbNamaDev.Size = new System.Drawing.Size(159, 20);
            this.tbNamaDev.TabIndex = 9;
            this.tbNamaDev.TextChanged += new System.EventHandler(this.tbNamaDev_TextChanged);
            // 
            // tbFiturSelesai
            // 
            this.tbFiturSelesai.Location = new System.Drawing.Point(175, 185);
            this.tbFiturSelesai.Name = "tbFiturSelesai";
            this.tbFiturSelesai.Size = new System.Drawing.Size(51, 20);
            this.tbFiturSelesai.TabIndex = 10;
            this.tbFiturSelesai.TextChanged += new System.EventHandler(this.tbFiturSelesai_TextChanged);
            // 
            // tbJmlBug
            // 
            this.tbJmlBug.Location = new System.Drawing.Point(175, 212);
            this.tbJmlBug.Name = "tbJmlBug";
            this.tbJmlBug.Size = new System.Drawing.Size(51, 20);
            this.tbJmlBug.TabIndex = 11;
            this.tbJmlBug.TextChanged += new System.EventHandler(this.tbJmlBug_TextChanged);
            // 
            // cbPilihProyek
            // 
            this.cbPilihProyek.FormattingEnabled = true;
            this.cbPilihProyek.Location = new System.Drawing.Point(175, 112);
            this.cbPilihProyek.Name = "cbPilihProyek";
            this.cbPilihProyek.Size = new System.Drawing.Size(159, 21);
            this.cbPilihProyek.TabIndex = 14;
            this.cbPilihProyek.SelectedIndexChanged += new System.EventHandler(this.cbPilihProyek_SelectedIndexChanged);
            // 
            // cbStatusKontrak
            // 
            this.cbStatusKontrak.FormattingEnabled = true;
            this.cbStatusKontrak.Location = new System.Drawing.Point(175, 139);
            this.cbStatusKontrak.Name = "cbStatusKontrak";
            this.cbStatusKontrak.Size = new System.Drawing.Size(159, 21);
            this.cbStatusKontrak.TabIndex = 15;
            this.cbStatusKontrak.SelectedIndexChanged += new System.EventHandler(this.cbStatusKontrak_SelectedIndexChanged);
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(68, 251);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(75, 23);
            this.btnInsert.TabIndex = 16;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(201, 251);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(340, 251);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblPerforma
            // 
            this.lblPerforma.AutoSize = true;
            this.lblPerforma.Location = new System.Drawing.Point(65, 279);
            this.lblPerforma.Name = "lblPerforma";
            this.lblPerforma.Size = new System.Drawing.Size(135, 13);
            this.lblPerforma.TabIndex = 19;
            this.lblPerforma.Text = "DAFTAR PERFORMA TIM";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(68, 295);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(572, 150);
            this.dataGridView1.TabIndex = 20;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lblDescFitur
            // 
            this.lblDescFitur.AutoSize = true;
            this.lblDescFitur.Location = new System.Drawing.Point(232, 188);
            this.lblDescFitur.Name = "lblDescFitur";
            this.lblDescFitur.Size = new System.Drawing.Size(144, 13);
            this.lblDescFitur.TabIndex = 21;
            this.lblDescFitur.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // lblDescBug
            // 
            this.lblDescBug.AutoSize = true;
            this.lblDescBug.Location = new System.Drawing.Point(232, 215);
            this.lblDescBug.Name = "lblDescBug";
            this.lblDescBug.Size = new System.Drawing.Size(145, 13);
            this.lblDescBug.TabIndex = 22;
            this.lblDescBug.Text = "(Jumlah bug yang ditemukan)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 483);
            this.Controls.Add(this.lblDescBug);
            this.Controls.Add(this.lblDescFitur);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblPerforma);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.cbStatusKontrak);
            this.Controls.Add(this.cbPilihProyek);
            this.Controls.Add(this.tbJmlBug);
            this.Controls.Add(this.tbFiturSelesai);
            this.Controls.Add(this.tbNamaDev);
            this.Controls.Add(this.lblJumlahBUg);
            this.Controls.Add(this.lblFiturSelesai);
            this.Controls.Add(this.lblDataKinerja);
            this.Controls.Add(this.lblStatusKontrak);
            this.Controls.Add(this.lblPilihProyek);
            this.Controls.Add(this.lblNamaDev);
            this.Controls.Add(this.lblDataDev);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblJudul);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblDataDev;
        private System.Windows.Forms.Label lblNamaDev;
        private System.Windows.Forms.Label lblPilihProyek;
        private System.Windows.Forms.Label lblStatusKontrak;
        private System.Windows.Forms.Label lblDataKinerja;
        private System.Windows.Forms.Label lblFiturSelesai;
        private System.Windows.Forms.Label lblJumlahBUg;
        private System.Windows.Forms.TextBox tbNamaDev;
        private System.Windows.Forms.TextBox tbFiturSelesai;
        private System.Windows.Forms.TextBox tbJmlBug;
        private System.Windows.Forms.ComboBox cbPilihProyek;
        private System.Windows.Forms.ComboBox cbStatusKontrak;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblPerforma;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblDescFitur;
        private System.Windows.Forms.Label lblDescBug;
    }
}

