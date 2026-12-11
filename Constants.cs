namespace Test_PC_ASDUE
{
    static class Constants
    {
        public const int MAX_COUNT_INSTALLERS = 4;
        public const int MAX_COUNT_COMPONENTS_FOR_PC_DCS_OPCv3 = 24;
        public const int MAX_COUNT_COMPONENTS_FOR_PC_DCS_OPCv5 = 24;
        public const int MAX_COUNT_COMPONENTS_FOR_PC_DCS_Client_OPCv3 = 24;
        public const int MAX_COUNT_COMPONENTS_FOR_PC_DCS_Client_OPCv5 = 24;
        public const bool install = true;
        public const bool checkBoxDCSOPC3 = false;
        public const bool checkBoxDCSOPC5 = true;
        public const bool checkBoxClientDCSOPC3 = false;
        public const bool checkBoxClientDCSOPC5 = false;
        public const bool unistall = false;
        public const string labelFolderSelection = "C:\\Test";
        public const string nameFile_PC_DCS_OPCv3 = "PC_DCS_OPCv3.0.exe";
        public const string nameFile_PC_DCS_OPCv5 = "PC_DCS_OPCv5.0.msi";
        public const string nameFile_PC_DCS_Client_OPCv3 = "Client_Mir_ASDU_OPCv3.0.exe";
        public const string nameFile_PC_DCS_Client_OPCv5 = "Client_Mir_ASDU_OPCv5.0_x64.msi";

        public const string standartPathToMirFolderx64 = "C:\\Program Files\\MIR";
        public const string standartPathToMirFolder = "C:\\Program Files (x86)\\MIR";
        public const string standartPathToComponentAlarmServerFolder = "C:\\Program Files (x86)\\MIR\\AlarmServer";
        public const string standartPathToComponentAlarmViewerFolder = "C:\\Program Files (x86)\\MIR\\AlarmViewer";
        public const string standartPathToComponentAuthServerFolder = "C:\\Program Files (x86)\\MIR\\AuthServer";
        public const string standartPathToComponentCascade2Folder = "C:\\Program Files (x86)\\MIR\\Cascade2";
        public const string standartPathToComponentAristoFolder = "C:\\Program Files (x86)\\MIR\\Aristo";
        public const string standartPathToComponentNZIFConverterFolder = "C:\\Program Files (x86)\\MIR\\NZIFConverter"; 
        public const string standartPathToComponentOPCServerV30Folder = "C:\\Program Files (x86)\\MIR\\OPCServerV30";
        public const string standartPathToComponentDCOMConfigFolder = "C:\\Program Files (x86)\\MIR\\DCOMConfig";
        public const string standartPathToComponentControlCenterAuthFolder = "C:\\Program Files (x86)\\MIR\\ControlCenterAuth";
        public const string standartPathToComponentEchelonFolder = "C:\\Program Files (x86)\\MIR\\Echelon";
        public const string standartPathToComponentEnergyResFolder = "C:\\Program Files (x86)\\MIR\\EnergyRes";
        public const string standartPathToComponentRobustProxyAppFolder = "C:\\Program Files (x86)\\MIR\\RobustProxyApp";
        public const string standartPathToComponentGoldenWayFolder = "C:\\Program Files (x86)\\MIR\\GoldenWay";
        public const string standartPathToComponentGPSServerFolder = "C:\\Program Files (x86)\\MIR\\GPSServer";
        public const string standartPathToComponentGuruxDLMSFolder = "C:\\Program Files (x86)\\MIR\\GuruxDLMS";
        public const string standartPathToComponentHotReservFolder = "C:\\Program Files (x86)\\MIR\\HotReserv";
        public const string standartPathToComponentJournalSystemFolder = "C:\\Program Files (x86)\\MIR\\JournalSystem";
        public const string standartPathToComponentMirAuthClientProxyFolder = "C:\\Program Files (x86)\\MIR\\Mir.Auth.Client.Proxy";
        public const string standartPathToComponentMirJournalServiceFolder = "C:\\Program Files (x86)\\MIR\\Mir.Journal.Service";
        public const string standartPathToComponentMirJournalViewerFolder = "C:\\Program Files (x86)\\MIR\\Mir.Journal.Viewer";
        public const string standartPathToComponentOPC5Folder = "C:\\Program Files \\MIR\\OPC5";
        public const string standartPathToComponentOPC5ClientFolder = "C:\\Program Files \\MIR\\OPC5\\Client";
        public const string standartPathToComponentOPC5ConfiguratorFolder = "C:\\Program Files \\MIR\\OPC5\\Configurator";
        public const string standartPathToComponentOPC5ServerFolder = "C:\\Program Files \\MIR\\OPC5\\Server";
        public const string standartPathToComponentProjectUpdaterFolder = "C:\\Program Files (x86)\\MIR\\ProjectUpdater";
        public const string standartPathToComponentServerOm4Folder = "C:\\Program Files (x86)\\MIR\\ServerOm4";
        public const string standartPathToComponentStartUpServiceFolder = "C:\\Program Files (x86)\\MIR\\StartUpService";
        public const string standartPathToComponentTrendXFolder = "C:\\Program Files (x86)\\MIR\\TrendX";

        //имена компонент.exe
        public const string nameFileExeAlarmServer = "AlarmSrv.exe";
        public const string nameFileExeAlarmView = "AlarmWorker3.exe";
        public const string nameFileExeAuthServer = "AuthServ.exe";
        public const string nameFileExeCascade2 = "cascade2.exe";
        public const string nameFileExeAristo = "aristo.exe";
        public const string nameFileExeNZIFConverter = "NZIFConverter.exe";
        public const string nameFileExeServerOm3 = "ServerOm3.exe";
        public const string nameFileExeDataSpy = "DataSpy.exe";
        public const string nameFileExeDCOMConfig = "ConfigureDCOM.exe"; 
        public const string nameFileExeDComPerm = "DComPerm.exe";
        public const string nameFileExeRunCfg = "RunCfg.exe";
        public const string nameFileExeControlCenterAuth = "starter.exe";
        public const string nameFileExeEchelon = "echelon.exe";
        public const string nameFileExeMirSplashProject = "MirSplashProject.exe";
        public const string nameFileExeGoldenWay = "goldenway.exe";
        public const string nameFileExeGPSServer = "GPSService.exe"; 
        public const string nameFileExeMonitorGPS = "MonitorGPS.exe"; 
        public const string nameFileExeHotReserv = "Fortress.exe";
        public const string nameFileExeServiceSynch = "ServiceSynch.exe";
        public const string nameFileExeJournalSystem = "JournalService.exe";
        public const string nameFileExeJournalViewer = "JournalViewer.exe"; 
        public const string nameFileExeMirAuthClientProxy = "Mir.Auth.Client.Proxy.exe";
        public const string nameFileExeMirJournalService = "Mir.Journal.Service.exe";
        public const string nameFileExeMirJournalViewer = "Mir.Journal.Viewer.exe";
        public const string nameFileExeOPC5Client = "Mir.OPC.Connector.exe";
        public const string nameFileExeOPC5Configurator = "Mir.OPC.Configurator.exe";
        public const string nameFileExeOPC5DataSpy = "DataSpy.exe";
        public const string nameFileExeMirOPCCoreService = "Mir.OPC.Core.Service.exe";
        public const string nameFileExeProjectUpdater = "projectUpdater.exe";
        public const string nameFileExeServerOm4 = "ServerOm4.exe";
        public const string nameFileExeStartUpService = "startUpService.exe";
        public const string nameFileExeTrendX = "TrendX.exe";
        public const string nameFileExeTrendMDIX = "TrendMDIX.exe";
        public const string nameFileExeEnergyRes = "EnergyAdmin.exe"; 
        public const string nameFileExeAccount = "Account.exe"; 
        public const string nameFileExeAtsImpExpt = "AtsImpExp.exe"; 
        public const string nameFileExeAutoUpdt = "AutoUpd.exe";
        public const string nameFileExeCalcPowers = "CalcPowers.exe";
        public const string nameFileExeMirImpExp = "MirImpExp.exe";
        public const string nameFileExeMirMailAts = "MirMailAts.exe";
        public const string nameFileExeReplSvc = "ReplSvc.exe"; 
        public const string nameFileExeReports2 = "Reports2.exe"; 
        public const string nameFileExeScktSrvr = "ScktSrvr.exe"; 
        public const string nameFileExeServiceDataCapture = "ServiceDataCapture.exe";
        public const string nameFileExeSpecificNorm = "SpecificNorm.exe"; 
        public const string nameFileExeTidy = "tidy.exe";
        public const string nameFileWatchDog = "WatchDog.exe"; 
        public const string nameFileRobustProxyApp = "robust_app_proxy.exe";
        public const string nameFileWebServ = "WebServ.exe";

        //имена процессов компонентов
        public const string nameProcessAlarmServer = "AlarmServer";
        public const string nameProcessAlarmView = "AlarmWorker3";
        public const string nameProcessAuthServer = "AuthServ";
        public const string nameProcessCascade2 = "cascade2";
        public const string nameProcessConfigureDCOM = "ConfigureDCOM";
        public const string nameProcessDComPerm = "DComPerm";
        public const string nameProcessRunCfg = "RunCfg";
        public const string nameProcessAristo = "aristo";
        public const string nameProcessNZIFConverter = "NZIFConverter";
        public const string nameProcessServerOm3 = "ServerOm3";
        public const string nameProcessDataSpy = "DataSpy";
        public const string nameProcessControlCenterAuth = "starter";
        public const string nameProcessEchelon = "echelon";
        public const string nameProcessMirSplashProject = "MirSplashProject";
        public const string nameProcessGoldenWay = "goldenway";
        public const string nameProcessGPSServer = "GPSService";
        public const string nameProcessMonitorGPS = "MonitorGPS";
        public const string nameProcessHotReserv = "Fortress";
        public const string nameProcessServiceSynch = "ServiceSynch";
        public const string nameProcessJournalSystem = "JournalService";
        public const string nameProcessJournalViewer = "JournalViewer";
        public const string nameProcessMirAuthClientProxy = "Mir.Auth.Client.Proxy";
        public const string nameProcessMirJournalService = "Mir.Journal.Service";
        public const string nameProcessMirJournalViewer = "Mir.Journal.Viewer";
        public const string nameProcessOPC5Client = "Mir.OPC.Connector";
        public const string nameProcessOPC5Configurator = "Mir.OPC.Configurator";
        public const string nameProcessOPC5DataSpy = "DataSpy";
        public const string nameProcessMirOPCCoreService = "Mir.OPC.Core.Service";
        public const string nameProcessProjectUpdater = "projectUpdater";
        public const string nameProcessServerOm4 = "ServerOm4";
        public const string nameProcessStartUpService = "startUpService";
        public const string nameProcessTrendX = "TrendX";
        public const string nameProcessTrendMDIX = "TrendMDIX";
        public const string nameProcessEnergyRes = "EnergyAdmin";
        public const string nameProcessAccount = "Account";
        public const string nameProcessAtsImpExpt = "AtsImpExp";
        public const string nameProcessAutoUpdt = "AutoUpd";
        public const string nameProcessCalcPowers = "CalcPowers";
        public const string nameProcessMirImpExp = "MirImpExp";
        public const string nameProcessMirMailAts = "MirMailAts";
        public const string nameProcessReplSvc = "ReplSvc";
        public const string nameProcessReports2 = "Reports2";
        public const string nameProcessScktSrvr = "ScktSrvr";
        public const string nameProcessServiceDataCapture = "ServiceDataCapture";
        public const string nameProcessSpecificNorm = "SpecificNorm";
        public const string nameProcessTidy = "tidy";
        public const string nameProcessWatchDog = "WatchDog";
        public const string nameProcessWebServ = "WebServ";

        //службы
        public const string nameServiceAlarmServer = "AlarmServer";
        public const string nameServiceGPSServer = "GPSSrv";
        public const string nameServiceJournalService = "JournalSrv";
        public const string nameServiceMirJournalService = "MirJournalService";
        public const string nameServiceStartUpService = "MIRStartUpService";
        public const string nameServiceOPC5Server = "MirOpcCoreService";
        public const string nameServiceWebServer = "WebServer";
        public const string nameServiceSocketServer = "SocketServer";
        public const string nameServiceSDC = "SDC";
        public const string nameServiceServiceSynch = "ServiceSynch";
        public const string nameServiceSWatchDog = "SWatchDog";
        public const string nameServiceReplication = "PollReplication";


        public const string fileToDeletePC_DCS_OPCv3_AND_FOR_PC_DCS_Client_OPCv3 = "unins000.exe";

        //установка компонентов по отдельности для PC_DCS_OPCv5.0.msi

        public const string nameComponentFeatureOPC5 = "OPC5Feature,ServerFeature,ConfiguratorFeature,ClientFeature";
        public const string nameComponentFeatureJournal = "JournalFeature,JournalServiceFeature,JournalViewerFeature";
        public const string nameComponentFeatureDependencies = "Dependencies";
        public const string nameComponentFeatureServerOPC4 = "ServerOPC4Feature";
        public const string nameComponentFeatureJournalSystem = "JournalSystemFeature";
        public const string nameComponentFeatureAlarmServer = "AlarmServerFeature";
        public const string nameComponentFeatureAlarmViewer = "AlarmViewerFeature";
        public const string nameComponentFeatureTrendX = "TrendXFeature";
        public const string nameComponentFeatureEnergyCalc = "AppServFeature,RobustProxyAppFeature,ReplSvcFeature,WatchDogFeature,WebServerFeature," +
                                                             "AppServConfFeature,AutoUpdFeature,DataStoreServiceFeature,AdminDBFeature," +
                                                             "CalcSrvFeature,AccountFeature,ImpExpModuleFeature,CalcPowersFeature,HelpEnergFeature";
        public const string nameComponentFeatureReservation = "ReservationFeature,ReservationFortressFeature,ReservationServiceSynchFeature";
        public const string nameComponentFeatureGPSService = "GPSServiceFeature";
        public const string nameComponentFeatureControlCenter = "ControlCenterFeature";
        public const string nameComponentFeatureOPCCascade = "OPCCascadeFeature";
        public const string nameComponentFeatureCascade2 = "Cascade2Feature";
        public const string nameComponentFeatureEchelon = "EchelonFeature";
        public const string nameComponentFeatureProjectUpdater = "ProjectUpdaterFeature";


        //службы для PC_DCS_OPCv5.0.msi
        public const string nameServiceRobustProxyApp = "MirAppProxyService";

        //установка компонентов по отдельности для Client_Mir_ASDU_OPCv5.0.msi

        public const string nameComponentAuthFeature = "AuthFeature";
        public const string nameComponentOPC5Feature = "OPC5Feature,ClientFeature,ConfiguratorFeature";
        public const string nameComponentJournalFeature = "JournalFeature,JournalViewerFeature";
        public const string nameComponentServerOPC4Feature = "ServerOPC4Feature";
        public const string nameComponentAlarmViewerFeature = "AlarmViewerFeature";
        public const string nameComponentTrendXFeature = "TrendXFeature";
        public const string nameComponentControlCenterFeature = "ControlCenterFeature";
        public const string nameComponentEchelonFeature = "EchelonFeature";
        public const string nameComponentProjectUpdaterFeature = "ProjectUpdaterFeature";

    }
}
