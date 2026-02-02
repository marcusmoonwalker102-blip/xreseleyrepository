using System.Windows;
using System.Windows.Controls;

namespace MekoPersonel
{
    public partial class oneUser : UserControl
    {
        public oneUser()
        {
            InitializeComponent();
        }

        private void ProgressContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is ViewModels.UserViewModel userVM)
            {
                userVM.Data.ProgressBarGenislik = e.NewSize.Width;
            }
        }
    }
}
