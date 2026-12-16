# Ek Ders Hakediş Sistemi

Türkçe kurulum EXE dosyası programı kullanıcı uygulama klasörüne kurar; masaüstü ve Başlat menüsünde özgün simgeli kısayollar oluşturur.
Tüm EXE kopyaları aynı `Masaüstü/Ek Ders Hakediş Sistemi` klasörünü kullanır:
`Veriler`, `Çıktılar`, `Yedekler`. Programın kaldırılması bu klasörleri silmez.
Kayıtlı hakedişler açılışta gösterilir; okuma sorunları sessizce boş listeye dönüştürülmez.
Açılış/kapanış yedekleri aynı gün değişmeyen içerik için tekrarlanmaz.
TCMB biçimine göre son 16 karakterinde harf içeren TR banka hesapları saklanabilir;
biçim kontrolü banka doğrulaması anlamına gelmez.

## 1.0.21 — Kararlı Sürüm

- Program tam ekran açılır; üst çubukta güncel sürüm kartı gösterilir.
- Öğretmen Listesi filtreleri hizalandı; Çıktı panelinde modül, ay ve yıl tek satırda gösterilir.
- Hakediş Detayı kartları 3×2 düzenine alındı ve yüzde 10 yükseltildi; hesaplama kuralı alt açıklaması kaldırıldı.
- Öğretmen Listesi > Detay panelinde filtrelenen öğretmenlerin adı, soyadı, TC, okulu ve işe giriş/çıkış tarihleri ortalanmış hibrit tablo görünümünde listelenir.
- Öğretmen detayları konum sorulmadan PDF olarak `Masaüstü/Ek Ders Hakediş Sistemi/Çıktılar/Öğretmen Detayları` altında kaydedilir; kayıt klasörü açılır. Kısa tarih/saat adları ve tekrar kayıtlarda numaralı ek kullanılır.
- Kurulum ve taşınabilir paket deneme öğretmeni, hakediş kaydı veya kişisel veri içermez. Mevcut kullanıcı kayıtları güncellemede korunur.
- Doğrulama: 505 Release birim testi geçti; tam ekran açılışı, 24 deneme öğretmeniyle arayüz, çok sayfalı PDF, otomatik klasör açılışı ve tekrar kayıt kontrolleri doğrulandı.

## 1.0.20 sürümü

- Ortaöğretim Ücretli Öğretmen modülü bağımsız hesaplama, dönem kayıtları ve SGK XML profiliyle etkinleştirildi. Altı modül kullanıma hazır.
- Öğretmen düzenleme ve modül düzeltmelerinde kaydedilmemiş ders bilgileri korunur; çakışmalar ve kayıt kaybı kontrolleri güçlendirildi.
- Geçmiş Öğretmen Havuzu, modül/yıl/TC filtreleri ve okul, modül, işe giriş tarihiyle yeniden görevlendirme eklendi.
- Öğretmen Listesi ve Çıktı paneline Tümü seçenekli dönem filtreleri eklendi.
- Mevcut bordro yerine yeni bordro kaydetmeden önce tutarlar ve önceki kayıt zamanı karşılaştırılır.
- Düzenleyen Görevli imza seçeneği, pasif alanların belirginleştirilmesi ve 3×3 kurum bilgileri yerleşimi eklendi.
- Bilgi kartları ortak lacivert/altın tasarıma ve sağda büyük saydam simgelere geçirildi; kurum plakası eklendi.
- Kişisel bordro oluşturulduktan sonra çıktı klasörü açılır.
- Doğrulama: 505 Release birim testi geçti; WPF kartları, imza, kasa, PDF/XML ve Ortaöğretim uçtan uca akışları kontrol edildi.
- Windows kurulum ve taşınabilir paket kişisel kayıt, kasa, kurtarma anahtarı ve örnek veri içermez.

## 1.0.19 sürümü

- İşten ayrılan öğretmen ayrılış ayında listelenir. Sonraki aylarda dönem listesine alınmaz.
- Öğretmen Listesi düzenleme kartındaki Kayıt Modülü seçicisi ilk kayıttaki modülü düzeltir. Öğretmen aynı kimlikle yeni modüle taşınır.
- Tarihli okul ve modül geçişleri görev geçmişi üzerinden yapılır. Kayıtlı bordrolar kendi modüllerinde saklanır.
- SGK XML kaydedildiğinde başarı bildiriminin ardından çıktı klasörü açılır.
- Windows kurulum dosyası ve taşınabilir paket kişisel ve örnek veri içermez.

