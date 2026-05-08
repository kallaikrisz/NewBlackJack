using System.Collections.Generic;
using System.Linq;

namespace Osztaly.Modell
{
    public class Jatekos
    {
        public string Nev { get; set; }
        public int Egyenleg { get; set; }
        public int Tet { get; private set; }
        public int Pontszam { get; private set; }
        public bool KorbenKesz { get; private set; }
        public bool KiAkarSzallni { get; private set; }
        public List<Kartya> Kartyak { get; private set; } = new List<Kartya>();

        public void UjKorInditasa(int tet)
        {

        }

        public void LapHuzasa(Kartya kartya)
        {

        }

        public void Megall()
        {

        }

        private void PontszamSzamitas()
        {

        }

        public void Kiszallas()
        {

        }
    }
}