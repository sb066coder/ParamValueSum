using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace ParamValueSum
{
    internal class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            CreateRibbon(application);
            return Result.Succeeded;
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        private void CreateRibbon(UIControlledApplication application)
        {
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            string tabName = "ПЛ-Тест";
            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
            }
            RibbonPanel panel =
                application.GetRibbonPanels(tabName).FirstOrDefault(rp => rp.Name == "Инструменты") ??
                application.CreateRibbonPanel(tabName, "Инструменты");
            AddButton(panel, "Сумма\nпараметров", assemblyPath, "ParamValueSum.LaunchProgram",
                      "Открывает окно суммы значений параметров",
                      @"/ParamValueSum;component/Resources/Icons/ParamValueSum 32x32.png");
        }

        private void AddButton(RibbonPanel ribbonPanel, string buttonName, string path,
                               string lincToCommand, string toolTip, string largeImagePath/*,
                               string smallImagePath, string helpLink*/)
        {
            PushButtonData buttonData = new PushButtonData(buttonName, buttonName, path, lincToCommand);
            //buttonData.SetContextualHelp(new ContextualHelp(ContextualHelpType.Url, helpLink));
            PushButton button = ribbonPanel.AddItem(buttonData) as PushButton;
            button.ToolTip = toolTip;
            button.LargeImage =
                (ImageSource)new BitmapImage(new Uri(largeImagePath, UriKind.RelativeOrAbsolute));
            //button.Image = new BitmapImage(new Uri(smallImagePath, UriKind.RelativeOrAbsolute));
        }
    }
}
