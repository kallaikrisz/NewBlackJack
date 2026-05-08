namespace Osztaly.Modell
{
    public class Kartya
    {
        public string Nev { get; }
        public int Alapertek { get; }

        public Kartya(string nev, int alapertek)
        {
            Nev = nev;
            Alapertek = alapertek;
        }

        public string KepFajlNev()
        {
            return $"/Grafikus;component/IMG/{Nev}.png";
        }
    }
}