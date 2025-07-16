using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Task4
{
    public class MyButton : Button
    {
        // Регистрация DependencyProperty (свойства зависимостей)
        public static readonly DependencyProperty IsToggledProperty =
            DependencyProperty.Register(
                nameof(IsToggled), // 1. Имя свойства (используется в XAML и привязках данных)   
                typeof(bool), // 2. Тип свойства (в данном случае string)  
                typeof(MyButton), // 3. Тип владельца свойства (класс, в котором объявлено свойство)

                // 4. Метаданные свойства (настройки поведения)
                new FrameworkPropertyMetadata(
                    // 4.1. Значение по умолчанию (пустая строка)
                    false,

                    // 4.2. Флаги поведения свойства (комбинация через битовые OR)
                    FrameworkPropertyMetadataOptions.None,

                    // 4.3. Callback при изменении значения свойства
                    new PropertyChangedCallback(OnIsToggledPropertyChanged),

                    // 4.4. Callback для принудительного изменения значения (Coerce)
                    new CoerceValueCallback(CoerceText),

                    // 4.5. Запрещено ли анимировать это свойство (true - запрещено)
                    true,

                    // 4.6. Когда обновлять источник привязки по умолчанию
                    UpdateSourceTrigger.LostFocus    // Обновлять при потере фокуса
                )
            );

        // CLR-обертка для удобства работы со свойством
        public bool IsToggled
        {
            // Получение значения через систему DependencyProperty
            get => (bool)GetValue(IsToggledProperty);

            // Установка значения через систему DependencyProperty
            set => SetValue(IsToggledProperty, value);
        }

        // Метод обратного вызова при изменении свойства
        private static void OnIsToggledPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // d - объект, где изменилось свойство
            // e.OldValue - предыдущее значение
            // e.NewValue - новое значение
            // 3. Колбэк при изменении счетчика
            var button = (MyButton)d;
            bool newValue = (bool)e.NewValue;

            // Обновляем текст кнопки
            button.Content = newValue == false
                ? "OFF"
                : "ON";
            button.Content = newValue == false
                ? "OFF"
                : "ON";

        }

        // Метод для принудительной коррекции значения
        private static object CoerceText(DependencyObject d, object baseValue)
        {
            // d - объект, где запрашивается значение
            // baseValue - предлагаемое новое значение
            // Можно модифицировать значение перед установкой
            return baseValue; // В данном случае просто возвращаем как есть
        }

        // 4. Конструктор
        public MyButton()
        {
            // Инициализация
            Content = "OFF";
            Background = Brushes.Red;
            

            //// Обработчик клика
            Click += (sender, e) =>
            {
                IsToggled = !IsToggled;
                Background = IsToggled ? Brushes.Green : Brushes.Red;
            };
        }

    }
}
