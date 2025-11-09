using backup_program;

public class Program
{
    public static void Main(string[] args)
    {

        var backupManager = new BackupManager(args);
        backupManager.loadChecklist();
        //run
        backupManager.Execute();
    }
}