## 1.0.18 sürümü

- İşe başlama tarihi seçili aydan sonraysa öğretmen dönem tablosunda gösterilmez.
- Boş kurum saatleri ince altın çerçeveli sıfır olarak görünür. Hesaplama sıfır saatle devam eder.
- Görev Yeri ve Gündüz Saat Toplamı sütunları yatay kaydırmada sabit kalır.
- Hakediş Kontrolleri üst çubuktan açılır ve seçilen kaydın ilgili hücresini görünür alana getirir.
- Dönem seçimi kaydırma sırasında görünür kalır. Panel düğmeleri ve kart başlıkları ortak yazım biçimini kullanır.
- Windows kurulum ve taşınabilir paket kişisel ve örnek veri içermez.

## 1.0.17 sürümü

- Koyu lacivert, altın sarısı ve Barut Mavisi teması. Panel içi ana işlemler altın, yardımcı işlemler Barut Mavisi, silme işlemleri bordo.
- Hakediş özetinde eş boyutlu kartlar, standart başlık ve tutar ölçüleri, Detay penceresinde Sol Simge Plakalı ödenek cetveli.
- Veri Girişi kartları eş yükseklikte. Hakediş işlem düğmeleri açılır listelerle hizalı.
- Önceki ve yeni kurum gündüz saatleri ile kurum saat uyarısı sütunları daraltıldı. Başlıklar iki satırda.
- Varsayılan pencere boyutu 1920×1080. Kaydedilmiş pencere tercihleri kullanılır.
- Windows kurulum dosyası ve taşınabilir ZIP kişisel veri içermez.

## 1.0.16 sürümü — Hakediş kartları ve öğretmen bilgileri

