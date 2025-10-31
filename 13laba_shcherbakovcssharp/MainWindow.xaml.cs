using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _13laba_shcherbakovcssharp;


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Button myButton = new Button();
        myButton.Content = "Hello";

        Grid.SetColumn(myButton, 0);
        Grid.SetRow(myButton, 0);

        Grid myGrid = (Grid)FindName("myGrid");
        myGrid.Children.Add(myButton);
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Hello");
    }
}

