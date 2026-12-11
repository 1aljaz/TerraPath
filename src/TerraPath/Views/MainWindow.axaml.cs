using Avalonia.Controls;

namespace TerraPath.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Platno.Teren = new TerraPath.Models.GeneratorTerena().PerlinovSum(100, 100, 10, 69);
    }
}