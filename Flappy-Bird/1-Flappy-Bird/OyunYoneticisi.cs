using System;
using System.Collections.Generic;
using System.Text;

namespace _1_Flappy_Bird
{

    public enum OyunDurumu
    {
        Hazir,
        Oynaniyor,
        OyunBitti
    }
    internal class OyunYoneticisi
    {
        public Kus Oyuncu { get; private set; }
        public List<BoruCifti> Borular {  get; private set; }
        public Control Zemin { get; private set; }

        public int Skor {  get; private set; }
        public int EnYuksekSkor {  get; private set; }
        public int BoruHizi { get; private set; }
        public int Seviye {  get; private set; }
        public OyunDurumu MevcutDurum { get; private set; }

        private readonly string _rekorDosyasi = "en_yuksek_skor.txt";

        public OyunYoneticisi(Kus oyuncu, List<BoruCifti> borular, Control zemin)
        {
            Oyuncu = oyuncu;
            Borular = borular;
            Zemin = zemin;
            EnYuksekSkoruYukle();
            OyunuSifirla();
        }

        public void OyunuSifirla()
        {
            Skor = 0;
            Seviye = 1;
            BoruHizi = 8;
            MevcutDurum = OyunDurumu.Hazir;
            Oyuncu.Sifirla();

            for(int i = 0; i< Borular.Count; i++)
            {
                Borular[i].KonumuSifirla(650 + (i * 420));
            }
        }

        public void OyunuBaslat()
        {
            if(MevcutDurum == OyunDurumu.Hazir)
            {
                MevcutDurum = OyunDurumu.Oynaniyor;
            }
        }

        public void Guncelle()
        {
            if (MevcutDurum != OyunDurumu.Oynaniyor) return;

            Oyuncu.YerCekimiUygula();

            foreach(var boru in Borular)
            {
                boru.HareketEt(BoruHizi);

                if(!boru.PuanAlindiMi && boru.AltBoru.Right < Oyuncu.Gorsel.Left)
                {
                    boru.PuanAlindiMi = true;
                    Skor++;
                    ZorluguGuncelle();
                }

                if(Oyuncu.CarpismaVarMi(boru.UstBoru) || Oyuncu.CarpismaVarMi(boru.AltBoru))
                {
                    OyunuBitir();
                    return;
                }
            }

            if (Oyuncu.CarpismaVarMi(Zemin) || Oyuncu.Gorsel.Top < -20) OyunuBitir();
        }
        
        private void ZorluguGuncelle()
        {
            Seviye = (Skor / 5) + 1;
            BoruHizi = 8 + (Seviye - 1) * 2;
        }

        private void OyunuBitir()
        {
            MevcutDurum = OyunDurumu.OyunBitti;
            if(Skor > EnYuksekSkor)
            {
                EnYuksekSkor = Skor;
                EnYuksekSkoruKaydet();
            }
        }

        private void EnYuksekSkoruYukle()
        {
            try
            {
                if (File.Exists(_rekorDosyasi))
                {
                    string icerik = File.ReadAllText(_rekorDosyasi);
                    int.TryParse(icerik, out int kayitliSkor);
                    EnYuksekSkor = kayitliSkor;
                }
            }
            catch
            {
                EnYuksekSkor = 0;
            }
        }

        private void EnYuksekSkoruKaydet()
        {
            try
            {
                File.WriteAllText(_rekorDosyasi, EnYuksekSkor.ToString());
            }
            catch
            {
                //Dosyaya erişemesse program kapanmasın diye burayı yazdık
            }
        }
    }

}
