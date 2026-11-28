using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposu _depo = new NotDeposu();
        private List<Not> _notlar = new List<Not>();
        private Not _aktifNot;

        private Panel pnlUstBar;
        private Label lblBaslikUst;
        private Label lblAramaEtiket;
        private TextBox txtArama;
        private ListBox lstNotlar;
        private Label lblNotBaslikEtiket;
        private TextBox txtBaslik;
        private Label lblIcerikEtiket;
        private RichTextBox rtbIcerik;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnTxtAktar;
        private Label lblTarih;

        private readonly Color ArkaPlanKremSari = Color.FromArgb(255, 251, 232);
        private readonly Color UstBarAltinSari = Color.FromArgb(255, 214, 51);
        private readonly Color KoyuYaziRengi = Color.FromArgb(46, 39, 12);
        private readonly Color GirdiArkaPlan = Color.FromArgb(255, 255, 248);
        private readonly Color KenarlikSari = Color.FromArgb(235, 190, 25);
        private readonly Color ListeSeciliSari = Color.FromArgb(255, 229, 120);
        private readonly Color ButonSari = Color.FromArgb(255, 204, 29);
        private readonly Color ButonVurguSari = Color.FromArgb(245, 178, 0);
        private readonly Color ButonSilKirmiziSari = Color.FromArgb(255, 224, 130);

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Not Defteri - YMH 219";
            this.Size = new Size(880, 560);
            this.MinimumSize = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ArkaPlanKremSari;
            this.ForeColor = KoyuYaziRengi;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            pnlUstBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(880, 46),
                BackColor = UstBarAltinSari,
                Dock = DockStyle.Top
            };

            lblBaslikUst = new Label
            {
                Location = new Point(16, 11),
                Size = new Size(420, 24),
                Text = "Sarı Not Defteri • YMH 219",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = KoyuYaziRengi,
                BackColor = Color.Transparent
            };
            pnlUstBar.Controls.Add(lblBaslikUst);

            lblAramaEtiket = new Label
            {
                Location = new Point(16, 58),
                Size = new Size(250, 20),
                Text = "Başlık veya İçerikte Ara:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = KoyuYaziRengi
            };

            txtArama = new TextBox
            {
                Location = new Point(16, 80),
                Size = new Size(250, 28),
                BackColor = GirdiArkaPlan,
                ForeColor = KoyuYaziRengi,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtArama.TextChanged += txtArama_TextChanged;

            lstNotlar = new ListBox
            {
                Location = new Point(16, 116),
                Size = new Size(250, 382),
                BackColor = GirdiArkaPlan,
                ForeColor = KoyuYaziRengi,
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 24
            };
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            lblNotBaslikEtiket = new Label
            {
                Location = new Point(286, 58),
                Size = new Size(560, 20),
                Text = "Not Başlığı",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = KoyuYaziRengi
            };

            txtBaslik = new TextBox
            {
                Location = new Point(286, 80),
                Size = new Size(560, 30),
                BackColor = GirdiArkaPlan,
                ForeColor = KoyuYaziRengi,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblIcerikEtiket = new Label
            {
                Location = new Point(286, 118),
                Size = new Size(560, 20),
                Text = "Not İçeriği",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = KoyuYaziRengi
            };

            rtbIcerik = new RichTextBox
            {
                Location = new Point(286, 140),
                Size = new Size(560, 275),
                BackColor = GirdiArkaPlan,
                ForeColor = KoyuYaziRengi,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTarih = new Label
            {
                Location = new Point(286, 422),
                Size = new Size(560, 24),
                Text = "Durum: Yeni Not",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(110, 88, 12)
            };

            btnYeni = ButonOlustur("Yeni Not", new Point(286, 456), new Size(125, 42), ButonSari);
            btnYeni.Click += btnYeni_Click;

            btnKaydet = ButonOlustur("Kaydet", new Point(421, 456), new Size(125, 42), ButonVurguSari);
            btnKaydet.Click += btnKaydet_Click;

            btnSil = ButonOlustur("Sil", new Point(556, 456), new Size(125, 42), ButonSilKirmiziSari);
            btnSil.Click += btnSil_Click;

            btnTxtAktar = ButonOlustur(".txt Dışa Aktar", new Point(691, 456), new Size(155, 42), ButonSari);
            btnTxtAktar.Click += btnTxtAktar_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlUstBar,
                lblAramaEtiket, txtArama, lstNotlar,
                lblNotBaslikEtiket, txtBaslik,
                lblIcerikEtiket, rtbIcerik,
                lblTarih,
                btnYeni, btnKaydet, btnSil, btnTxtAktar
            });

            this.Load += Form1_Load;
        }

        private Button ButonOlustur(string metin, Point konum, Size boyut, Color arkaPlan)
        {
            return new Button
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                BackColor = arkaPlan,
                ForeColor = KoyuYaziRengi,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                FlatAppearance =
                {
                    BorderColor = KenarlikSari,
                    BorderSize = 1,
                    MouseOverBackColor = ListeSeciliSari
                }
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string uyari;
            _notlar = _depo.Yukle(out uyari);
            if (!string.IsNullOrEmpty(uyari))
            {
                MessageBox.Show(uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            string filtre = txtArama != null ? txtArama.Text.Trim() : string.Empty;

            List<Not> gosterilecekNotlar = string.IsNullOrWhiteSpace(filtre)
                ? _notlar
                : _notlar.FindAll(n =>
                    (n.Baslik != null && n.Baslik.IndexOf(filtre, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (n.Icerik != null && n.Icerik.IndexOf(filtre, StringComparison.OrdinalIgnoreCase) >= 0));

            lstNotlar.DataSource = null;
            lstNotlar.DataSource = gosterilecekNotlar;
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            _aktifNot = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarih.Text = "Durum: Yeni Not";
            txtBaslik.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show("Lütfen bir not başlığı girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime simdi = DateTime.Now;

            if (_aktifNot == null)
            {
                Not yeniNot = new Not
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    OlusturulmaTarihi = simdi,
                    DuzenlenmeTarihi = simdi
                };
                _notlar.Add(yeniNot);
                _aktifNot = yeniNot;
            }
            else
            {
                _aktifNot.Baslik = baslik;
                _aktifNot.Icerik = icerik;
                _aktifNot.DuzenlenmeTarihi = simdi;
            }

            string hata;
            if (_depo.Kaydet(_notlar, out hata))
            {
                ListeyiYenile();
                lblTarih.Text = string.Format("Oluşturma: {0:g}  |  Düzenleme: {1:g}", _aktifNot.OlusturulmaTarihi, _aktifNot.DuzenlenmeTarihi);
                MessageBox.Show("Not kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Not secili = lstNotlar.SelectedItem as Not;
            if (secili != null)
            {
                _aktifNot = secili;
                txtBaslik.Text = secili.Baslik;
                rtbIcerik.Text = secili.Icerik;
                lblTarih.Text = string.Format("Oluşturma: {0:g}  |  Düzenleme: {1:g}", secili.OlusturulmaTarihi, secili.DuzenlenmeTarihi);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_aktifNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _notlar.Remove(_aktifNot);
            string silmeHatasi;
            _depo.Kaydet(_notlar, out silmeHatasi);
            btnYeni_Click(sender, e);
            ListeyiYenile();
        }

        private void btnTxtAktar_Click(object sender, EventArgs e)
        {
            if (_aktifNot == null)
            {
                MessageBox.Show("Dışa aktarmak için bir not seçin veya kaydedin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = string.Format("{0}.txt", _aktifNot.Baslik);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string hata;
                    if (_depo.TxtDisaAktar(_aktifNot, dialog.FileName, out hata))
                    {
                        MessageBox.Show("Not .txt dosyası olarak dışa aktarıldı.", "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}