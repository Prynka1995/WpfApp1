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
using static Task9.MainWindow;

namespace Task9
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ColorHistory colorHistory = new ColorHistory(); //Общий экземпляр класса
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ChangeColorExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            var random = new Random();
            // CurrentColor - это свойство для хранения текущего цвета
            var CurrentColor1 = new SolidColorBrush(Color.FromRgb(
                (byte)random.Next(256),
                (byte)random.Next(256),
                (byte)random.Next(256)));
            //var colorHistory = new ColorHistory();
            colorHistory.CurrentColor = CurrentColor1;
            border.Background = CurrentColor1;
        }
        private void UndoExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            //var colorHistory = new ColorHistory();
            if (colorHistory.ColorHistoryStack.Count > 1)
            {
                colorHistory.ColorHistoryStack.Pop(); // Удаляем текущий цвет
                border.Background = colorHistory.ColorHistoryStack.Peek(); // Берём предыдущий
            }
        }

        public class ColorHistory
        {
            private Stack<Brush> _colorHistory = new Stack<Brush>(); //Коллекция для хранения последовательности цветов
            private Brush _currentColor; //Поле 
            public Stack<Brush> ColorHistoryStack
            {
                get => _colorHistory;
            }
            public Brush CurrentColor //Свойство с проверкой
            {
                get => _currentColor;
                set
                {
                    _currentColor = value;

                    // Добавляем новый цвет в стек, если предыдущий цвет не такой же
                    // (либо стек пустой) 
                    if (_colorHistory.Count == 0 || _colorHistory.Peek() != value)
                    {
                        _colorHistory.Push(value);
                    }
                }
            }
        }
        private void CanExecuted(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = colorHistory.ColorHistoryStack.Count > 1 ? true : false;
        }
    }
}
