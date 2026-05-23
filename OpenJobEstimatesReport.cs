using System;
using System.Linq;
using System.Threading;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace Sage50Automation
{
    public static class OpenJobEstimatesReport
    {
        public static void Run(Window companyHome, UIA3Automation automation)
        {
            try
            {
                var cf = new ConditionFactory(new UIA3PropertyLibrary());
                
                Console.WriteLine("\nStep 1: Navigating to Reports & Forms menu...");
                Thread.Sleep(2000);
                
                AutomationElement reportsMenu = companyHome.FindFirstDescendant(cf.ByName("Reports & Forms"))
                                             ?? companyHome.FindFirstDescendant(cf.ByName("Reports &amp; Forms"))
                                             ?? companyHome.FindFirstDescendant(cf.ByName("Reports and Forms"))
                                             ?? companyHome.FindFirstDescendant(cf.ByName("Reports"));
                
                if (reportsMenu == null)
                {
                    var menuBar = companyHome.FindFirstDescendant(cf.ByControlType(ControlType.MenuBar))
                               ?? companyHome.FindFirstDescendant(cf.ByControlType(ControlType.ToolBar));
                    
                    if (menuBar != null)
                        reportsMenu = menuBar.FindFirstDescendant(cf.ByName("Reports & Forms"))
                                   ?? menuBar.FindFirstDescendant(cf.ByName("Reports"));
                }
                
                if (reportsMenu == null)
                    throw new Exception("Reports & Forms menu not found!");
                
                reportsMenu.Click();
                Thread.Sleep(1500);
                
                Console.WriteLine("Step 2: Clicking Jobs menu...");
                
                AutomationElement jobsMenu = companyHome.FindFirstDescendant(cf.ByControlType(ControlType.MenuItem).And(cf.ByName("Jobs...")))
                                           ?? companyHome.FindFirstDescendant(cf.ByControlType(ControlType.MenuItem).And(cf.ByName("Jobs")))
                                           ?? companyHome.FindFirstDescendant(cf.ByName("Jobs..."))
                                           ?? companyHome.FindFirstDescendant(cf.ByName("Jobs"));
                
                if (jobsMenu == null)
                    throw new Exception("Jobs menu not found!");
                
                jobsMenu.Click();
                Thread.Sleep(2000);
                
                Console.WriteLine("Step 3: Waiting for 'Select a Report or Form' window...");
                
                var desktop = automation.GetDesktop();
                Window selectReportWindow = Retry.WhileNull(
                    () =>
                    {
                        var allWindows = desktop.FindAllChildren(cf.ByControlType(ControlType.Window));
                        return allWindows.FirstOrDefault(w =>
                        {
                            try
                            {
                                var name = w.Name;
                                return name != null && 
                                       (name.Contains("Select a Report") || name.Contains("Select Report"));
                            }
                            catch { return false; }
                        })?.AsWindow();
                    },
                    TimeSpan.FromSeconds(10),
                    TimeSpan.FromMilliseconds(500),
                    throwOnTimeout: true
                ).Result;
                
                Console.WriteLine("Step 4: Selecting 'Job Reports' from left panel...");
                
                AutomationElement leftPanel = selectReportWindow.FindFirstDescendant(cf.ByControlType(ControlType.Tree))
                                           ?? selectReportWindow.FindFirstDescendant(cf.ByControlType(ControlType.List))
                                           ?? selectReportWindow.FindFirstDescendant(cf.ByControlType(ControlType.DataGrid))
                                           ?? selectReportWindow;
                
                var leftPanelChildren = leftPanel.FindAllChildren();
                
                AutomationElement jobReportsItem = leftPanelChildren.FirstOrDefault(c =>
                {
                    try
                    {
                        if (c.Name != null && c.Name.Equals("Job Reports", StringComparison.OrdinalIgnoreCase))
                            return true;
                        if (c.HelpText != null && c.HelpText.IndexOf("Job Reports", StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                        
                        var textElements = c.FindAllDescendants();
                        return textElements.Any(t =>
                        {
                            try { return t.Name != null && t.Name.IndexOf("Job Reports", StringComparison.OrdinalIgnoreCase) >= 0; }
                            catch { return false; }
                        });
                    }
                    catch { return false; }
                });
                
                // If not found by name, use position-based selection (7th item, index 6)
                if (jobReportsItem == null && leftPanelChildren.Length >= 7)
                    jobReportsItem = leftPanelChildren[6];
                
                if (jobReportsItem == null)
                    throw new Exception("Job Reports item not found in left panel!");
                
                jobReportsItem.Focus();
                Thread.Sleep(200);
                jobReportsItem.Click();
                Thread.Sleep(800);
                
                var selectionPattern = jobReportsItem.Patterns?.SelectionItem?.PatternOrDefault;
                if (selectionPattern != null)
                {
                    selectionPattern.Select();
                    Thread.Sleep(500);
                }
                
                Thread.Sleep(2000);
                
                Console.WriteLine("Step 5: Finding 'Job Estimates' report...");
                
                var allLists = selectReportWindow.FindAllDescendants(cf.ByControlType(ControlType.List)).ToArray();
                var allDataGrids = selectReportWindow.FindAllDescendants(cf.ByControlType(ControlType.DataGrid)).ToArray();
                
                AutomationElement rightPanel = allDataGrids.Length > 0 ? allDataGrids[0]
                                             : allLists.Length > 1 ? allLists[1]
                                             : selectReportWindow;
                
                var rightPanelItems = rightPanel.FindAllChildren();
                var listItemsOnly = rightPanelItems.Where(item =>
                {
                    try { return item.ControlType == ControlType.ListItem; }
                    catch { return false; }
                }).ToArray();
                
                AutomationElement jobEstimates = listItemsOnly.FirstOrDefault(item =>
                {
                    try
                    {
                        if (item.Name != null && item.Name.IndexOf("Job Estimates", StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                        
                        var descendants = item.FindAllDescendants();
                        return descendants.Any(d => d.Name != null && d.Name.IndexOf("Job Estimates", StringComparison.OrdinalIgnoreCase) >= 0);
                    }
                    catch { return false; }
                });
                
                // If not found by name, use position-based selection (5th item, index 4)
                if (jobEstimates == null && listItemsOnly.Length >= 5)
                    jobEstimates = listItemsOnly[4];
                
                if (jobEstimates == null)
                    throw new Exception("Job Estimates report not found!");
                
                Console.WriteLine("Step 6: Opening Job Estimates report...");
                
                jobEstimates.Focus();
                Thread.Sleep(300);
                var pt = jobEstimates.GetClickablePoint();
                Mouse.DoubleClick(pt);
                Thread.Sleep(2000);
                
                Console.WriteLine("\n✓ SUCCESS: Job Estimates report opened successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ ERROR: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}
