using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    internal static partial class DatabaseManager
    {
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(
                $"Data Source={AppPaths.DatabasePath};Version=3;");
        }

        // ── BAĞLANTI YARDIMCILARI ────────────────────────────────
        // Bağlantı açma/kapama ve hata çevirisi tek yerde. Servisler bu
        // ikisini kullanır; böylece her metotta using/Open tekrarı ve
        // yakalanmamış SQLite hatası kalmaz.

        public static T Query<T>(Func<SQLiteConnection, T> islem)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    return islem(conn);
                }
            }
            catch (DatabaseException)
            {
                throw;
            }
            catch (SQLiteException ex)
            {
                throw new DatabaseException(AnlasilirMesaj(ex), ex);
            }
            catch (IOException ex)
            {
                throw new DatabaseException(
                    "yApp could not read its data folder.\n\n" + KlasorSatiri(), ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new DatabaseException(
                    "yApp is not allowed to access its data folder.\n\n" + KlasorSatiri(), ex);
            }
        }

        public static void Execute(Action<SQLiteConnection> islem)
        {
            Query<object>(conn => { islem(conn); return null; });
        }

        private static string KlasorSatiri()
        {
            return "Data folder: " + AppPaths.DataFolder;
        }

        private static string AnlasilirMesaj(SQLiteException ex)
        {
            switch (ex.ResultCode)
            {
                case SQLiteErrorCode.Busy:
                case SQLiteErrorCode.Locked:
                    return "The database is currently in use.\n\n"
                        + "Another copy of yApp may still be running. "
                        + "Close it and try again.";

                case SQLiteErrorCode.Corrupt:
                case SQLiteErrorCode.NotADb:
                    return "The database file appears to be damaged.\n\n"
                        + "Move or delete taskflow.db to start with an empty "
                        + "database — but note this will lose saved data.\n\n"
                        + KlasorSatiri();

                case SQLiteErrorCode.ReadOnly:
                case SQLiteErrorCode.Perm:
                case SQLiteErrorCode.CantOpen:
                    return "yApp cannot write to its data folder.\n\n"
                        + "Check that the folder exists and is writable.\n\n"
                        + KlasorSatiri();

                case SQLiteErrorCode.Full:
                    return "There is not enough free disk space to save.\n\n"
                        + KlasorSatiri();

                default:
                    return "A database error occurred.\n\n" + ex.Message;
            }
        }

        public static void InitializeDatabase()
        {
            // Bağlantı açmak boş bir dosya oluşturduğu için taşıma önce yapılmalı.
            EskiVeritabaniniTasi();

            // Taşımalar satır birleştirip siliyor ve geri alınamıyor;
            // çalışacaklarsa önce dosyanın bir kopyası alınır.
            BackupManager.GocOncesiYedekle();

            Execute(conn =>
            {
                TablolariOlustur(conn);
                TamamlanmaKayitlariniTasi(conn);
                PlanlananTarihiTasi(conn);
                TekrarAraligiSutunlariniEkle(conn);
                TekrarlayanGorevleriBirlestir(conn);
                EskiHedefDosyalariniTasi(conn);
                ProfilFotografiSutunuEkle(conn);
            });
        }

        // ── YARDIMCILAR ──────────────────────────────────────────

        private static void Calistir(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                cmd.ExecuteNonQuery();
        }

        private static string AyarOku(SQLiteConnection conn, string key)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "SELECT Value FROM SchemaInfo WHERE Key = @Key", conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                object sonuc = cmd.ExecuteScalar();
                return sonuc == null ? null : sonuc.ToString();
            }
        }

        private static void AyarYaz(SQLiteConnection conn, string key, string value)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                "INSERT OR REPLACE INTO SchemaInfo (Key, Value) VALUES (@Key, @Value)", conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                cmd.Parameters.AddWithValue("@Value", value);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
