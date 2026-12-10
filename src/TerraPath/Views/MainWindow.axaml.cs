using Avalonia.Controls;

namespace TerraPath.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Platno.Teren = new TerraPath.Models.GeneratorTerena().Gradient(100, 100);
    }
}