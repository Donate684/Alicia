using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace Alicia.App.Converters;

public class IntEqualsConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null || parameter is null) return false;
        if (!int.TryParse(value.ToString(), out int v)) return false;
        if (!int.TryParse(parameter.ToString(), out int p)) return false;
        return v == p;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool b && b && parameter != null && int.TryParse(parameter.ToString(), out int p))
        {
            return p;
        }
        return BindingOperations.DoNothing;
    }
}
