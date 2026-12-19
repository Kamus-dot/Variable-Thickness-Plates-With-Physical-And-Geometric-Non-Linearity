using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Windows;
using WPFPlateModel.ViewModels;
using System.Windows.Controls;
using WPFPlateModel.Models;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using WPFPlateModel.Helpers;

namespace WPFPlateModel.Behaviors
{
    public partial class SliderBehavior : Behavior<Slider>
    {
        public static readonly DependencyProperty CollectionProperty =
            DependencyProperty.Register(nameof(Collection), typeof(ObservableDictionary<double, InfoPlateModel>), 
                typeof(SliderBehavior), new PropertyMetadata(null));
           
        public static readonly DependencyProperty AmountOfCallsProperty =
            DependencyProperty.Register(nameof(AmountOfCalls), typeof(int), 
                typeof(SliderBehavior), new PropertyMetadata(0));
       
        public ObservableDictionary<double, InfoPlateModel> Collection
        {
            get { return (ObservableDictionary<double, InfoPlateModel>)GetValue(CollectionProperty); }
            set { SetValue(CollectionProperty, value); }
        }

        public int AmountOfCalls
        {
            get { return (int)GetValue(AmountOfCallsProperty); }
            set { SetValue(AmountOfCallsProperty, value); }
        }

        public void Collection_Changed()
        {
            AmountOfCalls++;
            var Bar = new DoubleCollection([.. Collection.Keys]);
            AssociatedObject.Ticks = Bar;
            AssociatedObject.Maximum = Collection.Keys.Last();
        }

        public void Value_Changed()
        {
            double limit = 1;
            double min = 1;
            var mvm = AssociatedObject.DataContext as MainViewModel;
            if (mvm is not null)
            { 
                min = mvm.Min;
                limit = mvm.Limit; 
            }
            var brushColor = MapHeat.CreateHardBrush([.. (from x in Collection 
                                                      where AssociatedObject.Value >= x.Key 
                                                      select (x.Value.MaxTens - min)/limit)]);
            AssociatedObject.Background = brushColor;
        }
    }
}
