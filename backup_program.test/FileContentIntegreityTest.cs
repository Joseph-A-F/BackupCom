using backup_program;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Company.TestProject1;

[TestClass]
public class FileContentIntegreityTest
{
    // private TestContext TestContext { get; set; }
    [TestMethod]
    public void TestingFileIntegrityOnKritaFiles()
    {
        var result = BackupManager.VerifyContentIntegrity("/Users/nausetjf/Documents/KritaFiles", "/Volumes/Extreme SSD/KritaFiles");
        foreach (var missing_folder in result)
        {
            // TestContext.WriteLine(missing_folder);
        }
    }

    [TestMethod]
    public void TestIntegreityInTestingFilesEnviorment()
    {
        List<string> result = BackupManager.VerifyContentIntegrity("/Users/nausetjf/Projects/BackupCom/testing_files/test_source"
        , "/Users/nausetjf/Projects/BackupCom/testing_files/test_destination");
        foreach (var missing_folder in result)
        {
            System.Console.WriteLine(missing_folder);
        }
        CollectionAssert.AreEqual(new List<string>{
            "/Users/nausetjf/Projects/BackupCom/testing_files/test_source/testing_missing_file.txt",
            "/Users/nausetjf/Projects/BackupCom/testing_files/test_source/broken_file_test.txt",
            "/Users/nausetjf/Projects/BackupCom/testing_files/test_source/test_sub_directory",
            "/Users/nausetjf/Projects/BackupCom/testing_files/test_source/test_sub_directory/sub_directory_file_test.txt"
        }, result);
    }

}
