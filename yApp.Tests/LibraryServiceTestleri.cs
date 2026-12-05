using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Models;
using yApp.Services;

namespace yApp.Tests
{
    [TestClass]
    public class LibraryServiceTestleri : TestTemeli
    {
        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        private static BookItem Kitap(string baslik, int yil,
            string durum = LibraryStatus.Reading, int puan = 0)
        {
            BookItem kitap = new BookItem();
            kitap.Title = baslik;
            kitap.Author = "yazar";
            kitap.Status = durum;
            kitap.Rating = puan;
            kitap.Year = yil;
            return kitap;
        }

        private static MovieItem Film(string baslik, int yil,
            string durum = LibraryStatus.Watching)
        {
            MovieItem film = new MovieItem();
            film.Title = baslik;
            film.Type = "Movie";
            film.Status = durum;
            film.Rating = 0;
            film.Year = yil;
            return film;
        }

        // ── KİTAPLAR ─────────────────────────────────────────────

        [TestMethod]
        public void KitapEklenipYilaGoreOkunur()
        {
            LibraryService.AddBook(Kitap("kitap", 2026));
            LibraryService.AddBook(Kitap("gecen yil", 2025));

            List<BookItem> okunan = LibraryService.GetBooks(2026);

            Assert.AreEqual(1, okunan.Count, "Yalnızca o yılın kitapları dönmeli.");
            Assert.AreEqual("kitap", okunan[0].Title);
            Assert.AreEqual("yazar", okunan[0].Author);
        }

        [TestMethod]
        public void KitapDurumuGuncellenir()
        {
            LibraryService.AddBook(Kitap("kitap", 2026));
            int id = LibraryService.GetBooks(2026)[0].Id;

            LibraryService.UpdateBookStatus(id, LibraryStatus.Completed);

            Assert.AreEqual(LibraryStatus.Completed, LibraryService.GetBooks(2026)[0].Status);
        }

        [TestMethod]
        public void KitapPuaniGuncellenir()
        {
            LibraryService.AddBook(Kitap("kitap", 2026));
            int id = LibraryService.GetBooks(2026)[0].Id;

            LibraryService.UpdateBookRating(id, 4);

            Assert.AreEqual(4, LibraryService.GetBooks(2026)[0].Rating);
        }

        [TestMethod]
        public void KitapSilinir()
        {
            LibraryService.AddBook(Kitap("kitap", 2026));
            int id = LibraryService.GetBooks(2026)[0].Id;

            LibraryService.DeleteBook(id);

            Assert.AreEqual(0, LibraryService.GetBooks(2026).Count);
        }

        [TestMethod]
        public void YazarsizKitapBosMetinleSaklanir()
        {
            BookItem kitap = Kitap("kitap", 2026);
            kitap.Author = null;
            LibraryService.AddBook(kitap);

            Assert.AreEqual("", LibraryService.GetBooks(2026)[0].Author);
        }

        // ── FİLMLER ──────────────────────────────────────────────

        [TestMethod]
        public void FilmEklenipYilaGoreOkunur()
        {
            LibraryService.AddMovie(Film("film", 2026));
            LibraryService.AddMovie(Film("gecen yil", 2025));

            List<MovieItem> okunan = LibraryService.GetMovies(2026);

            Assert.AreEqual(1, okunan.Count);
            Assert.AreEqual("film", okunan[0].Title);
            Assert.AreEqual("Movie", okunan[0].Type);
        }

        [TestMethod]
        public void FilmDurumuVePuaniGuncellenir()
        {
            LibraryService.AddMovie(Film("film", 2026));
            int id = LibraryService.GetMovies(2026)[0].Id;

            LibraryService.UpdateMovieStatus(id, LibraryStatus.Completed);
            LibraryService.UpdateMovieRating(id, 5);

            MovieItem okunan = LibraryService.GetMovies(2026)[0];
            Assert.AreEqual(LibraryStatus.Completed, okunan.Status);
            Assert.AreEqual(5, okunan.Rating);
        }

        [TestMethod]
        public void FilmSilinir()
        {
            LibraryService.AddMovie(Film("film", 2026));
            int id = LibraryService.GetMovies(2026)[0].Id;

            LibraryService.DeleteMovie(id);

            Assert.AreEqual(0, LibraryService.GetMovies(2026).Count);
        }

        // Durum metinleri veritabanına olduğu gibi yazılıyor; değişirlerse
        // eski kayıtlar kartta boş seçili görünür.
        [TestMethod]
        public void DurumMetinleriVeritabaninaOlduguGibiYazilir()
        {
            LibraryService.AddBook(Kitap("kitap", 2026, LibraryStatus.WantToRead));
            LibraryService.AddMovie(Film("film", 2026, LibraryStatus.WantToWatch));

            Assert.AreEqual("Want to Read", Metin("SELECT Status FROM Books"));
            Assert.AreEqual("Want to Watch", Metin("SELECT Status FROM Movies"));
        }

        // ── PROFİL ───────────────────────────────────────────────

        [TestMethod]
        public void ProfilKaydedilipOkunur()
        {
            LibraryService.SaveProfile("Ada", "Lovelace");

            string[] profil = LibraryService.GetProfile();

            Assert.AreEqual("Ada", profil[0]);
            Assert.AreEqual("Lovelace", profil[1]);
        }

        [TestMethod]
        public void ProfilGuncellenirIkinciSatirAcilmaz()
        {
            LibraryService.SaveProfile("Ada", "Lovelace");
            LibraryService.SaveProfile("Yeni", "Ad");

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Profile"),
                "Profil tek satır olmalı.");
            Assert.AreEqual("Yeni", LibraryService.GetProfile()[0]);
        }

        [TestMethod]
        public void ProfilYokkenBosDegerDoner()
        {
            string[] profil = LibraryService.GetProfile();

            Assert.AreEqual("", profil[0]);
            Assert.AreEqual("", profil[1]);
        }
    }
}
