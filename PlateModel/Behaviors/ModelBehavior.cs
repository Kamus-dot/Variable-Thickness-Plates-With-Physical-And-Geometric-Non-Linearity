using HelixToolkit.Wpf.SharpDX;
using Microsoft.Xaml.Behaviors;
using System.Windows;
using WPFPlateModel.Models;
using WPFPlateModel.ViewModels;

namespace WPFPlateModel.Behaviors
{
    public partial class ModelBehavior : Behavior<MeshGeometryModel3D>
    {
        public void OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            float key = (float)e.NewValue;
            var mvm = AssociatedObject.DataContext as MainViewModel;
            if (mvm.PlateStateStorage.Dict.TryGetValue(key, out InfoPlateModel? plate))
            {
                AssociatedObject.Geometry = mvm.ModelMeshSetUp(plate);
            }
        }
    }
}
