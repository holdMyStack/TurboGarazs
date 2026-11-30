namespace TurboGarazs.Models
{
    // 5. feladat: a class mar oroklik a Jarmu osztalyt.
    public class Motor : Jarmu
    {
        public Motor(string nev) : base(nev, "Motor", "🏍️", 180)
        {
        }

        // 5. feladat: Motor: +20 pont, -15 allapot.
        // Ha Allapot < 20, return 0.
        public override int Versenyez()
        {
            if (Allapot >= 20)
            {
                Allapot -= 15;
                Pont += 20;

                return 20;
            }

            return 0;
        }
    }
}
