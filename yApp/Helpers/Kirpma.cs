using System.Collections.Generic;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Kutusuna sığmayan metni görünür biçimde kırpmak ve tamamını
    // ipucunda okutmak için. Yerleşim mutlak piksel olduğundan kutular
    // sabit; uzun başlık kaçınılmaz olarak taşıyor. Sessizce kesilmesi
    // en kötüsü: kullanıcı devamı olduğunu bile göremiyor.
    internal static class Kirpma
    {
        // Etiketi "…" ile kırpar; metin gerçekten taşıyorsa tamamını
        // ipucuna bağlar. Sığan metne ipucu bağlanmaz — imleç beklerken
        // gereksiz kutu açılmasın.
        public static void Isaretle(ToolTip ipucu, Label etiket, string tamMetin)
        {
            etiket.AutoEllipsis = true;

            if (TextRenderer.MeasureText(tamMetin, etiket.Font).Width
                    > etiket.Width)
                ipucu.SetToolTip(etiket, tamMetin);
        }

        // AutoSize etiketler için. Onlarda kutu metne göre oluştuğu için
        // kırpılacak bir kutu yok: etiket kesilmez, BÜYÜR. Hata türü de
        // farklı — komşusunun üstüne biner ya da panelin dışına taşar.
        //
        // Çözüm kutuyu sabitlemek değil, metnin kendisini kısaltmak.
        // Böylece etiketin kutusu daralmış metne yapışık kalıyor; bu
        // önemli, çünkü bu etiketlerden biri (aylık plan adı) tıklanabilir
        // ve sabit geniş bir kutu boş alana tıklayınca da menüyü açardı.
        //
        // enFazlaGenislik 0 ya da negatifse ölçü henüz bilinmiyor
        // demektir (pencere daha yerleşmemiş); metin olduğu gibi kalır.
        public static void MetniSigdir(ToolTip ipucu, Label etiket,
            string tamMetin, int enFazlaGenislik)
        {
            etiket.Text = tamMetin;
            ipucu.SetToolTip(etiket, null);

            if (string.IsNullOrEmpty(tamMetin) || enFazlaGenislik <= 0) return;

            if (TextRenderer.MeasureText(tamMetin, etiket.Font).Width
                    <= enFazlaGenislik)
                return;

            string kisa = tamMetin;

            while (kisa.Length > 1
                   && TextRenderer.MeasureText(kisa + "…", etiket.Font).Width
                          > enFazlaGenislik)
                kisa = kisa.Substring(0, kisa.Length - 1);

            etiket.Text = kisa + "…";
            ipucu.SetToolTip(etiket, tamMetin);
        }

        // Kabın çocuklarını atarak temizler ve onlara bağlı ipucu
        // kayıtlarını bırakır.
        //
        // Controls.Clear() tek başına yetmiyor: kontrolleri listeden
        // çıkarır ama atmaz. Kayıt duran bir ToolTip kontrole güçlü
        // referans tuttuğu için o kontroller toplanamıyor ve pencere
        // tanıtıcıları birikiyor. Ölçüldü (2026-11-30): MainForm'da her
        // çizimde 6 kayıt eklenip hiç düşmüyordu (6, 66, 366, 966) ve bin
        // civarında uygulama "pencere işleyicisi oluşturulamadı" ile
        // çöküyordu. Temizlikten sonra kayıt 6'da, USER tanıtıcıları
        // 1060 çizim boyunca ~104'te sabit kalıyor.
        //
        // ToolTip.RemoveAll() yerine kayıtlar tek tek bırakılıyor:
        // RemoveAll aynı ipucuna bağlı, bu kapta olmayan ve yeniden
        // kurulmayan etiketlerin (örneğin profil adının) kaydını da
        // silerdi.
        public static void Temizle(ToolTip ipucu, Control kap)
        {
            foreach (Control ctrl in Bosalt(kap))
            {
                IpucunuBirak(ipucu, ctrl);
                ctrl.Dispose();
            }
        }

        // İpucu bağlanmayan kaplar için. Aynı karar geçerli:
        // Controls.Clear() kontrolü listeden çıkarır ama ATMAZ,
        // yani pencere tanıtıcısı kontrol toplanana kadar duruyor.
        // Çizim toplayıcıdan hızlıysa süreç 10.000'lik USER
        // tanıtıcı kotasını aşıyor. Ölçüldü (2026-12-02):
        // CalendarPanel.Build() çizim başına ~69 tanıtıcı
        // bırakıyordu (0:120, 30:2191, 60:4261, 120:8401) ve
        // 150. çizimde "pencere işleyicisi oluşturulamadı" ile
        // çöküyordu.
        public static void Temizle(Control kap)
        {
            foreach (Control ctrl in Bosalt(kap)) ctrl.Dispose();
        }

        // Kabı boşaltıp çıkarılan kontrolleri döndürür. Liste
        // önce kopyalanıyor: Controls üzerinde gezerken onu
        // değiştirmek koleksiyonu bozar.
        private static List<Control> Bosalt(Control kap)
        {
            List<Control> eskiler = new List<Control>();
            foreach (Control ctrl in kap.Controls) eskiler.Add(ctrl);

            kap.Controls.Clear();
            return eskiler;
        }

        // İpucu kaydı, kontrol atıldığında kendiliğinden düşmüyor.
        // Kayıtlar yuvalanmış etiketlerde olduğu için ağaç geziliyor.
        private static void IpucunuBirak(ToolTip ipucu, Control ctrl)
        {
            ipucu.SetToolTip(ctrl, null);

            foreach (Control cocuk in ctrl.Controls)
                IpucunuBirak(ipucu, cocuk);
        }
    }
}
