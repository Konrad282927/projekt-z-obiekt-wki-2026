using System; // Potrzebne do losowania (Random)
using System.Collections.Generic;
using System.Windows;

namespace fiszkA
{
    public partial class NaukaWindow : Window
    {
        private List<Fiszka> mojaTalia;//lista przechowująca fiszki 
        private int aktualnyIndeks; //wskazuje na  fiszkę która jest w urzytku 
        
        // zmiennne do zliczania punktów 
        private int licznikDobrze = 0;
        private int licznikZle = 0;

        public NaukaWindow(List<Fiszka> taliaDoNauki)// okno wymaga podczas uruchomienia aby podać mu listę fiszek 
        {
            InitializeComponent();
            
            mojaTalia = taliaDoNauki; // rzepisanie tali do zmienej 

            if (mojaTalia != null && mojaTalia.Count > 0)// sprawdzenie czy lista nie jest pusta 
            {
                
                PrzetasujTalie(); //mieszanie kolejnośći fiszek 

                aktualnyIndeks = 0; // 
                ZaladujFiszke(aktualnyIndeks); 
            }
            else
            {
                MessageBox.Show("Błąd: Przekazana talia jest pusta!");
                this.Close();
            }
        }

        // kod TASUJĄCA 
        private void PrzetasujTalie()
        {
            Random rng = new Random(); // stworzenie generatora liczb losowych 
            int n = mojaTalia.Count; // pobiera liczbę kart 
            
            // Pętla idzie od końca listy i zamienia każdy element z innym losowym
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);//losuje numer karty z puli tych jeszcze nieułożonych 
                
                // Zamiana miejscami (kubek w kubek)
                Fiszka wartosc = mojaTalia[k]; // jest to zamiana tymczasowa . zamienia kartę losową k z kartą na obecnym kocu listy n 
                mojaTalia[k] = mojaTalia[n];
                mojaTalia[n] = wartosc;
            }
        }

        private void ZaladujFiszke(int indeks)
        {
            Fiszka karta = mojaTalia[indeks];   // pobiera  wskazany numer z listy
            PolePytania.Text = karta.Pytanie; 
            
           
            PoleOdpowiedzi.Text = ""; // usuwa stara odpowiedz 
            BtnPokaz.Visibility = Visibility.Visible; // upewnienie się przycisk pokarz odpowiedz jest widoczny 
            PanelOceny.Visibility = Visibility.Collapsed;// ukrywanie przycisku umiem nie umiem
        }

        private void PokazOdpowiedz_Click(object sender, RoutedEventArgs e)
        {
            PoleOdpowiedzi.Text = mojaTalia[aktualnyIndeks].Odpowiedz;// wpisuje odpowiedz do pola tekstowego 
            BtnPokaz.Visibility = Visibility.Collapsed;//przycisk pokarz odpowiedz znika 
            PanelOceny.Visibility = Visibility.Visible;// pokazuje się przyciski umiem nie umiem
        }

        private void Umiem_Click(object sender, RoutedEventArgs e)
        {
            licznikDobrze++;//licznik dodający unkty do dobrych 
            PrzejdzDalej();
        }

        private void NieUmiem_Click(object sender, RoutedEventArgs e)
        {
            licznikZle++;
            PrzejdzDalej();
        }

        private void PrzejdzDalej()
        {
            aktualnyIndeks++;

            if (aktualnyIndeks >= mojaTalia.Count)// sprawdza czy indeks wyszedł już poza listę 
            {
                double suma = licznikDobrze + licznikZle;
                double procent = (suma == 0) ? 0 : (licznikDobrze / suma) * 100;// zabezpieczenie aby nie dzielić prze z 0 e

                string raport = $"Koniec nauki!\n\n" +
                                $"✅ Umiesz: {licznikDobrze}\n" +
                                $"❌ Nie umiesz: {licznikZle}\n" +
                                $"📊 Skuteczność: {procent:F0}%";

                MessageBox.Show(raport, "Podsumowanie", MessageBoxButton.OK, MessageBoxImage.Information);

                WyborTaliWindow oknoWyboru = new WyborTaliWindow();// tworzenie nowego okna menu 
                oknoWyboru.Show(); //pokazuje je 
                this.Close(); // zamyka okno nauki 
            }
            else// jeżeli if był fałszywy to pobiera nowe dane 
            {
                ZaladujFiszke(aktualnyIndeks);
            }
        }
    }
}