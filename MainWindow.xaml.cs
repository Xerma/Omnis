using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Omnis.Scripts.Buttons;

namespace Omnis
{
    public partial class MainWindow : Window
    {
        AppSearch appSearch = new();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => NavList.SelectedIndex = 0;
        }

        private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavList.SelectedItem is not ListBoxItem item) return;

            if (item.Tag is Type pageType)
            {
                object? obj = Activator.CreateInstance(pageType);
                if (obj is Page page)
                {
                    ContentFrame.Navigate(page);
                    ContentFrame.NavigationService?.RemoveBackEntry();
                }
                // else: CreateInstance returned null or returned a type that isn't Page — do nothing or handle error
            }
            else if (item.Tag is string uri)
            {
                ContentFrame.Navigate(new Uri(uri, UriKind.RelativeOrAbsolute));
                ContentFrame.NavigationService?.RemoveBackEntry();
            }
        }
    }
}