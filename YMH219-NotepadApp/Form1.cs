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
        private Not? _aktifNot;

        private ListBox lstNotlar = null!;
        private TextBox txtBaslik = null!;
        private RichTextBox rtbIcerik = null!;
        private Button btnYeni = null!;
        private Button btnKaydet = null!;
        private Button btnSil = null!;
        private Button btnTxtAktar = null!;
        private Label lblTarih = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Not Defteri - YMH 219";
            this.Size = new Size(820, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            lstNotlar = new ListBox
            {
                Location = new Point(15, 15),
                Size = new Size(240, 445)
            };
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            txtBaslik = new TextBox
            {
                Location = new Point(275, 15),
                Size = new Size(510, 28),
                PlaceholderText = "Not başlığı girin..."
            };

            rtbIcerik = new RichTextBox
            {
                Location = new Point(275, 52),
                Size = new Size(510, 325)
            };

            lblTarih = new Label
            {
                Location = new Point(275, 385),
                Size = new Size(510, 22),
                Text = "Yeni Not"
            };

            btnYeni = new Button
            {
                Location = new Point(275, 415),
                Size = new Size(115, 35),
                Text = "Yeni Not"
            };
            btnYeni.Click += btnYeni_Click;

            btnKaydet = new Button
            {
                Location = new Point(400, 415),
                Size = new Size(115, 35),
                Text = "Kaydet"
            };
            btnKaydet.Click += btnKaydet_Click;

            btnSil = new Button
            {
                Location = new Point(525, 415),
                Size = new Size(115, 35),
                Text = "Sil"
            };
            btnSil.Click += btnSil_Click;

            btnTxtAktar = new Button
            {
                Location = new Point(650, 415),
                Size = new Size(135, 35),
                Text = ".txt Dışa Aktar"
            };
            btnTxtAktar.Click += btnTxtAktar_Click;

            this.Controls.AddRange(new Control[]
            {
                lstNotlar, txtBaslik, rtbIcerik, lblTarih,
                btnYeni, btnKaydet, btnSil, btnTxtAktar
            });

            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            _notlar = _depo.Yukle(out string? uyari);
            if (!string.IsNullOrEmpty(uyari))
            {
                MessageBox.Show(uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            lstNotlar.DataSource = null;
            lstNotlar.DataSource = _notlar;
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            _aktifNot = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarih.Text = "Yeni Not";
            txtBaslik.Focus();
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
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
                var yeniNot = new Not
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

            if (_depo.Kaydet(_notlar, out string? hata))
            {
                ListeyiYenile();
                lblTarih.Text = $"Oluşturma: {_aktifNot.OlusturulmaTarihi:g} | Düzenleme: {_aktifNot.DuzenlenmeTarihi:g}";
                MessageBox.Show("Not kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secili)
            {
                _aktifNot = secili;
                txtBaslik.Text = secili.Baslik;
                rtbIcerik.Text = secili.Icerik;
                lblTarih.Text = $"Oluşturma: {secili.OlusturulmaTarihi:g} | Düzenleme: {secili.DuzenlenmeTarihi:g}";
            }
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _notlar.Remove(_aktifNot);
            _depo.Kaydet(_notlar, out _);
            btnYeni_Click(sender, e);
            ListeyiYenile();
        }

        private void btnTxtAktar_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null)
            {
                MessageBox.Show("Dışa aktarmak için bir not seçin veya kaydedin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"{_aktifNot.Baslik}.txt"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                if (_depo.TxtDisaAktar(_aktifNot, dialog.FileName, out string? hata))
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