using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MekoPersonel
{
    public partial class oneMola : UserControl
    {
        public oneMola()
        {
            InitializeComponent();
        }

        private void CategoryMenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is calisan_data.mola selectedMola)
            {
                ContextMenu contextMenu = new ContextMenu();
                for (int i = 1; i <= 5; i++)
                {
                    MolaKategori kategori = (MolaKategori)i;
                    MenuItem menuItem = new MenuItem
                    {
                        Header = MolaKategoriHelper.GetKategoriAdi(kategori),
                        Tag = new { Mola = selectedMola, Kategori = kategori }
                    };
                    menuItem.Click += CategoryMenuItem_Click;
                    contextMenu.Items.Add(menuItem);
                }
                btn.ContextMenu = contextMenu;
                contextMenu.IsOpen = true;
            }
        }

        private void CategoryMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem mi && mi.Tag != null)
            {
                var tag = (dynamic)mi.Tag;
                var data = FindParentDataContext<calisan_data>(this);
                data?.SetMolaKategori(tag.Mola, tag.Kategori);
            }
        }

        private void MolaMenuItem_Click(object sender, RoutedEventArgs e)
        {
            UpdateKategori(sender, MolaKategori.Mola);
        }

        private void YillikIzinMenuItem_Click(object sender, RoutedEventArgs e)
        {
            UpdateKategori(sender, MolaKategori.YillikIzin);
        }

        private void MazeretIzniMenuItem_Click(object sender, RoutedEventArgs e)
        {
            UpdateKategori(sender, MolaKategori.MazeretIzni);
        }

        private void GorevliMenuItem_Click(object sender, RoutedEventArgs e)
        {
            UpdateKategori(sender, MolaKategori.Gorevli);
        }

        private void GecKalmaMenuItem_Click(object sender, RoutedEventArgs e)
        {
            UpdateKategori(sender, MolaKategori.GecKalma);
        }

        private void UpdateKategori(object sender, MolaKategori kategori)
        {
            if (sender is MenuItem mi && mi.Parent is ContextMenu cm && cm.PlacementTarget is TextBox tb && tb.DataContext is calisan_data.mola mola)
            {
                var data = FindParentDataContext<calisan_data>(this);
                data?.SetMolaKategori(mola, kategori);
            }
        }

        private T FindParentDataContext<T>(DependencyObject child) where T : class
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);
            if (parentObject == null) return null;

            if (parentObject is FrameworkElement fe && fe.DataContext is T dataContext)
            {
                return dataContext;
            }
            else
            {
                return FindParentDataContext<T>(parentObject);
            }
        }
    }
}
