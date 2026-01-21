using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Windows;

namespace fiszkA
{
    public class Fiszka // Definicja typu Fiszka
    {
        public int Id { get; set; } // ID fiszki w bazie
        public string Pytanie { get; set; } // Treść pytania
        public string Odpowiedz { get; set; } // Treść odpowiedzi
        
        // Wygląd fiszki na liście
        public override string ToString()
        {
            return $"{Pytanie} - {Odpowiedz}";
        }
    }

    public class Album // Definicja typu Album (pudełko na fiszki)
    {
        public int Id { get; set; } // ID albumu w bazie
        public string Nazwa { get; set; } // Nazwa albumu
        public List<Fiszka> Fiszki { get; set; } // Lista fiszek w środku

        public Album() { Fiszki = new List<Fiszka>(); } // Tworzy pustą listę w pamięci
        public Album(string nazwa) { Nazwa = nazwa; Fiszki = new List<Fiszka>(); }

        public override string ToString() { return $"{Nazwa} (Liczba fiszek: {Fiszki.Count})"; }
    }

    public static class RepozytoriumTalii
    {
        // Adres bazy danych (Pamiętaj o swoim porcie 12038)
        private static string connectionString = "Server=localhost;Port=12038;Database=po-db;User=po-db;Password=1234;";

        public static void ZaladujDaneStartowe()
        {
            try
            {
                // Sprawdza czy w bazie są jakiekolwiek albumy
                if (PobierzWszystkieAlbumy().Count == 0) GenerujDomyslneAlbumy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd bazy: {ex.Message}");
            }
        }

        private static void GenerujDomyslneAlbumy()
        {
            Album stolice = new Album("Stolice");
            stolice.Fiszki.Add(new Fiszka { Pytanie = "Polska", Odpowiedz = "Warszawa" });
            DodajNowyAlbum(stolice);
        }

        public static List<Album> PobierzWszystkieAlbumy()
        {
            List<Album> lista = new List<Album>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                //  Pobranie wszystkich albumów
                using (var cmd = new MySqlCommand("SELECT Id, Nazwa FROM Albumy", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) lista.Add(new Album { Id = reader.GetInt32("Id"), Nazwa = reader.GetString("Nazwa") });
                }

                //  Pobieranie fiszek dla każdego albumu
                foreach (var album in lista)
                {
                    using (var cmd = new MySqlCommand("SELECT Id, Pytanie, Odpowiedz FROM Fiszki WHERE AlbumId = @Id", conn))// tworzy zapytanie  daj mi listę albumów 
                    {
                        cmd.Parameters.AddWithValue("@Id", album.Id);// Podstawiamy ID aktualnego albumu (np. 10) w miejsce @Id
                        using (var reader = cmd.ExecuteReader())//pobieranie danych z bazy danych 
                        {
                            while (reader.Read())//czyta znalezione fiszki jedna po drugiej 
                            {
                                // Tworzymy obiekt Fiszka, wypełniamy go danymi i wrzucamy go DO ŚRODKA aktualnie przetwarzanego albumu (`album.Fiszki.Add`).
                                album.Fiszki.Add(new Fiszka
                                {
                                    Id = reader.GetInt32("Id"),
                                    Pytanie = reader.GetString("Pytanie"),
                                    Odpowiedz = reader.GetString("Odpowiedz")
                                });
                            }
                        }
                    }
                }
            }
            return lista;
        }

        public static void DodajNowyAlbum(Album nowyAlbum)
        {
       
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // Dodaj Album i pobierz ID
                var cmdAlb = new MySqlCommand("INSERT INTO Albumy (Nazwa) VALUES (@Nazwa); SELECT LAST_INSERT_ID();", conn);
                cmdAlb.Parameters.AddWithValue("@Nazwa", nowyAlbum.Nazwa);
                
                // Pobieramy ID nowego albumu
                int albumId = Convert.ToInt32(cmdAlb.ExecuteScalar());

                // 2. Pętla dodawania fiszek
                foreach (var f in nowyAlbum.Fiszki)
                {
                    var cmdF = new MySqlCommand("INSERT INTO Fiszki (Pytanie, Odpowiedz, AlbumId) VALUES (@P, @O, @AId)", conn);
                    cmdF.Parameters.AddWithValue("@P", f.Pytanie);
                    cmdF.Parameters.AddWithValue("@O", f.Odpowiedz);
                    cmdF.Parameters.AddWithValue("@AId", albumId); // Tu łączymy fiszkę z albumem
                    cmdF.ExecuteNonQuery();
                }
            } // Tu zamyka się połączenie
        }

        public static void UsunAlbum(Album album)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM Albumy WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", album.Id);
                cmd.ExecuteNonQuery();
            }
        }

      
        public static void AktualizujAlbum(Album edytowanyAlbum)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

             
        
              
                // Komenda SQL aktualizująca tekst w kolumnie Nazwa dla wskazanego ID.
                var cmdUpdate = new MySqlCommand("UPDATE Albumy SET Nazwa = @Nazwa WHERE Id = @Id", conn);
                cmdUpdate.Parameters.AddWithValue("@Nazwa", edytowanyAlbum.Nazwa);
                cmdUpdate.Parameters.AddWithValue("@Id", edytowanyAlbum.Id);
                cmdUpdate.ExecuteNonQuery(); // Wykonaj zmianę nazwy.

                
                // Zamiast sprawdzać każdą fiszkę z osobna, usuwamy wszystkie stare fiszki z tego albumu.
                var cmdDel = new MySqlCommand("DELETE FROM Fiszki WHERE AlbumId = @Id", conn);
                cmdDel.Parameters.AddWithValue("@Id", edytowanyAlbum.Id);
                cmdDel.ExecuteNonQuery(); // Teraz album jest pusty w środku (ale istnieje).

        

               
                // Bierzemy aktualną listę fiszek z programu i wstawiamy je jako nowe.
                foreach (var f in edytowanyAlbum.Fiszki)
                {
                    // Komenda INSERT dodająca nową fiszkę.
                    var cmdIns = new MySqlCommand("INSERT INTO Fiszki (Pytanie, Odpowiedz, AlbumId) VALUES (@P, @O, @AId)", conn);
            
                    // Przypisanie treści pytania i odpowiedzi.
                    cmdIns.Parameters.AddWithValue("@P", f.Pytanie);
                    cmdIns.Parameters.AddWithValue("@O", f.Odpowiedz);
            
                    // KLUCZOWE: Przypisujemy fiszce ID albumu, żeby wiedziała, do kogo należy (Relacja).
                    cmdIns.Parameters.AddWithValue("@AId", edytowanyAlbum.Id);
            
                    cmdIns.ExecuteNonQuery(); // Zapisz fiszkę w bazie.
                }
            }
        }
    }
}