using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;

namespace Sage50Automation
{
    public static class CreateNewCompany
    {
        public static void Run()
        {
            using (var automation = new UIA3Automation())
            {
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
                    var desktop = automation.GetDesktop();

                    Console.WriteLine("\nStep 1: Clicking 'Create a New Company' button...");
                    
                    var createButton = Retry.WhileNull(
                        () => main.FindFirstDescendant(cf.ByAutomationId("pictureBoxNew")),
                        TimeSpan.FromSeconds(10),
                        TimeSpan.FromMilliseconds(500),
                        throwOnTimeout: true
                    ).Result;
                    
                    createButton.Click();
                    Thread.Sleep(1000);

                    Console.WriteLine("Step 2: Finding 'Create a New Company' dialog...");
                    
                    // Try multiple possible dialog names
                    var createCompanyDialog = Retry.WhileNull(
                        () => main.FindFirstDescendant(cf.ByName("Create a New Company - Information"))
                           ?? main.FindFirstDescendant(cf.ByName("Create a New Company - Introduction"))
                           ?? main.FindFirstDescendant(cf.ByName("Create a New Company"))
                           ?? main.FindAllDescendants().FirstOrDefault(e =>
                           {
                               try
                               {
                                   var name = e.Name?.ToLower();
                                   return name != null && name.Contains("create") && name.Contains("new company");
                               }
                               catch { return false; }
                           }),
                        TimeSpan.FromSeconds(10),
                        TimeSpan.FromMilliseconds(500),
                        throwOnTimeout: false
                    ).Result;
                    
                    if (createCompanyDialog == null)
                    {
                        Console.WriteLine("\n  ERROR: Dialog not found!");
                        Console.WriteLine("  Available descendants with 'create' or 'company' in name:");
                        var allDescendants = main.FindAllDescendants();
                        foreach (var desc in allDescendants)
                        {
                            try
                            {
                                var name = desc.Name?.ToLower();
                                if (!string.IsNullOrWhiteSpace(name) && (name.Contains("create") || name.Contains("company")))
                                {
                                    Console.WriteLine($"    - Name: '{desc.Name}' | Type: {desc.ControlType}");
                                }
                            }
                            catch { }
                        }
                        throw new Exception("Could not find 'Create a New Company' dialog!");
                    }
                    
                    Console.WriteLine($"✓ Found dialog: '{createCompanyDialog.Name}'");
                    Thread.Sleep(500);

                    Console.WriteLine("\nStep 3: Clicking 'Next' button...");
                    
                    var nextButton = createCompanyDialog.FindFirstChild(cf.ByAutomationId("btnNext"))
                                  ?? createCompanyDialog.FindFirstDescendant(cf.ByAutomationId("btnNext"))
                                  ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Next")))
                                  ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Next >")))
                                  ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("&Next")));
                    
                    if (nextButton == null)
                    {
                        Console.WriteLine("\n  ERROR: Next button not found!");
                        Console.WriteLine("  Available buttons in dialog:");
                        var allButtons = createCompanyDialog.FindAllDescendants(cf.ByControlType(ControlType.Button));
                        foreach (var btn in allButtons)
                        {
                            try
                            {
                                Console.WriteLine($"    - Name: '{btn.Name}' | AutomationId: '{btn.AutomationId}'");
                            }
                            catch { }
                        }
                        throw new Exception("Could not find 'Next' button in the dialog!");
                    }
                    
                    nextButton.Click();
                    Console.WriteLine("✓ Clicked 'Next' button");
                    Thread.Sleep(2000);

                    Console.WriteLine("\nStep 4: Entering company name...");
                    
                    string newCompanyName = $"Demo Company {DateTime.Now:yyyyMMdd_HHmmss}";
                    
