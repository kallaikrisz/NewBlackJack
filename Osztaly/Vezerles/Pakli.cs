using Osztaly.Modell;

namespace Osztaly.Vezerles
{
    public class Pakli
    {
        private readonly List<Kartya> kartyak;
        private readonly Random random = new Random();

        public Pakli()
        {
            kartyak = new List<Kartya>();

            // Club ♣, Diamond ♦, Heart ♥, Spade ♠
            string[] szinek = { "C", "D", "H", "S" };

            foreach (string szin in szinek)
            {
                for (int ertek = 2; ertek <= 10; ertek++)
                {
                    kartyak.Add(new Kartya($"{szin}{ertek}", ertek));
                }
                kartyak.Add(new Kartya($"{szin}J", 10));
                kartyak.Add(new Kartya($"{szin}Q", 10));
                kartyak.Add(new Kartya($"{szin}K", 10));
                kartyak.Add(new Kartya($"{szin}A", 11));
            }
        }

        public Kartya Huz()
        {
            int index = random.Next(kartyak.Count);
            Kartya kivalasztott = kartyak[index];

            return new Kartya(kivalasztott.Nev, kivalasztott.Alapertek);
        }
    }
}