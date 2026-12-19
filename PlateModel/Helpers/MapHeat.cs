using HelixToolkit.Maths;
using System.Windows.Media;
using System.Windows;
using Color = System.Windows.Media.Color;

namespace WPFPlateModel.Helpers
{
    public static class MapHeat
    {
        /// <summary>
        /// Инженерная тепловая палитра (Jet): 0.0 = Синий (мин), 0.5 = Зеленый, 1.0 = Красный (макс)
        /// </summary>
        public static Color4 GetHeatMapColor(float t)
        {
            t = Math.Clamp(t, 0f, 1f);

            float r = Math.Clamp(1.5f - Math.Abs(4f * t - 3f), 0f, 1f);
            float g = Math.Clamp(1.5f - Math.Abs(4f * t - 2f), 0f, 1f);
            float b = Math.Clamp(1.5f - Math.Abs(4f * t - 1f), 0f, 1f);

            return new Color4(r, g, b, 1.0f);
        }
        public static Color ValueToColor(double value)
        {
            // value: 0 → синий, 0.5 → зелёный, 1 → красный
            value = Math.Clamp(value, 0.0, 1.0);

            byte r, g, b;

            if (value <= 0.5)
            {
                // Синий → Зелёный (0.0 → 0.5)
                double t = value / 0.5; // 0..1
                r = 0;
                g = (byte)(255 * t);
                b = (byte)(255 * (1 - t));
            }
            else
            {
                // Зелёный → Красный (0.5 → 1.0)
                double t = (value - 0.5) / 0.5; // 0..1
                r = (byte)(255 * t);
                g = (byte)(255 * (1 - t));
                b = 0;
            }

            return Color.FromRgb(r, g, b);
        }

        public static LinearGradientBrush CreateHardBrush(double[] values)
        {
            var brush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0.5),
                EndPoint = new Point(1, 0.5)
            };

            double step = 1.0 / values.Length;

            for (int i = 0; i < values.Length; i++)
            {
                Color c = ValueToColor(values[i]);
                brush.GradientStops.Add(new GradientStop(c, i * step));
                brush.GradientStops.Add(new GradientStop(c, (i + 1) * step));
            }

            return brush;
        }
    }
}
