using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class DirectoryTool
{
    [McpServerTool(Title = "Create directory in filesystem")]
    public void CreateDirectory(string path)
    {
        Directory.CreateDirectory(path);
    }

    [McpServerTool(Title = "Delete directory in filesystem")]
    public void DeleteDirectory(string path)
    {
        Directory.Delete(path, true);
    }

    [McpServerTool(Title = "Check directory existing in filesystem")]
    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    [McpServerTool(Title = "Move directory into new path with their contents in filesystem")]
    public void MoveDirectory(string path, string destinationPath)
    {
        Directory.Move(path, destinationPath);
    }

    [McpServerTool(Title = "Copy directory into new path with their contents in filesystem")]
    public void CopyDirectory(string sourceDir, string destinationDir)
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
