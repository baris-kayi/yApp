using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using yApp.Helpers;

namespace yApp.Database
{
    // Tabloların kurulumu. Açılışta bir kez çalışıyor;
    // CREATE TABLE IF NOT EXISTS olduğu için var olan veritabanına
    // dokunmuyor (sütun EKLEMEZ — o taşımaların işi).
    internal static partial class DatabaseManager
    {
        // ── TABLOLAR ─────────────────────────────────────────────

        private static void TablolariOlustur(SQLiteConnection conn)
        {
            // Şema sürümü / taşıma bayrakları
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS SchemaInfo (
                    Key   TEXT PRIMARY KEY,
                    Value TEXT
                );");

            // CreatedDate: görevin oluşturulduğu an (yyyy-MM-dd HH:mm:ss).
            // DueDate:     görevin planlandığı gün (yyyy-MM-dd). Tekrarlayan
            //              görevlerde boştur — onlar RecurringPattern ile
            //              hafta gününe bağlanır.
            // RecurringPattern: tekrarlayan görevin hafta günleri, virgülle
            //              ayrılmış ("Monday,Thursday") — MonthlyTasks.Days
            //              ile aynı biçim.
            // StartDate /  tekrarlayan görevin geçerli olduğu aralık;
            // EndDate:     EndDate boşsa süresizdir.
            // TaskType /   artık okunmuyor. TaskType'ı IsRecurring,
            // CompletedDate: tamamlanmayı TaskCompletions tutuyor. İkisi de
            //              eski veritabanlarındaki taşımalar için duruyor.
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title            TEXT NOT NULL,
                    Description      TEXT,
                    IsCompleted      INTEGER DEFAULT 0,
                    CreatedDate      TEXT NOT NULL,
                    DueDate          TEXT,
                    TaskType         TEXT NOT NULL,
                    IsRecurring      INTEGER DEFAULT 0,
                    RecurringPattern TEXT,
                    CompletedDate    TEXT,
                    StartDate        TEXT,
                    EndDate          TEXT
                );");

            // Bir görevin HANGİ GÜN tamamlandığını tutar.
            // Tekrarlayan görevler tek satır olduğu için tamamlanma bilgisi
            // Tasks.IsCompleted'te tutulamaz — her hafta bağımsız olmalı.
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS TaskCompletions (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    TaskId INTEGER NOT NULL,
                    Date   TEXT NOT NULL,
                    UNIQUE (TaskId, Date)
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS MonthlyTasks (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title     TEXT NOT NULL,
                    Color     TEXT NOT NULL,
                    Days      TEXT NOT NULL,
                    YearMonth TEXT NOT NULL
                );");

            // Aylık hedefler — önceden hedefler_YYYY_MM.json dosyalarındaydı.
            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Goals (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    YearMonth   TEXT NOT NULL,
                    Sira        INTEGER NOT NULL,
                    Title       TEXT,
                    IsCompleted INTEGER DEFAULT 0
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Books (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title  TEXT NOT NULL,
                    Author TEXT,
                    Status TEXT NOT NULL,
                    Rating INTEGER DEFAULT 0,
                    Year   INTEGER NOT NULL
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title  TEXT NOT NULL,
                    Type   TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    Rating INTEGER DEFAULT 0,
                    Year   INTEGER NOT NULL
                );");

            Calistir(conn, @"
                CREATE TABLE IF NOT EXISTS Profile (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT,
                    LastName  TEXT,
                    -- Profil fotoğrafı, 256x256 PNG. Dosya olarak
                    -- değil burada: BackupManager yalnızca
                    -- taskflow.db'yi kopyalıyor, yan dosya yedekte
                    -- yer almaz ve geri yükledikten sonra kaybolurdu.
                    Photo     BLOB
                );");
        }
    }
}
