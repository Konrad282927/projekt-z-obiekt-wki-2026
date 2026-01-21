using System.Collections.Generic;
using System.Windows;

namespace fiszkA
{
    public partial class DodajAlbumWindow : Window
    {
        private List<Fiszka> tymczasoweFiszki = new List<Fiszka>();// jest to prywatna lista która istnieje w pamięci tego konkretnego okna 

        public DodajAlbumWindow()
        {
            InitializeComponent();
        }

        private void DodajFiszke_Click(object sender, RoutedEventArgs e)
        {
            string pyt = InputPytanie.Text;// pobiera daych z pól tekstowych 
            string odp = InputOdpowiedz.Text;

            if (!string.IsNullOrWhiteSpace(pyt) && !string.IsNullOrWhiteSpace(odp))// !string.IsNullOrWhiteSpace(...) sprawdza czy jest nie jest puste
            {
                tymczasoweFiszki.Add(new Fiszka { Pytanie = pyt, Odpowiedz = odp });// jeżeli dane poprawne tworzy nowy obiekt 

                InputPytanie.Text = "";// czyścimy tym pola dlatego urzytkownik nie musi tego robić sam 
                InputOdpowiedz.Text = "";
                LicznikFiszek.Text = $"Dodano fiszek: {tymczasoweFiszki.Count}";
            }
            else
            {
                MessageBox.Show("Wpisz pytanie i odpowiedź!");// jeżeli wystąpi błąd 
            }
        }

        private void ZapiszAlbum_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = InputNazwaAlbumu.Text;// pobiera nazwę  w polu u góry 

            if (string.IsNullOrWhiteSpace(nazwa))
            {
                MessageBox.Show("Podaj nazwę albumu!");
                return;// jeżeli będzie puste kod poniżej się nie wykona 
            }

            if (tymczasoweFiszki.Count == 0)
            {
                MessageBox.Show("Dodaj przynajmniej jedną fiszkę!");
                return;// eżeli tymasowy bufor jest pusty też się nie wykona 
            }

            Album nowyAlbum = new Album(nazwa);// tworzy album i nakleja mu nazwę 
            nowyAlbum.Fiszki = tymczasoweFiszki;//przekłada  z listy czasowej do albumu 

            RepozytoriumTalii.DodajNowyAlbum(nowyAlbum);// wysłanie do zapisu 

            MessageBox.Show("Album zapisany!");
            this.Close();
        }
    }
}