# yApp

Haftalık görev takibini, aylık plan takvimini ve kişisel bir kitap/film
kütüphanesini tek pencerede toplayan masaüstü uygulaması. Windows Forms ile
yazıldı, verisini yerel bir SQLite dosyasında tutar.

## İndir ve çalıştır

**[Releases](../../releases)** sayfasından `yApp.exe`'yi indir ve çift
tıkla. Hepsi bu — kurulum yok, çıkarma yok, ek program yok.

Uygulama **tek dosya**: yanında başka hiçbir dosyaya ihtiyaç duymaz.
İstediğin klasörde durur, taşıyabilir, USB belleğe koyabilirsin.

Tarayıcın indirirken *"bu dosya güvenli olmayabilir"* diye sorabilir;
**Sakla**'yı seç. Az indirilmiş her `.exe` için sorulur.

Windows 10 (1803 ve üstü) ya da Windows 11 yeterli: .NET Framework 4.7.2
bu sürümlerle birlikte geliyor, ayrıca kurmak gerekmez.

Windows **"bilgisayarınızı korudu"** uyarısı gösterebilir. Uygulama kod
imzalama sertifikasıyla imzalanmadığı için normaldir; **Ek bilgi → Yine de
çalıştır** ile geçilir.

Veriler exe'nin yanına değil `%AppData%\yApp` altına yazılır; exe'yi
taşısan ya da silsen de verin kalır.

## Ekranlar

**Haftalık görünüm** — haftanın yedi günü yan yana, bugünün kolonu vurgulu.
Görev eklenir, tamamlanır, düzenlenir ve silinir; oklarla başka haftalara
gidilir, "This Week" düğmesi bugüne döndürür. Tekrarlayan görev seçilen
hafta günlerinde, başlangıç tarihinden itibaren ve varsa bitiş tarihine
kadar görünür.

Kutusuna sığmayan metin hiçbir yerde sessizce kesilmez: "…" ile kırpılır
ve tamamı imleci üstünde bekleterek okunur. Kırpılmayan metne ipucu
bağlanmaz. Kapsadığı yerler: görev başlığı ve açıklaması, arama sonucu
başlığı, hafta aralığı etiketi, başlıktaki karşılama (kullanıcının adını
taşıyor), aylık plan adları, profil adı, kütüphane kartlarındaki
kitap/film adları.

`AutoSize` etiketlerde kutu metne göre oluştuğu için kırpılacak bir kutu
yoktur — onlar kesilmez, büyüyüp komşusunun üstüne biner. Orada metnin
kendisi kısaltılır (`Helpers/Kirpma.cs`).

Sağ üstte haftanın ilerlemesi ("3 of 8 done") ve her gün başlığında o günün
sayacı durur. Soldaki **FIND** kutusuna yazıldığında hafta yerine tüm
görevler içinde arama sonuçları listelenir; her sonuç hangi güne ya da
hangi tekrar desenine bağlı olduğunu gösterir ve "Go to week" o haftaya
götürür. Esc aramayı kapatır.

**Aylık görünüm** — ayın takvimi ve her güne düşen planların renkli
noktaları; sağ tarafta o aya ait hedef defteri. Hedefler satırdan
çıkıldığında kendiliğinden kaydedilir.

**Profil** — ad/soyad, profil fotoğrafı, yıl bazlı kitap ve film
kütüphanesi; her kayıt için durum ve yıldız puanı. Üstteki sayaçlar
yalnızca bitirilenleri sayar.

Fotoğraf "Edit Profile" penceresinden seçilir; ortadan kareye kırpılıp
256×256'ya indirilir ve veritabanının içinde saklanır — yan dosya olsaydı
yedeğe girmez ve geri yüklemeden sonra kaybolurdu. Ana ekranın sol
üstündeki düğmede de görünür.

**Gezinme** — hafta, ay, yıl ve tarih seçici: dördü de aynı hap biçimli
öğeyi kullanır (‹ metin ›). Oklar çizimdir, yazı karakteri değil; her
ekran ölçeğinde keskin çıkar.

## Derleme

Kaynaktan derlemek yalnızca geliştirmek için gerekli; kullanmak için
yukarıdaki hazır sürüm yeterli.

**Visual Studio 2022 ile** (önerilen): `yApp.sln`'i aç ve derle. NuGet
paketlerini VS kendisi indirir, başka bir adım yok.

