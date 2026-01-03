using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Security.Cryptography;


namespace AıdatTakıpVeSiteYönetimSıstemı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        string baglantiString = "Data Source=MATBOOK\\MSSQLSERVER04;Initial Catalog=SiteYonetimSistemi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBoxkullanıcıadı.Text.Trim();
            string sifre = textboxkullanıcısifre.Text;

            if (string.IsNullOrWhiteSpace(textBoxkullanıcıadı.Text))
            {

                MessageBox.Show("Lütfen kullanıcı adınızı giriniz!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            
                textBoxkullanıcıadı.Focus();

                return;
            }
            if (string.IsNullOrWhiteSpace(textboxkullanıcısifre.Text))
            {
                MessageBox.Show("Lütfen şifrenizi giriniz!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textboxkullanıcısifre.Focus();
                return;
            }

     
            if (textboxkullanıcısifre.Text.Length < 6)
            {
                MessageBox.Show("Şifreniz en az 6 karakter uzunluğunda olmalıdır!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textboxkullanıcısifre.Focus();
                textboxkullanıcısifre.SelectAll(); 
                return;

            }
            if (!checkBox1.Checked)
            {
                MessageBox.Show("KVKK metnini onaylamanız gerekmektedir!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBox1.Focus();
                return;
            }
            if (!checkBox2.Checked)
            {
                MessageBox.Show("Çerez aydınlatma metnini onaylamanız gerekmektedir!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBox2.Focus();
                return;
            }
            if (!checkBox3.Checked)
            {
                MessageBox.Show("Veri kullanım iznini onaylamanız gerekmektedir!", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBox3.Focus();
                return;
            }

            if (KullaniciDogrula(kullaniciAdi, sifre))
            {
                int kullaniciID = GetKullaniciID(kullaniciAdi);
                if (kullaniciID > 0)
                {
                    List<string> roller = GetKullaniciRoller(kullaniciID);

                    if (roller.Count > 0)
                    {
                       
                        if (roller.Contains("Admin"))
                        {
                            GirisBasarili();
                            Form3 adminForm = new Form3();
                            this.Hide();
                            adminForm.ShowDialog();
                            this.Close();
                        }
                        else if (roller.Contains("SiteYoneticisi"))
                        {
                            GirisBasarili();
                            Form4 yoneticiForm = new Form4();
                            this.Hide();
                            yoneticiForm.ShowDialog();
                            this.Close();
                        }
                        else if (roller.Contains("Muhasebeci"))
                        {
                            GirisBasarili();
                            Form5 muhasebeForm = new Form5();
                            this.Hide();
                            muhasebeForm.ShowDialog();
                            this.Close();
                        }
                        else if (roller.Contains("Sakin"))
                        {
                           
                            Form2 sakinForm = new Form2(kullaniciID);
                            this.Hide();
                            GirisBasarili();
                            sakinForm.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            
                            MessageBox.Show("Bu kullanıcı için tanımlı bir rol bulunamadı veya yetkiniz yok!", "Uyarı",
                                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Bu kullanıcı için tanımlı bir rol bulunamadı!", "Uyarı",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Kullanıcı bilgileri alınamadı!", "Hata",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                textboxkullanıcısifre.Clear();
                textboxkullanıcısifre.Focus();
            }
        }

        
        private bool KullaniciDogrula(string kullaniciAdi, string sifre)
        {
            bool dogrulama = false;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiString))
                {
                    string sorgu = "SELECT COUNT(1) FROM KULLANICI WHERE KullaniciAdi = @KullaniciAdi AND SifreHash = @SifreHash";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@SifreHash", sifre);

                    baglanti.Open();
                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());
                   

                    if (sonuc > 0)
                    {
                        dogrulama = true;
                        string updateSorgu = "UPDATE KULLANICI SET SonGirisTarihi = GETDATE() WHERE KullaniciAdi = @KullaniciAdi";
                        SqlCommand updateKomut = new SqlCommand(updateSorgu, baglanti);
                        updateKomut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                        updateKomut.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dogrulama;
        }
        private int GetKullaniciID(string kullaniciAdi)
        {
            int kullaniciID = -1;
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiString))
                {
                    string sorgu = "SELECT KullaniciID FROM KULLANICI WHERE KullaniciAdi = @KullaniciAdi";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    baglanti.Open();
                    var result = komut.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        kullaniciID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı ID bulunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return kullaniciID;

        }
        private List<string> GetKullaniciRoller(int kullaniciID)
        {
            List<string> roller = new List<string>();
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiString))
                {
                    string sorgu = @"SELECT R.RolAdi 
                           FROM KULLANICI_ROL KR 
                           INNER JOIN ROL R ON KR.RolID = R.RolID 
                           WHERE KR.KullaniciID = @KullaniciID";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KullaniciID", kullaniciID);

                    baglanti.Open();
                    SqlDataReader reader = komut.ExecuteReader();

                    while (reader.Read())
                    {
                        roller.Add(reader["RolAdi"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Roller yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return roller;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void GirisBasarili()
        {
           
            Label bildirimLabel = new Label();

        
            bildirimLabel.Text = "Giriş Başarılı!";

           
            bildirimLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162))); 
            bildirimLabel.ForeColor = Color.DarkCyan;
            bildirimLabel.BackColor = Color.LightYellow; 
            bildirimLabel.BorderStyle = BorderStyle.FixedSingle; 
            bildirimLabel.Padding = new Padding(10);
            bildirimLabel.AutoSize = true; 

          
            int x = (this.ClientSize.Width - bildirimLabel.Width) / 2;
            int y = (this.ClientSize.Height - bildirimLabel.Height) / 2;
            bildirimLabel.Location = new Point(x, y);

         
            this.Controls.Add(bildirimLabel);

            bildirimLabel.BringToFront();

           
            System.Windows.Forms.Timer bildirimTimer = new System.Windows.Forms.Timer();
            bildirimTimer.Interval = 3000;

            bildirimTimer.Tick += (sender, e) => {
              
                if (this.Controls.Contains(bildirimLabel))
                {
                    this.Controls.Remove(bildirimLabel);
                }
              
                bildirimLabel.Dispose();

              
                bildirimTimer.Stop();
                bildirimTimer.Dispose();
            };

    
            bildirimTimer.Start();
        }

}
}
