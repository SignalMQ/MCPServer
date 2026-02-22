using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class FileTool
{
    [McpServerTool(Title = "Creates file in filesystem")]
    public void CreateFile(string filePath)
    {
        var fileInfo = new FileInfo(filePath);

        if (fileInfo.Exists) return;

        if (fileInfo.DirectoryName != null)
            Directory.CreateDirectory(fileInfo.DirectoryName);

        fileInfo.Create().Dispose();
    }

    [McpServerTool(Title = "Deletes file in filesystem")]
    public void DeleteFile(string filePath)
    {
        File.Delete(filePath);
    }

    [McpServerTool(Title = "Move file into new path with renaming feature in filesystem")]
    public void MoveFile(string filePath, string newPath)
    {
        File.Move(filePath, newPath, true);
    }

    [McpServerTool(Title = "Copy file into new path in filesystem")]
    public void CopyFile(string filePath, string newPath)
    {
        File.Copy(filePath, newPath, true);
    }

    [McpServerTool(Title = "Check for existing in filesystem")]
    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }

    [McpServerTool(Title = "Read all lines from file in filesystem")]
    public string[] ReadAllLines(string filePath)
    {
        return File.ReadAllLines(filePath);
    }

    [McpServerTool(Title = "Write lines into file in filesystem")]
    public void WriteAllLines(string filePath, string[] contents)
    {
        File.WriteAllLines(filePath, contents);
    }
}