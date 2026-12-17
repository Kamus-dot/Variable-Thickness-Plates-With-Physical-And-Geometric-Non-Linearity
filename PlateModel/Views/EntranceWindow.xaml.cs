using System;
using System.Windows;
using WPFPlateModel.ViewModels;

namespace WPFPlateModel
{
    public partial class EntranceWindow : Window
    {
        public EntranceWindow(EntranceViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
