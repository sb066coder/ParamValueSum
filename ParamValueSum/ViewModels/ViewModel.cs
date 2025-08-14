using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ParamValueSum.Model;
using ParamValueSum.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ParamValueSum.ViewModels {
  internal class ViewModel : INotifyPropertyChanged {
    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    private UIApplication uiApp;

    internal ViewModel(UIApplication uiApp) {
      this.uiApp = uiApp;
      PerformCalculateSum(null);
    }

    private ObservableCollection<PSumItem> pSumItems;
    public ObservableCollection<PSumItem> PSumItems {
      get { return pSumItems; }
      set {
        pSumItems = value;
        OnPropertyChanged();
      }
    }

    private int roundBy = 2;
    public int RoundBy {
      get { return roundBy; }
      set {
        roundBy = value;
        OnPropertyChanged();
      }
    }
    private string inputMultiplier = "1.0";
    public string InputMultiplier {
      get { return inputMultiplier; }
      set {
        char decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
        value = value.Replace('.', decimalSeparator);
        value = value.Replace(',', decimalSeparator);
        if (double.TryParse(value, out double result)) {
          inputMultiplier = value;
          Multiplier = result;
          OnPropertyChanged();
        } else {
          inputMultiplier = "1.0";
          Multiplier = 1.0;
          OnPropertyChanged();
        }
      }
    }
    private double multiplier = 1.0;
    public double Multiplier {
      get { return multiplier; }
      set {
        multiplier = value;
        OnPropertyChanged();
      }
    }

    private RelayCommand calculateSum;
    public RelayCommand CalculateSum {
      get {
        if (calculateSum == null) {
          calculateSum = new RelayCommand(PerformCalculateSum);
        }
        return calculateSum;
      }
    }

    public void PerformCalculateSum(object commandParameter) {
      Document doc = uiApp.ActiveUIDocument.Document;

      PSumItems = new ObservableCollection<PSumItem>(UserActions.GetPSumItems(uiApp, doc));
    }

    private RelayCommand decreaseRoundByClick;
    public RelayCommand DecreaseRoundByClick {
      get {
        if (decreaseRoundByClick == null) {
          decreaseRoundByClick = new RelayCommand(PerformDecreaseRoundByClick);
        }

        return decreaseRoundByClick;
      }
    }

    private void PerformDecreaseRoundByClick(object commandParameter) {
      if (RoundBy > 0) {
        RoundBy -= 1;
      }
    }

    private RelayCommand increaseRoundByClick;
    public RelayCommand IncreaseRoundByClick {
      get {
        if (increaseRoundByClick == null) {
          increaseRoundByClick = new RelayCommand(PerformIncreaseRoundByClick);
        }

        return increaseRoundByClick;
      }
    }

    private void PerformIncreaseRoundByClick(object commandParameter) {
      if (RoundBy < 5) {
        RoundBy += 1;
      }
    }
    private RelayCommand copyToClipboard;
    public RelayCommand CopyToClipboard {
      get {
        if (copyToClipboard == null) {
          copyToClipboard = new RelayCommand(PerformCopyToClipboard);
        }
        return copyToClipboard;
      }
    }
    private void PerformCopyToClipboard(object commandParameter) {
      Clipboard.SetText(commandParameter as string);
    }
  }
}
