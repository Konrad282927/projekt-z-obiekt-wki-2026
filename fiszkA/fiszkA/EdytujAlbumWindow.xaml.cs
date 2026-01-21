using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls; // Potrzebne do obsługi klikania w listę

namespace fiszkA
{
    public partial class EdytujAlbumWindow : Window
    {
        private Album edytowanyAlbum;
        private List<Fiszka> roboczaListaFiszek;
        
        // Zmienna, która pamięta, co edytujemy. Jak jest null, to nic nie edytujemy.
        private Fiszka aktualnieEdytowanaFiszka = null;

        public EdytujAlbumWindow(Album album)
        {
            InitializeComponent();
            edytowanyAlbum = album;
            
            // Wczytanie nazwy
            InputNazwaAlbumu.Text = album.Nazwa;
            
            // Kopia listy fiszek (żeby nie psuć oryginału przed zapisem)
            roboczaListaFiszek = new List<Fiszka>(album.Fiszki);
            
            OdswiezListe();
        }

        private void OdswiezListe()
        {
            ListaFiszekEdycja.ItemsSource = null;
            ListaFiszekEdycja.ItemsSource = roboczaListaFiszek;
        }

        //  Kliknięcie w element na liście -> Wczytanie do pól
        private void ListaFiszek_Wybrano(object sender, SelectionChangedEventArgs e)
        {
            var wybrana = ListaFiszekEdycja.SelectedItem as Fiszka;

            if (wybrana != null)
            {
                InputPytanie.Text = wybrana.Pytanie;
                InputOdpowiedz.Text = wybrana.Odpowiedz;

                aktualnieEdytowanaFiszka = wybrana;

                // Odblokowujemy przycisk edycji
                BtnZapiszZmiane.IsEnabled = true;
                BtnZapiszZmiane.Content = "Zapisz zmianę";
            }
        }

        //  Żółty przycisk - nadpisuje wybraną fiszkę
        private void ZapiszZmianeFiszki_Click(object sender, RoutedEventArgs e)
        {
            if (aktualnieEdytowanaFiszka != null)
            {
                aktualnieEdytowanaFiszka.Pytanie = InputPytanie.Text;
                aktualnieEdytowanaFiszka.Odpowiedz = InputOdpowiedz.Text;

                // Resetujemy formularz
                WyczyscPola();
                
                OdswiezListe();
            }
        }

        // Przycisk "Dodaj Nową"
        private void DodajFiszke_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(InputPytanie.Text) && !string.IsNullOrWhiteSpace(InputOdpowiedz.Text))
            {
                roboczaListaFiszek.Add(new Fiszka 
                { 
                    Pytanie = InputPytanie.Text, 
                    Odpowiedz = InputOdpowiedz.Text 
                });
                
                WyczyscPola();
                OdswiezListe();
            }
        }

        private void UsunFiszke_Click(object sender, RoutedEventArgs e)
        {
            var zaznaczona = ListaFiszekEdycja.SelectedItem as Fiszka;
            if (zaznaczona != null)
            {
                roboczaListaFiszek.Remove(zaznaczona);
                
                // Jeśli usunęliśmy tę, którą edytowaliśmy - czyścimy pola
                if (zaznaczona == aktualnieEdytowanaFiszka)
                {
                    WyczyscPola();
                }
                OdswiezListe();
            }
        }

        // Pomocnicza funkcja do czyszczenia
        private void WyczyscPola()
        {
            InputPytanie.Text = "";
            InputOdpowiedz.Text = "";
            aktualnieEdytowanaFiszka = null;
            BtnZapiszZmiane.IsEnabled = false;
            ListaFiszekEdycja.SelectedItem = null; // Odznaczamy na liście
        }

        //  Zapis do bazy danych 
        private void ZapiszZmiany_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputNazwaAlbumu.Text))
            {
                MessageBox.Show("Album musi mieć nazwę!");
                return;
            }

            edytowanyAlbum.Nazwa = InputNazwaAlbumu.Text;
            edytowanyAlbum.Fiszki = roboczaListaFiszek;

            RepozytoriumTalii.AktualizujAlbum(edytowanyAlbum);

            MessageBox.Show("Zapisano zmiany!");
            this.Close();
        }
    }
}