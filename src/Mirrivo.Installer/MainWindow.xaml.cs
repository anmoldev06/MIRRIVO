using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace Mirrivo.Installer;

public partial class MainWindow : Window
{
    private readonly bool _isUninstall;

    public MainWindow()
    {
        InitializeComponent();

        var args = Environment.GetCommandLineArgs();
        foreach (var arg in args)
        {
            if (arg.Equals("--uninstall", StringComparison.OrdinalIgnoreCase) || arg.Equals("/uninstall", StringComparison.OrdinalIgnoreCase))
            {
                _isUninstall = true;
            }
        }

        if (_isUninstall)
        {
            InstallConfigPanel.Visibility = Visibility.Collapsed;
            InstallButtons.Visibility = Visibility.Collapsed;
            UninstallPanel.Visibility = Visibility.Visible;
            UninstallButtons.Visibility = Visibility.Visible;
        }
        else
        {
            TxtInstallPath.Text = InstallManager.GetDefaultInstallDir();
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select Installation Directory",
            InitialDirectory = Path.GetDirectoryName(TxtInstallPath.Text) ?? ""
        };

        if (dialog.ShowDialog() == true)
        {
            TxtInstallPath.Text = Path.Combine(dialog.FolderName, "Mirrivo");
        }
    }

    private async void InstallButton_Click(object sender, RoutedEventArgs e)
    {
        string installDir = TxtInstallPath.Text.Trim();
        if (string.IsNullOrWhiteSpace(installDir))
        {
            MessageBox.Show("Please specify a valid installation folder.", "MIRRIVO Setup", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        bool createDesktop = ChkDesktopShortcut.IsChecked ?? true;
        bool pinTaskbar = ChkPinToTaskbar.IsChecked ?? true;
        bool createStartMenu = ChkStartMenu.IsChecked ?? true;
        bool launchAfter = ChkLaunchAfter.IsChecked ?? true;

        InstallConfigPanel.Visibility = Visibility.Collapsed;
        InstallButtons.Visibility = Visibility.Collapsed;
        ProgressPanel.Visibility = Visibility.Visible;

        var progress = new Progress<(int Percent, string Status)>(update =>
        {
            ProgressBar.Value = update.Percent;
            TxtProgressPercent.Text = $"{update.Percent}%";
            TxtProgressStatus.Text = update.Status;
        });

        try
        {
            await InstallManager.InstallAsync(
                installDir,
                createDesktop,
                pinTaskbar,
                createStartMenu,
                launchAfter,
                progress);

            ProgressPanel.Visibility = Visibility.Collapsed;
            CompletedPanel.Visibility = Visibility.Visible;
            BtnFinish.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Installation failed: {ex.Message}", "MIRRIVO Setup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            InstallConfigPanel.Visibility = Visibility.Visible;
            InstallButtons.Visibility = Visibility.Visible;
            ProgressPanel.Visibility = Visibility.Visible;
        }
    }

    private async void UninstallButton_Click(object sender, RoutedEventArgs e)
    {
        UninstallPanel.Visibility = Visibility.Collapsed;
        UninstallButtons.Visibility = Visibility.Collapsed;
        ProgressPanel.Visibility = Visibility.Visible;

        var progress = new Progress<(int Percent, string Status)>(update =>
        {
            ProgressBar.Value = update.Percent;
            TxtProgressPercent.Text = $"{update.Percent}%";
            TxtProgressStatus.Text = update.Status;
        });

        try
        {
            await InstallManager.UninstallAsync(progress);
            MessageBox.Show("MIRRIVO has been completely removed from your PC.", "MIRRIVO Uninstalled", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Uninstall failed: {ex.Message}", "MIRRIVO Uninstall Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
        }
    }

    private void FinishButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
