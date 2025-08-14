using ParamValueSum.ViewModels;
using System.Windows;

namespace ParamValueSum.Views
{
    partial class MainWindow : Window
    {
        internal MainWindow(ViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}
