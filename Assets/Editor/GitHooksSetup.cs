using System.Diagnostics;
using UnityEditor;

// Ativa os hooks versionados em .githooks ao abrir o projeto na Unity.
[InitializeOnLoad]
public static class GitHooksSetup
{
    private const string SessionKey = "GitHooksSetup.Done";

    static GitHooksSetup()
    {
        if (SessionState.GetBool(SessionKey, false)) return;
        SessionState.SetBool(SessionKey, true);

        try
        {
            using var process = Process.Start(new ProcessStartInfo("git", "config core.hooksPath .githooks")
            {
                UseShellExecute = false,
                CreateNoWindow = true
            });
            process.WaitForExit();

            if (process.ExitCode != 0)
                UnityEngine.Debug.LogWarning("Não foi possível ativar os hooks do Git.");
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogWarning($"Não foi possível ativar os hooks do Git: {e.Message}");
        }
    }
}
