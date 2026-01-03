
using Microsoft.Data.SqlClient;

using System.Data;


namespace AıdatTakıpVeSiteYönetimSıstemı
{
    public partial class Form2 : Form
    {
        string baglantiString = "Data Source=MATBOOK\\MSSQLSERVER04;Initial Catalog=SiteYonetimSistemi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        private int kullaniciID;
        public Form2(int kullaniciID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;

        }
        private void Form2_Load(object sender, EventArgs e)
        {
            KullaniciBilgileriniGetir();

        }
        private void KullaniciBilgileriniGetir()
        {
            try
            {
                using var baglanti = new SqlConnection(baglantiString);
                using var komut = new SqlCommand(
                    "SELECT Ad, Soyad FROM KULLANICI WHERE KullaniciID=@ID", baglanti);
                komut.Parameters.Add("@ID", SqlDbType.Int).Value = kullaniciID;

                baglanti.Open();
                using var rdr = komut.ExecuteReader();
                if (rdr.Read())
                {
                    string ad = rdr["Ad"].ToString();
                    string soyad = rdr["Soyad"].ToString();

                    richTextBox1.ReadOnly = true;
                    richTextBox1.Text = $"Hoş geldiniz, {ad} {soyad}";
                }
                else
                {
                    MessageBox.Show("Bu ID’ye ait kullanıcı bulunamadı");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı bilgileri alınamadı:\n" + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxArama_TextChanged(object sender, EventArgs e)
        {
            string aramaTerimi = textBoxArama.Text.ToLower();
            listBoxAramaSonuclari.Items.Clear();

            foreach (Control kontrol in panel2.Controls)
            {
                if (kontrol is ComboBox comboBox)
                {

                    if (comboBox.Text.ToLower().Contains(aramaTerimi) && !string.IsNullOrWhiteSpace(aramaTerimi))
                    {
                        listBoxAramaSonuclari.Items.Add($"[{comboBox.Text}]");
                    }

                    foreach (var item in comboBox.Items)
                    {
                        if (item != null && item.ToString().ToLower().Contains(aramaTerimi) && !string.IsNullOrWhiteSpace(aramaTerimi))
                        {

                            if (item.ToString().ToLower().Contains(aramaTerimi))
                            {
                                listBoxAramaSonuclari.Items.Add($"{item} ({comboBox.Text})");

                            }
                        }
                    }
                }
            }
        }

        private void listBoxAramaSonuclari_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxAramaSonuclari.SelectedItem != null)
            {
                string secilenMetin = listBoxAramaSonuclari.SelectedItem.ToString();
                string comboBasligi = "";


                if (secilenMetin.StartsWith("[") && secilenMetin.EndsWith("]"))
                {
                    comboBasligi = secilenMetin.Substring(1, secilenMetin.Length - 2);
                }

                else if (secilenMetin.Contains(" (") && secilenMetin.EndsWith(")"))
                {
                    int baslangicIndex = secilenMetin.LastIndexOf(" (");
                    comboBasligi = secilenMetin.Substring(baslangicIndex + 2, secilenMetin.Length - baslangicIndex - 3);


                    foreach (Control kontrol in panel2.Controls)
                    {
                        if (kontrol is ComboBox comboBox && comboBox.Text == comboBasligi)
                        {
                            comboBox.DroppedDown = true;
                            break;
                        }
                    }


                    listBoxAramaSonuclari.Items.Clear();
                    textBoxArama.Text = "";
                }
            }
        }



        private void VeriGetir(string secilenAlan, string secilenDeger)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiString))
                {
                    baglanti.Open();
                    string sorgu = "";

                    // Hangi alana göre arama yapılacağını belirleyen bir sorgu oluştur
                    if (secilenAlan == "AD")
                    {
                        sorgu = "SELECT * FROM KULLANICI WHERE Ad = @deger";
                    }
                    else if (secilenAlan == "SOYAD")
                    {
                        sorgu = "SELECT * FROM KULLANICI WHERE Soyad = @deger";
                    }
                    else if (secilenAlan == "TC KİMLİK NO")
                    {
                        sorgu = "SELECT * FROM KULLANICI WHERE TCKimlikNo = @deger";
                    }
                    // Diğer alanlar için de benzer sorgular ekleyebilirsiniz

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@deger", secilenDeger);

                        using (SqlDataReader reader = komut.ExecuteReader())
                        {
                            // Verileri textBoxDetay veya dataGridViewDetay üzerinde göster
                            if (reader.HasRows)
                            {
                                string detayBilgisi = "";
                                while (reader.Read())
                                {
                                    // Veritabanından okunan her sütunu detay bilgisine ekle
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        detayBilgisi += $"{reader.GetName(i)}: {reader.GetValue(i)}\n";
                                    }
                                    detayBilgisi += "----\n"; // Farklı kayıtları ayırmak için
                                }
                                dataGridView1.Text = detayBilgisi; // Eğer TextBox kullanıyorsanız
                                                                   // Eğer DataGridView kullanıyorsanız, reader'ı bir DataTable'a aktarıp DataSource'a atayabilirsiniz.
                            }
                            else
                            {
                                dataGridView1.Text = "Bu kritere uygun kayıt bulunamadı.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri tabanından veri alınırken bir hata oluştu: " + ex.Message);
            }
        }

        private void ortakComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox secilenComboBox && secilenComboBox.SelectedItem != null)
            {
                string secilenAlanBasligi = secilenComboBox.Text;
                string secilenDegerMetni = secilenComboBox.SelectedItem.ToString();

                string aramaAlani = "";

                // Seçilen ComboBox başlığına göre veritabanındaki ilgili alanı belirle
                if (secilenAlanBasligi == "KİŞİSEL BİLGİLER")
                {
                    if (secilenDegerMetni == "AD") aramaAlani = "Ad";
                    else if (secilenDegerMetni == "SOYAD") aramaAlani = "Soyad";
                    else if (secilenDegerMetni == "TC KİMLİK NO") aramaAlani = "TCKimlikNo";
                    // ... diğer kişisel bilgiler alanları
                }
                else if (secilenAlanBasligi == "SİTE BİLGİLERİ")
                {
                    if (secilenDegerMetni == "SİTE ADI") aramaAlani = "SiteAdi";
                    else if (secilenDegerMetni == "DAİRE NO") aramaAlani = "DaireNo";
                    // ... diğer site bilgileri alanları
                }
                // ... diğer ComboBox başlıkları için de benzer kontroller

                if (!string.IsNullOrEmpty(aramaAlani) && !string.IsNullOrWhiteSpace(textBoxArama.Text))
                {
                    VeriGetir(aramaAlani, textBoxArama.Text);
                }
                else if (!string.IsNullOrEmpty(aramaAlani))
                {
                    dataGridView1.Text = "Arama yapmak için bir değer girin.";
                }
            }
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {

        }
    }



}
