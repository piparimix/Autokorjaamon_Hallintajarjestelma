using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows;


namespace Autokorjaamon_Hallintajärjestelmä
{
    internal class Tietokanta
    {
        private static string ConnectionString = ConfigurationManager.ConnectionStrings["AutoJaHuolto"].ConnectionString;
        private static string RootConnectionString = ConfigurationManager.ConnectionStrings["RootConnection"].ConnectionString;

        public static void AlustaTietokanta()
        {
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(RootConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "CREATE DATABASE IF NOT EXISTS AutoJaHuolto";
                command.ExecuteNonQuery();
            }
        }

        public static void PoistaTietokanta()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(RootConnectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DROP DATABASE IF EXISTS AutoJaHuolto;";
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tietokannan poisto epäonnistui: " + ex.Message);
            }
        }

        public static void LuoTaulut()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            CREATE TABLE IF NOT EXISTS Asiakas (
                                Asiakas_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Etunimi VARCHAR(100),
                                Sukunimi VARCHAR(100),
                                Puhelin VARCHAR(100),
                                Sähköposti VARCHAR(100));

                            CREATE TABLE IF NOT EXISTS Ajoneuvo ( 
                                Ajoneuvo_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Asiakas_Id INT,
                                Merkki VARCHAR(100),
                                Malli VARCHAR(100),
                                Vari VARCHAR(100),
                                Rekisterinumero VARCHAR(100),
                                Vuosi INT,
                                FOREIGN KEY (Asiakas_Id) REFERENCES Asiakas(Asiakas_Id) ON DELETE CASCADE);

                            CREATE TABLE IF NOT EXISTS Työntekijä (
                                Työntekijä_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Etunimi VARCHAR(100),
                                Sukunimi VARCHAR(100),
                                Puhelin VARCHAR(100),
                                Sähköposti VARCHAR(100));

                            CREATE TABLE IF NOT EXISTS Työmääräys (
                                Työmääräys_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Asiakas_Id INT,
                                Ajoneuvo_Id INT,
                                Työmääräyspvm DATETIME,
                                Lisätiedot TEXT,
                                OnkoValmis BOOLEAN,
                                FOREIGN KEY (Asiakas_Id) REFERENCES Asiakas(Asiakas_Id) ON DELETE CASCADE,
                                FOREIGN KEY (Ajoneuvo_Id) REFERENCES Ajoneuvo(Ajoneuvo_Id) ON DELETE CASCADE);

                            CREATE TABLE IF NOT EXISTS Varaosa_palvelu (
                                Varaosa_palvelu_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Nimi VARCHAR(100),
                                Hinta DECIMAL(10, 2));

                            CREATE TABLE IF NOT EXISTS Työmääräysrivi (
                                Työmääräysrivi_Id INT AUTO_INCREMENT PRIMARY KEY,
                                Työmääräys_Id INT,
                                Määrä INT,
                                Työtehtävä TEXT,
                                Hinta DECIMAL(10, 2),
                                Varaosa_palvelu_Id INT,
                                FOREIGN KEY (Työmääräys_Id) REFERENCES Työmääräys(Työmääräys_Id) ON DELETE CASCADE,
                                FOREIGN KEY (Varaosa_palvelu_Id) REFERENCES Varaosa_palvelu(Varaosa_palvelu_Id) ON DELETE SET NULL);";

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Taulujen luonti epäonnistui: " + ex.Message);
            }
        }

        public static void TestidataGeneraattori()
        {
            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                using (MySqlCommand cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    Random rnd = new Random();

                    // --- 1. Luodaan varaosat ja palvelut ---
                    string[] varaosat = { "Öljynsuodatin", "Moottoriöljy 5W-30", "Sytytystulppa", "Jarrupalat", "Ilmansuodatin", "Mekaanikon työtunti", "Vianetsintä", "Rengastyöt" };
                    List<int> varaosaIdt = new List<int>();

                    foreach (string osa in varaosat)
                    {
                        decimal randomHinta = Convert.ToDecimal(rnd.Next(15, 120));

                        cmd.CommandText = $"INSERT INTO Varaosa_palvelu (Nimi, Hinta) VALUES ('{osa}', {randomHinta.ToString(System.Globalization.CultureInfo.InvariantCulture)});";
                        cmd.ExecuteNonQuery();
                        varaosaIdt.Add((int)cmd.LastInsertedId);
                    }

                    // --- 2. Luodaan asiakkaat ---
                    string[] etunimet = { "Matti", "Pekka", "Liisa", "Maija", "Kalle", "Ville", "Anna", "Eeva" };
                    string[] sukunimet = { "Korhonen", "Virtanen", "Mäkinen", "Nieminen", "Mäkelä", "Hämäläinen" };
                    List<int> asiakasIdt = new List<int>();

                    int asiakkaidenMaara = 10;

                    for (int i = 0; i < asiakkaidenMaara; i++)
                    {
                        string etunimi = etunimet[rnd.Next(etunimet.Length)];
                        string sukunimi = sukunimet[rnd.Next(sukunimet.Length)];
                        string puhelin = $"040{rnd.Next(1000000, 9999999)}";
                        string sahkoposti = $"{etunimi.ToLower()}.{sukunimi.ToLower()}@esimerkki.com";
                        cmd.CommandText = $"INSERT INTO Asiakas (Etunimi, Sukunimi, Puhelin, Sähköposti) VALUES ('{etunimi}', '{sukunimi}', '{puhelin}', '{sahkoposti}');";
                        cmd.ExecuteNonQuery();
                        asiakasIdt.Add((int)cmd.LastInsertedId);
                    }

                    // --- 3. Luodaan ajoneuvot ---
                    string[] merkit = { "Toyota", "Ford", "Volkswagen", "Honda", "Nissan", "Porsche", "Ferrari", "Tesla"};
                    string[] mallit = { "Corolla", "Focus", "Golf", "Civic", "Altima", "911", "488", "Model 3" };
                    string[] värit = { "Punainen", "Sininen", "Musta", "Valkoinen", "Harmaa", "Hopea", "Pinkki" };
                    
                    for (int i = 0; i < asiakasIdt.Count; i++)
                    {
                        int ajoneuvoidenMaara = rnd.Next(1, 4); // Jokaisella asiakkaalla 1-3 ajoneuvoa
                        for (int j = 0; j < ajoneuvoidenMaara; j++)
                        {
                            string merkki = merkit[rnd.Next(merkit.Length)];
                            string malli = mallit[rnd.Next(mallit.Length)];
                            string vari = värit[rnd.Next(värit.Length)];
                            string rekisterinumero = $"{(char)rnd.Next('A', 'Z' + 1)}{(char)rnd.Next('A', 'Z' + 1)}{(char)rnd.Next('A', 'Z' + 1)}-{rnd.Next(100, 1000)}";
                            int vuosi = rnd.Next(1990, DateTime.Now.Year + 1);
                            cmd.CommandText = $"INSERT INTO Ajoneuvo (Asiakas_Id, Merkki, Malli, Vari, Rekisterinumero, Vuosi) VALUES ({asiakasIdt[i]}, '{merkki}', '{malli}', '{vari}', '{rekisterinumero}', {vuosi});";
                            cmd.ExecuteNonQuery();
                        }
                    }
                    

                }
            }
        }
    }
}