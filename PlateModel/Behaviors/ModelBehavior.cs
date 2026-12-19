using CommunityToolkit.Mvvm.Input;
using HelixToolkit.Wpf.SharpDX;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using WPFPlateModel.Helpers;
using WPFPlateModel.Models;
using WPFPlateModel.ViewModels;

namespace WPFPlateModel.Behaviors
{
    public partial class ModelBehavior : Behavior<MeshGeometryModel3D>
    {
        public void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            double key = e.NewValue;
            var mvm = AssociatedObject.DataContext as MainViewModel;
            if (mvm.Dict.TryGetValue(key, out InfoPlateModel? plate))
            {
                AssociatedObject.Geometry = mvm.ModelMeshSetUp(plate);
            }
        }
    }
}