                    // Find the Company Name field
                    var companyNameField = createCompanyDialog.FindFirstDescendant(cf.ByAutomationId("txtCompanyName"))
                                        ?? createCompanyDialog.FindFirstDescendant(cf.ByName("Company Name"))
                                        ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Edit));
                    
                    if (companyNameField == null)
                    {
                        Console.WriteLine("\n  ERROR: Company Name field not found!");
                        Console.WriteLine("  Available Edit controls in dialog:");
                        var allEdits = createCompanyDialog.FindAllDescendants(cf.ByControlType(ControlType.Edit));
                        foreach (var edit in allEdits.Take(10))
                        {
                            try
                            {
                                Console.WriteLine($"    - Name: '{edit.Name}' | AutomationId: '{edit.AutomationId}'");
                            }
                            catch { }
                        }
                        throw new Exception("Could not find Company Name field!");
                    }
                    
                    companyNameField.Focus();
                    Thread.Sleep(300);
                    companyNameField.AsTextBox().Text = newCompanyName;
                    Console.WriteLine($"✓ Entered company name: '{newCompanyName}'");
                    Thread.Sleep(1000);

                    Console.WriteLine("\nStep 5: Clicking 'Finish' button...");
                    
                    var finishButton = createCompanyDialog.FindFirstChild(cf.ByAutomationId("btnFinish"))
                                    ?? createCompanyDialog.FindFirstDescendant(cf.ByAutomationId("btnFinish"))
                                    ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Finish")))
                                    ?? createCompanyDialog.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("&Finish")));
                    
                    if (finishButton == null)
                    {
                        Console.WriteLine("\n  ERROR: Finish button not found!");
                        Console.WriteLine("  Available buttons in dialog:");
                        var allButtons = createCompanyDialog.FindAllDescendants(cf.ByControlType(ControlType.Button));
                        foreach (var btn in allButtons)
                        {
                            try
                            {
                                Console.WriteLine($"    - Name: '{btn.Name}' | AutomationId: '{btn.AutomationId}'");
                            }
                            catch { }
                        }
                        throw new Exception("Could not find 'Finish' button in the dialog!");
                    }
                    
                    finishButton.Click();
                    Console.WriteLine("✓ Clicked 'Finish' button");
                    Thread.Sleep(3000);

                    Console.WriteLine("\n✓ Company creation completed!");
                    Console.WriteLine($"  Company Name: {newCompanyName}");
                    
                    Console.WriteLine("\nWaiting for new company window to open...");
                    
                    // Wait for the new company window (similar to OpenExistingCompany.cs)
                    Window companyHome = null;
                    
                    try
                    {
                        companyHome = Retry.WhileNull(
                            () =>
                            {
                                var windows = desktop.FindAllChildren(cf.ByControlType(ControlType.Window));
                                return windows.FirstOrDefault(w =>
                                {
                                    try
                                    {
                                        var name = w.Name?.ToLower();
                                        return name != null && 
                                               name.Contains(newCompanyName.ToLower()) ||
                                               (name.Contains("sage") && !name.Contains("setup") && !name.Contains("guide"));
                                    }
                                    catch { return false; }
                                })?.AsWindow();
                            },
                            TimeSpan.FromSeconds(15),
                            TimeSpan.FromMilliseconds(500),
                            throwOnTimeout: false
                        ).Result;
                    }
                    catch { }
                    
                    if (companyHome == null)
                    {
                        Console.WriteLine("  Could not find specific company window, using main window...");
                        companyHome = main;
                    }
                    else
                    {
                        Console.WriteLine($"✓ Found company window: '{companyHome.Name}'");
                    }

                    Console.WriteLine("\nStep 6: Finding 'Sage 50 Setup Guide' window (separate window)...");

                    // Give Sage 50 time to spawn the Setup Guide after company creation
                    Thread.Sleep(3000);

                    // Helper: check if an element looks like the Setup Guide
                    // We check AutomationId, and any window name that contains "setup" OR "guide" OR "new user"
                    // because the exact title varies by Sage 50 version
                    Window setupGuideWindow = null;
                    for (int attempt = 1; attempt <= 20 && setupGuideWindow == null; attempt++)
                    {
                        Console.WriteLine($"  Attempt {attempt}/20 – scanning all windows...");

                        // Collect ALL windows from every source in one pass
                        var allWindows = new System.Collections.Generic.List<AutomationElement>();
                        try { allWindows.AddRange(desktop.FindAllChildren(cf.ByControlType(ControlType.Window))); } catch { }
                        try { allWindows.AddRange(desktop.FindAllDescendants(cf.ByControlType(ControlType.Window))); } catch { }
                        try { allWindows.AddRange(main.FindAllDescendants(cf.ByControlType(ControlType.Window))); } catch { }
                        try { allWindows.AddRange(companyHome.FindAllDescendants(cf.ByControlType(ControlType.Window))); } catch { }

                        // Print every window on attempt 1 and every 5th attempt so we can see what's there
                        if (attempt == 1 || attempt % 5 == 0)
                        {
                            Console.WriteLine("  All visible windows right now:");
                            var seen = new System.Collections.Generic.HashSet<string>();
                            foreach (var w in allWindows)
                            {
                                try
                                {
                                    var key = $"{w.AutomationId}|{w.Name}";
                                    if (seen.Add(key))
                                        Console.WriteLine($"    - Name: '{w.Name}' | AutoId: '{w.AutomationId}'");
                                }
                                catch { }
                            }
                        }

                        foreach (var w in allWindows)
                        {
                            try
                            {
                                if (w.AutomationId == "NewUserSetupGuide") { setupGuideWindow = w.AsWindow(); break; }
                                var n = w.Name?.ToLower() ?? "";
                                if (n.Contains("setup") || n.Contains("guide") || n.Contains("new user"))
                                { setupGuideWindow = w.AsWindow(); break; }
                            }
                            catch { }
                        }

                        if (setupGuideWindow == null)
                            Thread.Sleep(500);
                    }

                    if (setupGuideWindow == null)
                    {
                        Console.WriteLine("  Setup Guide window not found after 20 attempts - skipping Steps 7 & 8.");
                    }
                    else
                    {
                        Console.WriteLine($"✓ Found Setup Guide: '{setupGuideWindow.Name}' | AutoId: '{setupGuideWindow.AutomationId}'");
                        Thread.Sleep(500);

                        Console.WriteLine("\nStep 7: Finding and checking 'Don't Show Again' checkbox...");

                        var checkbox = setupGuideWindow.FindFirstDescendant(cf.ByAutomationId("chkDontShowAgain"))
                                    ?? setupGuideWindow.FindFirstDescendant(cf.ByControlType(ControlType.CheckBox));

                        if (checkbox == null)
                        {
                            Console.WriteLine("\n  ERROR: Checkbox not found!");
                            var allCheckboxes = setupGuideWindow.FindAllDescendants(cf.ByControlType(ControlType.CheckBox));
                            foreach (var chk in allCheckboxes)
                            {
                                try { Console.WriteLine($"    - Name: '{chk.Name}' | AutomationId: '{chk.AutomationId}'"); }
                                catch { }
                            }
                            throw new Exception("Could not find checkbox in Setup Guide!");
                        }

                        checkbox.AsCheckBox().IsChecked = true;
                        Console.WriteLine($"✓ Checked: '{checkbox.Name}' (AutoId: {checkbox.AutomationId})");
                        Thread.Sleep(500);

                        Console.WriteLine("\nStep 8: Clicking 'Close' button...");

                        var closeButton = setupGuideWindow.FindFirstChild(cf.ByAutomationId("btnClose"))
                                       ?? setupGuideWindow.FindFirstDescendant(cf.ByAutomationId("btnClose"))
                                       ?? setupGuideWindow.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("Close")))
                                       ?? setupGuideWindow.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName("&Close")));

                        if (closeButton == null)
                        {
                            Console.WriteLine("\n  ERROR: Close button not found!");
                            var allButtons = setupGuideWindow.FindAllDescendants(cf.ByControlType(ControlType.Button));
                            foreach (var btn in allButtons)
                            {
                                try { Console.WriteLine($"    - Name: '{btn.Name}' | AutomationId: '{btn.AutomationId}'"); }
                                catch { }
                            }
                            throw new Exception("Could not find 'Close' button!");
                        }

                        closeButton.Click();
                        Console.WriteLine("✓ Clicked 'Close' button");
                        Thread.Sleep(1000);
                        Console.WriteLine("\n✓ Setup Guide closed!");
                    }

                    // Step 9: Navigate to Maintain > Customers/Prospects
                    Console.WriteLine("\nStep 9: Finding 'Maintain' menu...");
                    Console.WriteLine($"  Company window: '{companyHome.Name}' | Title: '{companyHome.Title}'");
                    
                    // Use the same pattern as Reports & Forms menu - search in the company window
                    AutomationElement maintainMenu = companyHome.FindFirstDescendant(cf.ByName("Maintain"));
                    
                    if (maintainMenu == null)
                    {
                        Console.WriteLine("  Maintain not found directly, searching in MenuBar/ToolBar...");
                        
                        // MenuBar is often a direct child, so try FindFirstChild first
                        var menuBar = companyHome.FindFirstChild(cf.ByControlType(ControlType.MenuBar))
                                   ?? companyHome.FindFirstDescendant(cf.ByControlType(ControlType.MenuBar))
                                   ?? companyHome.FindFirstChild(cf.ByControlType(ControlType.ToolBar))
                                   ?? companyHome.FindFirstDescendant(cf.ByControlType(ControlType.ToolBar));
                        
                        if (menuBar != null)
                        {
                            Console.WriteLine($"\n  Found {menuBar.ControlType}: '{menuBar.Name}'");
                            Console.WriteLine("  All menu items:");
                            var menuItems = menuBar.FindAllChildren();
                            foreach (var menu in menuItems)
                            {
                                try
                                {
                                    Console.WriteLine($"    - Name: '{menu.Name}' | ControlType: {menu.ControlType}");
                                }
                                catch { }
                            }
                            Console.WriteLine();
                            
                            maintainMenu = menuBar.FindFirstChild(cf.ByName("Maintain"))
                                        ?? menuBar.FindFirstDescendant(cf.ByName("Maintain"));
                        }
                        else
                        {
                            Console.WriteLine("  ERROR: MenuBar/ToolBar not found in company window!");
                            Console.WriteLine("\n  All direct children of company window:");
                            var children = companyHome.FindAllChildren();
                            foreach (var child in children.Take(20))
                            {
                                try
                                {
                                    Console.WriteLine($"    - Name: '{child.Name}' | ControlType: {child.ControlType}");
                                }
                                catch { }
                            }
                        }
                    }
                    
                    if (maintainMenu == null)
                    {
                        Console.WriteLine("\n  ERROR: Maintain menu not found!");
                        throw new Exception("Could not find 'Maintain' menu!");
                    }
                    
                    maintainMenu.Click();
                    Console.WriteLine("✓ Clicked 'Maintain' menu");
                    Thread.Sleep(500);

                    Console.WriteLine("\nStep 10: Finding 'Customers/Prospects...' option...");
                    
                    var customersOption = companyHome.FindFirstDescendant(cf.ByControlType(ControlType.MenuItem).And(cf.ByName("Customers/Prospects...")))
                                       ?? companyHome.FindFirstDescendant(cf.ByName("Customers/Prospects..."))
                                       ?? companyHome.FindFirstDescendant(cf.ByName("Customers/Prospects"));
                    
                    if (customersOption == null)
                    {
                        Console.WriteLine("\n  ERROR: Customers/Prospects option not found!");
                        Console.WriteLine("  Available menu items after clicking Maintain:");
                        var allMenuItems = companyHome.FindAllDescendants(cf.ByControlType(ControlType.MenuItem));
                        foreach (var menu in allMenuItems.Take(30))
                        {
                            try
                            {
                                var name = menu.Name;
                                if (!string.IsNullOrWhiteSpace(name) && name.ToLower().Contains("customer"))
                                {
                                    Console.WriteLine($"    - Name: '{menu.Name}' | AutomationId: '{menu.AutomationId}'");
                                }
                            }
                            catch { }
                        }
                        throw new Exception("Could not find 'Customers/Prospects...' option!");
                    }
                    
                    customersOption.Click();
                    Console.WriteLine("✓ Clicked 'Customers/Prospects...'");
                    Thread.Sleep(2000);

                    Console.WriteLine("\nStep 11: Finding 'Maintain Customers/Prospects' window...");
                    
                    var customersWindow = Retry.WhileNull(
                        () => companyHome.FindFirstDescendant(cf.ByName("Maintain Customers/Prospects"))
                           ?? desktop.FindAllChildren(cf.ByControlType(ControlType.Window))
                                .FirstOrDefault(w =>
                                {
                                    try
                                    {
                                        var name = w.Name?.ToLower();
                                        return name != null && name.Contains("maintain") && name.Contains("customers");
                                    }
                                    catch { return false; }
                                })?.AsWindow(),
                        TimeSpan.FromSeconds(10),
                        TimeSpan.FromMilliseconds(500),
                        throwOnTimeout: false
                    ).Result;
                    
                    if (customersWindow == null)
                    {
                        Console.WriteLine("\n  ERROR: Maintain Customers window not found!");
                        Console.WriteLine("  Available windows:");
                        var allWindows = desktop.FindAllChildren(cf.ByControlType(ControlType.Window));
                        foreach (var win in allWindows)
                        {
                            try
                            {
                                Console.WriteLine($"    - Name: '{win.Name}'");
                            }
                            catch { }
                        }
                        throw new Exception("Could not find 'Maintain Customers/Prospects' window!");
                    }
                    
                    Console.WriteLine($"✓ Found window: '{customersWindow.Name}'");
                    Thread.Sleep(500);

                    // Bring the window to the OS foreground so Keyboard.Type goes to the right place.
                    // The Maintain Customers window is an MDI child — without this, keystrokes can
                    // land on the wrong window or be swallowed entirely.
                    customersWindow.SetForeground();
                    Thread.Sleep(500);

                    Console.WriteLine("\nStep 12: Entering Customer ID...");

                    // Sage 50 Customer IDs are max 20 characters.
                    // CUST + MMddHHmmss = 14 characters – safely within the limit.
                    string customerId = $"CUST{DateTime.Now:MMddHHmmss}";

                    var customerIdField = customersWindow.FindFirstDescendant(cf.ByAutomationId("txtCustomerID"))
                                       ?? customersWindow.FindFirstDescendant(cf.ByName("Customer ID:"))
                                       ?? customersWindow.FindFirstDescendant(cf.ByName("Customer ID"))
                                       ?? customersWindow.FindAllDescendants(cf.ByControlType(ControlType.Edit)).FirstOrDefault();

                    if (customerIdField == null)
                    {
                        Console.WriteLine("\n  ERROR: Customer ID field not found!");
                        Console.WriteLine("  Available Edit controls:");
                        var allEdits = customersWindow.FindAllDescendants(cf.ByControlType(ControlType.Edit));
                        foreach (var edit in allEdits.Take(10))
                        {
                            try { Console.WriteLine($"    - Name: '{edit.Name}' | AutomationId: '{edit.AutomationId}'"); }
                            catch { }
                        }
                        throw new Exception("Could not find Customer ID field!");
                    }

                    // Click to give the field Windows focus, then type using real keystrokes.
                    // AsTextBox().Text = value is silently ignored by Sage 50 WinForms controls
                    // because it uses UIA ValuePattern and never fires the TextChanged event.
                    customerIdField.Click();
                    Thread.Sleep(400);
                    Keyboard.Press(VirtualKeyShort.CONTROL);
                    Keyboard.Press(VirtualKeyShort.KEY_A);
                    Keyboard.Release(VirtualKeyShort.KEY_A);
                    Keyboard.Release(VirtualKeyShort.CONTROL);
                    Thread.Sleep(100);
                    Keyboard.Type(customerId);
                    Console.WriteLine($"✓ Entered Customer ID: '{customerId}' ({customerId.Length} chars)");
                    // Tab out so Sage 50 validates the ID and unlocks the Name field
                    Keyboard.Press(VirtualKeyShort.TAB);
                    Keyboard.Release(VirtualKeyShort.TAB);
                    Thread.Sleep(600);

                    Console.WriteLine("\nStep 12b: Entering Customer Name (required field)...");

                    string customerName = $"Test Customer {DateTime.Now:yyyyMMdd}";

                    var customerNameField =
                        customersWindow.FindFirstDescendant(cf.ByAutomationId("txtName"))
                        ?? customersWindow.FindFirstDescendant(cf.ByAutomationId("txtCustomerName"))
                        ?? customersWindow.FindFirstDescendant(cf.ByAutomationId("masktxtName"))
                        ?? customersWindow.FindFirstDescendant(cf.ByName("Name:"))
                        ?? customersWindow.FindFirstDescendant(cf.ByName("Name"))
                        ?? customersWindow.FindFirstDescendant(cf.ByName("Customer Name"));

                    if (customerNameField != null)
                    {
                        customerNameField.Click();
                        Thread.Sleep(400);
                        Keyboard.Press(VirtualKeyShort.CONTROL);
                        Keyboard.Press(VirtualKeyShort.KEY_A);
                        Keyboard.Release(VirtualKeyShort.KEY_A);
                        Keyboard.Release(VirtualKeyShort.CONTROL);
                        Thread.Sleep(100);
                        Keyboard.Type(customerName);
                        Console.WriteLine($"✓ Entered Customer Name: '{customerName}'");
                    }
                    else
                    {
                        // After Tab from Customer ID, focus is on the Name field – just type
                        Console.WriteLine("  Name field not found by locator – typing into currently focused field...");
                        Keyboard.Press(VirtualKeyShort.CONTROL);
                        Keyboard.Press(VirtualKeyShort.KEY_A);
                        Keyboard.Release(VirtualKeyShort.KEY_A);
                        Keyboard.Release(VirtualKeyShort.CONTROL);
                        Thread.Sleep(100);
                        Keyboard.Type(customerName);
                        Console.WriteLine($"✓ Entered Customer Name via fallback: '{customerName}'");
                    }

                    Thread.Sleep(400);

                    Console.WriteLine("\nStep 13: Clicking 'Save & New' button in the m_toolbar...");

                    // The toolbar AutomationId is 'm_toolbar' on the Maintain Customers/Prospects window
                    var maintainToolbar = customersWindow.FindFirstDescendant(cf.ByAutomationId("m_toolbar"))
                                      ?? customersWindow.FindFirstChild(cf.ByAutomationId("m_toolbar"));

                    if (maintainToolbar == null)
                    {
                        Console.WriteLine("  m_toolbar not found, listing all toolbars and their children:");
                        foreach (var tb in customersWindow.FindAllDescendants(cf.ByControlType(ControlType.ToolBar)))
                        {
                            try
                            {
                                Console.WriteLine($"  ToolBar: Name='{tb.Name}' AutoId='{tb.AutomationId}'");
                                foreach (var btn in tb.FindAllChildren())
                                    Console.WriteLine($"    - Name: '{btn.Name}' | AutoId: '{btn.AutomationId}' | Type: {btn.ControlType}");
                            }
                            catch { }
                        }
                        throw new Exception("Could not find toolbar 'm_toolbar' on the Maintain Customers/Prospects window!");
                    }

                    Console.WriteLine($"  Found toolbar: '{maintainToolbar.Name}' | AutoId: '{maintainToolbar.AutomationId}'");
                    Console.WriteLine("  Toolbar buttons:");
                    foreach (var btn in maintainToolbar.FindAllChildren())
                    {
                        try { Console.WriteLine($"    - Name: '{btn.Name}' | AutoId: '{btn.AutomationId}' | Type: {btn.ControlType}"); }
                        catch { }
                    }

                    // Find "Save & New" button — try AutomationId first, then by name
                    var saveNewButton = maintainToolbar.FindFirstDescendant(cf.ByAutomationId("btnSaveNew"))
                                    ?? maintainToolbar.FindFirstChild(cf.ByAutomationId("btnSaveNew"))
                                    ?? maintainToolbar.FindFirstDescendant(cf.ByName("Save & New"))
                                    ?? maintainToolbar.FindFirstDescendant(cf.ByName("Save &amp; New"))
                                    ?? maintainToolbar.FindAllChildren()
                                                      .FirstOrDefault(b => { try { return b.Name?.ToLower().Contains("save") == true && b.Name?.ToLower().Contains("new") == true; } catch { return false; } });

                    if (saveNewButton == null)
                    {
                        Console.WriteLine("\n  ERROR: 'Save & New' button not found in m_toolbar!");
                        throw new Exception("Could not find 'Save & New' button in toolbar 'm_toolbar'!");
                    }

                    Console.WriteLine($"  Found 'Save & New': Name='{saveNewButton.Name}' | AutoId='{saveNewButton.AutomationId}'");

                    // Use InvokePattern (most reliable for toolbar buttons), fall back to mouse click
                    var invokePattern = saveNewButton.Patterns?.Invoke?.Pattern;
                    if (invokePattern != null)
                        invokePattern.Invoke();
                    else
                        saveNewButton.Click();

                    Console.WriteLine("✓ Clicked 'Save & New' button");
                    Thread.Sleep(1500);

                    Console.WriteLine("\n✓ SUCCESS: Customer created successfully!");
                    Console.WriteLine($"  Customer ID: {customerId}");
                    Console.WriteLine("\nPress any key to exit...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ ERROR: {ex.Message}");
                    Console.WriteLine(ex.StackTrace);
                }
            }
        }
    }
}
