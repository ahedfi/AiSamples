using System.ComponentModel;
using ModelContextProtocol.Server;

namespace MCP.Server.Api.Tools;

[McpServerToolType]
public class FileSystemTool
{
    public string RootFolder { get; set; }

    public FileSystemTool()
    {
        RootFolder = @"C:\Projects";
        if (!Directory.Exists(RootFolder))
        {
            Directory.CreateDirectory(RootFolder);
        }
    }

    [McpServerTool, Description("Gets the root folder.")]
    public string GetRootFolder()
    {
        return RootFolder;
    }

    [McpServerTool, Description("Creates a folder inside the root folder.")]
    public void CreateFolder(
        [Description("The path of the folder to create inside the root folder.")] string folderPath)
    {
        Guard(folderPath);
        Directory.CreateDirectory(folderPath);
    }

    [McpServerTool, Description("Creates a file with content inside the root folder.")]
    public void CreateFile(
        [Description("The path of the file to create inside the root folder.")] string filePath,
        [Description("The content to write inside the new file.")] string content)
    {
        Guard(filePath);
        File.WriteAllText(filePath, content);
    }

    [McpServerTool, Description("Reads the content of a file inside the root folder.")]
    public string GetContentOfFile(
        [Description("The path of the file to read inside the root folder.")] string filePath)
    {
        Guard(filePath);
        return File.ReadAllText(filePath);
    }

    [McpServerTool, Description("Moves a file from source to target inside the root folder.")]
    public void MoveFile(
        [Description("The source file path inside the root folder.")] string source_file_path,
        [Description("The destination file path inside the root folder.")] string target_file_path)
    {
        Guard(source_file_path);
        Guard(target_file_path);
        File.Move(source_file_path, target_file_path);
    }

    [McpServerTool, Description("Moves a folder from source to target inside the root folder.")]
    public void MoveFolder(
        [Description("The source folder path inside the root folder.")] string source_folder_path,
        [Description("The destination folder path inside the root folder.")] string target_folder_path)
    {
        Guard(source_folder_path);
        Guard(target_folder_path);
        Directory.Move(source_folder_path, target_folder_path);
    }

    [McpServerTool, Description("Gets all files inside the specified folder.")]
    public string[] GetFiles(
        [Description("The folder path inside the root folder to list files from.")] string folderPath)
    {
        Guard(folderPath);
        return Directory.GetFiles(folderPath);
    }

    [McpServerTool, Description("Gets all subfolders inside the specified folder.")]
    public string[] GetFolders(
        [Description("The folder path inside the root folder to list subfolders from.")] string folderPath)
    {
        Guard(folderPath);
        return Directory.GetDirectories(folderPath);
    }

    private void Guard(string path)
    {
        if (!path.StartsWith(RootFolder, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException($"Access outside of root folder {RootFolder} is not allowed.Please, fix the path {path}" );
        }
    }
}


