using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class DirectoryTool
{
    [McpServerTool]
    public void DirectoryCreate(string path)
    {
        Directory.CreateDirectory(path);
    }

    [McpServerTool]
    public void DirectoryDelete(string path)
    {
        Directory.Delete(path, true);
    }

    [McpServerTool]
    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    [McpServerTool]
    public void DirectoryMove(string path, string destinationPath)
    {
        Directory.Move(path, destinationPath);
    }

    [McpServerTool]
    public void DirectoryCopy(string sourceDir, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);

        foreach (var file in Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(sourceDir, file);
            var destFile = Path.Combine(destinationDir, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(destFile)!);
            File.Copy(file, destFile, true);
        }
    }
}
