using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class FileTool
{
    [McpServerTool]
    public void FileCreate(string filePath)
    {
        var fileInfo = new FileInfo(filePath);

        if (fileInfo.Exists) return;

        if (fileInfo.DirectoryName != null)
            Directory.CreateDirectory(fileInfo.DirectoryName);

        fileInfo.Create().Dispose();
    }

    [McpServerTool]
    public void FileDelete(string filePath)
    {
        File.Delete(filePath);
    }

    [McpServerTool]
    public void FileMove(string filePath, string newPath, bool overwrite)
    {
        File.Move(filePath, newPath, overwrite);
    }

    [McpServerTool]
    public void FileCopy(string filePath, string newPath)
    {
        File.Copy(filePath, newPath, true);
    }

    [McpServerTool]
    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }

    [McpServerTool]
    public string[] FileRead(string filePath)
    {
        return File.ReadAllLines(filePath);
    }

    [McpServerTool]
    public void FileWrite(string filePath, string[] contents)
    {
        File.WriteAllLines(filePath, contents);
    }
}