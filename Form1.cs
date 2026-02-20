using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Görsel_programlama_ödev_2
{
    public partial class FrmMayinTarlasiOyunu : Form
    {
        //Oyun sırasında geçen süre//
        int sure = 0;
        //Seçilen seviyeye göre bomba sayısı//
        int bombasayisi = 0;
        //Oyuncunun x konumu//
        int konumX = 0;
        //Oyuncunun y konumu//
        int konumY = 0;
        //20*20 lik mayın tarlası alanı için panelin içindeki 400 buton için dizi//
        Button[,] butonlar = new Button[20, 20];
        //Mayın tarlasındaki bombaların yerini tutar(1->Mayın var, 0->Boş)//
        int[,] harita = new int[20, 20];
        //Oyunun başlayıp başlamadığını kontrol eder//
        bool oyunbasladimi = false;
        //Kazanılıp kazanılmadığını belirlemek için gerekirler//
        int toplamguvenlialan = 0;
        int gidilenguvenlialan = 0;
        public FrmMayinTarlasiOyunu()
        {
            InitializeComponent();
        }

        //Form yüklendiğinde yapılacaklar//
        private void FrmMayinTarlasiOyunu_Load(object sender, EventArgs e)
        {
            //Mayın tarlası için konulan panelin boyutları sabitlenir//
            pnlMayinTarlasi.Width = 400;
            pnlMayinTarlasi.Height = 400;
            //20*20 lik mayın tarlası alanı oluşturulur//
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    Button btn = new Button();

                    btn.Width = 20;
                    btn.Height = 20;
                    //Butonun paneldeki konumu//
                    btn.Left = j * 20;
                    btn.Top = i * 20;
                    //Butonların panel içerisinde belli olmaması için kenarlıkları kapatılır ve görünümü değiştirilir//
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    //Oluşturulan buton bu diziye atanır//
                    butonlar[i, j] = btn;
                    //Butonu panele ekle//
                    pnlMayinTarlasi.Controls.Add(btn);
                }
            }
            //Zamanlayıcının aktifliği kontrol edilir//
            tmrZaman.Enabled = false;
            //Zamanlayıcının kaç milisaniyede bir artacağı ayarlanır//
            tmrZaman.Interval = 1000;//(1 saniye)//
            oyunbasladimi = false;
        }

        //Kaydet butonuna basınca yapılacaklar//
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            //İsim girilip girilmediği kontrol edilir girilmediyse uyarı verilir. Girildiysede kaydedildi der.//
            string isim = txtboxİsim.Text.Trim();
            if (string.IsNullOrEmpty(isim))
            {
                MessageBox.Show("Lütfen bir isim giriniz.");
                return;
            }
            else
            {
                MessageBox.Show(txtboxİsim.Text + " Kaydedildi.");
            }
            //Seçilen seviyeye göre bomba sayısı belirlenir//
            if (radiobtnKolay.Checked) bombasayisi = 40;
            else if (radiobtnOrta.Checked) bombasayisi = 50;
            else if (radiobtnZor.Checked) bombasayisi = 80;
            else
            {
                //Seviye seçilmediyse uyarı verir//
                MessageBox.Show("Seviye seçilmesi gerekiyor.");
                return;
            }
            //Oyunu başlat//
            oyunbasladimi = true;
            //Burada kullanılacak komutlar tekrar oynanacağı zaman kullanılanlarla aynı işleyişte olduğu için tekrardan yazılmayıp karışıklığı önledim//
            TekrarOyna();
        }

        //Genel hareket mekanizması//
        private void Hareket(int x, int y)
        {
            //Oyuncu kaydet butonuna basmadıysa oyun başlamaz ve seviye veya isim için uyarı verilir//
            if (oyunbasladimi == false)
            {
                MessageBox.Show("İsim girilmedi veya zorluk seçilmedi. Lütfen kontrol ediniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //Hedefteki yeni koordinatlar//
            int Xyeni = konumX + x;
            int Yyeni = konumY + y;
            //Zamanlayıcı aktif değilse başlat//
            if (tmrZaman.Enabled == false)
            {
                tmrZaman.Start();
            }
            //Sol sınır kontrol edilir//
            if (Xyeni < 0)
            {
                MessageBox.Show("Sol taraf sınırına ulaştınız.");
                return;
            }
            //Sağ sınır kontrol edilir//
            if (Xyeni >= 20)
            {
                MessageBox.Show("Sağ taraf sınırına ulaştınız.");
                return;
            }
            //Yukarı sınır kontrol edilir//
            if (Yyeni < 0)
            {
                MessageBox.Show("Yukarı taraf sınırına ulaştınız.");
                return;
            }
            //Aşağı sınır kontrol edilir//
            if (Yyeni >= 20)
            {
                MessageBox.Show("Aşağı taraf sınırına ulaştınız.");
                return;
            }
            //
            if (oyunbasladimi == false)
            {
                tmrZaman.Start();
                oyunbasladimi = true;
            }
            //Eğer gidilen yer maviyse gidilen güvenli alan sayısını arttır//
            if (butonlar[Yyeni, Xyeni].BackColor == Color.SkyBlue)
            {
                gidilenguvenlialan++;
            }
            //Geçtiğimiz yerler beyaz yapılır yani temizlenir//
            butonlar[konumY, konumX].Text = " ";
            butonlar[konumY, konumX].BackColor = Color.White;
            //Yeni konumdan devam et//
            konumX = Xyeni;
            konumY = Yyeni;
            //Gidilen konumda mayın varsa//
            if (harita[konumY, konumX] == 1)
            {
                //Zamanlayıcıyı durdur//
                tmrZaman.Stop();
                //Basılan mayını göster//
                butonlar[konumY, konumX].Text = "💣";
                //Mayının olduğu yeri kırmızı yap//
                butonlar[konumY, konumX].BackColor = Color.Red;
                //Mayının rengi siyah olsun//
                butonlar[konumY, konumX].ForeColor = Color.Black;
                //Geriye kalan mayınların hepsini göster//
                MayinlariGöster();
                //Girilen ismin yanına zamanı kaydet//
                BilgileriDosyayaKaydet();
                //Oyunu durdur//
                oyunbasladimi = false;
                //Tekrar oynamak isteyip istemediğini sor//
                DialogResult cevap = MessageBox.Show("Kaybettiniz! Tekrar oynamak ister misiniz?", "Oyun Bitti", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
               //İstiyorsa oyunu başlat ve tekrar oyna prosedürünü devreye sok//
                if (cevap == DialogResult.Yes)
                {
                    oyunbasladimi = true;
                    TekrarOyna();
                }
                //İstemiyorsa uygulamayı kapat//
                else
                {
                    Application.Exit();
                }

                    return;
            }
            //Eğer bütün güvenli alanlar bitirildiyse devreye girer//
            if (gidilenguvenlialan >= toplamguvenlialan)
            {
                //Zamanlayıcıyı durdur//
                tmrZaman.Stop();
                //Güvenli olan ve üstüne basılan en son butona koyulur//
                butonlar[konumY, konumX].Text = "🏆";
                //Arka plan rengini yeşil yap//
                butonlar[konumY, konumX].BackColor = Color.Green;
                //Kupanın rengini sarı yap//
                butonlar[konumY, konumX].ForeColor = Color.Yellow;
                //İsim ve zaman dosyaya kaydedilsin//
                BilgileriDosyayaKaydet();
                //Oyunu durdur//
                oyunbasladimi = false;
                //Tekrar oynamak istenip istenmediği sorulur//
                DialogResult cevap = MessageBox.Show("TEBRİKLER KAZANDINIZ! Tekrar oynamak ister misiniz?", "Zafer!", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
               //İsteniyorsa oyunu başlat ve tekrar oyna prosedürünü devreye sok//
                if (cevap == DialogResult.Yes)
                {
                    oyunbasladimi = true;
                    TekrarOyna();
                    return;
                }
                //İstenmiyorsa uygulamayı kapat//
                else
                {
                    Application.Exit();
                }
            }
            //Karakteri yeni konuma yerleştir ve bulunduğu yeri beyaz yap//
            butonlar[konumY, konumX].Text = "🤖";
            butonlar[konumY, konumX].BackColor = Color.White;
            //Karakterin rengi hareket sırasında kahverengi olur//
            butonlar[konumY, konumX].ForeColor = Color.Brown;
            //Yakındaki mayın sayısını güncelle//
            YakindakiMayinSayisi();
        }

        //Tekrar oyna sorulduğunda evet seçilirse gerçekleştirilir.
        private void TekrarOyna()
        {
            //Tekrar oynandığında aynı seviyede oynanmayacaksa tekrardan seviye seçildikten sonra kaydedilmelidir.//

            //Zamanlayıcıyı durdur//
            tmrZaman.Stop();
            //Toplam güvenli alan hesaplanır//
            toplamguvenlialan = (20 * 20) - bombasayisi;
            //Başlangıç noktasıda sayıldığı için 1 den başlar//
            gidilenguvenlialan = 1; 
            //Mayınları yerleştir//
            Mayinla(bombasayisi);
            //Mayın tarlasını temizle//
            Temizle();
            //Başlangıç konumunu ayarla//
            konumX = 9;
            konumY = 19;
            //Karakter konulur, arka plan rengi ayarlanır ve karakter rengi ayarlanır//
            butonlar[konumY, konumX].Text = "🤖";
            butonlar[konumY, konumX].ForeColor = Color.Brown;
            butonlar[konumY, konumX].BackColor = Color.White;
            sure = 0;

            lblZamanGöstergesi.Text = "00:00";
            YakindakiMayinSayisi();
        }

        //Oyun kaybedilirse bütün mayınlar gösterilir.
        private void MayinlariGöster()
        {
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    //Haritada mayın olan her yerde arka planlar kırmızı olsun ayrıca mayınlar siyah olsun//
                    if (harita[i, j] == 1)
                    {
                        butonlar[i, j].BackColor = Color.Red;
                        butonlar[i, j].ForeColor = Color.Black;
                        butonlar[i, j].Text = "💣";
                    }
                }
            }
        }

        //Yakındaki mayın sayısının hesaplaması ve gösterilmesi yapılır.
        private void YakindakiMayinSayisi()
        {
            int sayac = 0;
            //Sağdaki mayın kontrolü//
            if (konumX + 1 < 20 && harita[konumY, konumX + 1] == 1)
            {
                sayac++;
            }
            //Soldaki mayın kontrolü//
            if (konumX - 1 >= 0 && harita[konumY, konumX - 1] == 1)
            {
                sayac++;
            }
            //Aşağıdaki mayın kontrolü//
            if (konumY + 1 < 20 && harita[konumY + 1, konumX] == 1)
            {
                sayac++;
            }
            //Yukarıdaki mayın kontrolü//
            if (konumY - 1 >= 0 && harita[konumY - 1, konumX] == 1)
            {
                sayac++;
            }
            lblYakindakiMayinSayisiGöstergesi.Text = sayac.ToString();
        }

        //Mayın tarlası seçilen seviyeye göre rastgele mayınlanır.
        private void Mayinla(int sayi)
        {
            //Mayın tarlasını göster//
            Array.Clear(harita, 0, harita.Length);
            //Rastgele mayın yerleştir//
            Random rnd = new Random();
            int yerlesenmayin = 0;

            while (yerlesenmayin < sayi)
            {
                int a = rnd.Next(0, 20);//Satır//
                int b = rnd.Next(0, 20);//Sütun//
                //Eğer yer boşsa ve başlangıç noktası değilse mayın yerleştir//
                if (harita[a, b] == 0 && (a != 19 || b != 9))
                {
                    harita[a, b] = 1;
                    yerlesenmayin++;
                }
            }
        }

        //Tekrar oynamak istendiğinde mayın tarlası temizlenir yani sıfırlanır.
        private void Temizle()
        {
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    //Temizlendikten sonra ilk olarak butonlar boş ve renkleri belirlenir//
                    butonlar[i, j].Text = " ";
                    butonlar[i, j].BackColor = Color.SkyBlue;
                }
            }
        }

        //Zaman sayacının görünüş biçimi ayarlanır.//
        private void tmrZaman_Tick(object sender, EventArgs e)
        {
            sure++;
            int dk = sure / 60;
            int sn = sure % 60;
            if (dk < 10 && sn < 10)
            {
                lblZamanGöstergesi.Text = "0" + dk + ":" + "0" + sn;
            }

            if (dk < 10 && sn >= 10)
            {
                lblZamanGöstergesi.Text = "0" + dk + ":" + sn;
            }

            if (dk >= 10 && sn < 10)
            {
                lblZamanGöstergesi.Text = dk + ":" + "0" + sn;
            }
            if (dk >= 10 && sn >= 10)
            {
                lblZamanGöstergesi.Text = dk + ":" + sn;
            }

        }

        //İsim ve zaman bilgilerinin skorlar.txt adlı not defterine tanımlanması sağlanır.//
        //Skorlar.txt adlı not defterinin içindeki kayıtların silinip sıfırlanması için dosyayı projenin bin Debug kısmında sildim kod ilk çalıştığında skorları göstere basıldığında kayıt bulunulamadı denecek
        //ilk kayıt işlemi ve oyun oynandığında oyun bitince bin Debug altında skorlar.txt dosyası açılacak ve skorları göstere basıldığında kayıtlar gözükecek.//
        private void BilgileriDosyayaKaydet()
        {
            try
            {
                //Bilgiler dosyaya kaydedilirken oynanan seviyede kaydediliyor//
                string seviye = " ";
                if (radiobtnKolay.Checked)
                    seviye = "Kolay";
                else if (radiobtnOrta.Checked)
                    seviye = "Orta";
                else if (radiobtnZor.Checked)
                    seviye = "Zor";
    
                string dosyaYolu = "skorlar.txt";
                //Append ile dosyaya ekleme yapılır//
                FileStream fs = new FileStream(dosyaYolu, FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(txtboxİsim.Text + "-" + seviye + "-" + lblZamanGöstergesi.Text);
                sw.Close();
                fs.Close();
            }
            catch
            {
                //Hata oluşma durumunda program bozulmaz//
            }
        }

        //Skorları göster butonuna basıldığında skorlar.txt ye kaydedilen skorlar gösterilir.//
        private void btnSkorlarıGöster_Click(object sender, EventArgs e)
        {
            string dosyaYolu = "skorlar.txt";
            if (System.IO.File.Exists(dosyaYolu))
            {
                System.IO.StreamReader oku = new System.IO.StreamReader(dosyaYolu);
                string skorlar = oku.ReadToEnd();
                oku.Close();
                MessageBox.Show(skorlar, "Skor Tablosu");
            }
            else
            {
                MessageBox.Show("Henüz kayıtlı bir skor kaydı yok");
            }
        }
        private void btnYardım_Click(object sender, EventArgs e)
        {
            //Yardım butonuna basıldığında çıkan yazılar.//
            string mesaj = //"Yapımcı: Eren Engin Ağır-242701057\n" +//
                "Nasıl oynanır?\n" +
                "1-Seviye seçin\n" +
                "2-İsminizi girin ve kişiyi kaydet butonuna basın\n" +
                "3-Yön tuşlarını kullanarak 🤖 ile hareket edin\n" +
                "4-Mayınlara yakın sayısına dikkat edin ve mayınlardan kaçın\n" +
                "5-İyi oyunlar!";
            MessageBox.Show(mesaj, "Oyun Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnYukari_Click(object sender, EventArgs e)
        {
            //Yukarı butonunun işleyiş şeklidir.//
            Hareket(0, -1); 
        }
    
        private void btnSol_Click(object sender, EventArgs e)
        {
            //Sol butonunun işleyiş şeklidir.//
            Hareket(-1, 0);
        }

        private void btnSag_Click(object sender, EventArgs e)
        {
            //Sağ butonunun işleyiş şeklidir.//
            Hareket(1, 0);
        }

        private void btnAsagi_Click(object sender, EventArgs e)
        {
            //Aşağı butonunun işleyiş şeklidir.//
            Hareket(0, 1);
        }
    }
}
