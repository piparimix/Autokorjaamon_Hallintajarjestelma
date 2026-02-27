using System;
using System.Collections.Generic;
using System.Text;

namespace Autokorjaamon_Hallintajärjestelmä
{
    internal class Luokat
    {
    }

    public class Huoltaja
    {
        public string Etunimi { get; set; }
        public string Sukunimi { get; set; }
        public string Puhelin { get; set; }
        public string Sähköposti { get; set; }


    }
    public class Ajoneuvo
    {
        public string Merkki { get; set; }
        public string Malli { get; set; }
        public string Vari { get; set; }
        public string Rekisterinumero { get; set; }
        public int Vuosi { get; set; }
    }

    public class Asiakas
    {
        public string Etunimi { get; set; }
        public string Sukunimi { get; set; }
        public string Puhelin { get; set; }
        public string Sähköposti { get; set; }
    }

    public class Huolto
    {
        public Ajoneuvo Ajoneuvo { get; set; }
        public Asiakas Asiakas { get; set; }
        public DateTime Huoltopvm { get; set; }
        public string Huoltokohde { get; set; }
        private decimal _hinta { get; set; }
        public decimal Hinta
        {
            get { return _hinta; }
            set { _hinta = value; }
        }

        private decimal _alv { get; set; }
        public decimal Alv
        {
            get { return Hinta * 0.24m; }
        }
    }
}
