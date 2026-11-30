using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class AdatlapWindow : Window
    {
        private readonly Jarmu jarmu;

        public AdatlapWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;

            // TODO (4. feladat): írd ki a jarmu adatait az
            // általad létrehozott TextBlock vezérlőkbe!
            TextNev.Text = jarmu.Nev;
            TextTipus.Text = jarmu.Tipus;
            TextIkon.Text = jarmu.Ikon;

            ProgressAllapot.Value = jarmu.Allapot;
            ProgressPontszam.Value = jarmu.Pont;

            TextAllapot.Text = $"{jarmu.Allapot}/100";
            TextPontszam.Text = $"{jarmu.Pont} pont";
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            // TODO (4. feladat): zárd be ezt az ablakot!
            Close();
        }
    }
}
