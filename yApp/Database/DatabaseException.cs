using System;

namespace yApp.Database
{
    // Kullanıcıya olduğu gibi gösterilebilecek, anlaşılır mesaj taşıyan
    // veritabanı hatası. Teknik ayrıntı InnerException içinde kalır.
    internal class DatabaseException : Exception
    {
        public DatabaseException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
