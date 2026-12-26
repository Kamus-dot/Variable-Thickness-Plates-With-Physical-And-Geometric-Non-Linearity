using System.Windows;
using WPFPlateModel.ViewModels;

namespace WPFPlateModel
{
    /// <summary>
    /// Логика взаимодействия для GraphView.xaml
    /// </summary>
    public partial class GraphWindow : Window
    {
        public GraphWindow(string parameter, Func<string, GraphViewModel> func)
        {
            InitializeComponent();
            DataContext = func(parameter);
        }
    }
}
