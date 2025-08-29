using System.Collections.ObjectModel;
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

namespace Task8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> products { get; } = new ObservableCollection<Product>();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            products.Add(new Product()
            {
                ProductName = "Яблоки",
                ProductCost = 200,
                ImagePath = "Images/Apple.png",
                Category = Categories.Food
            }
            );
            products.Add(new Product()
            {
                ProductName = "Холодильник",
                ProductCost = 55000,
                ImagePath = "Images/Freezer.png",
                Category = Categories.Apliances
            }
            );
            products.Add(new Product()
            {
                ProductName = "Бананы",
                ProductCost = 150,
                ImagePath = "Images/Banana.png",
                Category = Categories.Food
            }
            );
        }
    }
}