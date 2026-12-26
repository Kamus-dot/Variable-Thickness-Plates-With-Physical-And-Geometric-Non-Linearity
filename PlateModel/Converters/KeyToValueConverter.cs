using System.Globalization;
using System.Windows;
using System.Windows.Data;
using WPFPlateModel.Models;
using System.Reflection;

namespace WPFPlateModel.Converters
{
    class KeyToValueConverter : IMultiValueConverter
    {
        // ViewModel -> View
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is IDictionary<float, InfoPlateModel> dict
                && values[1] is float key)
                return dict[key];

            return DependencyProperty.UnsetValue;

        }
        // View -> ViewModel
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
