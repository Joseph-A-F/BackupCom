using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.VisualBasic;

namespace backup_program;

public class BackupManager
{
    private const string BACKUP_PATH = "./backup_checklist.txt";
    private string[] args;


    // public List<IBackupCommand> commands;


    public BackupManager(string[] args)
    {
        this.args = args;
    }

    public void AppendCommandFromLine(string v)
    {

    }

    public void ClearCommands()
    {


    }

    /// <summary>
    /// Verifies the integrety of of a backup. If a file that's in the source path,
    /// is : 
    ///     - not present in destination
    ///     - has a different hash two its source path (implying a data corruption)
    /// it is returned 
    /// if there are no errors, returns an empty array.
    /// </summary>
    /// <param name="source_path"></param>
    /// <param name="destination_path"></param>
    /// <returns></returns>
    public static List<String> VerifyContentIntegrity(string source_path, string destination_path)
    {
        System.Console.WriteLine($"Verifying Content Integrity {source_path} {destination_path}");
        List<String> answer = new List<string>();
        //is source_path directory
        //is destiation path directory
        if (!Directory.Exists(source_path) || !Directory.Exists(destination_path))
        {
            throw new Exception($"Source Path or Destination path is invalid: {source_path} {destination_path}");
        }

        var source_folder = Directory.GetFiles(source_path);
        var destination_folder = Directory.GetFiles(destination_path);

        foreach (var file in source_folder)
        {
            string destination_file = Path.Combine(destination_path, Path.GetFileName(file));
            if (!destination_folder.Contains(destination_file))
            {
                answer.Add(file);
                continue;
            }

            //hash checking time 
            //compute hash of both files 
            //get md5 funciton
            var md5 = MD5.Create();

            var source_file_hash = md5.ComputeHash(File.OpenRead(file));
            var destination_file_hash = md5.ComputeHash(File.OpenRead(destination_file));
            if (!source_file_hash.SequenceEqual(destination_file_hash)) answer.Add(file);

            //if they aren't equal push to answer 
        }

        var source_folder_subdirectories = Directory.GetDirectories(source_path);
        var destination_folder_subdirectories = Directory.GetDirectories(destination_path);
        foreach (var folder in source_folder)
        {
            string sub_directory_placeholder_desination_folder = Path.Combine(
                destination_path, Path.GetDirectoryName(folder));
            if (!destination_folder_subdirectories.Contains(sub_directory_placeholder_desination_folder)) answer.Add(folder);

        }

        return answer;
    }

    public int CountQueue()
    {

        return 0;
    }

    public void loadChecklist()
    {
        if (!File.Exists(Path.GetFullPath(BACKUP_PATH)))
        {
            System.Console.WriteLine("\nERROR: ./backup_checklist.md is missing...\n");
            return;
        }
        string[] lines = File.ReadAllLines(BACKUP_PATH);
        // for each line 
        //     get command
        //     if command is copy "C" push to copy queue 
        //     if command is backup "B" push to copy queue, and add source to delete queue
        //     if command is erase "E" , add source to delete queue
        //     if command is execute "X", add the command to command queue
        foreach (var line in lines)
        {
            var line_split = line.Split(" ");

        }
    }

    public void Execute()
    {
        // Verification Checks 
        //     do the parent folder for the destination folders exist? 
        // Begin copying 
        // for each copy and backup
        //     copy contents of folder path to destination
        //     verify contents are exactly the same between the destination
        // beginning the erasing process 
        // first, change rename every file in the erase queue
        // for each erase 
        //     rename the file to add "_d" to the end of the filename. 
        // check the backup queue check which files differ from their copy 
        // print the differing files to the screen 
        // prompt the user if they are okay deleting 
        // if yes, begin deleting 
        // for each erase 
        //     delete source code contents 
    }
}
