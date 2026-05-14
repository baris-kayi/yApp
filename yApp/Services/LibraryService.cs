using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using yApp.Database;
using yApp.Models;

namespace yApp.Services
{
    internal class LibraryService
    {
        // ── KİTAP İŞLEMLERİ ─────────────────────────────────────

        public static void AddBook(BookItem book)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
                INSERT INTO Books (Title, Author, Status, Rating, Year)
                VALUES (@Title, @Author, @Status, @Rating, @Year)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", book.Title);
                    cmd.Parameters.AddWithValue("@Author", book.Author ?? "");
                    cmd.Parameters.AddWithValue("@Status", book.Status);
                    cmd.Parameters.AddWithValue("@Rating", book.Rating);
                    cmd.Parameters.AddWithValue("@Year", book.Year);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<BookItem> GetBooks(int year)
        {
            List<BookItem> books = new List<BookItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Books WHERE Year = @Year ORDER BY Id DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Year", year);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BookItem item = new BookItem();
                            item.Id = Convert.ToInt32(reader["Id"]);
                            item.Title = reader["Title"].ToString();
                            item.Author = reader["Author"].ToString();
                            item.Status = reader["Status"].ToString();
                            item.Rating = Convert.ToInt32(reader["Rating"]);
                            item.Year = Convert.ToInt32(reader["Year"]);
                            books.Add(item);
                        }
                    }
                }
            }
            return books;
        }

        public static void DeleteBook(int id)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Books WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateBookStatus(int id, string status)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Books SET Status = @Status WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateBookRating(int id, int rating)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Books SET Rating = @Rating WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Rating", rating);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── FİLM / DİZİ İŞLEMLERİ ───────────────────────────────

        public static void AddMovie(MovieItem movie)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = @"
                INSERT INTO Movies (Title, Type, Status, Rating, Year)
                VALUES (@Title, @Type, @Status, @Rating, @Year)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", movie.Title);
                    cmd.Parameters.AddWithValue("@Type", movie.Type);
                    cmd.Parameters.AddWithValue("@Status", movie.Status);
                    cmd.Parameters.AddWithValue("@Rating", movie.Rating);
                    cmd.Parameters.AddWithValue("@Year", movie.Year);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<MovieItem> GetMovies(int year)
        {
            List<MovieItem> movies = new List<MovieItem>();

            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Movies WHERE Year = @Year ORDER BY Id DESC";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Year", year);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MovieItem item = new MovieItem();
                            item.Id = Convert.ToInt32(reader["Id"]);
                            item.Title = reader["Title"].ToString();
                            item.Type = reader["Type"].ToString();
                            item.Status = reader["Status"].ToString();
                            item.Rating = Convert.ToInt32(reader["Rating"]);
                            item.Year = Convert.ToInt32(reader["Year"]);
                            movies.Add(item);
                        }
                    }
                }
            }
            return movies;
        }

        public static void DeleteMovie(int id)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Movies WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateMovieStatus(int id, string status)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Movies SET Status = @Status WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateMovieRating(int id, int rating)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Movies SET Rating = @Rating WHERE Id = @Id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Rating", rating);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── PROFİL İŞLEMLERİ ─────────────────────────────────────

        public static void SaveProfile(string firstName, string lastName)
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();

                // Önce mevcut profil var mı kontrol et
                string checkQuery = "SELECT COUNT(*) FROM Profile";
                using (SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, conn))
                {
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        // Yeni profil ekle
                        string insertQuery = @"
                        INSERT INTO Profile (FirstName, LastName)
                        VALUES (@FirstName, @LastName)";
                        using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FirstName", firstName);
                            cmd.Parameters.AddWithValue("@LastName", lastName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Mevcut profili güncelle
                        string updateQuery = @"
                        UPDATE Profile SET 
                        FirstName = @FirstName, 
                        LastName = @LastName";
                        using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FirstName", firstName);
                            cmd.Parameters.AddWithValue("@LastName", lastName);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        public static string[] GetProfile()
        {
            using (SQLiteConnection conn = DatabaseManager.GetConnection())
            {
                conn.Open();
                string query = "SELECT FirstName, LastName FROM Profile LIMIT 1";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new string[]
                            {
                            reader["FirstName"].ToString(),
                            reader["LastName"].ToString()
                            };
                        }
                    }
                }
            }
            return new string[] { "", "" };
        }
    }
}
