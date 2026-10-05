using kimiz.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace kimiz
{
    public partial class SiparisForm : Form
    {
        
        KafeVeri db;
        Siparis siparis;
        BindingList<SiparisDetay> blSiparisDetaylar;
        public SiparisForm(KafeVeri kafeVeri, Siparis siparis)
        {
            db = kafeVeri;
            this.siparis = siparis;
            blSiparisDetaylar = new BindingList<SiparisDetay>(siparis.siparisDetaylar);

            blSiparisDetaylar.ListChanged += BlSiparisDetaylar_ListChanged;


            InitializeComponent();

            Text = "Masa " + siparis.MasaNo;
            lblMasaNo.Text = string.Format("{0:00}", siparis.MasaNo);

            cboUrunler.DataSource = db.Urunler;
         
            dgvSiparisDetaylar.DataSource = blSiparisDetaylar;
            lblOdemeTutari.Text = siparis.ToplamTutarTL;

            MasaNolariYukle();

        }

        private void MasaNolariYukle()
        {
            cboMasaNolar.Items.Clear();

            for (int i = 1;  i <= 50; i++)
            {
                if (!db.MasaDoluMu(i) || i == siparis.MasaNo)
                {
                    cboMasaNolar.Items.Add(i);
                }
            }
            cboMasaNolar.SelectedItem = siparis.MasaNo;
        }

        private void BlSiparisDetaylar_ListChanged(object sender, ListChangedEventArgs e)
        {
            lblOdemeTutari.Text = siparis.ToplamTutarTL;
        }

        private void btnSiparisDetayEkle_Click(object sender, EventArgs e)
        {
            if (cboUrunler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen menüden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Urun secili = (Urun)cboUrunler.SelectedItem;
            SiparisDetay sd = new SiparisDetay
            {
                UrunAd = secili.UrunAd,
                BirimFiyat = secili.BirimFiyat,
                Adet = (int)nudUrunAdet.Value
            };

            blSiparisDetaylar.Add(sd);
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            // Bu pencereyi kapat
            Close();
        }

        private void btnSiparisIptal_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Bu siparişi iptal etmek istediğinize emin misiniz?",
                "Sipariş İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
                );

            if (dr == DialogResult.Yes)
            {
                db.MasayiKapat(siparis.MasaNo, SiparisDurum.Iptal);
                Close();
            }
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
               siparis.ToplamTutarTL + " tahsil edildiyse sipariş kapatılacaktır. Onaylıyor musunuz?",
               "Ödeme Alındı Onayı",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question,
               MessageBoxDefaultButton.Button2
               );

            if (dr == DialogResult.Yes)
            {
                db.MasayiKapat(siparis.MasaNo, SiparisDurum.Odendi);
                Close();
            }
        }

        private void btnMasaTasi_Click(object sender, EventArgs e)
        {
            if (cboMasaNolar.SelectedItem == null)
                return;

            int hedefMasaNo = (int)cboMasaNolar.SelectedItem;
            int kaynakMasaNo = siparis.MasaNo;

            if (hedefMasaNo == siparis.MasaNo)
                return;

            // Taşımaya başla
            siparis.MasaNo = hedefMasaNo;         
            Text = "Masa " + siparis.MasaNo;
            lblMasaNo.Text = string.Format("{0:00}", siparis.MasaNo);

            ((Form1)Owner).MasaTasi(kaynakMasaNo, hedefMasaNo);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"yazdir.txt", false, Encoding.UTF8))
                {
                    file.WriteLine("--- ADİSYON FİŞİ ---");
                    file.WriteLine("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    file.WriteLine("Masa No: " + siparis.MasaNo);
                    file.WriteLine("----------------------------------");
                    file.WriteLine(string.Format("{0,-18} {1,5} {2,8}", "Ürün", "Adet", "Tutar"));
                    file.WriteLine("----------------------------------");

                    foreach (var detay in siparis.siparisDetaylar)
                    {
                        file.WriteLine(string.Format("{0,-18} {1,5} {2,8}", detay.UrunAd, detay.Adet, detay.TutarTL));
                    }

                    file.WriteLine("----------------------------------");
                    file.WriteLine("Toplam: " + siparis.ToplamTutarTL);
                    file.WriteLine("----------------------------------");
                    file.WriteLine("Afiyet Olsun!");
                }

                var pi = new ProcessStartInfo("yazdir.txt")
                {
                    UseShellExecute = true,
                    Verb = "print"
                };
                System.Diagnostics.Process.Start(pi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Adisyon dosyası (yazdir.txt) oluşturuldu, ancak yazıcıya gönderilemedi: " + ex.Message, "Yazdırma Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvSiparisDetaylar.SelectedRows.Count > 0)
            {
                List<SiparisDetay> silinecekler = new List<SiparisDetay>();
                foreach (DataGridViewRow row in dgvSiparisDetaylar.SelectedRows)
                {
                    if (row.DataBoundItem is SiparisDetay sd)
                    {
                        silinecekler.Add(sd);
                    }
                }

                foreach (var sd in silinecekler)
                {
                    blSiparisDetaylar.Remove(sd);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
