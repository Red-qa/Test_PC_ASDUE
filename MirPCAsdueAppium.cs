using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Test_PC_ASDUE.settings;

namespace Test_PC_ASDUE
{
    [TestClass]
   public class MirPCAsdueAppium
    {
        private static WindowsDriver<WindowsElement> _session;
        
        private static AppiumWebElement _buttonNext;
        private static AppiumWebElement _buttonAsdue;
        private static AppiumWebElement _buttonAskue;

        private static ProcessStartInfo psi;
        public static AppiumWebElement _ObjectTab;
        public static AppiumWebElement _ModulesTab;
        public static AppiumWebElement _ListBoxModulesTab;
        private const string AppTitle = "Установка ";
     
      //  [ClassInitialize]
        public static void Setup()
        {
            renameInstall();
            StartWindowAppDriver();
            
            AppiumOptions appCapabilities = new AppiumOptions();
            appCapabilities.AddAdditionalCapability("app", CommonTestSettings.install_asdue);
            _session = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723"), appCapabilities);
            _session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Thread.Sleep(1000);
            // 1 страница
            
           
           }

        private static void StartWindowAppDriver()
        {

            psi = new ProcessStartInfo();
            psi.FileName = CommonTestSettings.WindowAppDriverID;
            Process.Start(psi);
                


        }

        private static void StopWindowAppDriver()
        {

            try
            {
                foreach (Process proc in Process.GetProcessesByName("conhost"))
                {
                    proc.Kill();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private static void StopDotNetInstall()
        {

            try
            {
                foreach (Process proc in Process.GetProcessesByName("dotnet-sdk-6.0.401-win-x86"))
                {
                    proc.Kill();
                }
            }
            
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        private static void WaitMainWindow()
        {
            for (int i = 0; i < 60; i++)
            {
                Thread.Sleep(TimeSpan.FromSeconds(1));
                if (_session.Title != null)
                {
                    if (_session.Title.StartsWith(AppTitle))
                        return;
                }

              //  testContext.WriteLine(string.Format("Ждем окно дальше, попытка №{0}", i + 1));

                if (_session.WindowHandles.Count > 0) _session.SwitchTo().Window(_session.WindowHandles[0]);
            }

            throw new InvalidOperationException("Не дождались главного окна конфигуратора");
        }

        private static void WaitMainWindow_dotnet()
        {
            for (int i = 0; i < 60; i++)
            {
                Thread.Sleep(TimeSpan.FromSeconds(1));
                if (_session.Title != null)
                {
                    if (_session.Title.StartsWith("Установщик Microsoft"))
                        return;
                }

                //  testContext.WriteLine(string.Format("Ждем окно дальше, попытка №{0}", i + 1));

                if (_session.WindowHandles.Count > 0) _session.SwitchTo().Window(_session.WindowHandles[0]);
            }

            throw new InvalidOperationException("Не дождались главного окна конфигуратора");
        }

        [ClassCleanup]
        public static void Cleanup()
        {
            // DeleteAllObjects();
            if (_session != null)
            {
               // _mainWindow.SendKeys(Keys.Alt + Keys.F4);
                // _session.Close();
                _session.Quit();
                _session = null;
            }

        }

        [TestMethod]
        public void Install_ASDUE()
        {
            Setup();
            WaitMainWindow();
            _buttonNext = _session.FindElementByName("Далее");
            _buttonNext.Click();
            Thread.Sleep(1000);
            Debug.WriteLine("Найдено главное окно и далее");
            // 2 страница
             WaitMainWindow();

            _buttonAsdue = _session.FindElementByName("Установка АСДУЭ");
            _buttonAskue = _session.FindElementByName("Установка АСКУЭ");
            _buttonNext = _session.FindElementByName("Далее");
            Thread.Sleep(1000);
            _buttonAsdue.Click();
            _buttonNext.Click();
            Thread.Sleep(1000);

            // 3 страница
            WaitMainWindow();
            _buttonNext = _session.FindElementByName("Установить");
            _buttonNext.Click();

            Thread.Sleep(300000);
            WaitMainWindow();
            _buttonNext = _session.FindElementByName("Готово");
            _buttonNext.Click();

            Install_dotnet();
        }
       
        public void Install_dotnet()
        {
            StopDotNetInstall();
            StartWindowAppDriver();

            AppiumOptions appCapabilities = new AppiumOptions();
            appCapabilities.AddAdditionalCapability("app", CommonTestSettings.install_dotnet6);
            _session = new WindowsDriver<WindowsElement>(new Uri("http://127.0.0.1:4723"), appCapabilities);
            _session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Thread.Sleep(1000);

            WaitMainWindow_dotnet();
            _buttonNext = _session.FindElementByName("Установить");
            _buttonNext.Click();
            Thread.Sleep(1000);
            // 2 страница
            WaitMainWindow_dotnet();

            Thread.Sleep(300000);
            WaitMainWindow_dotnet();
            _buttonNext = _session.FindElementByName("Закрыть");
            _buttonNext.Click();

            StopWindowAppDriver();
        }
        [TestMethod]
        public void Unstall_All()
        {

                       
            Setup();
            WaitMainWindow();
            _buttonNext = _session.FindElementByName("Далее");
            _buttonNext.Click();
            Thread.Sleep(1000);
            Debug.WriteLine("Найдено главное окно и далее");
            // 2 страница
            WaitMainWindow();

            _buttonAsdue = _session.FindElementByName("Удалить");
            Thread.Sleep(1000);
            _buttonAsdue.Click();
            Thread.Sleep(1000);

            // 3 страница
            WaitMainWindow();
            _buttonAsdue = _session.FindElementByName("Удалить");
            Thread.Sleep(1000);
            _buttonAsdue.Click();
            Thread.Sleep(1000);

            Thread.Sleep(300000);
            WaitMainWindow();
            _buttonNext = _session.FindElementByName("Готово");
            _buttonNext.Click();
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
        private void CheckingComponentLaunch(string nameProcess)
        {
           // var processes = Process.GetProcessesByName("SeviceSynch.exe");

           try
                {
                    Process[] processes = Process.GetProcessesByName(nameProcess);
                    foreach (Process clsProcess in processes)
                    {
                        try
                        {
                            clsProcess.Kill();
                        }
                        catch (Exception e)
                        {
                            Debug.WriteLine("Не удалось убить процесс....");
                        }
                    }
                }
                catch { Debug.WriteLine("Не удалось убить процесс...."); }

            }
        public static void renameInstall()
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
    }
   
   
   

}
