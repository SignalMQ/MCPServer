using ModelContextProtocol.Server;
using System.Diagnostics;

namespace MCPServer.Tools;

[McpServerToolType]
public class CommandPromptTool
{
    Process? MainProccess { get; set; }

    [McpServerTool(Title = "Run powershell proccess in background")]
    public bool RunPowershellProccess()
    {
        MainProccess = new Process()
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoExit -Command -",
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        return MainProccess.Start();
    }

    [McpServerTool(Title = "Kill powershell proccess")]
    public string KillPowershellProccess()
    {
        if (MainProccess == null) return "Proccess already stopped!";
        MainProccess.Kill();
        return "Successfully killed!";
    }

    [McpServerTool(Title = "Get output from powershell")]
    public async Task<string> GetPowershellOutput()
    {
        if (MainProccess == null) return "Proccess is not started!";
        return await MainProccess.StandardOutput.ReadToEndAsync();
    }

    [McpServerTool(Title = "Get errors from powershell")]
    public async Task<string> GetPowershellErrorOutput()
    {
        if (MainProccess == null) return "Proccess is not started";
        return await MainProccess.StandardError.ReadToEndAsync();
    }

    [McpServerTool(Title = "Write into powershell prompt input")]
    public async Task<string> PostPowershellInput(string input)
    {
        if (MainProccess == null || MainProccess.HasExited)
            return "Process is not started!";

        await MainProccess.StandardInput.WriteLineAsync(input);
        await MainProccess.StandardInput.FlushAsync();

        return "Successfully sent!";
    }
}
