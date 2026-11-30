using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace _1_Flappy_Bird
{
    public partial class Form1 : Form
    {
        private OyunYoneticisi _oyunYoneticisi;
        public Form1()
        {
            InitializeComponent();
            OyunuKur();

            ground.BringToFront();
            scoreText.BringToFront();
            highScoreText.BringToFront();
            gameOverText.BringToFront();
            restartText.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gameTimer.Interval = 20;
            gameTimer.Start();
        }

        private void OyunuKur()
        {
            // Zeminin her zaman boruların önünde görünmesini sağlar
            

            var kus = new Kus(flappyBird, Properties.Resources.bird, Properties.Resources.bird2);

            // boslukMiktari: 210 yaparak kuşun geçiş aralığını rahatlattık
            var borular = new List<BoruCifti>
            {
                new BoruCifti(pipeTop, pipeBottom, ground.Top, baslangicX: 800, boslukMiktari: 210)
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
            int formGenislik = this.ClientSize.Width;
            int formYukseklik = this.ClientSize.Height;

            if (_oyunYoneticisi.MevcutDurum == OyunDurumu.Hazir)
            {
                scoreText.Text = "Başlamak için SPACE";
                highScoreText.Text = $"En Yüksek Skor: {_oyunYoneticisi.EnYuksekSkor}";

                gameOverText.Visible = false;
                restartText.Visible = false;
            }
            else if (_oyunYoneticisi.MevcutDurum == OyunDurumu.Oynaniyor)
            {
                scoreText.Text = $"Skor: {_oyunYoneticisi.Skor}";
                highScoreText.Text = $"En Yüksek Skor: {_oyunYoneticisi.EnYuksekSkor}  |  Seviye: {_oyunYoneticisi.Seviye}";

                gameOverText.Visible = false;
                restartText.Visible = false;
            }
            else if (_oyunYoneticisi.MevcutDurum == OyunDurumu.OyunBitti)
            {
                
                scoreText.Text = $"Skor: {_oyunYoneticisi.Skor}";                
                highScoreText.Text = $"En Yüksek Skor: {_oyunYoneticisi.EnYuksekSkor}";

                gameOverText.Text = "OYUN BİTTİ!";
                gameOverText.Visible = true;

                restartText.Text = "Yeniden Başlatmak İçin [R] Tuşuna Basın";
                restartText.Visible = true;
            }

            
            scoreText.Location = new Point((formGenislik - scoreText.Width) / 2, 15);
            highScoreText.Location = new Point((formGenislik - highScoreText.Width) / 2, scoreText.Bottom + 4);

            
            if (gameOverText.Visible)
            {
                int ortaY = (formYukseklik / 2) - 45;
                gameOverText.Location = new Point((formGenislik - gameOverText.Width) / 2, ortaY);
                restartText.Location = new Point((formGenislik - restartText.Width) / 2, gameOverText.Bottom + 8);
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
