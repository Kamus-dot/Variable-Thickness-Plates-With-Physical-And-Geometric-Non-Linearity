using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Windows;
using WPFPlateModel.ViewModels;
using System.Windows.Controls;
using WPFPlateModel.Models;

namespace WPFPlateModel.Behaviors
{
    public partial class PlateStateBehavior : Behavior<Slider>
    {
        public static readonly DependencyProperty CollectionProperty =
            DependencyProperty.Register(nameof(Collection), typeof(Dictionary<double, InfoPlateModel>), 
                typeof(PlateStateBehavior), new PropertyMetadata(null, PlateStateStorage_PropertyChanged));
           
        public static readonly DependencyProperty AmountOfCallsProperty =
            DependencyProperty.Register(nameof(AmountOfCalls), typeof(int), 
                typeof(PlateStateBehavior), new PropertyMetadata(0));
       
        public Dictionary<double, InfoPlateModel> Collection
        {
            get { return (Dictionary<double, InfoPlateModel>)GetValue(CollectionProperty); }
            set { SetValue(CollectionProperty, value); }
        }

        public int AmountOfCalls
        {
            get { return (int)GetValue(AmountOfCallsProperty); }
            set { SetValue(AmountOfCallsProperty, value); }
        }

        private static void PlateStateStorage_PropertyChanged(DependencyObject depobj, DependencyPropertyChangedEventArgs e)
        {
            ((PlateStateBehavior)depobj).DataContext_Changed();
        }

        public void DataContext_Changed()
        {
            AmountOfCalls++;
        }
    }
}
