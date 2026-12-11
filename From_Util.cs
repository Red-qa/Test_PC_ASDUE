using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.ServiceProcess;
//using System.ServiceProcess;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Test_PC_ASDUE
{
    enum NameInstallers
    {
        PC_DCS_OPCv3 = 0,
        PC_DCS_OPCv5,
        PC_DCS_CLIENT_OPCv3,
        PC_DCS_CLIENT_OPCv5
    }

    enum NamesComponentForPC_DCS_OPCv3
    {
        AlarmServer = 0,
        AlarmViewer = 1,
        AuthServer = 2,
        Cascade2 = 3,
        ControlCenterAuth = 4,
        Echelon = 5,
        EnergyRes = 6,
        GoldenWay = 7,
        GPSServer = 8,
        HotReserv = 10,
        JournalSystem = 11,
        ProjectUpdater = 16,
        ServerOm4 = 17,
        StartUpService = 18,
        TrendX = 19,
        Aristo = 20,
        DCOMConfig = 21,
        NZIFConverter = 22,
        OPCServerV30 = 23
    }

    enum NamesComponentForPC_DCS_CLIENT_OPCv3
    {
        AlarmServer = 0,
        AlarmViewer,
        AuthServer,
        Cascade2

    }

    enum NamesComponentForPC_DCS_CLIENT_OPCv5
    {
        AlarmServer = 0,
        AlarmViewer = 1,
        AuthServer = 2,
        ControlCenterAuth = 4,
        Echelon = 5,
        HotReserv = 10,
        MirJournalViewer = 14,
        OPC5 = 15,
        ProjectUpdater = 16,
        ServerOm4 = 17,
        StartUpService = 18,
        TrendX = 19
    }

    enum NamesComponentForPC_DCS_OPCv5
    {
        AlarmServer = 0,
        AlarmViewer = 1,
        AuthServer = 2,
        Cascade2 = 3,
        ControlCenterAuth = 4,
        Echelon = 5,
        EnergyRes = 6,
        GoldenWay = 7,
        GPSServer = 8,
        GuruxDLMS = 9,
        HotReserv = 10,
        JournalSystem = 11,
        MirAuthClientProxy = 12,
        MirJournalService = 13,
        MirJournalViewer = 14,
        OPC5 = 15,
        ProjectUpdater = 16,
        ServerOm4 = 17,
        StartUpService = 18,
        TrendX = 19
    }

    enum AllComponents
    {
        AlarmServer = 0,
        AlarmViewer = 1,
        AuthServer = 2,
        Cascade2 = 3,
        ControlCenterAuth = 4,
        Echelon = 5,
        EnergyRes = 6,
        GoldenWay = 7,
        GPSServer = 8,
        GuruxDLMS = 9,
        HotReserv = 10,
        JournalSystem = 11,
        MirAuthClientProxy = 12,
        MirJournalService = 13,
        MirJournalViewer = 14,
        OPC5 = 15,
        ProjectUpdater = 16,
        ServerOm4 = 17,
        StartUpService = 18,
        TrendX = 19,
        Aristo = 20,
        DCOMConfig = 21,
        NZIFConverter = 22,
        OPCServerV30 = 23
    }



    public class From_Util
    {
        private string[] fileNamesInstallers;
        private int[] countComponentsInInstallers;
        private bool[][] installedComponents;
        private StreamWriter streamWriter;
        private static NameInstallers currentNameInstaller ;
        public From_Util()
        {
            
            countComponentsInInstallers = new int[Constants.MAX_COUNT_INSTALLERS];
            countComponentsInInstallers[(int)NameInstallers.PC_DCS_OPCv3] = Constants.MAX_COUNT_COMPONENTS_FOR_PC_DCS_OPCv3;
            countComponentsInInstallers[(int)NameInstallers.PC_DCS_OPCv5] = Constants.MAX_COUNT_COMPONENTS_FOR_PC_DCS_OPCv5;
            countComponentsInInstallers[(int)NameInstallers.PC_DCS_CLIENT_OPCv3] = Constants.MAX_COUNT_COMPONENTS_FOR_PC_DCS_Client_OPCv3;
            countComponentsInInstallers[(int)NameInstallers.PC_DCS_CLIENT_OPCv5] = Constants.MAX_COUNT_COMPONENTS_FOR_PC_DCS_Client_OPCv5;


            fileNamesInstallers = new string[Constants.MAX_COUNT_INSTALLERS];
            fileNamesInstallers[0] = Constants.nameFile_PC_DCS_OPCv3;
            fileNamesInstallers[1] = Constants.nameFile_PC_DCS_OPCv5;
            fileNamesInstallers[2] = Constants.nameFile_PC_DCS_Client_OPCv3;
            fileNamesInstallers[3] = Constants.nameFile_PC_DCS_Client_OPCv5;


            installedComponents = new bool[Constants.MAX_COUNT_INSTALLERS][];
            for (int i = 0; i < Constants.MAX_COUNT_INSTALLERS; i++)
            {
                installedComponents[i] = new bool[countComponentsInInstallers[i]];
                for (int j = 0; j < countComponentsInInstallers[i]; j++)
                {
                    installedComponents[i][j] = false;
                }
            }
        }

       
        private bool AppInstallation(NameInstallers currentNameInstaller)
        {
            Debug.WriteLine("Установка.");

            if (currentNameInstaller == NameInstallers.PC_DCS_OPCv5 || currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv5  )
            {
                if (!SendCommandCMD("/c" + Constants.labelFolderSelection + "\\" + fileNamesInstallers[(int)currentNameInstaller] + " /passive"))
                {
                    return false;
                }
            }
            else if (currentNameInstaller == NameInstallers.PC_DCS_OPCv3 || currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv3)
            {
                if (!SendCommandCMD("/c" + Constants.labelFolderSelection + "\\" + fileNamesInstallers[(int)currentNameInstaller] + " /silent"))
                {
                    return false;
                }
            }


            for (int j = 0; j < countComponentsInInstallers[(int)currentNameInstaller]; j++)
            {
                installedComponents[(int)currentNameInstaller][j] = true;
            }
            return true;
        }


        private bool SendCommandCMD(string arg)
        {
            try
            {
                Process process = Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = arg,
                    WindowStyle = ProcessWindowStyle.Hidden
                });
                process.WaitForExit();
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool AppUnistall(NameInstallers currentNameInstaller)
        {
            if (currentNameInstaller == NameInstallers.PC_DCS_OPCv5 || NameInstallers.PC_DCS_CLIENT_OPCv5 == currentNameInstaller)
            {
                if (!SendCommandCMD("/c msiexec /x " + Constants.labelFolderSelection + "\\" + fileNamesInstallers[(int)currentNameInstaller] + " /passive"))
                {
                    return false;
                }
            }
            else if (currentNameInstaller == NameInstallers.PC_DCS_OPCv3 || currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv3)
            {
                if (!SendCommandCMD("/c \"" + Constants.standartPathToMirFolder + "\\" + Constants.fileToDeletePC_DCS_OPCv3_AND_FOR_PC_DCS_Client_OPCv3 + "\"" + "/silent"))
                {
                    return false;
                }
            }

            for (int j = 0; j < countComponentsInInstallers[(int)currentNameInstaller]; j++)
            {
                installedComponents[(int)currentNameInstaller][j] = false;
            }
            return true;
        }

        private bool checkComponentsPC_DCS_OPCv3(bool isInstall)
        {
            checkComponentAlarmServer(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentAlarmViewer(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentAristo(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentAuthServer(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentCascade2(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentControlCenterAuth(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentDCOMConfig(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentEchelon(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentGoldenWay(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentGPSServer(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentHotReserv(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentJournalSystem(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentNZIFConverter(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentOPCServerV30(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentProjectUpdater(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentServerOm4(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentStartUpService(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentEnergyRes(NameInstallers.PC_DCS_OPCv3, isInstall);
            checkComponentTrendX(NameInstallers.PC_DCS_OPCv3, isInstall);
            return true;
        }

        private bool checkComponentsPC_DCS_OPCv5(bool isInstall)
        {
            Assert.IsTrue(checkComponentAlarmServer(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentAlarmViewer(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentAuthServer(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentCascade2(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentControlCenterAuth(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentEchelon(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentGoldenWay(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentGPSServer(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentGuruxDLMS(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentHotReserv(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentJournalSystem(NameInstallers.PC_DCS_OPCv5, isInstall));
//            Assert.IsTrue(checkComponentMirAuthClientProxy(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentMirJournalService(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentMirJournalViewer(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentOPC5(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentProjectUpdater(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentServerOm4(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentStartUpService(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentEnergyRes(NameInstallers.PC_DCS_OPCv5, isInstall));
            Assert.IsTrue(checkComponentTrendX(NameInstallers.PC_DCS_OPCv5, isInstall));
            return true;
        }

        private bool checkComponentsPC_DCS_CLIENT_OPCv3(bool isInstall)
        {
            checkComponentAlarmViewer(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentAuthServer(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentControlCenterAuth(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentDCOMConfig(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentEchelon(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentProjectUpdater(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentServerOm4(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            checkComponentTrendX(NameInstallers.PC_DCS_CLIENT_OPCv3, isInstall);
            return true;
        }

        private bool checkComponentsPC_DCS_CLIENT_OPCv5(bool isInstall)
        {
            Assert.IsTrue(checkComponentAlarmViewer(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentAuthServer(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentControlCenterAuth(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentEchelon(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentMirJournalViewer(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentOPC5(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentProjectUpdater(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentServerOm4(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            Assert.IsTrue(checkComponentTrendX(NameInstallers.PC_DCS_CLIENT_OPCv5, isInstall));
            return true;
        }

        private bool checkComponents(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (currentNameInstaller == NameInstallers.PC_DCS_OPCv3)
            {
                checkComponentsPC_DCS_OPCv3(isInstall);
            }
            else if (currentNameInstaller == NameInstallers.PC_DCS_OPCv5)
            {
                checkComponentsPC_DCS_OPCv5(isInstall);
            }
            else if (currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv3)
            {
                checkComponentsPC_DCS_CLIENT_OPCv3(isInstall);
            }
            else if (currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv5)
            {
                checkComponentsPC_DCS_CLIENT_OPCv5(isInstall);
            }
            return true;
        }

        private bool IsProcessOpen(string name)
        {
            foreach (Process clsProcess in Process.GetProcesses())
            {
                if (clsProcess.ProcessName.Contains(name))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsServiceInstalled(string serviceName)
        {
            ServiceController[] services = ServiceController.GetServices();
            ServiceController tempServices = null;


            foreach (ServiceController service in services)
            {
                if (service.ServiceName == serviceName)
                {
                    tempServices = service;
                    break;
                }
            }

            if (tempServices == null)
            {
                return false;
            }

            if (!tempServices.Status.Equals(ServiceControllerStatus.Running))
            {
                try
                {
                    tempServices.Start();
                    tempServices.WaitForStatus(ServiceControllerStatus.Running);
                    return true;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }

        private bool checkingComponentLaunch(string path, string nameFile, string nameProcess)
        {
            Process process = null;
            try
            {
                process = Process.Start(new ProcessStartInfo
                {
                    FileName = path + "\\" + nameFile
                });

            }
            catch
            {
                return false;
            }

            System.Threading.Thread.Sleep(1000);
            if (IsProcessOpen(nameProcess))
            {
                try
                {
                    process.Kill();
                }
                catch
                {
                    Process[] processes = Process.GetProcessesByName(nameProcess);
                    foreach (Process clsProcess in processes)
                    {
                        try
                        {
                            clsProcess.Kill();
                        }
                        catch (Exception e) { Debug.WriteLine("Не удалось убить процесс....");
                        }
                    }
                }

                return true;
            }
            else
            {
                return false;
            }

        }

        private bool checkOPC5Server(bool isInstall)
        {
            bool result = true;

            bool resultFileExe = File.Exists(Constants.standartPathToComponentOPC5ServerFolder + "\\" + Constants.nameFileExeMirOPCCoreService);

            if (isInstall)
            {

                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirOPCCoreService + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceOPC5Server))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirOPCCoreService + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirOPCCoreService + "\".", Color.Red);
                    result = false;
                }
            }

            return result;
        }

        private bool checkOPC5Configurator(bool isInstall)
        {
            bool result = true;

            bool resultFileExe = File.Exists(Constants.standartPathToComponentOPC5ConfiguratorFolder + "\\" + Constants.nameFileExeOPC5Configurator);
            bool resultFileDataSpyExe = File.Exists(Constants.standartPathToComponentOPC5ConfiguratorFolder + "\\" + Constants.nameFileExeOPC5DataSpy);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeOPC5Configurator + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentOPC5ConfiguratorFolder, Constants.nameFileExeOPC5Configurator, Constants.nameProcessOPC5Configurator))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeOPC5Configurator + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileDataSpyExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeOPC5DataSpy + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentOPC5ConfiguratorFolder, Constants.nameFileExeOPC5DataSpy, Constants.nameProcessOPC5DataSpy))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeOPC5DataSpy + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeOPC5Configurator + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDataSpyExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeOPC5DataSpy + "\".", Color.Red);
                    result = false;
                }
            }

            return result;
        }

        private bool checkOPC5Client(bool isInstall)
        {
            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\" + Constants.nameFileExeOPC5Client);
            bool resultFileDapperDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Dapper.dll");
            //bool resultFileEntityFrameworkDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\EntityFramework.dll");
           // bool resultFileEntityFrameworkSqlServerDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\EntityFramework.SqlServer.dll");
            bool resultFileMirAuthClientProxyInterfacesDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.Auth.Client.Proxy.Interfaces.dll");
            bool resultFileMirDataQueuesDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.Data.Queues.dll");
            bool resultFileMirJournalClientDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.Journal.Client.dll");
            bool resultFileMirJournalInterfacesDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.Journal.Interfaces.dll");
          //  bool resultFileCommonStringsDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Common.Strings.dll");
            bool resultFileMirOPCCoreClientDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.OPC.Core.Client.dll");
            bool resultFileMirOPCCoreCommonDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.OPC.Core.Common.dll");
            bool resultFileMirOPCCoreServiceInterfacesDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.OPC.Core.Service.Interfaces.dll");
            bool resultFileMirOPCLicenseModelDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.OPC.License.Model.dll");
            bool resultFileMirWcfBaseClientDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Mir.Wcf.BaseClient.dll");
            bool resultFileNickBuhroTranslitDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\NickBuhro.Translit.dll");
            bool resultFileNLogDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\NLog.dll");
           // bool resultFileOPCBaseDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\OPCBase.dll");
           // bool resultFileSystemDataSQLiteDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\System.Data.SQLite.dll");
           // bool resultFileSystemDataSQLiteEF6Dll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\System.Data.SQLite.EF6.dll");
          //  bool resultFileSystemDataSQLiteLinqDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\System.Data.SQLite.Linq.dll");
            bool resultFileSystemDataSqlServerCeDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\System.Data.SqlServerCe.dll");
           // bool resultFileThreadUtilsDll = File.Exists(Constants.standartPathToComponentOPC5ClientFolder + "\\Thread.Utils.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeOPC5Client + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentOPC5ClientFolder, Constants.nameFileExeOPC5Client, Constants.nameProcessOPC5Client))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeOPC5Client + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileDapperDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Dapper.dll\".", Color.Red);
                    result = false;
                }
               /*
                *if (!resultFileEntityFrameworkDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"EntityFramework.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileEntityFrameworkSqlServerDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"EntityFramework.SqlServer.dll\".", Color.Red);
                    result = false;
                }
                */
                if (!resultFileMirAuthClientProxyInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Auth.Client.Proxy.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Client.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
               /* if (!resultFileCommonStringsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Common.Strings.dll\".", Color.Red);
                    result = false;
                }
                */
                if (!resultFileMirOPCCoreClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.OPC.Core.Client.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirOPCCoreCommonDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.OPC.Core.Common.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirOPCCoreServiceInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.OPC.Core.Service.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirOPCLicenseModelDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.OPC.License.Model.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirWcfBaseClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Wcf.BaseClient.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileNickBuhroTranslitDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"NickBuhro.Translit.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                /*  if (!resultFileOPCBaseDll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"OPCBase.dll\".", Color.Red);
                      result = false;
                  }
                  if (!resultFileSystemDataSQLiteDll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"System.Data.SQLite.dll\".", Color.Red);
                      result = false;
                  }
                  if (!resultFileSystemDataSQLiteEF6Dll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"System.Data.SQLite.EF6.dll\".", Color.Red);
                      result = false;
                  }
                  if (!resultFileSystemDataSQLiteLinqDll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"System.Data.SQLite.Linq.dll\".", Color.Red);
                      result = false;
                  }
                   if (!resultFileThreadUtilsDll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"Thread.Utils.dll\".", Color.Red);
                      result = false;
                  }
                  */
                if (!resultFileSystemDataSqlServerCeDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"System.Data.SqlServerCe.dll\".", Color.Red);
                    result = false;
                }
               
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeOPC5Client + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDapperDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Dapperc.dll\".", Color.Red);
                    result = false;
                }
             /*   if (resultFileEntityFrameworkDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"EntityFramework.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileEntityFrameworkSqlServerDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"EntityFramework.SqlServer.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileCommonStringsDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Common.Strings.dll\".", Color.Red);
                    result = false;
                }
                */
                if (resultFileMirAuthClientProxyInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Auth.Client.Proxy.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Client.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
             
                if (resultFileMirOPCCoreClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.OPC.Core.Client.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirOPCCoreCommonDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.OPC.Core.Common.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirOPCCoreServiceInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.OPC.Core.Service.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirOPCLicenseModelDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.OPC.License.Model.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirWcfBaseClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Wcf.BaseClient.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileNickBuhroTranslitDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"NickBuhro.Translit.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                /*  if (resultFileOPCBaseDll)
                  {
                      Debug.WriteLine("Ошибка!!! Присутствует файл \"OPCBase.dll\".", Color.Red);
                      result = false;
                  }
                  if (resultFileSystemDataSQLiteDll)
                  {
                      Debug.WriteLine("Ошибка!!! Присутствует файл \"System.Data.SQLite.dll\".", Color.Red);
                      result = false;
                  }
                  if (resultFileSystemDataSQLiteEF6Dll)
                  {
                      Debug.WriteLine("Ошибка!!! Присутствует файл \"System.Data.SQLite.EF6.dll\".", Color.Red);
                      result = false;
                  }
                  if (resultFileSystemDataSQLiteLinqDll)
                  {
                      Debug.WriteLine("Ошибка!!! Присутствует файл \"System.Data.SQLite.Linq.dll\".", Color.Red);
                      result = false;
                  }
                   if (resultFileThreadUtilsDll)
                  {
                      Debug.WriteLine("Ошибка!!! Присутствует файл \"Thread.Utils.dll\".", Color.Red);
                      result = false;
                  }
                  */
                if (resultFileSystemDataSqlServerCeDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"System.Data.SqlServerCe.dll\".", Color.Red);
                    result = false;
                }
               
            }

            return result;
        }

        private bool checkComponentOPC5(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.OPC5])
            {
                return true;
            }

            bool result = checkOPC5Client(isInstall) && checkOPC5Configurator(isInstall);

            if (currentNameInstaller != NameInstallers.PC_DCS_CLIENT_OPCv5 && currentNameInstaller != NameInstallers.PC_DCS_CLIENT_OPCv3)
            {
                result = result && checkOPC5Server(isInstall);
            }

            if (result)
            {
                Debug.WriteLine("Компонент OPC5 успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент OPC5 провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentServerOm4(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.ServerOm4])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentServerOm4Folder + "\\" + Constants.nameFileExeServerOm4);
            bool resultFileCascadPluginDll = File.Exists(Constants.standartPathToComponentServerOm4Folder + "\\Plugins\\cascadPlugin.dll");
            bool resultFileMdb = File.Exists(Constants.standartPathToComponentServerOm4Folder + "\\OPCServerV4.mdb");
            bool resultFileRegExDll = File.Exists(Constants.standartPathToComponentServerOm4Folder + "\\RegEx.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeServerOm4 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentServerOm4Folder, Constants.nameFileExeServerOm4, Constants.nameProcessServerOm4))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeServerOm4 + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileCascadPluginDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"cascadPlugin.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"OPCServerV4.mdb\".", Color.Red);
                    result = false;
                }
                if (!resultFileRegExDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"RegEx.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeServerOm4 + "\".", Color.Red);
                    result = false;
                }
                if (resultFileCascadPluginDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"cascadPlugin.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"OPCServerV4.mdb\".", Color.Red);
                    result = false;
                }
                if (resultFileRegExDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"RegEx.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент ServerOm4 успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент ServerOm4 провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentTrendX(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.TrendX])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentTrendXFolder + "\\" + Constants.nameFileExeTrendX);
            bool resultFileTrendMDIXExe = File.Exists(Constants.standartPathToComponentTrendXFolder + "\\" + Constants.nameFileExeTrendMDIX);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeTrendX + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentTrendXFolder, Constants.nameFileExeTrendX, Constants.nameProcessTrendX))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeTrendX + "\".", Color.Red);
                        result = false;
                    }
                }

                if (!resultFileTrendMDIXExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeTrendMDIX + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentTrendXFolder, Constants.nameFileExeTrendMDIX, Constants.nameProcessTrendMDIX))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeTrendMDIX + "\".", Color.Red);
                        result = false;
                    }
                }

            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeTrendX + "\".", Color.Red);
                    result = false;
                }

                if (resultFileTrendMDIXExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeTrendMDIX + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент TrendX успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент TrendX провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentStartUpService(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.StartUpService])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentStartUpServiceFolder + "\\" + Constants.nameFileExeStartUpService);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeStartUpService + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceStartUpService))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeStartUpService + "\".", Color.Red);
                        result = false;
                    }
                }

            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeStartUpService + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент StartUpService успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент StartUpService провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentProjectUpdater(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.ProjectUpdater])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentProjectUpdaterFolder + "\\" + Constants.nameFileExeProjectUpdater);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeProjectUpdater + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentProjectUpdaterFolder, Constants.nameFileExeProjectUpdater, Constants.nameProcessProjectUpdater))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeProjectUpdater + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeProjectUpdater + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент ProjectUpdater успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент ProjectUpdater провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentMirJournalViewer(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.MirJournalViewer])
            {
                return true;
            }
            //Заплатка
            if (!isInstall)
            {
                int i = 0;
                while (i < 3)
                {
                    try
                    {
                        if (Directory.Exists(Constants.standartPathToComponentMirJournalServiceFolder) ||
                            Directory.Exists(Constants.standartPathToComponentMirJournalViewerFolder))
                        {
                            i++;
                            Thread.Sleep(60000);
                            Directory.Delete(Constants.standartPathToComponentMirJournalServiceFolder, true);
                            Directory.Delete(Constants.standartPathToComponentMirJournalViewerFolder, true);
                            i = 3;
                        }
                        else { i = 3; }
                    }
                    catch (Exception e)
                    {
                        Debug.WriteLine("Не получилось удалить папку Journal");
                        Debug.WriteLine("Засыпаем на 30 c.");
                        Thread.Sleep(30000);
                        Debug.WriteLine("Просыпаемся");
                    }
                }
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\" + Constants.nameFileExeMirJournalViewer);
            //bool resultFileCommonStringsDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Common.Strings.dll");
            //bool resultFileCommonStringsDll = true;
            bool resultFileCommonServiceLocatorDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\CommonServiceLocator.dll");
            //bool resultFileDialogsNet47Dll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Dialogs.Net47.dll");
            //bool resultFileDialogsNet47Dll = true;
            bool resultFileGalaSoftMvvmLightDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\GalaSoft.MvvmLight.dll");
            bool resultFileGalaSoftMvvmLightExtrasDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\GalaSoft.MvvmLight.Extras.dll");
            bool resultFileGalaSoftMvvmLightPlatformDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\GalaSoft.MvvmLight.Platform.dll");
            bool resultFileHardcodetWpfTaskbarNotificationDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Hardcodet.Wpf.TaskbarNotification.dll");
            bool resultFileMirDataQueuesDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Mir.Data.Queues.dll");
            bool resultFileMirJournalClientDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Mir.Journal.Client.dll");
            bool resultFileMirJournalInterfacesDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Mir.Journal.Interfaces.dll");
            bool resultFileMirWcfBaseClientDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Mir.Wcf.BaseClient.dll");
            bool resultFileNLogDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\NLog.dll");
            bool resultFileSyncfusionCompressionBaseDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Syncfusion.Compression.Base.dll");
            bool resultFileSyncfusionLicensingDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Syncfusion.Licensing.dll");
            bool resultFileSyncfusionXlsIOBaseDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Syncfusion.XlsIO.Base.dll");
            bool resultFileSystemWindowsInteractivityDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\System.Windows.Interactivity.dll");
           // bool resultFileThreadUtilsDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Thread.Utils.dll");
            //bool resultFileThreadUtilsDll = true;
            bool resultFileXceedWpfAvalonDockDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.AvalonDock.dll");
            bool resultFileXceedWpfAvalonDockThemesAeroDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.AvalonDock.Themes.Aero.dll");
            bool resultFileXceedWpfAvalonDockThemesMetroDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.AvalonDock.Themes.Metro.dll");
            bool resultFileXceedWpfAvalonDockThemesVS2010Dll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.AvalonDock.Themes.VS2010.dll");
            bool resultFileXceedWpfDataGridDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.DataGrid.dll");
            bool resultFileXceedWpfToolkitDll = File.Exists(Constants.standartPathToComponentMirJournalViewerFolder + "\\Xceed.Wpf.Toolkit.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirJournalViewer + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentMirJournalViewerFolder, Constants.nameFileExeMirJournalViewer, Constants.nameProcessMirJournalViewer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirJournalViewer + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileXceedWpfToolkitDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.Toolkit.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileXceedWpfDataGridDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.DataGrid.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileXceedWpfAvalonDockThemesVS2010Dll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.AvalonDock.Themes.VS2010.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileXceedWpfAvalonDockThemesMetroDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.AvalonDock.Themes.Metro.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileXceedWpfAvalonDockThemesAeroDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.AvalonDock.Themes.Aero.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileXceedWpfAvalonDockDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Xceed.Wpf.AvalonDock.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileSystemWindowsInteractivityDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"System.Windows.Interactivity.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileSyncfusionXlsIOBaseDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Syncfusion.XlsIO.Base.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileSyncfusionLicensingDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Syncfusion.Licensing.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileSyncfusionCompressionBaseDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Syncfusion.Compression.Base.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirWcfBaseClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Wcf.BaseClient.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileGalaSoftMvvmLightExtrasDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"GalaSoft.MvvmLight.Extras.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileGalaSoftMvvmLightPlatformDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"GalaSoft.MvvmLight.Platform.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileHardcodetWpfTaskbarNotificationDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Hardcodet.Wpf.TaskbarNotification.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Client.dll\".", Color.Red);
                    result = false;
                }
               /* if (!resultFileCommonStringsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Common.Strings.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileDialogsNet47Dll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Dialogs.Net47.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileThreadUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Thread.Utils.dll\".", Color.Red);
                    result = false;
                }
                */
                if (!resultFileCommonServiceLocatorDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"CommonServiceLocator.dll\".", Color.Red);
                    result = false;
                }
               
                if (!resultFileGalaSoftMvvmLightDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"GalaSoft.MvvmLight.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
               
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirJournalViewer + "\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfToolkitDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.Toolkit.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfDataGridDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.DataGrid.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfAvalonDockThemesVS2010Dll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.AvalonDock.Themes.VS2010.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfAvalonDockThemesMetroDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.AvalonDock.Themes.Metro.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfAvalonDockThemesAeroDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.AvalonDock.Themes.Aero.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileXceedWpfAvalonDockDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Xceed.Wpf.AvalonDock.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileSystemWindowsInteractivityDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"System.Windows.Interactivity.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileSyncfusionXlsIOBaseDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Syncfusion.XlsIO.Base.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileSyncfusionLicensingDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Syncfusion.Licensing.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileSyncfusionCompressionBaseDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Syncfusion.Compression.Base.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirWcfBaseClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Wcf.BaseClient.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileGalaSoftMvvmLightExtrasDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GalaSoft.MvvmLight.Extras.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileGalaSoftMvvmLightPlatformDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GalaSoft.MvvmLight.Platform.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileHardcodetWpfTaskbarNotificationDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Hardcodet.Wpf.TaskbarNotification.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalClientDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Client.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileCommonServiceLocatorDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"CommonServiceLocator.dll\".", Color.Red);
                    result = false;
                }
                /*if (resultFileDialogsNet47Dll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Dialogs.Net47.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileCommonStringsDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Common.Strings.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileThreadUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Thread.Utils.dll\".", Color.Red);
                    result = false;
                }
                */
                if (resultFileGalaSoftMvvmLightDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GalaSoft.MvvmLight.dll\".", Color.Red);
                    result = false;
                }
               
                if (resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                
            }

            if (result)
            {
                Debug.WriteLine("Компонент MirJournalViewer успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент MirJournalViewer провалил проверку.", Color.Red);
            }



            return result;
        }

        private bool checkComponentMirJournalService(NameInstallers currentNameInstaller, bool isInstall)


        {
           
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.MirJournalService])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\" + Constants.nameFileExeMirJournalService);
            bool resultFileDapperDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Dapper.dll");
            bool resultFileEntityFrameworkDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\EntityFramework.dll");
            bool resultFileEntityFrameworkSqlServerDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\EntityFramework.SqlServer.dll");
            bool resultFileMirDataQueuesDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Mir.Data.Queues.dll");
            bool resultFileMirJournalInterfacesDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Mir.Journal.Interfaces.dll");
            bool resultFileMirJournalModelDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Mir.Journal.Model.dll");
          //  bool resultFileMirUtilsDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Mir.Utils.dll");
            bool resultFileNetstandardDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\netstandard.dll");
            bool resultFileNLogDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\NLog.dll");
            //bool resultFileThreadUtilsDll = File.Exists(Constants.standartPathToComponentMirJournalServiceFolder + "\\Thread.Utils.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirJournalService + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceMirJournalService))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirJournalService + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileDapperDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Dapper.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileEntityFrameworkDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"EntityFramework.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileEntityFrameworkSqlServerDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"EntityFramework.SqlServer.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMirJournalModelDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Journal.Model.dll\".", Color.Red);
                    result = false;
                }
                /*if (!resultFileMirUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Utils.dll\".", Color.Red);
                    result = false;
                }
                */
                if (!resultFileNetstandardDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"netstandard.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                /*if (!resultFileThreadUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Thread.Utils.dll\".", Color.Red);
                    result = false;
                }
                */
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirJournalService + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDapperDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Dapper.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileEntityFrameworkDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"EntityFramework.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileEntityFrameworkSqlServerDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"EntityFramework.SqlServer.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirDataQueuesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Data.Queues.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMirJournalModelDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Journal.Model.dll\".", Color.Red);
                    result = false;
                }
                /*   if (resultFileMirUtilsDll)
                   {
                       Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Utils.dll\".", Color.Red);
                       result = false;
                 }
                  */
                if (resultFileNetstandardDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"netstandard.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                /*  if (resultFileThreadUtilsDll)
                  {
                      Debug.WriteLine("Ошибка!!! Отсутствует файл \"Thread.Utils.dll\".", Color.Red);
                      result = false;
                  }
                   */
            }


            if (result)
            {
                Debug.WriteLine("Компонент MirJournalService успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент MirJournalService провалил проверку.", Color.Red);
            }


            return result;
        }

        private bool checkComponentMirAuthClientProxy(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.MirAuthClientProxy])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentMirAuthClientProxyFolder + "\\" + Constants.nameFileExeMirAuthClientProxy);
            bool resultFileMirAuthClientProxyInterfacesDll = File.Exists(Constants.standartPathToComponentMirAuthClientProxyFolder + "\\Mir.Auth.Client.Proxy.Interfaces.dll");
            bool resultFileNLogDll = File.Exists(Constants.standartPathToComponentMirAuthClientProxyFolder + "\\NLog.dll");
            bool resultFileThreadUtilsDll = File.Exists(Constants.standartPathToComponentMirAuthClientProxyFolder + "\\Thread.Utils.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirAuthClientProxy + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentMirAuthClientProxyFolder, Constants.nameFileExeMirAuthClientProxy, Constants.nameProcessMirAuthClientProxy))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirAuthClientProxy + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMirAuthClientProxyInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Mir.Auth.Client.Proxy.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileThreadUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Thread.Utils.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirAuthClientProxy + "\".", Color.Red);
                    result = false;
                }

                if (resultFileMirAuthClientProxyInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Mir.Auth.Client.Proxy.Interfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileNLogDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"NLog.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileThreadUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Thread.Utils.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент MirAuthClientProxy успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент MirAuthClientProxy провалил проверку.", Color.Red);
            }


            return result;
        }

        private bool checkComponentJournalSystem(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.JournalSystem])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentJournalSystemFolder + "\\" + Constants.nameFileExeJournalSystem);
            bool resultFileJournalViewerExe = File.Exists(Constants.standartPathToComponentJournalSystemFolder + "\\" + Constants.nameFileExeJournalViewer);
            bool resultFileMdb = File.Exists(Constants.standartPathToComponentJournalSystemFolder + "\\Reserve.mdb");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeJournalSystem + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceJournalService))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeGPSServer + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileJournalViewerExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeJournalViewer + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentJournalSystemFolder, Constants.nameFileExeJournalViewer, Constants.nameProcessJournalViewer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeJournalViewer + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Reserve.mdb\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeJournalSystem + "\".", Color.Red);
                    result = false;
                }
                if (resultFileJournalViewerExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeJournalViewer + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Reserve.mdb\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент JournalSystem успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент JournalSystem провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentHotReserv(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.HotReserv])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\" + Constants.nameFileExeHotReserv);
            bool resultFileServiceSynchExe = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\" + Constants.nameFileExeServiceSynch);
            bool resultFileAccessDll = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\Access.dll");
            bool resultFileAccessInterfacesDll = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\AccessInterfaces.dll");
            bool resultFileEnergyResSynchDll = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\EnergyResSynch.dll");
            bool resultFileUtilsDll = File.Exists(Constants.standartPathToComponentHotReservFolder + "\\Utils.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeHotReserv + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentHotReservFolder, Constants.nameFileExeHotReserv, Constants.nameProcessHotReserv))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeHotReserv + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileServiceSynchExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeServiceSynch + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceServiceSynch))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeServiceSynch + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileAccessDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Access.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileAccessInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AccessInterfaces.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileEnergyResSynchDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"EnergyResSynch.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Utils.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeHotReserv + "\".", Color.Red);
                    result = false;
                }
                if (resultFileAccessDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Access.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileAccessInterfacesDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AccessInterfaces.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileEnergyResSynchDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"EnergyResSynch.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileUtilsDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Utils.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент HotReserv успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент HotReserv провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentGuruxDLMS(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.GuruxDLMS])
            {
                return true;
            }

            bool result = true;
            bool resultFileDll = File.Exists(Constants.standartPathToComponentGPSServerFolder + "\\GuruxDLMS2.dll");

            if (isInstall)
            {
                if (resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GuruxDLMS2.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GuruxDLMS2.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент GuruxDLMS успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент GuruxDLMS провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentGPSServer(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.GPSServer])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentGPSServerFolder + "\\" + Constants.nameFileExeGPSServer);
            bool resultFileDll = File.Exists(Constants.standartPathToComponentGPSServerFolder + "\\GPSCnfg.dll");
            bool resultFileMsc = File.Exists(Constants.standartPathToComponentGPSServerFolder + "\\GPSCnfg.msc");
            bool resultFileExeMonitorGPS = File.Exists(Constants.standartPathToComponentGPSServerFolder + "\\" + Constants.nameFileExeMonitorGPS);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeGPSServer + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceGPSServer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeGPSServer + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileExeMonitorGPS)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMonitorGPS + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentGPSServerFolder, Constants.nameFileExeMonitorGPS, Constants.nameProcessMonitorGPS))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMonitorGPS + "\".", Color.Red);
                        result = false;
                    }
                }

                if (!resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"GPSCnfg.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"GPSCnfg.msc\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeGPSServer + "\".", Color.Red);
                    result = false;
                }
                if (resultFileExeMonitorGPS)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMonitorGPS + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GPSCnfg.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"GPSCnfg.msc\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент GPSServer успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент GPSServer провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentGoldenWay(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.GoldenWay])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentGoldenWayFolder + "\\" + Constants.nameFileExeGoldenWay);
            bool resultFileCommlogMdb = File.Exists(Constants.standartPathToComponentGoldenWayFolder + "\\commlog.mdb");
            bool resultFileGwconfigMdb = File.Exists(Constants.standartPathToComponentGoldenWayFolder + "\\gwconfig.mdb");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeCascade2 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentGoldenWayFolder, Constants.nameFileExeGoldenWay, Constants.nameProcessGoldenWay))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeGoldenWay + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileCommlogMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"commlog.mdb\".", Color.Red);
                    result = false;
                }
                if (!resultFileGwconfigMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"gwconfig.mdb\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeGoldenWay + "\".", Color.Red);
                    result = false;
                }
                if (resultFileCommlogMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"commlog.mdb\".", Color.Red);
                    result = false;
                }
                if (resultFileGwconfigMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"gwconfig.mdb\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент GoldenWay успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент GoldenWay провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentEnergyRes(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.EnergyRes])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeEnergyRes);
            bool resultFileAppConfMsc = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\AppConf.msc");
            bool resultFileAccountExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeAccount);
            bool resultFileAtsImpExptExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeAtsImpExpt);
            bool resultFileAutoUpdtExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeAutoUpdt);
            bool resultFileCalcPowersExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeCalcPowers);
            bool resultFileMirImpExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeMirImpExp);
            bool resultFileReplSvcExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeReplSvc);
            bool resultFileReports2Exe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeReports2);
            bool resultFileScktSrvrExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeScktSrvr);
            bool resultFileMirMailAtsExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeMirMailAts);
            bool resultFileSpecificNormExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeSpecificNorm);
            bool resultFileTidyExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeTidy);
            bool resultFileServiceDataCaptureExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileExeServiceDataCapture);
            bool resultFileWebServExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileWebServ);
            bool resultFileWatchDogExe = File.Exists(Constants.standartPathToComponentEnergyResFolder + "\\" + Constants.nameFileWatchDog);
            bool resultFileRobustProxyAppExe = File.Exists(Constants.standartPathToComponentRobustProxyAppFolder + "\\" + Constants.nameFileRobustProxyApp);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeEnergyRes + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeEnergyRes, Constants.nameProcessEnergyRes))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeEnergyRes + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileAppConfMsc)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AppConf.msc\".", Color.Red);
                    result = false;
                }
                if (!resultFileAccountExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAccount + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeAccount, Constants.nameProcessAccount))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAccount + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileAtsImpExptExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAtsImpExpt + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeAtsImpExpt, Constants.nameProcessAtsImpExpt))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAtsImpExpt + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileAutoUpdtExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAutoUpdt + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeAutoUpdt, Constants.nameProcessAutoUpdt))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAutoUpdt + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileCalcPowersExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeCalcPowers + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeCalcPowers, Constants.nameProcessCalcPowers))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeCalcPowers + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMirImpExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirImpExp + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeMirImpExp, Constants.nameProcessMirImpExp))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirImpExp + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileReplSvcExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeReplSvc + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceReplication))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeReplSvc + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileRobustProxyAppExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileRobustProxyApp + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceRobustProxyApp))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileRobustProxyApp + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileReports2Exe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeReports2 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeReports2, Constants.nameProcessReports2))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeReports2 + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileScktSrvrExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeScktSrvr + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceSocketServer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeScktSrvr + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMirMailAtsExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeMirMailAts + "\".", Color.Red);
                    result = false;
                }
                if (!resultFileSpecificNormExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeSpecificNorm + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeSpecificNorm, Constants.nameProcessSpecificNorm))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeSpecificNorm + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileTidyExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeTidy + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEnergyResFolder, Constants.nameFileExeTidy, Constants.nameProcessTidy))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeTidy + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileServiceDataCaptureExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeServiceDataCapture + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceSDC))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeServiceDataCapture + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileWebServExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileWebServ + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceWebServer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileWebServ + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileWatchDogExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileWatchDog + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceSWatchDog))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileWatchDog + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeEnergyRes + "\".", Color.Red);
                    result = false;
                }
                if (resultFileAppConfMsc)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AppConf.msc\".", Color.Red);
                    result = false;
                }
                if (resultFileAccountExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAccount + "\".", Color.Red);
                    result = false;
                }
                if (resultFileAtsImpExptExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAtsImpExpt + "\".", Color.Red);
                    result = false;
                }
                if (resultFileRobustProxyAppExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileRobustProxyApp + "\".", Color.Red);
                    result = false;
                }
                if (resultFileAutoUpdtExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAutoUpdt + "\".", Color.Red);
                    result = false;
                }
                if (resultFileCalcPowersExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeCalcPowers + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMirImpExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirImpExp + "\".", Color.Red);
                    result = false;
                }
                if (resultFileReplSvcExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeReplSvc + "\".", Color.Red);
                    result = false;
                }
                if (resultFileReports2Exe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeReports2 + "\".", Color.Red);
                    result = false;
                }
                if (resultFileScktSrvrExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeScktSrvr + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMirMailAtsExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeMirMailAts + "\".", Color.Red);
                    result = false;
                }
                if (resultFileSpecificNormExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeSpecificNorm + "\".", Color.Red);
                    result = false;
                }
                if (resultFileTidyExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeTidy + "\".", Color.Red);
                    result = false;
                }
                if (resultFileServiceDataCaptureExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeServiceDataCapture + "\".", Color.Red);
                    result = false;
                }
                if (resultFileWebServExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileWebServ + "\".", Color.Red);
                    result = false;
                }
                if (resultFileWatchDogExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileWatchDog + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент EnergyRes успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент EnergyRes провалил проверку.", Color.Red);
            }

            return true;
        }

        private bool checkComponentEchelon(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.Echelon])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentEchelonFolder + "\\" + Constants.nameFileExeEchelon);
            bool resultFileSec_dll = File.Exists(Constants.standartPathToComponentEchelonFolder + "\\HelperComponents\\sec_dll.dll");
            bool resultFileMIRCardsDialogDll = File.Exists(Constants.standartPathToComponentEchelonFolder + "\\HelperComponents\\MIRCardsDialog.dll");
            bool resultFileMirSplashProjectExe = File.Exists(Constants.standartPathToComponentEchelonFolder + "\\HelperComponents\\MirSplash\\" + Constants.nameFileExeMirSplashProject);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeEchelon + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEchelonFolder, Constants.nameFileExeEchelon, Constants.nameProcessEchelon))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeEchelon + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMirSplashProjectExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"MirSplashProject.exe\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentEchelonFolder + "\\HelperComponents\\MirSplash", Constants.nameFileExeMirSplashProject, Constants.nameProcessMirSplashProject))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeMirSplashProject + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileSec_dll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"sec_dll.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMIRCardsDialogDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"MIRCardsDialog.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeEchelon + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMirSplashProjectExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"MirSplashProject.exe\".", Color.Red);
                    result = false;
                }
                if (resultFileSec_dll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"sec_dll.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMIRCardsDialogDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"MIRCardsDialog.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент Echelon успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент Echelon провалил проверку.", Color.Red);
            }
            return result;
        }

        private bool checkComponentControlCenterAuth(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.ControlCenterAuth])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentControlCenterAuthFolder + "\\" + Constants.nameFileExeControlCenterAuth);
            bool resultFileMdb = File.Exists(Constants.standartPathToComponentControlCenterAuthFolder + "\\starter.mdb");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeCascade2 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentControlCenterAuthFolder, Constants.nameFileExeControlCenterAuth, Constants.nameProcessControlCenterAuth))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeControlCenterAuth + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"starter.mdb\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeControlCenterAuth + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"starter.mdb\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент ControlCenterAuth успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент ControlCenterAuth провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentDCOMConfig(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.DCOMConfig])
            {
                return true;
            }
            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentDCOMConfigFolder + "\\" + Constants.nameFileExeDCOMConfig);
            bool resultFileDComPermExe = File.Exists(Constants.standartPathToComponentDCOMConfigFolder + "\\" + Constants.nameFileExeDComPerm);
            bool resultFileRunCfgExe = File.Exists(Constants.standartPathToComponentDCOMConfigFolder + "\\" + Constants.nameFileExeRunCfg);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeDCOMConfig + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentDCOMConfigFolder, Constants.nameFileExeDCOMConfig, Constants.nameProcessConfigureDCOM))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeDCOMConfig + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileDComPermExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeDComPerm + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentDCOMConfigFolder, Constants.nameFileExeDComPerm, Constants.nameProcessDComPerm))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeDComPerm + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileRunCfgExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeRunCfg + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentDCOMConfigFolder, Constants.nameFileExeRunCfg, Constants.nameProcessRunCfg))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeRunCfg + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeDCOMConfig + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDComPermExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeDComPerm + "\".", Color.Red);
                    result = false;
                }
                if (resultFileRunCfgExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeRunCfg + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент DCOMConfig успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент DCOMConfig провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentOPCServerV30(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.OPCServerV30])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentOPCServerV30Folder + "\\" + Constants.nameFileExeServerOm3);
            bool resultFileDataSpyExe = File.Exists(Constants.standartPathToComponentOPCServerV30Folder + "\\" + Constants.nameFileExeDataSpy);
            bool resultFileMirDrvDLL = File.Exists(Constants.standartPathToComponentOPCServerV30Folder + "\\MirDrv.dll");
            bool resultFileMsgBusDLL = File.Exists(Constants.standartPathToComponentOPCServerV30Folder + "\\MsgBus.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeServerOm3 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentOPCServerV30Folder, Constants.nameFileExeServerOm3, Constants.nameProcessServerOm3))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeServerOm3 + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileDataSpyExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeDataSpy + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentOPCServerV30Folder, Constants.nameFileExeDataSpy, Constants.nameProcessDataSpy))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeDataSpy + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMirDrvDLL)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"MirDrv.dll\".", Color.Red);
                    result = false;
                }
                if (!resultFileMsgBusDLL)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"MsgBus.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeServerOm3 + "\".", Color.Red);
                    result = false;
                }
                if (resultFileDataSpyExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeDataSpy + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMirDrvDLL)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"MirDrv.dll\".", Color.Red);
                    result = false;
                }
                if (resultFileMsgBusDLL)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"MsgBus.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент OPCServerV30 успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент OPCServerV30 провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentNZIFConverter(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.NZIFConverter])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentNZIFConverterFolder + "\\" + Constants.nameFileExeNZIFConverter);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeNZIFConverter + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentNZIFConverterFolder, Constants.nameFileExeNZIFConverter, Constants.nameProcessNZIFConverter))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeNZIFConverter + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeNZIFConverter + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент NZIFConverter успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент NZIFConverter провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentAristo(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.Aristo])
            {
                return true;
            }
            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentAristoFolder + "\\" + Constants.nameFileExeAristo);

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAristo + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentAristoFolder, Constants.nameFileExeAristo, Constants.nameProcessAristo))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAristo + "\".", Color.Red);
                        result = false;
                    }
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAristo + "\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент Aristo успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент Aristo провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentCascade2(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.Cascade2])
            {
                return true;
            }
            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentCascade2Folder + "\\" + Constants.nameFileExeCascade2);
            bool resultFileMdb = File.Exists(Constants.standartPathToComponentCascade2Folder + "\\config.mdb");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeCascade2 + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!checkingComponentLaunch(Constants.standartPathToComponentCascade2Folder, Constants.nameFileExeCascade2, Constants.nameProcessCascade2))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeCascade2 + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"config.mdb\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeCascade2 + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"config.mdb\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент Cascade2 успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент Cascade2 провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentAlarmViewer(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.AlarmViewer])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentAlarmViewerFolder + "\\" + Constants.nameFileExeAlarmView);
            bool resultFileOcx = File.Exists(Constants.standartPathToComponentAlarmViewerFolder + "\\AlarmView.ocx");
            bool resultFileTlb = File.Exists(Constants.standartPathToComponentAlarmViewerFolder + "\\CustomAction.tlb");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAlarmView + "\".", Color.Red);
                    result = false;
                }
                else
                {
                   if (!checkingComponentLaunch(Constants.standartPathToComponentAlarmViewerFolder, Constants.nameFileExeAlarmView, Constants.nameProcessAlarmView))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAlarmView + "\".", Color.Red);
                        result = false;
                    }
                    
                }
                if (!resultFileOcx)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AlarmView.ocx\".", Color.Red);
                    result = false;
                }
                if (!resultFileTlb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"CustomAction.tlb\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAlarmView + "\".", Color.Red);
                    result = false;
                }
                if (resultFileOcx)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AlarmView.ocx\".", Color.Red);
                    result = false;
                }
                if (resultFileTlb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"CustomAction.tlb\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент AlarmViewer успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент AlarmViewer провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentAuthServer(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.AuthServer])
            {
                return true;
            }

            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentAuthServerFolder + "\\" + Constants.nameFileExeAuthServer);
            bool resultFileMsc = File.Exists(Constants.standartPathToComponentAuthServerFolder + "\\AuthCnfg.msc");
            bool resultFileDll = File.Exists(Constants.standartPathToComponentAuthServerFolder + "\\AuthCnfg.dll");

            if (isInstall)
            {
                if (currentNameInstaller != NameInstallers.PC_DCS_CLIENT_OPCv3 && currentNameInstaller != NameInstallers.PC_DCS_CLIENT_OPCv5)
                {
                    if (!resultFileExe)
                    {
                        Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAuthServer + "\".");
                        result = false;
                    }
                    else
                    {
                        if (!checkingComponentLaunch(Constants.standartPathToComponentAuthServerFolder, Constants.nameFileExeAuthServer, Constants.nameProcessAuthServer))
                        {
                            Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAuthServer + "\".");
                            result = false;
                        }
                    }
                }
                if (!resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AuthCnfg.msc\".");
                    result = false;
                }
                if (!resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AuthCnfg.dll\".");
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAuthServer + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AuthCnfg.msc\".", Color.Red);
                    result = false;
                }
                if (resultFileDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AuthCnfg.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент AuthServer успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент AuthServer провалил проверку.", Color.Red);
            }

            return result;
        }

        private bool checkComponentAlarmServer(NameInstallers currentNameInstaller, bool isInstall)
        {
            if (isInstall && !installedComponents[(int)currentNameInstaller][(int)AllComponents.AlarmServer])
            {
                return true;
            }


            bool result = true;
            bool resultFileExe = File.Exists(Constants.standartPathToComponentAlarmServerFolder + "\\" + Constants.nameFileExeAlarmServer);
            bool resultFileMdb = File.Exists(Constants.standartPathToComponentAlarmServerFolder + "\\Reserve.mdb");
            bool resultFileMsc = File.Exists(Constants.standartPathToComponentAlarmServerFolder + "\\AlarmCfg.msc");
            bool resultFileCfgDll = File.Exists(Constants.standartPathToComponentAlarmServerFolder + "\\AlarmCfg.dll");

            if (isInstall)
            {
                if (!resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"" + Constants.nameFileExeAlarmServer + "\".", Color.Red);
                    result = false;
                }
                else
                {
                    if (!IsServiceInstalled(Constants.nameServiceAlarmServer))
                    {
                        Debug.WriteLine("Ошибка!!! Возникли проблемы с запуском файла \"" + Constants.nameFileExeAlarmServer + "\".", Color.Red);
                        result = false;
                    }
                }
                if (!resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"Reserve.mdb\".", Color.Red);
                    result = false;
                }
                if (!resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AlarmCfg.msc\".", Color.Red);
                    result = false;
                }
                if (!resultFileCfgDll)
                {
                    Debug.WriteLine("Ошибка!!! Отсутствует файл \"AlarmCfg.dll\".", Color.Red);
                    result = false;
                }
            }
            else
            {
                if (resultFileExe)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"" + Constants.nameFileExeAlarmServer + "\".", Color.Red);
                    result = false;
                }
                if (resultFileMdb)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"Reserve.mdb\".", Color.Red);
                    result = false;
                }
                if (resultFileMsc)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AlarmCfg.msc\".", Color.Red);
                    result = false;
                }
                if (resultFileCfgDll)
                {
                    Debug.WriteLine("Ошибка!!! Присутствует файл \"AlarmCfg.dll\".", Color.Red);
                    result = false;
                }
            }

            if (result)
            {
                Debug.WriteLine("Компонент AlarmServer успешно прошел проверку.");
            }
            else
            {
                Debug.WriteLine("Компонент AlarmServer провалил проверку.", Color.Red);
            }
            return result;
        }

        static void deleteFolder(string folder)
        {
            try
            {
                //Класс DirectoryInfo как раз позволяет работать с папками. Создаём объект этого
                //класса, в качестве параметра передав путь до папки.
                DirectoryInfo di = new DirectoryInfo(folder);
                //Создаём массив дочерних вложенных директорий директории di
                DirectoryInfo[] diA = di.GetDirectories();
                //Создаём массив дочерних файлов директории di
                FileInfo[] fi = di.GetFiles();
                //В цикле пробегаемся по всем файлам директории di и удаляем их
                foreach (FileInfo f in fi)
                {
                    f.Delete();
                }
                //В цикле пробегаемся по всем вложенным директориям директории di 
                foreach (DirectoryInfo df in diA)
                {
                    //Как раз пошла рекурсия
                    deleteFolder(df.FullName);
                    //Если в папке нет больше вложенных папок и файлов - удаляем её,
                    if (df.GetDirectories().Length == 0 && df.GetFiles().Length == 0) df.Delete();
                }
            }
            //Начинаем перехватывать ошибки
            //DirectoryNotFoundException - директория не найдена
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine("Директория не найдена. Ошибка: " + ex.Message);
            }
            //UnauthorizedAccessException - отсутствует доступ к файлу или папке
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Отсутствует доступ. Ошибка: " + ex.Message);
            }
            //Во всех остальных случаях
            catch (Exception ex)
            {
                Console.WriteLine("Произошла ошибка. Обратитесь к администратору. Ошибка: " + ex.Message);
            }
        }

        private void checkcomponentDeleteAndInstall(NameInstallers currentNameInstaller)
        {
            
            if (currentNameInstaller == NameInstallers.PC_DCS_OPCv5)
            {
                Debug.WriteLine("Удаляю компонент OPC5.");
                deleteComponent(Constants.nameComponentFeatureOPC5, currentNameInstaller);
                Debug.WriteLine("Компонент OPC5 удален начинаю проверку.");
               Assert.IsTrue(checkComponentOPC5(currentNameInstaller, Constants.unistall));
                //Assert.IsTrue(checkComponentAuthServer(currentNameInstaller, Constants.unistall));
                
                Debug.WriteLine("Устанавливаю компонент OPC5.");
                InstallComponent(Constants.nameComponentFeatureOPC5, currentNameInstaller);
                Assert.IsTrue(checkComponentOPC5(currentNameInstaller, Constants.install));
                Assert.IsTrue(checkComponentAuthServer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Journal.");
                deleteComponent(Constants.nameComponentFeatureJournal, currentNameInstaller);
                Assert.IsTrue(checkComponentMirJournalService(currentNameInstaller, Constants.unistall));
                Assert.IsTrue(checkComponentMirJournalViewer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Journal.");
                InstallComponent(Constants.nameComponentFeatureJournal, currentNameInstaller);
                Assert.IsTrue(checkComponentMirJournalService(currentNameInstaller, Constants.install));
                Assert.IsTrue(checkComponentMirJournalViewer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ServerOPC4.");
                deleteComponent(Constants.nameComponentFeatureServerOPC4, currentNameInstaller);
                Assert.IsTrue(checkComponentServerOm4(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ServerOPC4.");
                InstallComponent(Constants.nameComponentFeatureServerOPC4, currentNameInstaller);
                Assert.IsTrue(checkComponentServerOm4(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ServerOPC4.");
                deleteComponent(Constants.nameComponentFeatureJournalSystem, currentNameInstaller);
                Assert.IsTrue(checkComponentJournalSystem(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ServerOPC4.");
                InstallComponent(Constants.nameComponentFeatureJournalSystem, currentNameInstaller);
                Assert.IsTrue(checkComponentJournalSystem(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент AlarmServer.");
                deleteComponent(Constants.nameComponentFeatureAlarmServer, currentNameInstaller);
                Assert.IsTrue(checkComponentAlarmServer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент AlarmServer.");
                InstallComponent(Constants.nameComponentFeatureAlarmServer, currentNameInstaller);
                Assert.IsTrue(checkComponentAlarmServer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент AlarmViewer.");
                deleteComponent(Constants.nameComponentFeatureAlarmViewer, currentNameInstaller);

                Assert.IsTrue(checkComponentAlarmViewer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент AlarmViewer.");
                InstallComponent(Constants.nameComponentFeatureAlarmViewer, currentNameInstaller);
                Assert.IsTrue(checkComponentAlarmViewer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент TrendX.");
                deleteComponent(Constants.nameComponentFeatureTrendX, currentNameInstaller);
                Assert.IsTrue(checkComponentTrendX(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент TrendX.");
                InstallComponent(Constants.nameComponentFeatureTrendX, currentNameInstaller);
                Assert.IsTrue(checkComponentTrendX(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент EnergyCalc.");
                deleteComponent(Constants.nameComponentFeatureEnergyCalc, currentNameInstaller);
                Assert.IsTrue(checkComponentEnergyRes(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент EnergyCalc.");
                InstallComponent(Constants.nameComponentFeatureEnergyCalc, currentNameInstaller);
                Assert.IsTrue(checkComponentEnergyRes(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Reservation.");
                deleteComponent(Constants.nameComponentFeatureReservation, currentNameInstaller);
                Assert.IsTrue(checkComponentHotReserv(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Reservation.");
                InstallComponent(Constants.nameComponentFeatureReservation, currentNameInstaller);
                Assert.IsTrue(checkComponentHotReserv(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент GPSService.");
                deleteComponent(Constants.nameComponentFeatureGPSService, currentNameInstaller);
                Assert.IsTrue(checkComponentGPSServer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент GPSService.");
                InstallComponent(Constants.nameComponentFeatureGPSService, currentNameInstaller);
                Assert.IsTrue(checkComponentGPSServer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ControlCenter.");
                deleteComponent(Constants.nameComponentFeatureControlCenter, currentNameInstaller);
                Assert.IsTrue(checkComponentControlCenterAuth(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ControlCenter.");
                InstallComponent(Constants.nameComponentFeatureControlCenter, currentNameInstaller);
                Assert.IsTrue(checkComponentControlCenterAuth(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент OPCCascade.");
                deleteComponent(Constants.nameComponentFeatureOPCCascade, currentNameInstaller);
                Assert.IsTrue(checkComponentGoldenWay(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент OPCCascade.");
                InstallComponent(Constants.nameComponentFeatureOPCCascade, currentNameInstaller);
                Assert.IsTrue(checkComponentGoldenWay(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Cascade2.");
                deleteComponent(Constants.nameComponentFeatureCascade2, currentNameInstaller);
                Assert.IsTrue(checkComponentCascade2(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Cascade2.");
                InstallComponent(Constants.nameComponentFeatureCascade2, currentNameInstaller);
                Assert.IsTrue(checkComponentCascade2(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Echelon.");
                deleteComponent(Constants.nameComponentFeatureEchelon, currentNameInstaller);
                Assert.IsTrue(checkComponentEchelon(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Echelon.");
                InstallComponent(Constants.nameComponentFeatureEchelon, currentNameInstaller);
                Assert.IsTrue(checkComponentEchelon(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ProjectUpdater.");
                deleteComponent(Constants.nameComponentFeatureProjectUpdater, currentNameInstaller);
                Assert.IsTrue(checkComponentProjectUpdater(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ProjectUpdater.");
                InstallComponent(Constants.nameComponentFeatureProjectUpdater, currentNameInstaller);
                Assert.IsTrue(checkComponentProjectUpdater(currentNameInstaller, Constants.install));
            }

            if (currentNameInstaller == NameInstallers.PC_DCS_CLIENT_OPCv5)
            {
                Debug.WriteLine("Удаляю компонент AuthServer.");
                deleteComponent(Constants.nameComponentAuthFeature, currentNameInstaller);
               Assert.IsTrue( checkComponentAuthServer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент AuthServer.");
                InstallComponent(Constants.nameComponentAuthFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentAuthServer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент OPC5.");
                deleteComponent(Constants.nameComponentOPC5Feature, currentNameInstaller);
                Assert.IsTrue(checkComponentOPC5(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент OPC5.");
                InstallComponent(Constants.nameComponentOPC5Feature, currentNameInstaller);
                Assert.IsTrue(checkComponentOPC5(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Journal.");
                deleteComponent(Constants.nameComponentJournalFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentMirJournalViewer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Journal.");
                InstallComponent(Constants.nameComponentJournalFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentMirJournalViewer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ServerOPC4.");
                deleteComponent(Constants.nameComponentServerOPC4Feature, currentNameInstaller);
                Assert.IsTrue(checkComponentServerOm4(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ServerOPC4.");
                InstallComponent(Constants.nameComponentServerOPC4Feature, currentNameInstaller);
                Assert.IsTrue(checkComponentServerOm4(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент AlarmViewer.");
                deleteComponent(Constants.nameComponentAlarmViewerFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentAlarmViewer(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент AlarmViewer.");
                InstallComponent(Constants.nameComponentAlarmViewerFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentAlarmViewer(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент TrendX.");
                deleteComponent(Constants.nameComponentTrendXFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentTrendX(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент TrendX.");
                InstallComponent(Constants.nameComponentTrendXFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentTrendX(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ControlCenter.");
                deleteComponent(Constants.nameComponentControlCenterFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentControlCenterAuth(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ControlCenter.");
                InstallComponent(Constants.nameComponentControlCenterFeature, currentNameInstaller);
                Assert.IsTrue(checkComponentControlCenterAuth(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент Echelon.");
                deleteComponent(Constants.nameComponentFeatureEchelon, currentNameInstaller);
                Assert.IsTrue(checkComponentEchelon(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент Echelon.");
                InstallComponent(Constants.nameComponentFeatureEchelon, currentNameInstaller);
                Assert.IsTrue(checkComponentEchelon(currentNameInstaller, Constants.install));

                Debug.WriteLine("Удаляю компонент ProjectUpdater.");
                deleteComponent(Constants.nameComponentFeatureProjectUpdater, currentNameInstaller);
                Assert.IsTrue(checkComponentProjectUpdater(currentNameInstaller, Constants.unistall));
                Debug.WriteLine("Устанавливаю компонент ProjectUpdater.");
                InstallComponent(Constants.nameComponentFeatureProjectUpdater, currentNameInstaller);
                Assert.IsTrue(checkComponentProjectUpdater(currentNameInstaller, Constants.install));
            }
        }

        private bool InstallComponent(string name, NameInstallers currentNameInstaller)
        {
            return SendCommandCMD("/c msiexec /i " + Constants.labelFolderSelection + "\\" + fileNamesInstallers[(int)currentNameInstaller] + " ADDLOCAL=\"" + name + "\" /passive");
        }

        private bool deleteComponent(string name, NameInstallers currentNameInstaller)
        {
            return SendCommandCMD("/c msiexec /i " + Constants.labelFolderSelection + "\\" + fileNamesInstallers[(int)currentNameInstaller] + " REMOVE=\"" + name + "\" /passive");
        }
        public void testcheckComponents(string name) {
            currentNameInstaller = (NameInstallers)Enum.Parse(typeof(NameInstallers), name);
            Debug.WriteLine("Проверяю удаление и установку компонентов по отдельности. ");
                checkcomponentDeleteAndInstall(currentNameInstaller);
                Debug.WriteLine("");
                Thread.Sleep(10000);
                Debug.WriteLine("Проверяю что все на месте. ");
                checkComponents(currentNameInstaller, Constants.install);
                Debug.WriteLine("");
            
        }

        public void testcheckUninstall(string name) {
            
            currentNameInstaller = (NameInstallers)Enum.Parse(typeof(NameInstallers), name);
            Debug.WriteLine("Удаляю программы, установленные инсталлятором \"" + fileNamesInstallers[(int)currentNameInstaller] + "\" .");
            if (!AppUnistall(currentNameInstaller))
            {
                Debug.WriteLine("Не обнаружено файла для удаляения. Дальнейшая проверка не возможна.");
            }
            Debug.WriteLine("");
            Thread.Sleep(10000);
            Debug.WriteLine("Проверяю что все удалилось правильно. ");
            checkComponents(currentNameInstaller, Constants.unistall);
            Debug.WriteLine("");
            
            Debug.WriteLine("Удаляю программы, установленные инсталлятором \"" + fileNamesInstallers[(int)currentNameInstaller] + "\" .");

           // MirPCAsdueAppium mirPCAsdueAppium = new MirPCAsdueAppium();
           // mirPCAsdueAppium.Unstall_All();

            Debug.WriteLine("");
            Thread.Sleep(10000);
            Debug.WriteLine("Проверяю что все удалилось правильно. ");
            checkComponents(currentNameInstaller, Constants.unistall);
            Debug.WriteLine("");
            
        }


        public void installStartProcess(string name)
        {
                     currentNameInstaller= (NameInstallers)Enum.Parse(typeof(NameInstallers), name);



                            //currentNameInstaller = NameInstallers.PC_DCS_OPCv5;
                            //Шаг 1: устанавливаем инсталлятор
                        Debug.WriteLine("<---------------------------------------------------------------------------------------------->");
                            Debug.WriteLine("Проверка инсталлятора \"" + fileNamesInstallers[(int)currentNameInstaller] + "\" .");
                            Debug.WriteLine("Проверяю отсутствие компонентов и файлов перед установкой : ");
                        Thread.Sleep(10000);
                        checkComponents(currentNameInstaller, Constants.unistall);
                            Debug.WriteLine("");

                            if (!AppInstallation(currentNameInstaller))
                            {
                                Debug.WriteLine("Инсталлятор \"" + fileNamesInstallers[(int)currentNameInstaller] + "\" не обнаружен.");
                            }
                            Debug.WriteLine("");
                        Thread.Sleep(10000);
                        Debug.WriteLine("Проверяю правильность установки. ");
                            checkComponents(currentNameInstaller, Constants.install);
                            Debug.WriteLine("");

                        Debug.WriteLine("<---------------------------------------------------------------------------------------------->");

                        
           


            

        }

       

          

        
    }
}
