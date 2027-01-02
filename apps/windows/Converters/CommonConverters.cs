using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MrAgenticAi.Windows.Converters;

/// <summary>
/// Converts boolean to brush
/// </summary>
public sealed class BoolToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && parameter is string param)
        {
            var parts = param.Split(';');
            if (parts.Length == 2)
            {
                var trueBrush = parts[0].StartsWith("{StaticResource")
                    ? (SolidColorBrush)Application.Current.TryFindResource(parts[0].Trim('{', '}').Split(' ')[1])
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString(parts[0])!);
                var falseBrush = parts[1].StartsWith("{StaticResource")
                    ? (SolidColorBrush)Application.Current.TryFindResource(parts[1].Trim('{', '}').Split(' ')[1])
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString(parts[1])!);
                return b ? trueBrush : falseBrush;
            }
        }
        return DependencyProperty.UnsetValue;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts boolean to icon string
/// </summary>
public sealed class BoolToIconConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool b && parameter is string param)
        {
            var parts = param.Split(';');
            if (parts.Length == 2)
                return b ? parts[0] : parts[1];
        }
        return "💬";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts role to horizontal alignment
/// </summary>
public sealed class RoleToAlignmentConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is string role && role == "user" ? HorizontalAlignment.Right : HorizontalAlignment.Left;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts role to label
/// </summary>
public sealed class RoleToLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is string role ? role switch
        {
            "user" => "You",
            "assistant" => "Assistant",
            "system" => "System",
            "tool" => "Tool",
            _ => role
        } : "Unknown";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts string to bool (non-empty = true)
/// </summary>
public sealed class StringToBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return !string.IsNullOrWhiteSpace(value as string);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts null to visibility
/// </summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var invert = parameter?.ToString() == "invert";
        var isNull = value == null;
        return (isNull ^ invert) ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts display name to initials
/// </summary>
public sealed class NameToInitialsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string name && !string.IsNullOrWhiteSpace(name))
        {
            var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return name.Substring(0, Math.Min(2, name.Length)).ToUpper();
        }
        return "A";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>
/// Converts status string to brush
/// </summary>
public sealed class StatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string status)
        {
            return status switch
            {
                "ACTIVE" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4ADE80")!),
                "PLANNED" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8B5CF6")!),
                "NOT CONNECTED" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A8A8A8")!),
                _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A8A8A8")!)
            };
        }
        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A8A8A8")!);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}