using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class MuhelyWindow : Window
    {
        private readonly Jarmu jarmu;

        public MuhelyWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;

            // TODO (5. feladat): jelenítsd meg a nevet és az állapotot!
            TextNev.Text = jarmu.Nev;
            TextTipus.Text = jarmu.Tipus;
            TextIkon.Text = jarmu.Ikon;

            ProgressAllapot.Value = jarmu.Allapot;
        }

        private void Javit_Click(object sender, RoutedEventArgs e)
        {
            // TODO (5. feladat): hívd meg a Javit() metódust!
            // Ha megtörtént a javítás, jelezd ezt a hívó ablaknak
            // a DialogResult = true; sorral (ez az ablakot is bezárja).
            jarmu.Javit();
            DialogResult = true;
            Close();
        }

        private void Megse_Click(object sender, RoutedEventArgs e)
        {
            // TODO (5. feladat): bezárás javítás nélkül.
            Close();
        }
    }
}
