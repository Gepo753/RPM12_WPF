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
        // Таймер для статусбара (из лекции)
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();
            StartTimer();
        }

        // 10. Статусбар: Вывод времени и даты
        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Tick += Timer_Tick;
            timer.Interval = new TimeSpan(0, 0, 1); // Обновление каждую секунду
            timer.IsEnabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            tbDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            tbTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        // 14. Очистка результатов при изменении исходных данных
        private void Input_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Если результаты уже есть, очищаем их
            if (tbResult1 != null && tbResult2 != null)
            {
                tbResult1.Text = "";
                tbResult2.Text = "";
            }
        }

        // Обработка нажатия на кнопку "Рассчитать"
        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            // 13. При нажатии на кнопку фокус на первое поле
            tbX1.Focus();

            // Проверка на пустоту (15. Уведомление при отсутствии данных)
            if (string.IsNullOrWhiteSpace(tbX1.Text) || string.IsNullOrWhiteSpace(tbY1.Text) ||
                string.IsNullOrWhiteSpace(tbX2.Text) || string.IsNullOrWhiteSpace(tbY2.Text) ||
                string.IsNullOrWhiteSpace(tbChislo.Text))
            {
                MessageBox.Show("Заполните все исходные данные!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Валидация и расчет для Задачи 1
            if (double.TryParse(tbX1.Text, out double x1) &&
                double.TryParse(tbY1.Text, out double y1) &&
                double.TryParse(tbX2.Text, out double x2) &&
                double.TryParse(tbY2.Text, out double y2))
            {
                double rasstoyanie = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
                tbResult1.Text = rasstoyanie.ToString("F2"); // Округляем до 2 знаков
            }
            else
            {
                MessageBox.Show("Координаты должны быть числами!", "Ошибка");
                return;
            }

            // Валидация и расчет для Задачи 2
            if (int.TryParse(tbChislo.Text, out int chislo))
            {
                // Проверка, что число трехзначное (от 100 до 999 или от -999 до -100)
                int absChislo = Math.Abs(chislo);
                if (absChislo >= 100 && absChislo <= 999)
                {
                    // Операция деления нацело (отбрасываем остаток)
                    int sotni = absChislo / 100;
                    tbResult2.Text = sotni.ToString();
                }
                else
                {
                    MessageBox.Show("Введите трехзначное число!", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Введите целое число!", "Ошибка");
            }
        }

        // Обработка нажатия Enter для вызова расчета (дополнительное удобство)
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Calculate_Click(sender, e);
            }
        }

        // Меню: Выход
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Меню: О программе
        private void Infa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №12\nВариант 12\nРазработал: [Ваше ФИО]\nЗадание: Расчет расстояния между точками и вычисление первой цифры числа.", "О программе");
        }
    }
}