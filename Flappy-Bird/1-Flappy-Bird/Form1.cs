namespace _1_Flappy_Bird
{
    public partial class Form1 : Form
    {
        private OyunYoneticisi _oyunYoneticisi;
        public Form1()
        {
            InitializeComponent();
            OyunuKur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gameTimer.Interval = 20;
            gameTimer.Start();
        }

        private void OyunuKur()
        {
            // Zeminin her zaman boruların önünde görünmesini sağlar
            ground.BringToFront();
            scoreText.BringToFront();

            var kus = new Kus(flappyBird, Properties.Resources.bird, Properties.Resources.bird2
            );

            // boslukMiktari: 210 yaparak kuşun geçiş aralığını rahatlattık
            var borular = new List<BoruCifti>
            {
                new BoruCifti(pipeTop, pipeBottom, ground.Top, baslangicX: 800, boslukMiktari: 210)
                // Tasarımda 2. boru çifti varsa aşağıdaki satırı aktif et:
                // , new BoruCifti(pipeTop2, pipeBottom2, ground.Top, baslangicX: 800, boslukMiktari: 210)
            };

            _oyunYoneticisi = new OyunYoneticisi(kus, borular, ground);
            ArayuzuGuncelle();
        }
        private void gameTimerEvent(object sender, EventArgs e)
        {
            _oyunYoneticisi.Guncelle();
            ArayuzuGuncelle();
                
        }

        private void ArayuzuGuncelle()
        {
            if(_oyunYoneticisi.MevcutDurum == OyunDurumu.Hazir)
            {
                scoreText.Text = $"Başlamak için SPACE | En Yüksek: {_oyunYoneticisi.EnYuksekSkor}";
            }
            else if (_oyunYoneticisi.MevcutDurum == OyunDurumu.Oynaniyor)
            {
                scoreText.Text = $"Skor:  {_oyunYoneticisi.Skor} | Seviye: {_oyunYoneticisi.Seviye} | Rekor: {_oyunYoneticisi.EnYuksekSkor}";
            }
            else if (_oyunYoneticisi.MevcutDurum == OyunDurumu.OyunBitti)
            {
                scoreText.Text = $"OYUN BİTTİ! Skor: {_oyunYoneticisi.Skor} (Rekor: {_oyunYoneticisi.EnYuksekSkor}) - Yeniden Başlat: [R]";
            }

        }

        //Space tuşu bırakılırsa
        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
               if(_oyunYoneticisi.MevcutDurum == OyunDurumu.Hazir)
                {
                    _oyunYoneticisi.OyunuBaslat();
                }

               if(_oyunYoneticisi.MevcutDurum == OyunDurumu.Oynaniyor)
                {
                    _oyunYoneticisi.Oyuncu.Zipla();
                }
            }

            else if (e.KeyCode == Keys.R && _oyunYoneticisi.MevcutDurum == OyunDurumu.OyunBitti)
            {
                _oyunYoneticisi.OyunuSifirla();
                ArayuzuGuncelle();
            }
        }
        //Space tuşuna basılırsa
        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && _oyunYoneticisi.MevcutDurum == OyunDurumu.Oynaniyor)
            {
                _oyunYoneticisi.Oyuncu.ZiplamayiBirak(12);
            }
        }

        private void endGame()
        {
            gameTimer.Stop();
            scoreText.Text += " Oyun Bitti!";
        }
    }
}
