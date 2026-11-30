using System.Diagnostics.Eventing.Reader;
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

namespace polafigur
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonClick_OblPoleKw(object sender, RoutedEventArgs e)
        {
            int bok;

            if(int.TryParse(tbSquareSide.Text, out bok))
            {
                tbSquareArea.Text = Math.Pow(bok, 2).ToString();
            }
            else
            {
                MessageBox.Show("Bok musi być liczbą!");
            }
        }

        private void ButtonClick_OblObwKw(object sender, RoutedEventArgs e)
        {
            int bok;

            if (int.TryParse(tbSquareSide.Text, out bok))
            {
                tbSquarePerimeter.Text = (4 * int.Parse(tbSquareSide.Text)).ToString();
            }
            else
            {
                MessageBox.Show("Bok musi być liczbą!");
            }
        }

        private void ButtonClick_OblPoleProst(object sender, RoutedEventArgs e)
        {
            int bok1;
            int bok2;

            if (int.TryParse(tbRectangleLength.Text, out bok1) && int.TryParse(tbRectangleWidth.Text, out bok2))
            {
                tbRectangleArea.Text = (int.Parse(tbRectangleLength.Text) * int.Parse(tbRectangleWidth.Text)).ToString();
            }
            else
            {
                MessageBox.Show("Bok musi być liczbą!");
            }
        }

        private void ButtonClick_OblObwProst(object sender, RoutedEventArgs e)
        {
            int bok1;
            int bok2;

            if (int.TryParse(tbRectangleLength.Text, out bok1) && int.TryParse(tbRectangleWidth.Text, out bok2))
            {
                tbRectanglePerimeter.Text = (2 * (int.Parse(tbRectangleLength.Text) + int.Parse(tbRectangleWidth.Text))).ToString();
            }
            else
            {
                MessageBox.Show("Bok musi być liczbą!");
            }
        }
    }
}