**Komut satırından:** `yApp` eski biçimli `packages.config` kullandığı
için paketleri `nuget.exe` geri yüklemeli. `MSBuild -t:Restore` bu
projeyi atlar (yalnızca `yApp.Tests`'i görür), `dotnet restore` de işe
yaramaz. `nuget.exe` Windows'la gelmez;
[nuget.org/downloads](https://www.nuget.org/downloads) adresinden tek
dosya olarak iner.

```
nuget restore yApp.sln
msbuild yApp.sln -p:Configuration=Release
```

Buradaki `msbuild` Visual Studio'nunki olmalı, .NET SDK'nınki değil
(sebebi aşağıda, Testler bölümünde).

Tek bağımlılık `System.Data.SQLite`. Çıktı:
`yApp/bin/Release/yApp.exe` — **tek başına çalışır**, dağıtılan şey odur.

### Tek dosya nasıl oluyor

Dağıtılan paket önce on üç dosyaydı ve hepsi gerekliydi: yalnızca
`yApp.exe` açılmıyor, yönetilen DLL'ler yanında olsa bile `x86`/`x64`
klasörleri olmadan açılmıyordu. Kullanıcı ZIP'in içindeki exe'ye çift
tıklayınca uygulama sessizce kapanıyordu.

Yan dosyalar artık `EmbeddedResource` olarak exe'nin içinde
(`yApp.csproj`), çıkarma ve yükleme işi `Helpers/GomuluDosyalar.cs`'te.
İki ayrı yol var, çünkü iki ayrı tür dosya var:

- **Yönetilen DLL'ler** diske hiç çıkmıyor; `AssemblyResolve` olayında
  bellekten yükleniyorlar. Çözme sürüme bakılmadan ada göre yapılıyor —
  bu, `app.config` bağlama yönlendirmelerinin yerine geçiyor.
- **Yerli `SQLite.Interop.dll`** bellekten yüklenemiyor; Windows
  yükleyicisi dosya yolu istiyor. `%LOCALAPPDATA%\yApp
ative\<sürüm>\`
  altına, mimariye göre (`x86` / `x64`) çıkarılıyor. Dosya yerindeyse ve
  boyu tutuyorsa tekrar yazılmıyor.

`GomuluDosyalar.Hazirla()` `Main`'in **ilk satırı**: .NET bir yöntemi ilk
kez derlerken içindeki tiplerin derlemelerini çözüyor, yani kanca geç
kurulursa çözme denemesi daha önce başarısız olur.

Kaynaktan derleyende `bin/Release` klasöründe DLL'ler yine duruyor
(testler onları kullanıyor); dağıtımda yalnızca exe gönderiliyor.

## Testler

`yApp.Tests` iki katmanı kapsar.

**Veri:** şema taşımaları, görev sorguları, arama, yedekleme, hedefler,
aylık planlar ve kütüphane.

**Arayüz:** `ArayuzTestleri` sekiz formu ekran dışında açıp ölçüyor —
pencerenin iç alanının dışında kalan kontrol var mı, üretilen metinler
kutularına sığıyor mu (on iki ayın tamamı, iki yılın bütün haftaları),
görev kartındaki düğmeler kartın içinde ve tıklanabilir boyutta mı,
sığmayan pencere kırpılıp kaydırılabilir oluyor mu. `TasarimTestleri`
kaynağı tarar: ham renk yalnızca `Theme`'de, ham yazı tipi yalnızca
`Yazi`'de, iki font ailesi ve ölçekte punto.

Arayüz testleri `[STATestClass]` ile koşar; WinForms kontrolü STA
olmayan bir iş parçacığında pencere tanıtıcısı oluşturamaz.

Visual Studio'da **Test Explorer** (Ctrl+R, A) ya da komut satırından:

```
msbuild yApp.sln -restore -p:Configuration=Debug
vstest.console yApp.Tests\bin\Debug\net472\yApp.Tests.dll
```

`dotnet test` **çalışmaz**: .NET SDK eski biçimli `yApp.csproj`'u
derleyemiyor (`GenerateResource` için x86 .NET Framework görev ana
makinesi gerekiyor). Derleme Visual Studio'nun MSBuild'iyle yapılmalı.

Her test `YAPP_DATA_DIR` ile kendi geçici klasöründe çalışır; gerçek
veritabanına dokunulmaz. Ortam değişkeni süreç genelinde olduğu için
testler bilerek sırayla koşar (`[assembly: DoNotParallelize]`).

## Veri

Veritabanı `%AppData%\yApp\taskflow.db` dosyasıdır. Uygulama klasöründe
değildir: orası "Clean Solution" ile silinebiliyor ve veriler kayboluyordu.

`YAPP_DATA_DIR` ortam değişkeni verilirse veritabanı o klasörde aranır.
Testlerde ayrı bir klasöre yönlendirmek için kullanılıyor.

Aynı veritabanına bakan ikinci bir kopya açılmaz: uygulama zaten
çalışıyorsa yeni kopya açık pencereyi öne getirip kapanır (öne
getiremezse görev çubuğu düğmesi yanıp söner). İki süreç aynı SQLite
dosyasına yazdığında eşzamanlı yazma "database is locked" ile düşüyor ve
iki pencere birbirinin değişikliğini görmüyor. Kilit veri klasörüne göre
adlandırıldığı için `YAPP_DATA_DIR` ile başka bir klasöre bakan kopya
engellenmez.

Şema her açılışta `DatabaseManager.InitializeDatabase` içinde kontrol
edilir. Eski sürümlerden gelen taşımalar `SchemaInfo` tablosundaki
bayraklarla bir kez çalışır.

### Yedekleme

Profil penceresinin sol altındaki **Back up…** veritabanının kopyasını
seçtiğin yere yazar. **Restore…** bir yedeği geri yükler; geri yüklemeden
önce o anki veri `backups` klasörüne kopyalanır ve işlem bitince uygulama
yeniden başlar.

Şema taşıması çalışacaksa açılışta kendiliğinden bir kopya alınır:

```
%AppData%\yApp\backups\taskflow-YYYYAAGG-SSDDss.db
```

Taşımalar satır birleştirip silebildiği ve geri alınamadığı için kopya
taşımadan **önce** alınır. Son beş kopya saklanır, eskiler silinir. Şema
güncelse açılışta kopya alınmaz.

## Pencere boyutları

Pencereler sabit ölçülerle tasarlandı (ana pencere 1300x750). Bu ölçü
pencerenin **iç alanı**: `FormOlcusu.Uygula` değeri `ClientSize`'a yazar,
dış boyut kenarlık ve başlık çubuğu kadar daha büyüktür. Önceden
`form.Size`'a yazılıyordu ve yerleşim sandığından 16x39 piksel az yer
buluyordu; sekiz formda on sekiz kontrol kesiliyordu.

Ekran ya da Windows ölçeği bu ölçüyü barındıramıyorsa pencere çalışma
alanına kırpılır,
yeniden boyutlandırılabilir hale gelir ve içerik kaydırmayla erişilebilir
kalır (`Helpers/FormOlcusu.cs`). Haftalık görünümde başlık şeridi sağa
yaslı durur, gün kolonları pencere genişliğinden hesaplanır.

Uygulama `app.manifest` ile **sistem DPI farkındalığı** bildirir
(`dpiAware` = `true`): %100 üstü ölçeklerde yazılar net çizilir ve
ekranın tamamı kullanılır. Bilerek `PerMonitorV2` değil — `Olcek`
katsayıyı süreç başında bir kez okuduğu için, çalışırken başka ölçekli
bir monitöre taşındığında yerleşimin yeniden hesaplanması gerekirdi.
Sistem farkındalığında Windows o durumda eskisi gibi gerip
bulanıklaştırır — bozulmaz. Gerekçenin tamamı `yApp/app.manifest`
içinde yazılı.

## Kaynak düzeni

```
yApp/
  Program.cs       açılış, veritabanı hazırlığı, yakalanmamış hata ağı
  MainForm.cs      haftalık görünüm
  Forms/           diğer pencereler
  Services/        veritabanı işlemleri (görev, aylık plan, hedef, kütüphane)
  Database/        bağlantı, şema, taşımalar ve hata çevirisi
  Models/          veri sınıfları
  Helpers/         tema, tipografi, takvim ızgarası, yuvarlak buton,
                   pencere ölçüsü, arama eşleştirmesi, yollar, simge,
                   gömülü dosyalar
```

Formlar arayüzü Designer ile değil kodla kurar; `*.Designer.cs` dosyaları
yalnızca iskelet içerir.

## Lisans

MIT — tam metni [LICENSE](LICENSE) dosyasında. Özetçe: kullanabilir,
değiştirebilir ve dağıtabilirsin; tek şart telif notunu korumak.
