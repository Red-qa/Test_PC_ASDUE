using System;
using System.Diagnostics;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Test_PC_ASDUE
{
    [TestClass]
    public class Install_PCASDUE
    {
        static String ProgramFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        static String Mir = ProgramFiles + "\\Mir";
        static String inst = "C:\\Test\\PC_DCS_OPCv5.0.msi";
        private From_Util util = new From_Util();
        public TestContext TestContext { get; set; }
        public static string nameInstall;

        [TestInitialize]
        public void TestInitialize()
        {
            nameInstall = (string)TestContext.Properties["nameInstall"];
        }
        public void renameInstall()
        {
            string[] files = Directory.GetFiles("C:\\Test\\");
            string nameinstall = "";
            try
            {
                foreach (string s in files)
                {
                    if (s.StartsWith("C:\\Test\\PC_DCS_x64_")) nameinstall = s;
                }
                File.Copy(nameinstall, "C:\\Test\\PC_DCS_OPCv5.0.msi", true);
                File.Delete(nameinstall);
                Assert.IsTrue(File.Exists("C:\\Test\\PC_DCS_OPCv5.0.msi"));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ошибка переименования файла инсталяции");
            }
        }
        
       // [TestMethod]

        public void A_testInstall()
        {
           renameInstall();
           util.installStartProcess(nameInstall);
        }

      // [TestMethod]
       
        public void B_testcheckcomponentDeleteAndInstall() {
            renameInstall();
            util.testcheckComponents(nameInstall);
        }

       // [TestMethod]
        public void C_testUninstall() {

            util.testcheckUninstall(nameInstall);
        }
        /*  public void isMirPathExist()
          {
              Assert.IsTrue(Directory.Exists(Mir));
              String[] folders = File.ReadAllLines("files\\name_folders_mir.txt");
              foreach (string folder in folders)
              {
                  Assert.IsTrue(Directory.Exists(Mir + "\\" + folder));
                  Debug.WriteLine(folder);
              }
          }

      */



        public void readNames(String file) {
            String[] names = File.ReadAllLines(file);
        }

       
    }
}
