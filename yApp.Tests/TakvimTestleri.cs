using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Helpers;

namespace yApp.Tests
{
    // CalendarPanel'in ızgara matematiği ve seçim davranışı.
    //
    // Bu hesaplar üç formda birebir kopyalanmış haldeyken tek yere
    // toplanmıştı, ama DOĞRUDAN testi yoktu: tek takvim testi
    // (ArayuzTestleri.TakvimIzgarasiOlcekleBuyuyor) yalnızca ölçek
    // özelliklerinin aktığını sınıyor — hangi günün hangi kolona
    // düştüğünü, kaç satır çizildiğini ve seçimin üç kipte nasıl
    // davrandığını değil.
    //
    // CalendarPanel bir Control olduğu için STA gerekiyor; veritabanına
    // ihtiyacı yok, bu yüzden TestTemeli'nden türemiyor.
    //
    // Olcek burada SIFIRLANIYOR (katsayı 1,0): ölçek bu testlerin konusu
    // değil ve ölçeklenmiş değerler beklenen koordinatları bulanıklaştırır.
    [STATestClass]
    public class TakvimTestleri
    {
        private const int Kare = 40;
        private const int Pay = 4;
        private const int IzgaraUstu = 30;

        [TestInitialize]
        public void OlcegiSifirla()
        {
            Olcek.KatsayiAyarla(1.0);
        }

        [TestCleanup]
        public void OlcegiGeriAl()
        {
            Olcek.KatsayiSifirla();
        }

        private static CalendarPanel Takvim(int yil, int ay,
            CalendarSelection kip = CalendarSelection.None)
        {
            CalendarPanel takvim = new CalendarPanel();
            takvim.Month = new DateTime(yil, ay, 1);
            takvim.CellSize = Kare;
            takvim.CellPadding = Pay;
            takvim.DayGridTop = IzgaraUstu;
            takvim.ShowDayHeaders = false;
            takvim.SelectionMode = kip;
            takvim.Build();
            return takvim;
        }

        // Gün kareleri Tag'inde gün numarasını taşıyor.
        private static Dictionary<int, Control> Kareler(CalendarPanel takvim)
        {
            Dictionary<int, Control> kareler = new Dictionary<int, Control>();
            foreach (Control c in takvim.Controls)
                if (c.Tag is int) kareler[(int)c.Tag] = c;
            return kareler;
        }

        // Pazartesi-başlangıçlı sütun indeksi (0..6).
        private static int BeklenenIlkSutun(int yil, int ay)
        {
            int gun = (int)new DateTime(yil, ay, 1).DayOfWeek;
            return gun == 0 ? 6 : gun - 1;
        }

        private static int BeklenenSatir(int yil, int ay)
        {
            return (BeklenenIlkSutun(yil, ay)
                + DateTime.DaysInMonth(yil, ay) - 1) / 7 + 1;
        }

