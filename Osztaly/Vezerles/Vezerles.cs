using Osztaly.Modell;

namespace Osztaly.Vezerles
{
    public class JatekVezerlo
    {
        public JatekAllapot Allapot { get; private set; }
        private Pakli Pakli;
        public JatekVezerlo(JatekAllapot allapot, Pakli pakli)
        {
            Allapot = allapot;
            Pakli = pakli;
        }
        // Fázisok
        public void NevBekeres()
        {

        }
        public void TetBekeres()
        {

        }
        public void KorInditas()
        {

        }
        public void KorLezaras()
        {

        }
        // Játékosok lépései
        public void AktivJatekosLapHuzas()
        {

        }
        public void AktivJatekosMegall()
        {

        }
        public void KovetkezoJatekos()
        {

        }
    }
}