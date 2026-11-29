using System;
using System.Collections.Generic;
using System.Text;

namespace _1_Flappy_Bird
{
    internal class BoruCifti
    {
        public PictureBox UstBoru { get; private set; }
        public PictureBox AltBoru { get; private set; }
        public bool PuanAlindiMi { get; set; }

        private readonly int _baslangicX;
        private readonly int _boslukMiktari;
        private readonly int _zeminUstSiniri;
        private static readonly Random _rastgele = new Random();

        public BoruCifti(PictureBox ustBoru, PictureBox altBoru, int zeminUstSiniri, int baslangicX = 800, int boslukMiktari = 210)
        {
            UstBoru = ustBoru;
            AltBoru = altBoru;
            _zeminUstSiniri = zeminUstSiniri;
            _baslangicX = baslangicX;
            _boslukMiktari = boslukMiktari;
        }

        public void HareketEt(int hiz)
        {
            UstBoru.Left -= hiz;
            AltBoru.Left -= hiz;

            if(AltBoru.Right < 0)
            {
                KonumuSifirla(_baslangicX);
            }
        }

        public void KonumuSifirla(int xKonumu)
        {
            UstBoru.Left = xKonumu;
            AltBoru.Left = xKonumu;
            PuanAlindiMi = false;

            int minimumUstSinir = 50;
            int maksimumUstSinir = Math.Max(minimumUstSinir + 20, _zeminUstSiniri - _boslukMiktari - 50);

            int boslukBaslangicY = _rastgele.Next(minimumUstSinir, maksimumUstSinir);

            // Üst boru her zaman en tepeden (0) başlar ve boşluğa kadar uzanır
            UstBoru.Top = 0;
            UstBoru.Height = boslukBaslangicY;

            // Alt boru boşluğun bittiği yerden başlar ve zeminin içine kadar uzanır
            AltBoru.Top = boslukBaslangicY + _boslukMiktari;
            AltBoru.Height = (_zeminUstSiniri - AltBoru.Top) + 20;
        }
    }
}
