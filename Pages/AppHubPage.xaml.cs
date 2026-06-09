using Omnis.Models;
using Omnis.Scripts.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Diagnostics;

namespace Omnis.Pages
{
    /// <summary>
    /// Interaction logic for AppHubPage.xaml
    /// </summary>
    public partial class AppHubPage : Page
    {
        public ObservableCollection<AppEntry> DiscoveredApps { get; private set; } = new ObservableCollection<AppEntry>();
        public ICollectionView? AppsView { get; private set; }

        public AppHubPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void GetApps(object sender, RoutedEventArgs e)
        {
            DiscoveredApps = new ObservableCollection<AppEntry>(AppDiscoveryService.GetInstalledApps());

            AppsView = CollectionViewSource.GetDefaultView(DiscoveredApps);

            AppsView.SortDescriptions.Add(
                new SortDescription(
                    nameof(AppEntry.Name),
                    ListSortDirection.Ascending));

            AppHubList.ItemsSource = AppsView;
        }

        private void LaunchApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not AppEntry app)
                return;

            if (string.IsNullOrEmpty(app.ShortcutPath))
                return;
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = app.ShortcutPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error launching app: {ex.Message}");
            }
        }
    }
}
