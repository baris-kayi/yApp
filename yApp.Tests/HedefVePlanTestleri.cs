using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Services;

namespace yApp.Tests
{
    [TestClass]
    public class GoalServiceTestleri : TestTemeli
    {
        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        private static GoalService.GoalItem Hedef(string baslik, bool tamamlandi = false)
        {
            GoalService.GoalItem item = new GoalService.GoalItem();
            item.Title = baslik;
            item.IsCompleted = tamamlandi;
            return item;
        }

        [TestMethod]
        public void HedeflerSiraylaKaydedilipOkunur()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("bir"), Hedef("iki", true), Hedef("uc")
            });

            List<GoalService.GoalItem> okunan = GoalService.GetGoals("2026-06");

            Assert.AreEqual(3, okunan.Count);
            Assert.AreEqual("bir", okunan[0].Title);
            Assert.AreEqual("iki", okunan[1].Title);
            Assert.IsTrue(okunan[1].IsCompleted);
            Assert.AreEqual("uc", okunan[2].Title);
        }

        // Defter ekranda hep 15 satır gösteriyor; sondaki boşlar
        // kaydedilirse her ay 15 boş satır birikirdi.
        [TestMethod]
        public void SondakiBosSatirlarKaydedilmez()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("bir"), Hedef(""), Hedef("   "), Hedef("")
            });

            Assert.AreEqual(1, GoalService.GetGoals("2026-06").Count);
        }

        [TestMethod]
        public void AradakiBosSatirKorunur()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("bir"), Hedef(""), Hedef("uc")
            });

            List<GoalService.GoalItem> okunan = GoalService.GetGoals("2026-06");

            Assert.AreEqual(3, okunan.Count, "Aradaki boşluk kullanıcının bıraktığı yer.");
            Assert.AreEqual("", okunan[1].Title);
        }

        [TestMethod]
        public void IsaretliBosSatirKaydedilir()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("bir"), Hedef("", true)
            });

            Assert.AreEqual(2, GoalService.GetGoals("2026-06").Count,
                "Tiki işaretli satır boş olsa da kullanıcının bir eylemi.");
        }

        [TestMethod]
        public void KaydetmeAyinEskiHedeflerininUzerineYazar()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("bir"), Hedef("iki")
            });
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem>
            {
                Hedef("tek")
            });

            List<GoalService.GoalItem> okunan = GoalService.GetGoals("2026-06");

            Assert.AreEqual(1, okunan.Count, "Eski satırlar birikmemeli.");
            Assert.AreEqual("tek", okunan[0].Title);
        }

        [TestMethod]
        public void BaskaAyinHedefleriDonmez()
        {
            GoalService.SaveGoals("2026-06", new List<GoalService.GoalItem> { Hedef("haziran") });
            GoalService.SaveGoals("2026-07", new List<GoalService.GoalItem> { Hedef("temmuz") });

            Assert.AreEqual("haziran", GoalService.GetGoals("2026-06")[0].Title);
            Assert.AreEqual("temmuz", GoalService.GetGoals("2026-07")[0].Title);
        }

        [TestMethod]
        public void HedefiOlmayanAyBosListeDoner()
        {
            Assert.AreEqual(0, GoalService.GetGoals("2026-09").Count);
        }
    }

    [TestClass]
    public class MonthlyTaskServiceTestleri : TestTemeli
    {
        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        private static MonthlyTaskService.MonthlyTaskItem Plan(
            string baslik, string ay, params int[] gunler)
        {
            MonthlyTaskService.MonthlyTaskItem plan =
                new MonthlyTaskService.MonthlyTaskItem();
            plan.Title = baslik;
            plan.Color = "#E01E00";
            plan.YearMonth = ay;
            plan.Days = new List<int>(gunler);
            return plan;
        }

        [TestMethod]
        public void PlanEklenipOkunur()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("sinav", "2026-06", 5, 12, 19));

            List<MonthlyTaskService.MonthlyTaskItem> okunan =
                MonthlyTaskService.GetMonthlyTasks("2026-06");

            Assert.AreEqual(1, okunan.Count);
            Assert.AreEqual("sinav", okunan[0].Title);
            CollectionAssert.AreEqual(new List<int> { 5, 12, 19 }, okunan[0].Days);
        }

        [TestMethod]
        public void GunlerVirgulluListeOlarakSaklanir()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("sinav", "2026-06", 5, 12));

            Assert.AreEqual("5,12", Metin("SELECT Days FROM MonthlyTasks"));
        }

        [TestMethod]
        public void PlanGuncellenir()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("sinav", "2026-06", 5));
            MonthlyTaskService.MonthlyTaskItem plan =
                MonthlyTaskService.GetMonthlyTasks("2026-06")[0];

            plan.Title = "final";
            plan.Days = new List<int> { 20, 21 };
            MonthlyTaskService.UpdateMonthlyTask(plan);

            List<MonthlyTaskService.MonthlyTaskItem> okunan =
                MonthlyTaskService.GetMonthlyTasks("2026-06");

            Assert.AreEqual(1, okunan.Count, "Güncelleme yeni satır açmamalı.");
            Assert.AreEqual("final", okunan[0].Title);
            CollectionAssert.AreEqual(new List<int> { 20, 21 }, okunan[0].Days);
        }

        [TestMethod]
        public void PlanSilinir()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("sinav", "2026-06", 5));
            int id = MonthlyTaskService.GetMonthlyTasks("2026-06")[0].Id;

            MonthlyTaskService.DeleteMonthlyTask(id);

            Assert.AreEqual(0, MonthlyTaskService.GetMonthlyTasks("2026-06").Count);
        }

        [TestMethod]
        public void BaskaAyinPlanlariDonmez()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("haziran", "2026-06", 5));
            MonthlyTaskService.AddMonthlyTask(Plan("temmuz", "2026-07", 5));

            Assert.AreEqual(1, MonthlyTaskService.GetMonthlyTasks("2026-06").Count);
            Assert.AreEqual("haziran", MonthlyTaskService.GetMonthlyTasks("2026-06")[0].Title);
        }

        [TestMethod]
        public void BozukGunListesiCokmeyeYolAcmaz()
        {
            MonthlyTaskService.AddMonthlyTask(Plan("sinav", "2026-06", 5));
            Calistir("UPDATE MonthlyTasks SET Days = '5,,abc,12';");

            List<MonthlyTaskService.MonthlyTaskItem> okunan =
                MonthlyTaskService.GetMonthlyTasks("2026-06");

            CollectionAssert.AreEqual(new List<int> { 5, 12 }, okunan[0].Days,
                "Çözülemeyen parçalar atlanmalı.");
        }
    }
}
