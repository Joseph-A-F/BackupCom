namespace backup_program.test;

using backup_program;

[TestClass]
public sealed class BackupManagerTest
{
    private backup_program.BackupManager manager;

    public BackupManagerTest()
    {
        this.manager = new backup_program.BackupManager(new string[] { "" });
    }

    [TestMethod]
    public void returnsTrueIfBackupChecklistIsMissing()
    {
        this.manager.loadChecklist();
        if (File.Exists("./backup_checklist.md") && File.ReadAllBytes("./backup_checklist.md").Length != 0)
        {
            Assert.IsTrue(this.manager.CountQueue() == 0);
        }
        else
        {
            // Assert.IsTrue(this.manager.CountQueue() != 0);
        }
    }

    [TestMethod]
    public void readsCopyCorrectly()
    {
        this.manager.ClearCommands();
        this.manager.AppendCommandFromLine(" - copy: ./");
    }

}
