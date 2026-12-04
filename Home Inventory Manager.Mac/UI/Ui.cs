using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Home_Inventory_Manager
{
    /// <summary>Colours and small layout helpers used by every window.</summary>
    internal static class Ui
    {
        public static readonly IBrush Header = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse("#1F3550"), 0), new GradientStop(Color.Parse("#3B5F8A"), 1) },
        };
        public static readonly IBrush Page = new SolidColorBrush(Color.Parse("#EEF2F7"));
        public static readonly IBrush Panel = Brushes.White;
        public static readonly IBrush Line = new SolidColorBrush(Color.Parse("#D3DCE6"));
        public static readonly IBrush Accent = new SolidColorBrush(Color.Parse("#2F5D8A"));
        public static readonly IBrush Soft = new SolidColorBrush(Color.Parse("#5B6B7C"));
        public static readonly IBrush Warn = Brushes.Firebrick;

        /// <summary>A two-column grid of "Label:  input" rows.</summary>
        public static Grid Form(double labelWidth, params (string Label, Control Input)[] rows)
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions($"{labelWidth},*") };
            foreach (var (label, input) in rows)
            {
                int r = grid.RowDefinitions.Count;
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                bool tall = input is TextBox { AcceptsReturn: true };
                var l = new TextBlock
                {
                    Text = label,
                    FontWeight = FontWeight.SemiBold,
                    VerticalAlignment = tall ? VerticalAlignment.Top : VerticalAlignment.Center,
                    Margin = new Thickness(0, tall ? 10 : 4, 10, 4),
                    TextWrapping = TextWrapping.Wrap,
                };
                input.Margin = new Thickness(0, 3);
                Grid.SetRow(l, r);
                Grid.SetRow(input, r);
                Grid.SetColumn(input, 1);
                grid.Children.Add(l);
                grid.Children.Add(input);
            }
            return grid;
        }

        public static Border Card(string? title, Control content)
        {
            var stack = new StackPanel { Spacing = 6 };
            if (title != null)
                stack.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Accent });
            stack.Children.Add(content);
            return new Border
            {
                Background = Panel, BorderBrush = Line, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8), Padding = new Thickness(16, 12), Child = stack,
            };
        }

        public static TextBox Box(double? width = null) => width is double w ? new TextBox { Width = w, HorizontalAlignment = HorizontalAlignment.Left } : new TextBox();

        public static TextBox Multi(double height) => new() { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = height };

        public static ComboBox Combo(IEnumerable<string> items, bool editable = true, double? width = null)
        {
            var c = new ComboBox { IsEditable = editable, ItemsSource = items.ToList(), HorizontalAlignment = HorizontalAlignment.Stretch };
            if (width is double w) { c.Width = w; c.HorizontalAlignment = HorizontalAlignment.Left; }
            return c;
        }

        /// <summary>A date box that can be left empty ("no date").</summary>
        public static CalendarDatePicker Date() => new()
        {
            SelectedDateFormat = CalendarDatePickerFormat.Short,
            Watermark = "No date",
            Width = 200,
            HorizontalAlignment = HorizontalAlignment.Left,
        };

        public static StackPanel Row(double spacing, params Control[] items)
        {
            var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing };
            foreach (var c in items) p.Children.Add(c);
            return p;
        }

        public static string Money(decimal? amount) => amount?.ToString("N2", CultureInfo.CurrentCulture) ?? "";

        /// <summary>Empty is fine (unknown). Accepts 1200, 1,200.50 or $1,200. False if it isn't a number.</summary>
        public static bool TryMoney(string? text, out decimal? amount)
        {
            amount = null;
            text = (text ?? "").Trim();
            if (text == "") return true;
            if (!decimal.TryParse(text, NumberStyles.Currency, CultureInfo.CurrentCulture, out var d)) return false;
            amount = d;
            return true;
        }
    }
}
