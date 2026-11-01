namespace yApp.Models
{
    // Kitap ve film durumları. Dört ayrı formda serbest metin olarak
    // tekrarlanıyordu; birinde bir harf kaysa kartın ComboBox'ı sessizce
    // boş seçili açılır, kullanıcı nedenini anlamazdı.
    internal static class LibraryStatus
    {
        public const string WantToRead  = "Want to Read";
        public const string Reading     = "Reading";

        public const string WantToWatch = "Want to Watch";
        public const string Watching    = "Watching";

        // Hem kitap hem film için "bitti" anlamına gelir; profildeki
        // sayaçlar yalnızca bunu sayar.
        public const string Completed   = "Completed";

        // ComboBox sıraları — ekleme formu ile kart aynı listeyi kullanır.
        public static readonly string[] Books =
            { WantToRead, Reading, Completed };

        public static readonly string[] Movies =
            { WantToWatch, Watching, Completed };
    }
}
