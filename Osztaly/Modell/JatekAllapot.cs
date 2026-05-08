using System.Collections.Generic;

namespace Osztaly.Modell
{
    public class JatekAllapot
    {
        public List<Jatekos> Jatekosok { get; private set; } = new List<Jatekos>();

        public Oszto Oszto { get; private set; } = new Oszto();

        public int AktualisJatekosIndex { get; set; }

        public int AktualisKor { get; set; }

        public Fazis AktualisFazis { get; set; }    

        public Jatekos AktualisJatekos
        {
            get{return Jatekosok[AktualisJatekosIndex];}
        }
    }
}