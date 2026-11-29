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
        private static readonly Random _rastgele = new Random();

        public BoruCifti(PictureBox ustBoru, PictureBox altBoru, int baslangicX = 800, int boslukMiktari = 150)
        {
            UstBoru = ustBoru;
            AltBoru = altBoru;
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

            int ustBoruAltSiniri = _rastgele.Next(80, 260);
            UstBoru.Top = ustBoruAltSiniri - UstBoru.Height;
            AltBoru.Top = ustBoruAltSiniri + _boslukMiktari;
        }
    }
}
