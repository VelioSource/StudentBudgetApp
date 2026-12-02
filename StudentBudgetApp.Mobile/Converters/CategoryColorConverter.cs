using System.Globalization;

namespace StudentBudgetApp.Mobile.Converters;

// Gives the selected category button a light blue background
public class CategoryColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value != null && value.ToString() == parameter?.ToString())
        {
            return Color.FromArgb("#C9D8F0");
        }

        return Colors.White;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}