- Hakediş özetindeki sekiz kart hibrit tablonun altında yer alır. Her kartın ayrı bir simgesi vardır. SGK Kontrol Tutarı, kişi ve işveren primlerinin toplamını gösterir.
- Ad ve soyad ayrı alanlarda kaydedilir. Birden fazla kelimeden oluşan soyadlar SGK XML çıktısına birlikte aktarılır.
- Tablo işlemleri başlığın sağında aynı satırdadır. Meslek kodu seçicisi ve tarih alanları Gece Mavisi tasarımıyla uyumludur.
- [Güncel verisiz kurulum ve taşınabilir paket](https://github.com/m-calimlier/Ek-Ders-Hakedis-Sistemi/releases/latest)

## 1.0.15 sürümü — Tarih okunabilirliği

- Banka ödeme tarihi ve hibrit tablonun tarih düzenleme alanları ortak Gece Mavisi tarih stilini kullanır. Koyu zemindeki tarih metni açık renkle gösterilir.
- Sağ üstteki küçültme, büyütme/geri yükleme ve kapatma simgeleri beyazdır; düğme zeminleri değiştirilmez.
- Ödeme tarihi zorunluluğu, hesaplamalar ve kayıtlar korunur. Dağıtım kişisel veri içermez.
- [Güncel verisiz kurulum paketi](https://github.com/m-calimlier/Ek-Ders-Hakedis-Sistemi/releases/latest)

## 1.0.14 sürümü — Gece Mavisi

- Ana ekranlar, giriş alanları, tablolar, açılır listeler, takvim ve yardımcı pencereler ortak Gece Mavisi tasarımındadır.
- Programa özel simgelerle Türkçe koyu mavi kurulum ekranı; açık mavi işlem düğmeleri ve altın menü vurguları.
- Hesaplamalar, kayıt biçimi, kurum geçişi mantığı, kasa davranışı ve resmî çıktı düzenleri korunur.
- İşe başlama ayı yeşil işaretlenir; normal ve seçili satırlarda metin kontrastı doğrulanmıştır. Eksik IBAN uyarısı korunur.
- Doğrulama: 315 birim testi, tam WPF/PDF/XML akışları, gerçek tablo hücreleri ve takvim gün/ay/yıl/klavye testleri.
- Dağıtımda yalnız program, kullanım belgesi ve lisans vardır; kişisel kayıtlar, banka bilgileri, kasa, yedek ve çıktılar bulunmaz.
- [Güncel kurulum ve taşınabilir paket](https://github.com/m-calimlier/Ek-Ders-Hakedis-Sistemi/releases/tag/v1.0.14)

## 1.0.13 sürümü

- Boş Halkbank Excel şablonu programa gömülüdür; kullanıcıdan şablon dosyası seçmesi istenmez.
- Banka çıktısı, ödeme tarihi seçildikten sonra bölüm/dönem klasörüne otomatik kaydedilir; başarı bildiriminden sonra klasör açılır.
- Şablonun düzeni ve sabit hücreleri korunur. Firma bilgileri bölümün banka sabitlerinden, personel bilgileri seçilen kayıtlı hakedişten alınır.
- Kişisel kayıtlar, banka sabitleri, kasa ve kurtarma anahtarları dağıtılmaz. Gömülü şablon boş ve kişisel verilerden temizlenmiştir.
- Doğrulama: 315 birim testi ve şablon dosyası bulunmayan temiz kurulumda banka çıktı akışı.
- [Güncel kurulum ve taşınabilir paket](https://github.com/m-calimlier/Ek-Ders-Hakedis-Sistemi/releases/tag/v1.0.13)

## 1.0.12 sürümü

- Bordroda mali başlıklar düşeydir; uzun başlıklar uygun genişlikte iki satıra bölünür. Sütun adları ve sırası düzenlendi, gereksiz sabit/birim ücret sütunları kaldırıldı.
- Kalan gelir ve damga vergisi istisnalarının kişi değerleri gösterilir; toplam hücreleri boş bırakılır. Damga istisna kalanı sıfırın altına düşmez. GV istisnası ve brüt asgari ücret bütün modüllerde ortak düzenlenir.
- PDF başarı bildirimi kapatılınca oluşturulan klasör açılır. Detay penceresinde talep edilecek ödenekler kartı bulunur.
- Hibrit tabloda işe başlama ayı seçili ayla eşleşen satır açık yeşildir; yıl ve saat girişi koşul değildir. Ay değişince renk yeniden değerlendirilir; bu işaret bordroya taşınmaz.
- IBAN Kontrol sütunu kaldırıldı; doğrulama sürer. Kurum geçişindeki iki gündüz saati uygun modüller arasında önizlemeye birlikte yansır; ödeme modülü ve kayıt sürümü korunur.
- Doğrulama: 314 birim testi, tüm WPF akışları ve PDF/XML kontrolleri geçti.
- Dağıtım yalnız program, kullanım belgesi ve lisansı içerir. Öğretmenler, hakedişler, banka sabitleri/şablonları, kişisel kasa ve kurtarma anahtarları dağıtılmaz.
- [Güncel kurulum ve taşınabilir paket](https://github.com/m-calimlier/Ek-Ders-Hakedis-Sistemi/releases/tag/v1.0.12)

## 1.0.10 sürümü

- Tek satırlı bordro: kullanılmayan DYK/icra/gündüz saat sütunları gizlenir. GV matrahı ve pozitif kalan istisna ayrı sütunlardır; kayıtlı mali sonuçlar korunur.
- İşe başlama ve ayrılış tarihleri yan yana; hakediş Detay penceresinde özetler ve salt okunur liste korunarak gereksiz iki kart kaldırıldı.
- Kasa başka uygulamaya geçince kilitlenmez; gösterilen şifre maskelenir. Beş dakika hareketsizlik ve Windows kilidi koruması sürer.
- Kurtarma kodu onaya kadar görünür. Açık kasada onayla yeni kurtarma kodu üretilebilir; işyeri bilgileri ve ana parola korunur.
- Doğrulama: 300 Release birim testi ve tam WPF/PDF/XML/kasa testleri geçti.
- Kaynak ve dağıtım kişisel veri, kasa, kurtarma kodu veya çıktı içermez. Yerel güncelleme öncesi veri/kasa ve EXE yedeği alınır.

## 1.0.6 birleşik sürüm

- İki bilgisayarda geliştirilen özellikler bir aradadır: şifre kasası, bordro ayrıntıları, modül filtreleme, güvenli aylık giriş ve okul geçişi saatleri.
- Şifre Kasası iki sabit işyeri grubunu içerir; ana parola en az 10 karakter, bir harf, bir rakam ve bir sembol içermelidir. Şifreli taşıma, kurtarma ve otomatik kilitleme desteklenir.
- `Kasa` klasörü yalnız kullanıcı kendi kasasını oluşturduğunda açılır. Kişisel kasa ve kurtarma anahtarı kaynak koduna veya dağıtım paketine dahil edilmez. Kasa, normal veri yedeğinden ayrı dışa aktarılmalıdır.
- [Kasa kullanımı ve güvenlik sınırları](docs/SIFRE_KASASI.md)
- Doğrulama: 281 Release birim testi ve birleşik WPF akışları (kasa, kurum saatleri, modül filtresi, Detay, PDF/XML) geçti.

## 1.0.5 güncellemesi

- Çıktılar modüle göre filtrelenir; Detay düğmesi kayıtlı hakedişin özet kartlarını ve salt okunur bordro listesini açar.
- Aylık ders kartı modül ve öğretmen seçilmeden boş açılır. Öğretmen Listesi → Veri Girişine Al, açık seçimi karta taşır.
- IBAN olmadan öğretmen kaydedilebilir. Hakediş oluşturulurken eksik IBAN açıklayıcı bildirimle engellenir; öğretmen listesinde eksikler kırmızı gösterilir.
- Sayısal girişlerde sıfıra tıklanınca alan temizlenir; değer yazılmadan çıkılırsa sıfır geri gelir.
- Mevcut kayıtlar ve dondurulmuş hakedişler korunur; güncelleme yalnız uygulama dosyasına yapılır. Veri ve program yedeği alınmalıdır.
- Doğrulama: 265 birim testi ve tüm WPF arayüz akışları (PDF, SGK XML, kayıt, modül filtresi, Detay/Kapat) geçti.

C# / WPF Windows masaüstü projesi; OEHS düğme, kart ve panel şablonlarını kullanır. Öğretmen kaydı yalnız Veri Girişi'nde yapılır. Aylık ders girişi, dönem sabitleri ve canlı hibrit hakediş tablosu JSON'a kaydedilir. Aylık kayıtlar ve hakedişler modül/yıl/ay kapsamında ayrılır; sabitler ortaktır. SQL, son kullanıcıda Excel veya ayrıca .NET kurulumu gerektirmez. Kaynak Excel başlıkları aynen korunur. 7.190 meslek kodu aramalı açılır listeden seçilir. Eksik Gün Sayısı SGK yan bilgisidir; parasal hakedişi etkilemez. Kayıtlı hakedişten üç PDF, doğrudan yazdırma ve özgün XSD ile doğrulanan SGK XML çıktısı alınır.

Her öğretmenin tek kişi kartı vardır; aynı TC ile ikinci kişi açılmaz. İsteğe bağlı okul/modül değişikliği alanında okul, tarih ve hedef modül kaydedilir. Geçiş tarihi yeni okulda başlama tarihidir. Geçiş ayında iki kurumun gündüz saatleri ayrı girilir, toplam seçilen tek ödeme modülünde hesaplanır; boş taraf sıfır kabul edilip hibrit tabloda uyarılır. Sonraki aylarda tek alan kullanılır; yeni geçiş tanımlanan ayda iki alan yeniden açılır. Kişi iki modül bordrosuna bölünmez. Görev geçmişi normal SGK işe giriş/çıkış tarihlerini veya kayıtlı bordroları değiştirmez. Eski modülsüz veriler ilk sürümün Temel Eğitim Ücretli Öğretmen kapsamına göre, orijinali yedeklenerek yeni biçime geçirilir.

## Kullanıcının belirlediği kapsam

- Windows için kendi .NET çalışma ortamını içeren EXE/ZIP yayınlanır. Yayın betiği taşınabilir paket, `scripts/Build-Installer.ps1` ise Türkçe kurulum sihirbazı üretir.
- SQL/SQLite ve veri tabanı sunucusu kullanılmaz.
- Temel Eğitim Ücretli Öğretmen, Din Öğretimi Ücretli Öğretmen, Mesleki Eğitim Merkezi Ücretli Öğretmen, Halk Eğitim Merkezi Usta Öğretici ve Halk Eğitim Merkezi Emekli Usta Öğretici ayrı hesaplama çekirdekleriyle kullanılabilir. Diğer eğitim modülleri daha sonra kendi kurallarıyla eklenir.
- OEHS projesinin `feature/official-payment-document-templates` dalındaki renk ve kart düzeni referans alınır.
- Bordro, Banka Listesi ve Personel Bildirimi çıktı akışındadır. Bordro tek yatay A4'e okunaklı sığmıyorsa açık hata verilir; satırlar düşürülmez.
- Kişisel bordro talep üzerine; diğer bilgi amaçlı Excel çıktıları isteğe bağlıdır.
- Halkbank yükleme dosyası ayrı bir aktarım çıktısıdır, yazdırılacak belge değildir.

## Belgeler

- [Güncel saklama, taşınabilirlik ve çıktı tasarımı](docs/TASARIM_KARARLARI.md)
- [Excel incelemesi ve güncellenmiş yol haritası](docs/INCELEME_VE_YOL_HARITASI.md)
- [Ayrı hesaplama çekirdekleri ve geliştirme komutları](docs/MODUL_MIMARISI.md)
- [İlk sürüm kullanım notu](docs/KULLANIM.txt)
- [Taşınabilir EXE/ZIP hazırlama ve GitHub Releases](docs/TASINABILIR_YAYIN.md)
- [Arayüz referansı ve yeni kayıt akışı](docs/ARAYUZ_REFERANSI.md)
- [Modüle ait öğretmen kayıtları ve veri geçişi](docs/MODUL_OGRETMEN_KAYITLARI.md)

Gerçek personel Excel'leri, kullanıcı verileri, yedekler ve ödeme dosyaları bu depoya dahil edilmez.


[Excel denetimi, 50 senaryo karşılaştırması ve yeni ekran akışı](docs/EXCEL_DENETIMI.md).

[Yeni çekirdekler öncesi uygulama denetimi](docs/CEKIRDEK_ONCESI_DENETIM_2026-10-24.md).

[Din Öğretimi Ücretli Öğretmen çekirdeği, Excel formülleri ve kaynakta tespit edilen sapmalar](docs/DIN_OGRETIMI.md).

[Halk Eğitim Merkezi Usta Öğretici çekirdeği ve Excel doğrulaması](docs/HALK_EGITIMI.md).

[Emekli Usta Öğretici çekirdeği, ayrı dönem sabitleri ve SGK belge 02](docs/EMEKLI_HALK_EGITIMI.md).

[Mesleki Eğitim Merkezi Ücretli Öğretmen çekirdeği ve eski/güncel sabit ayrımı](docs/MESLEKI_EGITIMI.md).

Kişisel Bordro ekranında modül ve ay/yıl seçilerek kayıtlı hakedişten tek öğretmen için A4 PDF alınır; Klasör düğmesi kaydedilen konumu açar. Sol menüde temel işlemler ve Kişisel Bordro/Dönem Sabitleri grupları ayrıdır. Öğretmen Listesi adı, sabitlerin hizaları ve simgelerden ayrı tutar alanları günceldir; sol altta kullanıcı imzası bulunur.

Program adı Ek Ders Hakediş Sistemi'dir; güncel derleme `Ek Ders Hakediş Sistemi.exe` üretir. Diğer İşlemler grubunun sonundaki Ayarlar paneli 1280×720, 1366×768 ve 1920×1080 pencere tercihlerini JSON'da saklar. Pencere kullanılabilir ekran alanına sığdırılır; tercih sonraki açılışta uygulanır. Kilitli dönem sabitleri gri, Güncelle ile açılan alanlar beyazdır. Hibrit başlıklar değiştirilmeden satırlara bölünür; toplam sütun genişliği azaltılmıştır. Yeni PDF/XML çıktılarının kökü Masaüstü/Ek Ders Hakediş Sistemi/Çıktılar'dır; daha önceki çıktı dosyaları taşınmaz.
