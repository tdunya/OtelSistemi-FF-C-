using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OtelSistemi
{
    public partial class Form1 : Form
    {
        public class Otaq
        {
            public int ID { get; set; }
            public int Nomre { get; set; }
            public int Mertebe { get; set; }
            public decimal Qiymet { get; set; }
            public string Status { get; set; }
            public int Sahesi { get; set; }
        }

        public class Gonaq
        {
            public int ID { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string Email { get; set; }
            public string Telefon { get; set; }
            public string Pasport { get; set; }
            public DateTime GeliseTarixi { get; set; }
            public DateTime GedisheTarixi { get; set; }
            public int OtaqID { get; set; }

            public override string ToString() => $"{Ad} {Soyad}";
        }

        List<Otaq> otaqlar = new List<Otaq>();
        List<Gonaq> qonaqlar = new List<Gonaq>();
        Otaq? secilenOtaq = null;
        int gonaqSayisi = 0;

        
        ComboBox comboBoxMertebe;
        ListBox listBoxOtaqlar;
        Label labelOtaqMelumat;
        TextBox textBoxAd, textBoxSoyad, textBoxEmail, textBoxTelefon, textBoxPasport;
        DateTimePicker dateTimePickerGelish, dateTimePickerGedish;
        Button buttonSifarisEt;

        public Form1()
        {
            this.Text = "Otel Qeydiyyat Sistemi";
            this.ClientSize = new Size(700, 400);

            
            comboBoxMertebe = new ComboBox() { Location = new Point(20, 20), Width = 150 };
            comboBoxMertebe.SelectedIndexChanged += comboBoxMertebe_SelectedIndexChanged;

            
            listBoxOtaqlar = new ListBox() { Location = new Point(20, 60), Size = new Size(300, 150) };
            listBoxOtaqlar.SelectedIndexChanged += listBoxOtaqlar_SelectedIndexChanged;

            
            labelOtaqMelumat = new Label() { Location = new Point(20, 220), Size = new Size(300, 150), BackColor = SystemColors.Control, BorderStyle = BorderStyle.FixedSingle };

            
            textBoxAd = new TextBox() { Location = new Point(350, 40), Width = 200, PlaceholderText = "Ad" };
            textBoxSoyad = new TextBox() { Location = new Point(350, 70), Width = 200, PlaceholderText = "Soyad" };
            textBoxEmail = new TextBox() { Location = new Point(350, 100), Width = 200, PlaceholderText = "Email" };
            textBoxTelefon = new TextBox() { Location = new Point(350, 130), Width = 200, PlaceholderText = "Telefon" };
            textBoxPasport = new TextBox() { Location = new Point(350, 160), Width = 200, PlaceholderText = "Pasport" };

            
            dateTimePickerGelish = new DateTimePicker() { Location = new Point(350, 190) };
            dateTimePickerGedish = new DateTimePicker() { Location = new Point(350, 220) };

            
            buttonSifarisEt = new Button() { Location = new Point(350, 260), Text = "Sifariş Et", Width = 200 };
            buttonSifarisEt.Click += buttonSifarisEt_Click;

            this.Controls.AddRange(new Control[]
            {
                comboBoxMertebe, listBoxOtaqlar, labelOtaqMelumat,
                textBoxAd, textBoxSoyad, textBoxEmail, textBoxTelefon, textBoxPasport,
                dateTimePickerGelish, dateTimePickerGedish,
                buttonSifarisEt
            });

            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OtaqlariYarat();
            MertebelerinComboBosalt();
        }

        private void OtaqlariYarat()
        {
            int id = 1;
            for (int mertebe = 1; mertebe <= 5; mertebe++)
            {
                for (int otaq = 1; otaq <= 10; otaq++)
                {
                    otaqlar.Add(new Otaq
                    {
                        ID = id,
                        Nomre = (mertebe * 100) + otaq,
                        Mertebe = mertebe,
                        Qiymet = 50 + (mertebe * 10),
                        Status = "Boş",
                        Sahesi = 70
                    });
                    id++;
                }
            }
        }

        private void MertebelerinComboBosalt()
        {
            comboBoxMertebe.Items.Add("- Mərtəbə Seçin -");
            for (int i = 1; i <= 5; i++)
            {
                comboBoxMertebe.Items.Add(i);
            }
            comboBoxMertebe.SelectedIndex = 0;
        }

        private void comboBoxMertebe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxMertebe.SelectedIndex > 0)
            {
                int mertebe = int.Parse(comboBoxMertebe.SelectedItem.ToString()!);
                OtaqlariListboxaYukle(mertebe);
            }
            else
            {
                listBoxOtaqlar.Items.Clear();
            }
        }

        private void OtaqlariListboxaYukle(int mertebe)
        {
            listBoxOtaqlar.Items.Clear();
            var filtreliOtaqlar = otaqlar.Where(o => o.Mertebe == mertebe).ToList();

            foreach (var otaq in filtreliOtaqlar)
            {
                string melumat = $"Otaq #{otaq.Nomre} | Qiymət: {otaq.Qiymet}₼ | {otaq.Status}";
                listBoxOtaqlar.Items.Add(melumat);
            }
        }

        private void listBoxOtaqlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxOtaqlar.SelectedIndex < 0 || comboBoxMertebe.SelectedIndex == 0) return;

            int mertebe = int.Parse(comboBoxMertebe.SelectedItem.ToString()!);
            var filtreliOtaqlar = otaqlar.Where(o => o.Mertebe == mertebe).ToList();
            secilenOtaq = filtreliOtaqlar[listBoxOtaqlar.SelectedIndex];

            labelOtaqMelumat.Text =
                $"Otaq #{secilenOtaq.Nomre}\nMərtəbə: {secilenOtaq.Mertebe}\n" +
                $"Sahə: {secilenOtaq.Sahesi} m²\nStatus: {secilenOtaq.Status}\nQiymət: {secilenOtaq.Qiymet}₼";

            labelOtaqMelumat.BackColor = secilenOtaq.Status == "Boş" ? Color.LightGreen : Color.LightCoral;
            buttonSifarisEt.Enabled = secilenOtaq.Status == "Boş";
        }

        private void buttonSifarisEt_Click(object sender, EventArgs e)
        {
            if (secilenOtaq == null) { MessageBox.Show("Otaq seçin!", "Xəta"); return; }
            if (secilenOtaq.Status == "Dolu") { MessageBox.Show("Bu otaq doludur!", "Xəta"); return; }

            if (string.IsNullOrWhiteSpace(textBoxAd.Text) ||
                string.IsNullOrWhiteSpace(textBoxSoyad.Text) ||
                string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                string.IsNullOrWhiteSpace(textBoxTelefon.Text) ||
                string.IsNullOrWhiteSpace(textBoxPasport.Text))
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəta");
                return;
            }

            if (dateTimePickerGedish.Value <= dateTimePickerGelish.Value)
            {
                MessageBox.Show("Gediş tarixi gəliş tarixindən sonra olmalıdır!", "Xəta");
                return;
            }

            gonaqSayisi++;
            Gonaq yeniGonaq = new Gonaq
            {
                ID = gonaqSayisi,
                Ad = textBoxAd.Text,
                Soyad = textBoxSoyad.Text,
                Email = textBoxEmail.Text,
                Telefon = textBoxTelefon.Text,
                Pasport = textBoxPasport.Text,
                GeliseTarixi = dateTimePickerGelish.Value,
                GedisheTarixi = dateTimePickerGedish.Value,
                OtaqID = secilenOtaq.ID
            };
            qonaqlar.Add(yeniGonaq);

            secilenOtaq.Status = "Dolu";
            OtaqlariListboxaYukle(secilenOtaq.Mertebe);
            TumunuTemizle();

            
            int gunSayisi = (yeniGonaq.GedisheTarixi - yeniGonaq.GeliseTarixi).Days;
            decimal toplam = secilenOtaq.Qiymet * gunSayisi;
            string melumat =
                $"=== SİFARİŞ TƏSDİQ ===\n\n" +
                $"QONAQ:\nAd: {yeniGonaq.Ad}\nSoyad: {yeniGonaq.Soyad}\nEmail: {yeniGonaq.Email}\nTelefon: {yeniGonaq.Telefon}\n\n" +
                $"OTAQ:\nNomrə: #{secilenOtaq.Nomre}\nMərtəbə: {secilenOtaq.Mertebe}\n\n" +
                $"ÖDƏNİŞ:\nGəliş: {yeniGonaq.GeliseTarixi:dd.MM.yyyy}\nGediş: {yeniGonaq.GedisheTarixi:dd.MM.yyyy}\n" +
                $"Gün Sayısı: {gunSayisi}\nGünlük: {secilenOtaq.Qiymet}₼\nTOPLAM: {toplam}₼";

            MessageBox.Show(melumat, "ÖDƏNİŞ");
        }

        private void TumunuTemizle()
        {
            textBoxAd.Clear(); textBoxSoyad.Clear(); textBoxEmail.Clear(); textBoxTelefon.Clear(); textBoxPasport.Clear();
            dateTimePickerGelish.Value = DateTime.Today;
            dateTimePickerGedish.Value = DateTime.Today.AddDays(1);
            labelOtaqMelumat.Text = "Otaq Seçin";
            labelOtaqMelumat.BackColor = SystemColors.Control;
            secilenOtaq = null;
            listBoxOtaqlar.SelectedIndex = -1;
            comboBoxMertebe.SelectedIndex = 0;
        }
    }
}
