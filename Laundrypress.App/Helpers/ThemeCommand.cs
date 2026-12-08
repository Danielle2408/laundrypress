using System.Windows.Input;

namespace Laundrypress.App.Helpers;

public static class ThemeCommand
{
    public static ICommand Basculer { get; } = new RelayCommand(_ => App.Theme.BasculerClairSombre());
}
