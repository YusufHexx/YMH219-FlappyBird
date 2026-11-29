using System;
using System.Collections.Generic;
using System.Text;

namespace _1_Flappy_Bird
{
    internal class Kus
    {
        public PictureBox Gorsel { get; private set; }
        public int YerCekimi { get; set; } = 12;
        public int ZiplamaGucu { get; set; } = -14;
        private readonly Point _baslangicKonumu;
        private readonly Image _normalGorsel;
        private readonly Image _kanatAcikGorsel;

        public Kus(PictureBox kusKontrolu, Image normalGorsel, Image kanatAcikGorsel)
        {
            Gorsel = kusKontrolu;
            _baslangicKonumu = kusKontrolu.Location;
            _normalGorsel = normalGorsel;
            _kanatAcikGorsel = kanatAcikGorsel;

            Gorsel.Image = _normalGorsel;
        }

        public void YerCekimiUygula()
        {
            Gorsel.Top += YerCekimi;
        }

        public void Zipla()
        {
            YerCekimi = ZiplamaGucu;
            Gorsel.Image = _kanatAcikGorsel;
        }

        public void ZiplamayiBirak(int varsayilanYerCekimi = 12)
        {
            YerCekimi = varsayilanYerCekimi;
            Gorsel.Image = _normalGorsel;
        }

        public void Sifirla()
        {
            Gorsel.Location = _baslangicKonumu;
            Gorsel.Image = _normalGorsel;
            YerCekimi = 12;
        }

        public bool CarpismaVarMi(Control engel)
        {
            return Gorsel.Bounds.IntersectsWith(engel.Bounds);
        }
    }
}
