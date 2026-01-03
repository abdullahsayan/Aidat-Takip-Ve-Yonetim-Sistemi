namespace AıdatTakıpVeSiteYönetimSıstemı
{
    partial class Form2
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
            panel1 = new Panel();
            button1 = new Button();
            richTextBox1 = new RichTextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            panel2 = new Panel();
            comboBox8 = new ComboBox();
            comboBox7 = new ComboBox();
            comboBox6 = new ComboBox();
            comboBox5 = new ComboBox();
            comboBox4 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            textBoxArama = new TextBox();
            listBoxAramaSonuclari = new ListBox();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(richTextBox1);
            panel1.Location = new Point(2, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 82);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(640, 0);
            button1.Name = "button1";
            button1.Size = new Size(158, 86);
            button1.TabIndex = 5;
            button1.Text = "ÇIKIŞ";
            button1.UseVisualStyleBackColor = false;
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(255, 192, 128);
            richTextBox1.Location = new Point(0, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(644, 82);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.Info;
            comboBox1.DisplayMember = "DA";
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "TÜM BİLGİLER", "AD", "SOYAD", "TC KİMLİK NO", "TELEFON NO", "DAİRE NO", "EMAİL" });
            comboBox1.Location = new Point(3, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(249, 29);
            comboBox1.TabIndex = 1;
            comboBox1.Tag = "KULLANICI";
            comboBox1.Text = "KİŞİSEL BİLGİLER";
            comboBox1.ValueMember = "DAIRE";
            // 
            // comboBox2
            // 
            comboBox2.BackColor = SystemColors.Info;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "TÜM BİLGİLER", "SİTE ADI", "DAİRE NO", "YÖNETİCİ İSİM", "ADRES", "YÖNETİCİ TELEFON(1)", "YÖNETİCİ TELEFON(2)", "GÖREVLİ TELEFON(1)", "GÖREVLİ TELEFON(2)" });
            comboBox2.Location = new Point(0, 49);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(249, 29);
            comboBox2.TabIndex = 2;
            comboBox2.Tag = "SITE";
            comboBox2.Text = "SİTE BİLGİLERİ";
            // 
            // comboBox3
            // 
            comboBox3.BackColor = SystemColors.Info;
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "AİDAT ÖDEME", "GÜNCEL AİDAT TUTARI", "BU AYKİ AİDAT TUTARINIZ", "GÜNCEL AİDAT TUTARINIZ", "DİĞER ÖDEME BİLGİLERİNİZ", "GEÇMİŞ DÖNEM ÖDENMEYEN AİDAT TUTARLARINIZ", "TOLAM FAİZ(GECİKME) TUTARI", "GEÇMİŞ ÖDEME BİLGİLERİNİZ" });
            comboBox3.Location = new Point(0, 99);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(249, 29);
            comboBox3.TabIndex = 3;
            comboBox3.Text = "AİDAT BİLGİLERİ";
            // 
            // panel2
            // 
            panel2.BackColor = Color.SeaShell;
            panel2.Controls.Add(comboBox8);
            panel2.Controls.Add(comboBox7);
            panel2.Controls.Add(comboBox6);
            panel2.Controls.Add(comboBox5);
            panel2.Controls.Add(comboBox4);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(comboBox3);
            panel2.Location = new Point(2, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(263, 366);
            panel2.TabIndex = 4;
            // 
            // comboBox8
            // 
            comboBox8.BackColor = SystemColors.Info;
            comboBox8.FormattingEnabled = true;
            comboBox8.Items.AddRange(new object[] { "KAYIT SİLME BAŞVURUSU" });
            comboBox8.Location = new Point(0, 323);
            comboBox8.Name = "comboBox8";
            comboBox8.Size = new Size(249, 29);
            comboBox8.TabIndex = 8;
            comboBox8.Text = "KAYIT SİLME";
            // 
            // comboBox7
            // 
            comboBox7.BackColor = SystemColors.Info;
            comboBox7.FormattingEnabled = true;
            comboBox7.Items.AddRange(new object[] { "AD SOYAD GÜNCELLEME", "NUMARA GÜNCELLEME", "EMAİL GÜNCELLEME", "TELEFON NO GÜNCELLEME", "KULLANICI AD GÜNCELLEME", "GİRİŞ ŞİFRESİ GÜNCELLEME" });
            comboBox7.Location = new Point(0, 283);
            comboBox7.Name = "comboBox7";
            comboBox7.Size = new Size(249, 29);
            comboBox7.TabIndex = 7;
            comboBox7.Text = "GÜNCELLEME İŞLEMLERİ";
            // 
            // comboBox6
            // 
            comboBox6.BackColor = SystemColors.Info;
            comboBox6.FormattingEnabled = true;
            comboBox6.Items.AddRange(new object[] { "FİNANSAL ANALİZİNİZ" });
            comboBox6.Location = new Point(0, 239);
            comboBox6.Name = "comboBox6";
            comboBox6.Size = new Size(249, 29);
            comboBox6.TabIndex = 6;
            comboBox6.Text = "FİNANSAL ANALİZ";
            // 
            // comboBox5
            // 
            comboBox5.BackColor = SystemColors.Info;
            comboBox5.FormattingEnabled = true;
            comboBox5.Items.AddRange(new object[] { "TALEP VE ŞİKAYET GÖNDERMEK", "ÖNCEKİ TALEP ŞİKAYET VE ÖNERİLERİNİZ" });
            comboBox5.Location = new Point(0, 193);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(249, 29);
            comboBox5.TabIndex = 5;
            comboBox5.Text = "TALEP ŞİKAYET VE ÖNERİ";
            // 
            // comboBox4
            // 
            comboBox4.BackColor = SystemColors.Info;
            comboBox4.FormattingEnabled = true;
            comboBox4.Items.AddRange(new object[] { "GEÇMİŞ DUYURULAR", "GÜNCEL DUYURULAR" });
            comboBox4.Location = new Point(3, 148);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(249, 29);
            comboBox4.TabIndex = 4;
            comboBox4.Text = "DUYURULAR";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = SystemColors.ActiveCaption;
            dateTimePicker1.CalendarMonthBackground = SystemColors.Highlight;
            dateTimePicker1.CalendarTitleBackColor = SystemColors.Highlight;
            dateTimePicker1.CalendarTitleForeColor = SystemColors.Desktop;
            dateTimePicker1.Cursor = Cursors.No;
            dateTimePicker1.Location = new Point(566, 86);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(234, 29);
            dateTimePicker1.TabIndex = 0;
            // 
            // textBoxArama
            // 
            textBoxArama.BackColor = SystemColors.GradientActiveCaption;
            textBoxArama.Cursor = Cursors.IBeam;
            textBoxArama.Location = new Point(271, 86);
            textBoxArama.Name = "textBoxArama";
            textBoxArama.Size = new Size(289, 29);
            textBoxArama.TabIndex = 5;
            // 
            // listBoxAramaSonuclari
            // 
            listBoxAramaSonuclari.FormattingEnabled = true;
            listBoxAramaSonuclari.ItemHeight = 21;
            listBoxAramaSonuclari.Location = new Point(271, 121);
            listBoxAramaSonuclari.Name = "listBoxAramaSonuclari";
            listBoxAramaSonuclari.Size = new Size(289, 25);
            listBoxAramaSonuclari.TabIndex = 6;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.GradientInactiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(271, 152);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(517, 286);
            dataGridView1.TabIndex = 7;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(listBoxAramaSonuclari);
            Controls.Add(textBoxArama);
            Controls.Add(panel2);
            Controls.Add(dateTimePicker1);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load_1;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private RichTextBox richTextBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Panel panel2;
        private ComboBox comboBox7;
        private ComboBox comboBox6;
        private ComboBox comboBox5;
        private ComboBox comboBox4;
        private ComboBox comboBox8;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private TextBox textBoxArama;
        private ListBox listBoxAramaSonuclari;
        private DataGridView dataGridView1;
    }
}