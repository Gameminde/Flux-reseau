using System.Windows;

namespace NetFlowManager;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Vérifier si l'application s'exécute avec des privilèges administrateur
        if (!IsRunningAsAdministrator())
        {
            MessageBox.Show(
                "Cette application nécessite des privilèges administrateur pour gérer le pare-feu Windows.\n\n" +
                "Veuillez relancer l'application en tant qu'administrateur.",
                "Privilèges Administrateur Requis",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
            Shutdown();
        }
    }

    private static bool IsRunningAsAdministrator()
    {
        var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }
}
