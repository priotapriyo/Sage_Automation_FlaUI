using System;
using System.Linq;
using System.Threading;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.Core.Exceptions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace Sage50Automation
{
    public static class Sage50Helper
    {
        public const string Sage50Path = @"C:\Program Files (x86)\Sage\Peachtree\Peachw.exe";
        public static readonly string[] CompanyNames = { "Bellwether Garden Supply", "Bellweather Garden Supply" };

        public static Window WaitForWindow(UIA3Automation automation, string[] namesOrContains, TimeSpan timeout)
        {
            var result = Retry.WhileNull(
                () =>
                {
                    var desktop = automation.GetDesktop();
                    var cf = new ConditionFactory(new UIA3PropertyLibrary());

                    foreach (var n in namesOrContains)
                    {
                        var exact = desktop.FindFirstDescendant(cf.ByControlType(ControlType.Window).And(cf.ByName(n)));
                        if (exact != null) return exact.AsWindow();
                    }

                    var windows = desktop.FindAllChildren(cf.ByControlType(ControlType.Window));
                    var contains = windows.FirstOrDefault(win =>
                        !string.IsNullOrWhiteSpace(win.Name) &&
                        namesOrContains.Any(n => win.Name.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0));
                    return contains?.AsWindow();
                },
                timeout,
                TimeSpan.FromMilliseconds(500),
                throwOnTimeout: true
            );

            var w = result.Result;
            Thread.Sleep(800);
            return w;
        }

        public static void InvokeOrClick(AutomationElement el)
        {
            if (el == null) throw new Exception("Element to click not found.");
            el.Focus();
            var invoke = el.Patterns?.Invoke?.Pattern;
            if (invoke != null)
            {
                invoke.Invoke();
                return;
            }
            Mouse.Click(el.GetClickablePoint());
        }

        public static void SelectCompanyItem(AutomationElement root, string[] companyNames, TimeSpan timeout)
        {
            var result = Retry.WhileNull(
                () =>
                {
                    var cf = new ConditionFactory(new UIA3PropertyLibrary());

                    var container = root.FindFirstDescendant(cf.ByControlType(ControlType.List))
                                 ?? root.FindFirstDescendant(cf.ByControlType(ControlType.DataGrid))
                                 ?? root.FindFirstDescendant(cf.ByControlType(ControlType.Tree))
                                 ?? root;

                    var items = container.FindAllDescendants(cf.ByControlType(ControlType.ListItem))
                               .Concat(container.FindAllDescendants(cf.ByControlType(ControlType.TreeItem)))
                               .Concat(container.FindAllDescendants(cf.ByControlType(ControlType.DataItem)))
                               .ToArray();

                    if (items.Length == 0)
                        items = container.FindAllDescendants();

                    var target = items.FirstOrDefault(i =>
                    {
                        try
                        {
                            return !string.IsNullOrWhiteSpace(i.Name) &&
                                   companyNames.Any(n => i.Name.Equals(n, StringComparison.OrdinalIgnoreCase));
                        }
                        catch (PropertyNotSupportedException) { return false; }
                    })
                    ?? items.FirstOrDefault(i =>
                    {
                        try
                        {
                            return !string.IsNullOrWhiteSpace(i.Name) &&
                                   companyNames.Any(n => i.Name.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0);
                        }
                        catch (PropertyNotSupportedException) { return false; }
                    });
                    return target;
                },
                timeout,
                TimeSpan.FromMilliseconds(500),
                throwOnTimeout: true
            );

            var item = result.Result;
            if (item == null) throw new Exception("Company list item not found.");

            item.Focus();
            var pt = item.GetClickablePoint();
            Mouse.Click(pt);
            Thread.Sleep(200);
            Mouse.DoubleClick(pt);
        }
    }
}
