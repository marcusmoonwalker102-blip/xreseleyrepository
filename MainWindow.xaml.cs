using MekoPersonel.ViewModels;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MekoPersonel
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // XAML'den gelen DataContext'i al ve MainWindow referansını set et
            Loaded += (s, e) =>
            {
                if (DataContext is MainViewModel mainVM)
                {
                    mainVM.MainWindowRef = this;
                }
            };
        }

        private void OneUser_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is UserViewModel userVM)
            {
                if (DataContext is MainViewModel mainVM)
                {
                    mainVM.SelectedUser = userVM;
                }
            }
        }

        // Artık kullanılmıyor - SummaryControl sağ tık menüsü kullanıyor
        /*private void CategoryMenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is calisan_data.mola selectedMola)
            {
                ContextMenu contextMenu = new ContextMenu();
                for (int i = 1; i <= 4; i++)
                {
                    MolaKategori kategori = (MolaKategori)i;
                    MenuItem menuItem = new MenuItem
                    {
                        Header = MolaKategoriHelper.GetKategoriAdi(kategori),
                        Tag = kategori
                    };
                    menuItem.Click += (s, args) =>
                    {
                        if (s is MenuItem mi && mi.Tag is MolaKategori kat)
                        {
                            if (DataContext is MainViewModel mainVM && mainVM.SelectedUser != null)
                            {
                                mainVM.SelectedUser.Data.SetMolaKategori(selectedMola, kat);
                            }
                        }
                    };
                    contextMenu.Items.Add(menuItem);
                }
                btn.ContextMenu = contextMenu;
                contextMenu.IsOpen = true;
            }
        }*/

        private void ExportUserExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem mi && mi.DataContext is UserViewModel userVM)
            {
                ExportToExcel(new List<UserViewModel> { userVM });
            }
        }

        private void ExportAllExcel_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel mainVM)
            {
                ExportToExcel(mainVM.UserViewModelsView.Cast<UserViewModel>().ToList());
            }
        }

        private void ExportToExcel(List<UserViewModel> users)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files (*.csv)|*.csv",
                FileName = $"Personel_Rapor_{DateTime.Now:ddMMyy_HHmm}.csv"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("MEKO PERSONEL TAKİP RAPORU");
                        sw.WriteLine($"Rapor Tarihi:;{DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                        sw.WriteLine("");
                        sw.WriteLine("Personel;İşlem;Başlangıç;Bitiş;Süre;Kategori;Net Çalışma");

                        foreach (var user in users)
                        {
                            //var data = user.Data;
                            //var records = data.TemizleMukerrerKayitlar(data.source_user_kayitlar.ToList());

                            var data = user.Data;
                            var records = data.source_user_kayitlar.ToList();

                            foreach (var rec in records)
                            {
                                sw.WriteLine($"{user.Calisan.AD_SOYAD};{rec.YON};{rec.TARIH_SAAT:dd.MM.yyyy HH:mm:ss};;;;");
                            }

                            foreach (var m in data.Molalar)
                            {
                                string bitis = m.mola_bitis?.ToString("dd.MM.yyyy HH:mm:ss") ?? "Açık";
                                string sure = TimeSpan.FromSeconds(m.Mola_Fark_sn).ToString(@"hh\:mm\:ss");
                                sw.WriteLine($"{user.Calisan.AD_SOYAD};MOLA;{m.mola_baslangic:dd.MM.yyyy HH:mm:ss};{bitis};{sure};{m.KategoriAdi};");
                            }

                            sw.WriteLine($"{user.Calisan.AD_SOYAD};TOPLAM;;;;;{data.StrCalismaSuresi}");
                            sw.WriteLine(";;;;;;");
                        }
                    }
                    MessageBox.Show("Rapor başarıyla oluşturuldu.", "Başarılı", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (DataContext is MainViewModel mainVM)
            {
                mainVM.OnClosing();
            }
            base.OnClosing(e);
        }


        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainViewModel mainVM)
            {
                if(dt_select.SelectedDate is DateTime _day)
                    mainVM.Current_date = _day;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dt_select.SelectedDate = DateTime.Now.Date;
            dg1.SelectionChanged += dg1_SelectionChanged;   
        }

        private void dg1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg1.SelectedItem is TimeRecords time_rec)
            {
                if (DataContext is MainViewModel mainVM )
                {
                    mainVM.SelectedUser = mainVM.UserViewModels.Where(x => x.Calisan.CALISAN_NO == time_rec.CALISAN_NO).FirstOrDefault();
                }
            }
        }
        private void ScrollViewer_MouseEnter(object sender, MouseEventArgs e)
        {
            PositionIndicator.Visibility = Visibility.Visible;
            VerticalGuideLine.Visibility = Visibility.Visible;
        }

        private void ScrollViewer_MouseLeave(object sender, MouseEventArgs e)
        {
            PositionIndicator.Visibility = Visibility.Collapsed;
            VerticalGuideLine.Visibility = Visibility.Collapsed;
        }
        private void ScrollViewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (scw.ActualWidth <= 1) return;

            Point mousePos = e.GetPosition(scw);

            // ────────────────────────────────────────────────
            // Saat hesaplama kısmı (değişmedi)
            double ratio = mousePos.X / scw.ActualWidth;
            double totalMinutes = 12 * 60;
            double minutesFromStart = ratio * totalMinutes;
            int hours = 7 + (int)(minutesFromStart / 60);
            int minutes = (int)(minutesFromStart % 60);
            string timeString = $"{hours:00}:{minutes:00}";
            txtPosition.Text = timeString;

            // ────────────────────────────────────────────────
            // PositionIndicator (tooltip kutusu) konumu
            double offsetX = 18;
            double offsetY = 56;
            double left = mousePos.X + offsetX;
            double top = mousePos.Y + offsetY;

            double viewportWidth = scw.ActualWidth;
            double viewportHeight = scw.ActualHeight;
            double boxWidth = PositionIndicator.ActualWidth;
            double boxHeight = PositionIndicator.ActualHeight;

            const double ignoredMargin = 1.2;

            if (left + boxWidth > viewportWidth - ignoredMargin)
                left = mousePos.X - boxWidth - 6;

            if (top + boxHeight > viewportHeight - ignoredMargin)
                top = mousePos.Y - boxHeight - 10;

            if (left < 4) left = 4;
            if (top < 4) top = 4;

            Canvas.SetLeft(PositionIndicator, left);
            Canvas.SetTop(PositionIndicator, top);

            // ────────────────────────────────────────────────
            // Kesikli dikey çizgi → tam fare X konumunda, viewport'un tamamını kaplar
            Canvas.SetLeft(VerticalGuideLine, mousePos.X);

            // Başlangıç ve bitiş noktaları (tam viewport yüksekliği)
            VerticalGuideLine.Y1 = 34;
            VerticalGuideLine.Y2 = viewportHeight +36;

            VerticalGuideLine.Visibility = Visibility.Visible;
            PositionIndicator.Visibility = Visibility.Visible;
        }
    }
}
