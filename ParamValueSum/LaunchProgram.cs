using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.Creation;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using ParamValueSum.ViewModels;
using ParamValueSum.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ParamValueSum {
  [Transaction(TransactionMode.Manual)]
  class LaunchProgram : IExternalCommand {
    private static MainWindow mainWindow;
    public Result Execute(ExternalCommandData commandData, ref string message,
                          ElementSet elements) {
      if (mainWindow == null) {
        ViewModel vm = new ViewModel(commandData.Application);
        mainWindow = new MainWindow(vm);
        mainWindow.Topmost = true;
        mainWindow.Closed += (sender, e) => { mainWindow = null; };
        UIApplication uiApp = commandData.Application;
        uiApp.Application.DocumentClosed += OnDocumentClosed;
      }
      if (mainWindow.IsVisible) {
        mainWindow.Activate();
      } else {
        mainWindow.Show();
      }
      return Result.Succeeded;
    }

    private void OnDocumentClosed(object sender, DocumentClosedEventArgs e) {
      Autodesk.Revit.ApplicationServices.Application app = sender as Autodesk.Revit.ApplicationServices.Application;
      if (app == null)
        return;

      if (app.Documents.Size == 0) {
        if (mainWindow != null) {

          app.DocumentClosed -= OnDocumentClosed;

          mainWindow.Dispatcher.Invoke(() => { mainWindow.Close(); });
        }
      }
    }
  }
}
