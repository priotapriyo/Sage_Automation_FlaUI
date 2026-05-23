using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace Sage50Automation
{
    public static class OpenExistingCompany
    {
        public static Window Run(UIA3Automation automation = null)
        {
            bool ownsAutomation = automation == null;
            if (ownsAutomation)
                automation = new UIA3Automation();

            try
            {
                var app = Application.Launch(Sage50Helper.Sage50Path);
                Console.WriteLine("Sage 50 launched successfully!");

                var main = Retry.WhileNull(
                    () => app.GetMainWindow(automation),
                    TimeSpan.FromSeconds(40),
                    TimeSpan.FromMilliseconds(500),
                    throwOnTimeout: true
                ).Result;

                Thread.Sleep(1500);
                var cf = new ConditionFactory(new UIA3PropertyLibrary());

                Console.WriteLine("\nStep 1: Clicking 'Open an Existing Company' button...");
                
                var openButton = Retry.WhileNull(
                    () => main.FindFirstDescendant(cf.ByAutomationId("pictureBoxOpen")),
                    TimeSpan.FromSeconds(10),
                    TimeSpan.FromMilliseconds(500),
                    throwOnTimeout: true
                ).Result;
                
                openButton.Click();
                Thread.Sleep(1000);

                Console.WriteLine("Step 2: Finding 'Open an Existing Company' dialog...");
                
                var openCompanyDialog = Retry.WhileNull(
                    () => main.FindFirstDescendant(cf.ByName("Open an Existing Company")),
                    TimeSpan.FromSeconds(10),
                    TimeSpan.FromMilliseconds(500),
                    throwOnTimeout: true
                ).Result;
                
                Thread.Sleep(500);

                Console.WriteLine("Step 3: Selecting company from list...");
                
                try
                {
                    Sage50Helper.SelectCompanyItem(openCompanyDialog.AsWindow(), Sage50Helper.CompanyNames, TimeSpan.FromSeconds(5));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Company may already be selected: {ex.Message}");
                }

                Console.WriteLine("Step 4: Clicking OK button...");
                
                var okButton = openCompanyDialog.FindFirstChild(cf.ByAutomationId("btnOK"))
                            ?? openCompanyDialog.FindFirstDescendant(cf.ByAutomationId("btnOK"))
                            ?? openCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("OK")))
                            ?? openCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Ok")))
                            ?? openCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Open")));
                
                if (okButton == null)
                    throw new Exception("Could not find OK button in the dialog!");
                
                okButton.Click();
                Thread.Sleep(3000);

                Console.WriteLine("Step 5: Waiting for company window to open...");
                
                var desktop = automation.GetDesktop();
                Window companyHome = null;
                
                try
                {
                    companyHome = Sage50Helper.WaitForWindow(automation, Sage50Helper.CompanyNames, TimeSpan.FromSeconds(30));
                }
                catch (TimeoutException)
                {
                    var sageWindows = desktop.FindAllChildren(cf.ByControlType(ControlType.Window))
                        .Where(w =>
                        {
                            try
                            {
                                var name = w.Name?.ToLower();
                                return name != null && 
                                       (name.Contains("sage") || name.Contains("peach")) &&
                                       !name.Contains("start") &&
                                       !name.Contains("open an existing");
                            }
                            catch { return false; }
                        }).ToArray();
                    
                    if (sageWindows.Length > 0)
                        companyHome = sageWindows[0].AsWindow();
                }
                
                if (companyHome == null)
                    throw new Exception("Could not find company window!");

                Console.WriteLine($"✓ Company opened: {companyHome.Title}");
                return companyHome;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ ERROR: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
            finally
            {
                if (ownsAutomation)
                    automation?.Dispose();
            }
        }
    }
}
