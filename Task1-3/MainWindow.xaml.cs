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

namespace Task1_3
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

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            Random rnd = new Random();
            Button button = (Button)sender;

            int rndWidth = rnd.Next(Convert.ToInt32(button.ActualWidth - MainGrid.ActualWidth), Convert.ToInt32(MainGrid.ActualWidth - button.ActualWidth));

            int rndHeight = rnd.Next(Convert.ToInt32(button.ActualHeight / 2 + button.ActualHeight - MainGrid.ActualHeight),Convert.ToInt32(MainGrid.ActualHeight - button.ActualHeight - button.ActualHeight / 2));

            button.Margin = new Thickness(rndWidth, rndHeight, 0,0);
        }
    }
}