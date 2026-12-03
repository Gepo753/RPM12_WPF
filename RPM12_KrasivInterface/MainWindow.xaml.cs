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
using System.Windows.Threading;

namespace RPM12_KrasivInterface
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
   
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();
            StartTimer();
        }

        // 11. Статусбар: Таймер для даты и времени (Лекция стр. 14)
        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Tick += (s, e) =>
            {
                tbDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
                tbTime.Text = DateTime.Now.ToString("HH:mm:ss");
            };
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.IsEnabled = true;
        }

        // 14. Очистка результатов при изменении исходных данных
        private void Input_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (tbResult1 != null) tbResult1.Text = "";
            if (tbResult2 != null) tbResult2.Text = "";
        }

        // ================= ЗАДАЧА 1 =================
        private void CalculateTask1_Click(object sender, RoutedEventArgs e)
        {
            // 13. Передача фокуса первому элементу
            tbX1.Focus();

            // 15. Проверка на пустоту
            if (string.IsNullOrWhiteSpace(tbX1.Text) || string.IsNullOrWhiteSpace(tbY1.Text) ||
                string.IsNullOrWhiteSpace(tbX2.Text) || string.IsNullOrWhiteSpace(tbY2.Text))
            {
                MessageBox.Show("Заполните все координаты!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (double.TryParse(tbX1.Text, out double x1) && double.TryParse(tbY1.Text, out double y1) &&
                double.TryParse(tbX2.Text, out double x2) && double.TryParse(tbY2.Text, out double y2))
            {
                // Формула расстояния
                double rasstoyanie = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
                tbResult1.Text = rasstoyanie.ToString("F2");
            }
            else
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка");
            }
        }

        // ================= ЗАДАЧА 2 =================
        private void CalculateTask2_Click(object sender, RoutedEventArgs e)
        {
            // 13. Передача фокуса
            tbChislo.Focus();

            if (string.IsNullOrWhiteSpace(tbChislo.Text))
            {
                MessageBox.Show("Введите число!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(tbChislo.Text, out int chislo))
            {
                int absChislo = Math.Abs(chislo);
                if (absChislo >= 100 && absChislo <= 999)
                {
                    // Вычисление первой цифры (сотни)
                    int sotni = absChislo / 100;
                    tbResult2.Text = sotni.ToString();
                }
                else
                {
                    MessageBox.Show("Число должно быть трехзначным (от 100 до 999)!", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Введите целое число!", "Ошибка");
            }
        }

        // Вспомогательный метод очистки полей из контекстного меню
        private void ClearInputs1_Click(object sender, RoutedEventArgs e)
        {
            tbX1.Clear(); tbY1.Clear(); tbX2.Clear(); tbY2.Clear();
            tbResult1.Text = "";
        }

        // Обработка Enter для вызова расчета
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CalculateTask1_Click(sender, e); // Или можно проверять активную вкладку
            }
        }

        // Меню: Выход
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        // Меню: О программе
        private void Infa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №12\nВариант 12\nРазработал: [Ваше ФИО]\nЗадание: 1. Расстояние между точками. 2. Первая цифра числа.", "О программе");
        }
    }
}
