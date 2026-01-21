using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace fiszkA
{
    public partial class WyborTaliWindow : Window
    {
        public WyborTaliWindow()
        {
            InitializeComponent();//tu konstrułujemy okno
            RepozytoriumTalii.ZaladujDaneStartowe();// sprawdza czy są dane 
            OdswiezListe();//bierze dane z magazynu 
        }

        private void OdswiezListe()
        {
            ListaAlbumow.ItemsSource = null;// odłącza listę na ekranie od jakich kolwiek danych 
            var aktualnaLista = RepozytoriumTalii.PobierzWszystkieAlbumy();// pobiera aktualny stan danych 
            ListaAlbumow.ItemsSource = new List<Album>(aktualnaLista);//tworzy zupełnie nową listę kopiuje do niej elementy 
        }// funkcjia jest wywoływana za każdym razem kiedy dodajesz lub usuwasz dane 
        private void EdytujAlbum_Click(object sender, RoutedEventArgs e)
        {
            Album wybranyAlbum = ListaAlbumow.SelectedItem as Album;

            if (wybranyAlbum != null)
            {
                // Otwieramy okno edycji i przekazujemy wybrany album
                EdytujAlbumWindow edycja = new EdytujAlbumWindow(wybranyAlbum);
                edycja.ShowDialog(); // ShowDialog czeka aż zamkniesz okno
        
                // Po zamknięciu odświeżamy listę, żeby zobaczyć nową nazwę/liczbę fiszek
                OdswiezListe();
            }
            else
            {
                MessageBox.Show("Zaznacz album, który chcesz edytować!");
            }
        }
        private void RozpocznijNauke_Click(object sender, RoutedEventArgs e)
        {
            Album wybranyAlbum = ListaAlbumow.SelectedItem as Album;// as album jest rzutwoanie danych 

            if (wybranyAlbum != null)// zabezpieczenie jak urzytkownik nie zaznaczy danych 
            {
                NaukaWindow nauka = new NaukaWindow(wybranyAlbum.Fiszki);// tworzy na początku puste okno a później przekazuje dane od "wybranyAlbum.Fiszki" 
                nauka.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Musisz najpierw zaznaczyć album z listy!");// jeżeli urzytkownik nic nie kliknoł to mu wyswetli to 
            }
        }

        private void UsunAlbum_Click(object sender, RoutedEventArgs e)
        {
            Album wybranyAlbum = ListaAlbumow.SelectedItem as Album;

            if (wybranyAlbum != null)
            {
                MessageBoxResult decyzja = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć album: {wybranyAlbum.Nazwa}?", 
                    "Potwierdzenie usuwania", 
                    MessageBoxButton.YesNo, // wymusza na urzytkownikowi podjęcia decyzji tak lub nie 
                    MessageBoxImage.Warning);

                if (decyzja == MessageBoxResult.Yes)
                {
                    RepozytoriumTalii.UsunAlbum(wybranyAlbum);// usuwa album z listy 
                    OdswiezListe();
                }
            }
            else
            {
                MessageBox.Show("Najpierw zaznacz album, który chcesz usunąć!");
            }
        }

        private void DodajAlbum_Click(object sender, RoutedEventArgs e)
        {
            DodajAlbumWindow oknoDodawania = new DodajAlbumWindow();
            oknoDodawania.ShowDialog(); // dzięki temu urzykownik nie może kliknąć nic innego w aplikacji dopuki nie zamknie okna 
            OdswiezListe();// uruchomi się dopiero kiedy urzytkownik doda album lub zamknie okno 
        }

        private void Wroc_Click(object sender, RoutedEventArgs e)
        {
            MainWindow menu = new MainWindow();// tworzy nową instalacjię menu głównego 
            menu.Show();// otwiera okno show i dalej kod leci normalnie 
            this.Close();
        }
    }
}