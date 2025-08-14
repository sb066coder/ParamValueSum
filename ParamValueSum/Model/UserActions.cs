using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ParamValueSum.Model {
  internal static class UserActions {
    internal static List<PSumItem> GetPSumItems(UIApplication uiApp, Document doc) {
      var elements = uiApp.ActiveUIDocument.Selection.GetElementIds().Select(doc.GetElement);
      if (elements.Count() == 0)
        return new List<PSumItem>();
      var pMaps = elements.Select(e => e.ParametersMap);
      return elements.First()
          .Parameters.Cast<Parameter>()
          .Where(p => p.StorageType == StorageType.Integer || p.StorageType == StorageType.Double)
          .Select(p => p.Definition.Name)
          .Where(n => pMaps.All(pm => pm.Contains(n)))
          .Select(name => {
            double valueSum = pMaps.Aggregate(0.0, (sum, pm) => {
              Parameter p = pm.get_Item(name);
              return sum + (p.StorageType == StorageType.Double ? p.AsDouble() : p.AsInteger());
            });
            string unit;
            ForgeTypeId ftId = null;
            try {
              ftId = pMaps.First().get_Item(name).GetUnitTypeId();
            } catch (Exception) {
            }
            if (ftId != null) {
              unit = GetUnit(ftId);
              valueSum = UnitUtils.ConvertFromInternalUnits(valueSum, ftId);
            } else {
              unit = "";
            }
            return new PSumItem(name, valueSum, unit);
          })
          .OrderBy(e => e.PName)
          .ToList();
    }
    static Dictionary<string, string> unitDict =
        new Dictionary<string, string>() { { "MILLIMETERS", "мм" },
                                           { "CUBIC_METERS", "м³" },
                                           { "SQUARE_METERS", "м²" },
                                           { "METERS", "м" } };

    private static string GetUnit(ForgeTypeId ftId) {
      if (ftId == null)
        return "";
      string catUnit = UnitUtils.GetTypeCatalogStringForUnit(ftId);
      if (unitDict.ContainsKey(catUnit)) {
        return unitDict[catUnit];
      }
      return catUnit;
    }
  }
}
