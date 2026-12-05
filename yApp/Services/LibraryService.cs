using System;
using System.Collections.Generic;
using System.Data;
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
            DatabaseManager.Execute(conn =>
            {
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
            });
        }

        public static List<BookItem> GetBooks(int year)
        {
            return DatabaseManager.Query(conn =>
            {
                List<BookItem> books = new List<BookItem>();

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
                return books;
            });
        }

        public static void DeleteBook(int id)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "DELETE FROM Books WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public static void UpdateBookStatus(int id, string status)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "UPDATE Books SET Status = @Status WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public static void UpdateBookRating(int id, int rating)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "UPDATE Books SET Rating = @Rating WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Rating", rating);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // ── FİLM / DİZİ İŞLEMLERİ ───────────────────────────────

        public static void AddMovie(MovieItem movie)
        {
            DatabaseManager.Execute(conn =>
            {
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
            });
        }

        public static List<MovieItem> GetMovies(int year)
        {
            return DatabaseManager.Query(conn =>
            {
                List<MovieItem> movies = new List<MovieItem>();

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
                return movies;
            });
        }

        public static void DeleteMovie(int id)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "DELETE FROM Movies WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public static void UpdateMovieStatus(int id, string status)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "UPDATE Movies SET Status = @Status WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public static void UpdateMovieRating(int id, int rating)
        {
            DatabaseManager.Execute(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "UPDATE Movies SET Rating = @Rating WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Rating", rating);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // ── PROFİL İŞLEMLERİ ─────────────────────────────────────

        public static void SaveProfile(string firstName, string lastName)
        {
            DatabaseManager.Execute(conn =>
            {
                // Önce mevcut profil var mı kontrol et
                int count;
                using (SQLiteCommand checkCmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Profile", conn))
                {
                    count = Convert.ToInt32(checkCmd.ExecuteScalar());
                }

                string query = count == 0
                    ? "INSERT INTO Profile (FirstName, LastName) VALUES (@FirstName, @LastName)"
                    : "UPDATE Profile SET FirstName = @FirstName, LastName = @LastName";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // Profil fotoğrafını yazar. null vermek fotoğrafı kaldırır.
        //
        // SaveProfile'dan ayrı duruyor: ad değiştiğinde fotoğrafı
        // yeniden yazmak (birkaç yüz KB) gereksiz, ve adı kaydeden
        // yolun fotoğrafı sessizce silmesi de istenmez.
        public static void SaveProfilePhoto(byte[] resim)
        {
            DatabaseManager.Execute(conn =>
            {
                // Profil satırı henüz yoksa önce kurulmalı; aksi halde
                // UPDATE sessizce hiçbir satıra dokunmaz ve fotoğraf
                // kaybolur.
                int count;
                using (SQLiteCommand checkCmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Profile", conn))
                {
                    count = Convert.ToInt32(checkCmd.ExecuteScalar());
                }

                if (count == 0)
                {
                    using (SQLiteCommand ekle = new SQLiteCommand(
                        "INSERT INTO Profile (FirstName, LastName) "
                        + "VALUES ('', '')", conn))
                        ekle.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand(
                    "UPDATE Profile SET Photo = @Photo", conn))
                {
                    cmd.Parameters.Add("@Photo", DbType.Binary).Value =
                        resim == null ? (object)DBNull.Value : resim;
                    cmd.ExecuteNonQuery();
                }
            });
        }

        // Fotoğraf seçilmemişse null döner.
        public static byte[] GetProfilePhoto()
        {
            return DatabaseManager.Query(conn =>
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT Photo FROM Profile LIMIT 1", conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read() && !(reader["Photo"] is DBNull))
                        return (byte[])reader["Photo"];
                }
                return null;
            });
        }

        public static string[] GetProfile()
        {
            return DatabaseManager.Query(conn =>
            {
                string query = "SELECT FirstName, LastName FROM Profile LIMIT 1";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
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
                return new string[] { "", "" };
            });
        }
    }
}
