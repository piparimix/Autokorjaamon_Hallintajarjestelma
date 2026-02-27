using System;
using System.Collections.Generic;
using System.Text;

namespace Autokorjaamon_Hallintajärjestelmä
{
    internal class Luokat
    {
    }

    public class Työntekijä
    {
        public int Työntekijä_Id { get; set; }
        public string Etunimi { get; set; }
        public string Sukunimi { get; set; }
        public string Puhelin { get; set; }
        public string Sähköposti { get; set; }
    }
    public class Ajoneuvo
    {
        public Asiakas Asiakas { get; set; }
        public int Ajoneuvo_Id { get; set; }
        public string Merkki { get; set; }
        public string Malli { get; set; }
        public string Vari { get; set; }
        public string Rekisterinumero { get; set; }
        public int Vuosi { get; set; }
    }

    public class Asiakas
    {
        public int Asiakas_Id { get; set; }
        public string Etunimi { get; set; }
        public string Sukunimi { get; set; }
        public string Puhelin { get; set; }
        public string Sähköposti { get; set; }
        public List<Ajoneuvo> Ajoneuvot { get; set; }
    }

    public class Työmääräysrivi
    {
        public int Työmääräysrivi_Id { get; set; }
        public int Määrä { get; set; }
        public string Työtehtävä { get; set; }
        public decimal Hinta { get; set; }
        public Varaosa_palvelu VaraosaPalvelu { get; set; }
    }

    public class Työmääräys
    {
        public int Työmääräys_Id { get; set; }
        public string Lisätiedot { get; set; }
        public Ajoneuvo Ajoneuvo { get; set; }
        public Asiakas Asiakas { get; set; }
        public DateTime Työmääräyspvm { get; set; }
        public List<Työmääräysrivi> Työmääräysrivit { get; set; }
        public bool OnkoValmis { get; set; }
    }

    public class Varaosa_palvelu
    {
        public int Varaosa_Id { get; set; }
        public string VaraosanNimi { get; set; }
        public decimal Hinta { get; set; }
    }
}
