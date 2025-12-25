using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using NetFlowManager.Models;
using NetFlowManager.Services;

namespace NetFlowManager;

public partial class MainWindow : Window
{
    private readonly ProcessMonitor _processMonitor;
    private readonly FirewallManager _firewallManager;
    private readonly RulesEngine _rulesEngine;
    private readonly AppDbContext _dbContext;
    
    private ObservableCollection<ProcessInfo> _allProcesses = new();
    private ObservableCollection<ProcessInfo> _filteredProcesses = new();

    public MainWindow()
    {
        InitializeComponent();

        // Initialiser les services
        _dbContext = new AppDbContext();
        _firewallManager = new FirewallManager();
        _processMonitor = new ProcessMonitor();
        _rulesEngine = new RulesEngine(_firewallManager, _dbContext);

        // Configurer la liste
        ProcessListView.ItemsSource = _filteredProcesses;

        // S'abonner aux événements
        _processMonitor.ProcessListUpdated += OnProcessListUpdated;

        // Initialiser l'application
        InitializeApp();
    }

    private async void InitializeApp()
    {
        try
        {
            // Initialiser la base de données
            await _dbContext.InitializeDatabase();

            // Créer les profils par défaut
            await _rulesEngine.CreateDefaultProfiles();

            // Charger les profils dans le ComboBox
            await LoadProfiles();

            // Charger la liste initiale des processus
            RefreshProcessList();

            StatusText.Text = "Actif";
            StatusIndicator.Text = "🟢";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erreur lors de l'initialisation: {ex.Message}",
                "Erreur",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }

    private async Task LoadProfiles()
    {
        var profiles = await _rulesEngine.GetAllProfiles();
        
        ProfileComboBox.Items.Clear();
        foreach (var profile in profiles)
        {
            var item = new ComboBoxItem
            {
                Content = profile.Name,
                Tag = profile.Id
            };

            if (profile.IsActive)
            {
                item.IsSelected = true;
            }

            ProfileComboBox.Items.Add(item);
        }
    }

    private void RefreshProcessList()
    {
        var processes = _processMonitor.GetRunningProcesses();
        
        // Mettre à jour le statut de chaque processus
        foreach (var process in processes)
        {
            process.Status = _firewallManager.GetApplicationStatus(process.ExecutablePath);
        }

        _allProcesses = new ObservableCollection<ProcessInfo>(processes);
        ApplyFilter();
        UpdateStatistics();
    }

    private void ApplyFilter()
    {
        _filteredProcesses.Clear();

        var selectedCategory = (CategoryFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

        foreach (var process in _allProcesses)
        {
            if (selectedCategory == "Toutes" || process.Category == selectedCategory)
            {
                _filteredProcesses.Add(process);
            }
        }
    }

    private void UpdateStatistics()
    {
        var allowed = _allProcesses.Count(p => p.Status == NetworkStatus.Allowed);
        var blocked = _allProcesses.Count(p => p.Status == NetworkStatus.Blocked);
        var total = _allProcesses.Count;

        AllowedCount.Text = allowed.ToString();
        BlockedCount.Text = blocked.ToString();
        TotalCount.Text = total.ToString();
    }

    private void OnProcessListUpdated(object? sender, List<ProcessInfo> processes)
    {
        // Mettre à jour dans le thread UI
        Dispatcher.Invoke(() =>
        {
            RefreshProcessList();
        });
    }

    private async void AllowButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ProcessInfo process)
        {
            var rule = new ApplicationRule
            {
                Name = process.ProcessName,
                ExecutablePath = process.ExecutablePath,
                IsAllowed = true,
                IsActive = true,
                Category = process.Category
            };

            await _rulesEngine.SetRule(rule);
            RefreshProcessList();
        }
    }

    private async void BlockButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is ProcessInfo process)
        {
            var rule = new ApplicationRule
            {
                Name = process.ProcessName,
                ExecutablePath = process.ExecutablePath,
                IsAllowed = false,
                IsActive = true,
                Category = process.Category
            };

            await _rulesEngine.SetRule(rule);
            RefreshProcessList();
        }
    }

    private async void ProfileComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProfileComboBox.SelectedItem is ComboBoxItem item && item.Tag is int profileId)
        {
            await _rulesEngine.ActivateProfile(profileId);
            RefreshProcessList();
        }
    }

    private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilter();
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshProcessList();
    }

    private async void ClearRulesButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Êtes-vous sûr de vouloir supprimer toutes les règles de pare-feu ?\n\n" +
            "Cette action ne peut pas être annulée.",
            "Confirmation",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result == MessageBoxResult.Yes)
        {
            _firewallManager.RemoveAllRules();
            
            var rules = await _rulesEngine.GetAllRules();
            foreach (var rule in rules)
            {
                await _rulesEngine.RemoveRule(rule.ExecutablePath);
            }

            RefreshProcessList();
            MessageBox.Show("Toutes les règles ont été supprimées.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _processMonitor.Dispose();
    }
}
