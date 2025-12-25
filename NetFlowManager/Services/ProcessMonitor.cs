using System.Diagnostics;
using System.Management;
using NetFlowManager.Models;

namespace NetFlowManager.Services;

/// <summary>
/// Service de monitoring des processus avec accès réseau
/// </summary>
public class ProcessMonitor
{
    private readonly Timer _monitorTimer;
    private List<ProcessInfo> _cachedProcesses = new();

    public event EventHandler<ProcessInfo>? ProcessStarted;
    public event EventHandler<int>? ProcessStopped;
    public event EventHandler<List<ProcessInfo>>? ProcessListUpdated;

    public ProcessMonitor()
    {
        // Rafraîchir la liste des processus toutes les 5 secondes
        _monitorTimer = new Timer(MonitorProcesses, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Obtient la liste de tous les processus en cours d'exécution
    /// </summary>
    public List<ProcessInfo> GetRunningProcesses()
    {
        var processes = new List<ProcessInfo>();
        var processesWithNetwork = GetProcessesWithNetworkActivity();

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (string.IsNullOrEmpty(process.MainModule?.FileName))
                    continue;

                var processInfo = new ProcessInfo
                {
                    ProcessId = process.Id,
                    ProcessName = process.ProcessName,
                    ExecutablePath = process.MainModule.FileName,
                    HasActiveConnections = processesWithNetwork.Contains(process.Id),
                    Category = CategorizeProcess(process.ProcessName),
                    IconPath = ExtractIcon(process.MainModule.FileName)
                };

                processes.Add(processInfo);
            }
            catch
            {
                // Ignorer les processus inaccessibles (système, privilèges insuffisants)
                continue;
            }
        }

        return processes.DistinctBy(p => p.ExecutablePath).ToList();
    }

    /// <summary>
    /// Obtient les processus avec activité réseau active
    /// </summary>
    private HashSet<int> GetProcessesWithNetworkActivity()
    {
        var processIds = new HashSet<int>();

        try
        {
            // Utiliser netstat pour détecter les connexions actives
            var startInfo = new ProcessStartInfo
            {
                FileName = "netstat",
                Arguments = "-ano",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null) return processIds;

            while (!process.StandardOutput.EndOfStream)
            {
                var line = process.StandardOutput.ReadLine();
                if (string.IsNullOrEmpty(line) || !line.Contains("ESTABLISHED"))
                    continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 4 && int.TryParse(parts[^1], out var pid))
                {
                    processIds.Add(pid);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la détection des connexions réseau: {ex.Message}");
        }

        return processIds;
    }

    /// <summary>
    /// Catégorise automatiquement un processus
    /// </summary>
    private string CategorizeProcess(string processName)
    {
        var name = processName.ToLower();

        if (name.Contains("chrome") || name.Contains("firefox") || name.Contains("edge") || 
            name.Contains("opera") || name.Contains("brave"))
            return "Navigateur";

        if (name.Contains("steam") || name.Contains("epic") || name.Contains("riot") || 
            name.Contains("battlenet"))
            return "Gaming";

        if (name.Contains("discord") || name.Contains("slack") || name.Contains("teams") || 
            name.Contains("zoom") || name.Contains("skype"))
            return "Communication";

        if (name.Contains("outlook") || name.Contains("thunderbird"))
            return "Email";

        if (name.Contains("spotify") || name.Contains("vlc") || name.Contains("itunes"))
            return "Média";

        if (name.Contains("svchost") || name.Contains("system") || name.Contains("service"))
            return "Système";

        return "Autre";
    }

    /// <summary>
    /// Extrait le chemin de l'icône d'une application
    /// </summary>
    private string? ExtractIcon(string executablePath)
    {
        // Pour l'instant, retourner le chemin de l'exécutable
        // L'icône sera extraite par WPF automatiquement
        return executablePath;
    }

    /// <summary>
    /// Surveille les processus en arrière-plan
    /// </summary>
    private void MonitorProcesses(object? state)
    {
        var currentProcesses = GetRunningProcesses();
        
        // Détecter les nouveaux processus
        foreach (var process in currentProcesses)
        {
            if (!_cachedProcesses.Any(p => p.ProcessId == process.ProcessId))
            {
                ProcessStarted?.Invoke(this, process);
            }
        }

        // Détecter les processus arrêtés
        foreach (var cachedProcess in _cachedProcesses)
        {
            if (!currentProcesses.Any(p => p.ProcessId == cachedProcess.ProcessId))
            {
                ProcessStopped?.Invoke(this, cachedProcess.ProcessId);
            }
        }

        _cachedProcesses = currentProcesses;
        ProcessListUpdated?.Invoke(this, currentProcesses);
    }

    public void Dispose()
    {
        _monitorTimer?.Dispose();
    }
}
