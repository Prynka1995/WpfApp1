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

namespace Task3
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Проверка согласия
            if (!CheckBox1.IsChecked ?? false)
            {
                MessageBox.Show("Ошибка: сам не люблю ФЗ 152!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //Курсы
            var selectedCourse = CourseList.SelectedItems
                   .Cast<ListBoxItem>()
                   .Select(item => item.Content.ToString())
                   .ToList();

            string message = $"Студент: {StudentName.Text}\n" +
            $"Факультет: {FacultetComboBox.Text}\n" +
            $"Курсы: {string.Join(", ", selectedCourse)}\n";

            MessageBox.Show(message, "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}