        private static void GunuTiklat(CalendarPanel takvim, int gun)
        {
            MethodInfo onClick = typeof(Control).GetMethod("OnClick",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(onClick, "Control.OnClick bulunamadı.");

            Control kare;
            Assert.IsTrue(Kareler(takvim).TryGetValue(gun, out kare),
                "kurgu geçerliliği: " + gun + ". gün karesi olmalı.");

            onClick.Invoke(kare, new object[] { EventArgs.Empty });
        }

        // ── IZGARA ───────────────────────────────────────────────

        // Dört yılın bütün ayları (artık yıllar dahil): ayın ilk günü
        // doğru kolona düşüyor, her gün tek bir kare alıyor ve
        // koordinatlar CellSize / CellPadding / DayGridTop'tan türüyor.
        [STATestMethod]
        public void ButunAylarinIzgarasiDogruYerlesiyor()
        {
            int dortSatirli = 0;
            int altiSatirli = 0;

            for (int yil = 2024; yil <= 2027; yil++)
            {
                for (int ay = 1; ay <= 12; ay++)
                {
                    using (CalendarPanel takvim = Takvim(yil, ay))
                    {
                        int gunSayisi = DateTime.DaysInMonth(yil, ay);
                        int ilkSutun = BeklenenIlkSutun(yil, ay);
                        int satirSayisi = BeklenenSatir(yil, ay);

                        if (satirSayisi == 4) dortSatirli++;
                        if (satirSayisi == 6) altiSatirli++;

                        string ayAdi = yil + "-" + ay.ToString("00");
                        Dictionary<int, Control> kareler = Kareler(takvim);

                        Assert.AreEqual(gunSayisi, kareler.Count,
                            ayAdi + ": gün karesi sayısı aydaki gün "
                            + "sayısı kadar olmalı.");
                        Assert.AreEqual(satirSayisi, takvim.RowCount,
                            ayAdi + ": RowCount yanlış — panel yüksekliği "
                            + "buna göre ayarlanıyor.");

                        for (int gun = 1; gun <= gunSayisi; gun++)
                        {
                            int toplam = ilkSutun + gun - 1;
                            Control kare = kareler[gun];

                            Assert.AreEqual(toplam % 7 * Kare + Pay / 2,
                                kare.Left,
                                ayAdi + ": " + gun + ". günün X'i yanlış.");
                            Assert.AreEqual(
                                IzgaraUstu + toplam / 7 * Kare, kare.Top,
                                ayAdi + ": " + gun + ". günün Y'si yanlış.");
                            Assert.AreEqual(Kare - Pay, kare.Width,
                                ayAdi + ": kare genişliği CellSize - "
                                + "CellPadding olmalı.");
                        }
                    }
                }
            }

            // Kurgu geçerliliği: aralık hem en kısa (4 satır) hem en uzun
            // (6 satır) ayı içermeli, yoksa kenar durumlar sınanmamış olur.
            Assert.IsTrue(dortSatirli > 0,
                "kurgu geçerliliği: 4 satırlı ay bulunmalı.");
            Assert.IsTrue(altiSatirli > 0,
                "kurgu geçerliliği: 6 satırlı ay bulunmalı.");
        }

        [STATestMethod]
        public void AyinIlkGunuPazartesiBaslangicliKolonaDuser()
        {
            // 2026-06-01 pazartesi -> 0. kolon, 2026-02-01 pazar -> 6. kolon.
            using (CalendarPanel haziran = Takvim(2026, 6))
            {
                Assert.AreEqual(DayOfWeek.Monday,
                    new DateTime(2026, 6, 1).DayOfWeek,
                    "kurgu geçerliliği: 1 Haziran 2026 pazartesi olmalı.");
                Assert.AreEqual(Pay / 2, Kareler(haziran)[1].Left,
                    "Pazartesi başlayan ay ilk kolondan başlamalı.");
            }

            using (CalendarPanel subat = Takvim(2026, 2))
            {
                Assert.AreEqual(DayOfWeek.Sunday,
                    new DateTime(2026, 2, 1).DayOfWeek,
                    "kurgu geçerliliği: 1 Şubat 2026 pazar olmalı.");
                Assert.AreEqual(6 * Kare + Pay / 2, Kareler(subat)[1].Left,
                    "Pazar, pazartesi-başlangıçlı ızgarada SON kolon.");
            }
        }

        [STATestMethod]
        public void HerGunIcinDayCellCreatedBirKezTetiklenir()
        {
            List<int> gorulen = new List<int>();

            CalendarPanel takvim = new CalendarPanel();
            takvim.Month = new DateTime(2026, 6, 1);
            takvim.CellSize = Kare;
            takvim.CellPadding = Pay;
            takvim.DayGridTop = IzgaraUstu;
            takvim.ShowDayHeaders = false;
            takvim.DayCellCreated += (s, e) => gorulen.Add(e.Day);

            using (takvim)
            {
                takvim.Build();

                Assert.AreEqual(30, gorulen.Count,
                    "Haziran 30 gün: olay 30 kez tetiklenmeli. "
                    + "MonthlyView bu olayda renkli noktaları ekliyor.");
                for (int gun = 1; gun <= 30; gun++)
                    Assert.IsTrue(gorulen.Contains(gun),
                        gun + ". gün için olay tetiklenmedi.");
            }
        }

        // ── SEÇİM ────────────────────────────────────────────────

        [STATestMethod]
        public void NoneKipindeTiklamaSecimYapmaz()
        {
            using (CalendarPanel takvim = Takvim(2026, 6, CalendarSelection.None))
            {
                GunuTiklat(takvim, 5);
                GunuTiklat(takvim, 12);

                Assert.AreEqual(0, takvim.SelectedDays.Count,
                    "MonthlyView takvimi salt gösterim; tıklama seçim "
                    + "yapmamalı.");
            }
        }

        [STATestMethod]
        public void SingleKipindeIkinciTiklamaIlkiniBirakir()
        {
            using (CalendarPanel takvim = Takvim(2026, 6, CalendarSelection.Single))
            {
                GunuTiklat(takvim, 5);
                Assert.AreEqual(1, takvim.SelectedDays.Count,
                    "kurgu geçerliliği: ilk tıklama seçmeli.");

                GunuTiklat(takvim, 12);

                Assert.AreEqual(1, takvim.SelectedDays.Count,
                    "Tek seçim kipinde yalnızca bir gün kalmalı.");
                Assert.AreEqual(12, takvim.SelectedDays[0]);
            }
        }

        [STATestMethod]
        public void SingleKipindeAyniGuneTekrarTiklamakSecimiBozmaz()
        {
            using (CalendarPanel takvim = Takvim(2026, 6, CalendarSelection.Single))
            {
                GunuTiklat(takvim, 5);
                GunuTiklat(takvim, 5);

                // AddTaskForm bu kipi kullanıyor: gün seçimi boşalırsa
                // kaydetmede tarih kaybolurdu.
                Assert.AreEqual(1, takvim.SelectedDays.Count,
                    "Aynı güne tekrar tıklamak seçimi boşaltmamalı.");
                Assert.AreEqual(5, takvim.SelectedDays[0]);
            }
        }

        [STATestMethod]
        public void MultipleKipindeGunlerBirikirVeTekrarTiklamaKaldirir()
        {
            using (CalendarPanel takvim = Takvim(2026, 6, CalendarSelection.Multiple))
            {
                GunuTiklat(takvim, 5);
                GunuTiklat(takvim, 12);

                Assert.AreEqual(2, takvim.SelectedDays.Count,
                    "Çoklu seçimde günler birikmeli.");
                Assert.IsTrue(takvim.SelectedDays.Contains(5));
                Assert.IsTrue(takvim.SelectedDays.Contains(12));

                GunuTiklat(takvim, 5);

                Assert.AreEqual(1, takvim.SelectedDays.Count,
                    "Seçili güne tekrar tıklamak onu kaldırmalı.");
                Assert.AreEqual(12, takvim.SelectedDays[0]);
            }
        }

        [STATestMethod]
        public void SecimDegistiginceSelectionChangedTetiklenir()
        {
            int sayac = 0;

            CalendarPanel takvim = new CalendarPanel();
            takvim.Month = new DateTime(2026, 6, 1);
            takvim.CellSize = Kare;
            takvim.CellPadding = Pay;
            takvim.DayGridTop = IzgaraUstu;
            takvim.ShowDayHeaders = false;
            takvim.SelectionMode = CalendarSelection.Multiple;
            takvim.SelectionChanged += (s, e) => sayac++;

            using (takvim)
            {
                takvim.Build();
                GunuTiklat(takvim, 5);
                GunuTiklat(takvim, 12);

                // MonthlyTaskForm seçilen günleri bu olayla izliyor.
                Assert.AreEqual(2, sayac,
                    "Her seçim değişiminde olay tetiklenmeli.");
            }
        }

        // ── YENİDEN ÇİZİM ────────────────────────────────────────

        [STATestMethod]
        public void YenidenCizmekSecimiKorur()
        {
            using (CalendarPanel takvim = Takvim(2026, 6, CalendarSelection.Multiple))
            {
                GunuTiklat(takvim, 5);
                GunuTiklat(takvim, 12);

                // MonthlyTaskForm renk değişiminde Build'i yeniden
                // çağırıyor; seçili günler kaybolmamalı.
                takvim.Build();

                Assert.AreEqual(2, takvim.SelectedDays.Count,
                    "Yeniden çizim seçimi korumalı.");
                Assert.AreEqual(30, Kareler(takvim).Count,
                    "Yeniden çizimden sonra kareler bir kez kurulmalı; "
                    + "eskiler atılmıyorsa sayı katlanır.");
            }
        }
    }
}
