using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Xaml.Behaviors;

namespace WPFPlateModel.Behaviors
{
    public partial class InfoPanelBehavior : Behavior<UIElement>
    {
        /// <summary>
        /// Время выполнения анимаций
        /// </summary>
        public static readonly DependencyProperty DurationProperty = DependencyProperty.Register(
            nameof(Duration), typeof(TimeSpan), typeof(InfoPanelBehavior), 
            new PropertyMetadata(TimeSpan.FromSeconds(0.3)));

        /// <summary>
        /// FrameworkElement у которого меняется толщина
        /// </summary>
        public static readonly DependencyProperty TabElementProperty = DependencyProperty.Register(
            nameof(TabElement), typeof(FrameworkElement), typeof(InfoPanelBehavior));

        public TimeSpan Duration
        {
            get => (TimeSpan)GetValue(DurationProperty);
            set => SetValue(DurationProperty, value);
        }
        public FrameworkElement TabElement
        {
            get => (FrameworkElement)GetValue(TabElementProperty);
            set => SetValue(TabElementProperty, value);
        }

        private double _actWidth;
        public void RunAnimation()
        {
            if (TabElement.ActualWidth == 0)
            {
                var sb = new Storyboard();

                var widthAnim = new DoubleAnimation(0, _actWidth, Duration);
                var rotateAnim = new DoubleAnimation(180, 0, Duration);

                Storyboard.SetTargetProperty(rotateAnim, new PropertyPath("RenderTransform.Angle"));
                Storyboard.SetTarget(rotateAnim, AssociatedObject);
                sb.Children.Add(rotateAnim);

                Storyboard.SetTargetProperty(widthAnim, new PropertyPath(FrameworkElement.WidthProperty));
                Storyboard.SetTarget(widthAnim, TabElement);
                sb.Children.Add(widthAnim);


                sb.Begin();
            }
            else
            {
                _actWidth = TabElement.ActualWidth;

                var sb = new Storyboard();
                var widthAnim = new DoubleAnimation(_actWidth, 0, Duration);
                var rotateAnim = new DoubleAnimation(0, 180, Duration);

                Storyboard.SetTargetProperty(widthAnim, new PropertyPath(FrameworkElement.WidthProperty));
                Storyboard.SetTarget(widthAnim, TabElement);
                sb.Children.Add(widthAnim);

                Storyboard.SetTargetProperty(rotateAnim, new PropertyPath("RenderTransform.Angle"));
                Storyboard.SetTarget(rotateAnim, AssociatedObject);
                sb.Children.Add(rotateAnim);

                sb.Begin();
            }
        }
    }
}
