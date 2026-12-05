using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;

namespace yApp.Helpers
{
    // Uygulamanın yanındaki dosyaları exe'nin içinden çıkarır.
    //
    // Neden: dağıtılan paket on üç dosyaydı ve hepsi gerekliydi.
    // Ölçüldü — yalnızca yApp.exe açılmıyor, yönetilen DLL'ler yanında
    // olsa bile x86/x64 klasörleri olmadan açılmıyor. Kullanıcı ZIP'in
    // içindeki exe'ye çift tıklayınca uygulama sessizce kapanıyordu.
    // Artık tek dosya: her şey exe'nin içinde gömülü duruyor.
    //
    // İki ayrı iş var, çünkü iki ayrı tür dosya var:
    //
    //   Yönetilen DLL'ler (System.Data.SQLite ve arkadaşları) diskte
    //   olmak zorunda değil; .NET onları bellekten yükleyebiliyor.
    //   AssemblyResolve olayı bunun için.
    //
    //   Yerli DLL (SQLite.Interop.dll) bellekten yüklenemiyor; Windows
    //   yükleyicisi dosya yolu istiyor. O yüzden diske çıkarılıyor.
    //   32 ve 64 bit sürümleri ayrı; hangisinin gerektiği çalışma
    //   anında belli oluyor (derleme AnyCPU).
    internal static class GomuluDosyalar
    {
        [DllImport("kernel32.dll", SetLastError = true,
            CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibrary(string yol);

        private static readonly Assembly Kendi =
            Assembly.GetExecutingAssembly();

        // Program.cs'in ilk satırı bunu çağırır. SQLite'a dokunan
        // hiçbir şeyden önce çalışmalı: .NET bir yöntemi ilk kez
        // derlerken içindeki tiplerin derlemelerini çözüyor, yani
        // kanca geç kurulursa çözme denemesi daha önce başarısız olur.
        internal static void Hazirla()
        {
            AppDomain.CurrentDomain.AssemblyResolve += YonetilenCoz;
            YerliSQLiteYukle();
        }

        // ── YÖNETİLEN DERLEMELER ─────────────────────────────────

        // Sürüme bakmadan yalnızca ada göre çözüyoruz. Bu, app.config
        // bağlama yönlendirmelerinin yerine geçiyor: paketlerin
        // birbirinden istediği sürümler tutmadığında yönlendirme
        // gerekirdi, burada zaten tek bir kopya var.
        private static Assembly YonetilenCoz(object gonderen,
            ResolveEventArgs e)
        {
            string ad = new AssemblyName(e.Name).Name;
            string kaynak = "yApp.Gomulu." + ad + ".dll";

            using (Stream akis = Kendi.GetManifestResourceStream(kaynak))
            {
                if (akis == null) return null;

                byte[] ham = new byte[akis.Length];
                akis.Read(ham, 0, ham.Length);
                return Assembly.Load(ham);
            }
        }

        // ── YERLİ SQLITE ─────────────────────────────────────────

        private static void YerliSQLiteYukle()
        {
            string mimari = IntPtr.Size == 8 ? "x64" : "x86";
            string kaynak = "yApp.Gomulu." + mimari + ".SQLite.Interop.dll";

            try
            {
                // Her sürüm kendi klasörüne çıkıyor: uygulama
                // güncellenince eski dosya kullanılmasın. Kullanıcının
                // yazma hakkı olan bir yer gerekiyor; Program Files'a
                // kurulmuş olabilir.
                string surum = Kendi.GetName().Version.ToString();
                string klasor = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "yApp", "native", surum, mimari);
                Directory.CreateDirectory(klasor);

                string hedef = Path.Combine(klasor, "SQLite.Interop.dll");
                Cikar(kaynak, hedef);

                // System.Data.SQLite kendi yükleme denemesini bu
                // klasörden yapsın. Değişken süreç geneli; yalnızca bu
                // sürece yazılıyor.
                Environment.SetEnvironmentVariable(
                    "PreLoadSQLite_BaseDirectory",
                    Directory.GetParent(klasor).FullName);

                // Ayrıca doğrudan yükleniyor: modül süreçte zaten
                // açıksa, P/Invoke "SQLite.Interop.dll" adını ararken
                // Windows yükleyicisi onu buluyor ve arama yapmıyor.
                LoadLibrary(hedef);
            }
            catch (Exception ex)
            {
                // Çıkarma başarısız olursa uygulamayı burada
                // öldürmüyoruz: exe'nin yanında gerçek bir x86/x64
                // klasörü duruyorsa (kaynaktan derleyenlerde durum bu)
                // SQLite onu kendi bulur.
                Debug.WriteLine("Yerli SQLite çıkarılamadı: " + ex.Message);
            }
        }

        // Dosya yerindeyse ve boyu tutuyorsa tekrar yazılmıyor: her
        // açılışta 2 MB yazmanın anlamı yok. Önce geçici ada yazıp
        // sonra taşıyoruz; iki kopya aynı anda açılırsa yarım dosya
        // kalmasın.
        private static void Cikar(string kaynak, string hedef)
        {
            using (Stream akis = Kendi.GetManifestResourceStream(kaynak))
            {
                if (akis == null)
                    throw new FileNotFoundException(
                        "Gömülü kaynak yok: " + kaynak);

                if (File.Exists(hedef)
                    && new FileInfo(hedef).Length == akis.Length)
                    return;

                string gecici = hedef + "." + Guid.NewGuid().ToString("N");
                using (FileStream fs = File.Create(gecici))
                    akis.CopyTo(fs);

                try
                {
                    File.Delete(hedef);
                    File.Move(gecici, hedef);
                }
                catch (IOException)
                {
                    // Başka bir kopya dosyayı açık tutuyor olabilir;
                    // o zaten aynı içerikte, mevcut olan kullanılsın.
                    File.Delete(gecici);
                }
            }
        }

        // ── LOGO ─────────────────────────────────────────────────

        // Eskiden Application.StartupPath'ten okunuyordu; artık gömülü.
        // Akış Image'in ömrü boyunca açık kalmalı, bu yüzden belleğe
        // kopyalanıp öyle veriliyor.
        internal static Image Logo()
        {
            using (Stream akis =
                Kendi.GetManifestResourceStream("yApp.Gomulu.yapp.png"))
            {
                if (akis == null) return null;

                MemoryStream bellek = new MemoryStream();
                akis.CopyTo(bellek);
                bellek.Position = 0;
                return Image.FromStream(bellek);
            }
        }
    }
}
