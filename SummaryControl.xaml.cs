using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MekoPersonel
{
    public partial class SummaryControl : UserControl
    {
        public SummaryControl()
        {
            InitializeComponent();
        }

        private void MolaMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is calisan_data data && sender is MenuItem mi && mi.Parent is ContextMenu cm && cm.PlacementTarget is TextBox tb)
            {
                SetKategoriForOpenMola(data, MolaKategori.Mola);
            }
        }

        private void YillikIzinMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is calisan_data data)
            {
                SetKategoriForOpenMola(data, MolaKategori.YillikIzin);
            }
        }

        private void MazeretIzniMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is calisan_data data)
            {
                SetKategoriForOpenMola(data, MolaKategori.MazeretIzni);
            }
        }

        private void GorevliMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is calisan_data data)
            {
                SetKategoriForOpenMola(data, MolaKategori.Gorevli);
            }
        }

        private void GecKalmaMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is calisan_data data)
            {
                SetKategoriForOpenMola(data, MolaKategori.GecKalma);
            }
        }

        private void SetKategoriForOpenMola(calisan_data data, MolaKategori kategori)
        {
            var acikMola = data.Molalar.FirstOrDefault(m => m.mola_bitis == null || m.mola_bitis == System.DateTime.MinValue);
            if (acikMola != null)
            {
                data.SetMolaKategori(acikMola, kategori);
            }
        }
    }
}
