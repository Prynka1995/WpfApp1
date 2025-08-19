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

namespace Task1_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int status = 0;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void button_Click(object sender, RoutedEventArgs e)
        {
            status++;
            if (status == 4) status = 1;
            Color gcolor = Color.FromRgb(0, 128, 0);
            Color ycolor = Color.FromRgb(255, 255, 0);
            Color rcolor = Color.FromRgb(255, 0, 0);
            Color greyColor = Color.FromRgb(128, 128, 128);

            switch (status)
            {
                case 1:
                    gCircle.Fill = new SolidColorBrush(gcolor);
                    yCircle.Fill = new SolidColorBrush(greyColor);
                    rCircle.Fill = new SolidColorBrush(greyColor);
                    break;
                case 2:
                    gCircle.Fill = new SolidColorBrush(greyColor);
                    yCircle.Fill = new SolidColorBrush(ycolor);
                    rCircle.Fill = new SolidColorBrush(greyColor);
                    break;
                case 3:
                    gCircle.Fill = new SolidColorBrush(greyColor);
                    yCircle.Fill = new SolidColorBrush(greyColor);
                    rCircle.Fill = new SolidColorBrush(rcolor);
                    break;
            }
        }
    }
}