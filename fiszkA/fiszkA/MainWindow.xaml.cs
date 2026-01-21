using System.Windows;

namespace fiszkA
{
    public partial class MainWindow : Window // ta część kodu zosatnie skompilowana przez kompilator na podstawie pliku xaml ta klasa dekaruje okno 
    {
        public MainWindow()/// ta metoda to budowniczy który buduje okna w pamięci komputera 
        {
            InitializeComponent(); 
        }

        private void PrzyciskStart_Click(object sender, RoutedEventArgs e)
        {
            WyborTaliWindow oknoWyboru = new WyborTaliWindow();//tworzy nowe okna które odpowiadją za wybór fiszek
            oknoWyboru.Show();
            this.Close();
        }

        private void PrzyciskWyjscie_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}