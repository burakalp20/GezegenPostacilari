# Gezegen Postacıları Nesne Yönelimli Robot Simülasyonu

Burak Alp Aydoğmuş: 26001119

Kocaeli Üniversitesi Bilgisayar Mühendisliği

Özet: Gezegen Postacıları, ortak bir komut dizisini farklı hareket yetenekleriyle uygulayan robotların paket teslimatını modelleyen bir C# uygulamasıdır. Çalışmada zemin etkileri, enerji tüketimi, çarpışmalar ve teslim durumları ayrı sorumluluklar altında düzenlenmiştir. Gövde ve zemin davranışları soyut sınıflarla tanımlanmış; robotun değişken durumu kontrollü metotlarla korunmuştur. Standart dört gövdeye ek olarak sıçrama ile kaymayı birleştiren hibrit gövde, standart zeminlere ek olarak bataklık geliştirilmiştir. Yeni türler kendi sınıflarından kayıt olur. Uygulama .NET 8 üzerinde çalışır ve komut sonlarını gösteren konsol ve Windows Forms görünümleri içerir. Doğrulama çalışmasında 188 kontrol başarılı olmuş; şartnamedeki üç örneğin teslim sayısı ve kalan enerji değerleri elde edilmiştir. Sonuçlar, sınanan senaryolar için davranış ve dosya işleme tutarlılığını göstermektedir.

Anahtar kelimeler: Nesne yönelimli programlama, robot simülasyonu, polimorfizm, enerji modeli, C#.

I. GİRİŞ

Projenin amacı, gezegen yüzeyindeki kargo robotlarını aynı komutlarla yönetirken farklı gövdelerin farklı zeminlere verdiği tepkileri modellemektir [1]. Bir komutun sonucu yalnızca hedef konuma bağlı değildir. Robotun yeteneği, kalan enerjisi, diğer robotların konumları ve hedef zeminin özel kuralı da sonucu belirler. Bu nedenle hareket ile zemin davranışlarının tek bir sınıfta toplanması, yeni türlerin eklenmesini zorlaştırır.

Uygulamada bu sorumluluklar Robot, RobotGovdesi, Zemin, Komut, Harita ve Simulasyon sınıfları arasında paylaştırılmıştır. Dosya okuyucuları girdileri doğrular; simülasyon yalnızca geçerli girdiler üzerinde başlar. Görünüm katmanı ise hesaplanan durumu gösterir. Böylece haritanın ekrana yazılması hareket kurallarını değiştirmez.

Geliştirmede okunabilir Türkçe sınıf ve metot adları, açık türler ve giriş sınırlarının denetlenmesi tercih edilmiştir. Enerji değerleri adlandırılmış sabitlerde tutulur. Bu yaklaşım disiplinli kodlama ilkelerinden yararlanır; C# uygulaması için resmî bir MISRA uygunluk sertifikasyonu iddiası taşımaz.

II. YÖNTEM VE VERİ AKIŞI

A. Harita ve komutların okunması

Program harita ve komut dosyalarının yollarını komut satırından alır. Yol verilmezse uygulamanın TestData klasöründeki örnekler kullanılır. HaritaOkuyucu; BOYUT, ENERJI ve ROBOT tanımlarını, ardından HARITA bölümünü işler. Robot numarası 1 ile 9 arasındadır. Başlangıç hücresindeki rakam robotun konumunu belirtir; bu hücrenin altında düz zemin bulunur.

Başlıklar, boyutlar, enerji, kayıtlı gövde adları ve zemin sembolleri denetlenir. Hücre satırları kırpılmaz; böylece baştaki veya sondaki fazladan boşluklar yanlışlıkla kabul edilmez. Satır genişliği ve sayısı, yinelenen robotlar, eksik başlangıç konumları ve harita sonrasındaki fazladan veri kontrol edilir. Hatalı bir tanımda satır numarası ve neden bildirilir.

İki boyutlu harita dizisi, hücre satırları doğrulandıktan sonra oluşturulur. Bu sıra, çok büyük boyut bildiren fakat az sayıda hücre içeren hatalı bir dosyanın gereksiz büyük dizi tahsisi başlatmasını önler. Dosyalar standart .NET dosya API’leriyle okunur; uygulamanın giriş işleme kısmında üçüncü taraf dosya okuma kütüphanesi kullanılmaz.

B. Komutların yürütülmesi

KomutOkuyucu, ILERI n, SAG ve SOL satırlarını komut nesnelerine dönüştürür. İleri adım sayısı 1 ile 99 arasındadır. Boş satırlar ve açıklamalar atlanır. Geçersiz bir komut bulunursa simülasyon başlatılmaz. Simulasyon her komutta robotları numaraya göre sıralar; bir robot komutunun bütün adımlarını bitirdikten sonra sıradaki robot aynı komutu uygular.

Başlangıç yönü doğudur. Koordinatlarda x sağa, y aşağıya doğru artar. SAG ve SOL yönü 90 derece değiştirir ve enerji tüketmez. IleriKomutu sıradaki hücreyi hesaplar, sınır ve doluluk kontrolünü yapar, ardından hareketi o hücrenin Zemin nesnesine devreder. Yönü koordinat farkına çeviren seçim, gövde veya zemin türünü seçmek için kullanılmaz.

Duvar, sınır, dolu hücre veya geçilemeyen göl, ilgili robotun mevcut ileri komutunu sonlandırır. Sonraki komutlar yalnızca AKTIF robotlara uygulanır. Bu sıra, aynı hücreye yönelen robotlar için tekrarlanabilir bir sonuç sağlar.

III. SINIF TASARIMI

[UML diyagramı: GezegenPostacilari_UML.pdf]

Şekil 1. Temel sınıfların UML ilişki özeti. Çizgiler ilişkileri, uçlardaki sayılar hedef çokluklarını gösterir. Alt sınıflar metinde ve ek UML belgesinde verilmiştir.

Robot, numarası ve gövdesiyle birlikte konum, yön, enerji ve durum bilgilerini taşır. Konum, Yon, Enerji ve Durum özelliklerinin değiştiricileri dışarıya kapalıdır. HareketEt, EnerjiHarca, SagaDon, SolaDon ve TeslimEt metotları izin verilen değişimleri yönetir. Böylece zeminler enerji değerini doğrudan azaltmaz; Robot üzerinden işlem yapar.

RobotGovdesi soyut sınıfı Ad ile Ucabilir, Sicrayabilir ve Kayabilir yeteneklerini sunar. PaletliGovde, SicrayanGovde, HavaliGovde, KizakliGovde ve HibritGovde bu sınıftan türemiştir. Yetenekler davranış için kullanılır; dosyadaki gövde adı yalnızca tür kaydının bulunmasını ve çıktının yazılmasını sağlar.

Harita, Zemin nesnelerine başvuran iki boyutlu hücre dizisini saklar. Simulasyon bir harita ve robot listesini kullanır. HucreDoluMu teslim edilen robotları hesaba katmaz; enerjisiz robotları ise engel olarak görmeye devam eder. Bu tercih teslim sonrası aynı rampanın başka robotlar tarafından kullanılmasını sağlar.

A. Soyutlama ve polimorfizm

Zemin üst sınıfı EnerjiMaliyeti, GecilebilirMi, EtkilesimiUygula ve VarisSonrasiUygula metotlarını tanımlar. DuzZemin, TozFirtinasi, KraterliKaya, MetanGolu, BuzKabugu, Engel, TeslimRampasi ve Bataklik bu yapıyı özelleştirir. Hareket motoru zemin tür adlarını karşılaştırmaz; çağrılan sanal metot ilgili alt sınıfın davranışını çalıştırır.

Yetenek denetimi, gövde adından bağımsızdır. Örneğin MetanGolu, yalnızca Ucabilir özelliğini değerlendirir. Böylece sonradan eklenen başka bir uçabilen gövde aynı göl kuralını kullanabilir. KaymaYuzeyiMi ve SicramaInisineUygunMu özellikleri de özel hareketlerin zemin adlarına bağlanmasını önler.

Komut soyut sınıfından IleriKomutu, SagKomutu ve SolKomutu türetilmiştir. Simulasyon her nesneye Uygula çağrısı yapar. Yeni bir komut için yeni alt sınıf ve komut okuyucusunda tanıma eklenmesi yeterlidir; simülasyon döngüsünün değiştirilmesi gerekmez. Okuyucudaki metin çözümlemesi ile komutun çalıştırılması ayrı sorumluluklardır.

B. Yeni türlerin eklenmesi

GovdeFabrikasi ad ile gövde, ZeminFabrikasi sembol ile zemin eşleştirmelerini tutar. HibritGovde ve Bataklik kendi sınıflarındaki ModuleInitializer işaretli KayitOl metotlarıyla kaydolur. Yeni bir alt sınıf aynı yöntemi kullanabilir. Bu durumda okuyucunun, hareket motorunun veya mevcut fabrika kaynak listesinin değiştirilmesi gerekmez.

Kaydet işlemleri boş veya dosya biçimiyle çakışan adları ve sembolleri reddeder. Yinelenen kayıt mevcut nesnenin üzerine yazmaz. Kayıtlara erişim kilitle korunur. Gövde ve zemin nesneleri paylaşıldığından bunlarda robota özgü değişken durum tutulmaz; bu durum Robot nesnesine aittir. Eklenecek yeni sınıflar projeyle birlikte derlenir; çalışma anında dış DLL yükleyen bir eklenti sistemi bulunmaz.

C. Tasarımın gerekçesi

Bu ayrım kalıtımı ortak sözleşmelerde, polimorfizmi davranış seçiminde, kapsüllemeyi robot durumunda ve soyutlamayı motorun kullandığı arayüzlerde somutlaştırır. EnerjiMaliyetleri sınıfı sayısal değerleri tek yerde toplar. KonsolGorunumu kayıtlı zeminleri listelediği için yeni bir zemin eklenince açıklama listesi de kendiliğinden genişler.

IV. ZEMİN VE ENERJİ KURALLARI

TABLO I. Standart hareket maliyetleri [1]

Zemin | P | S | H | K
Düz | 1 | 1 | 1 | 1
Toz | 2 | 2 | 1* | 2
Kaya | 3 | 2* | 1 | 3
Metan | - | - | 1 | -
Buz | 2 | 2 | 1 | 1*
Teslim | 1 | 1 | 1 | 1
Duvar | - | - | - | -

P: Paletli, S: Sıçrayan, H: Havalı, K: Kızaklı. “-” geçiş yoktur. Yıldızlı hücreler aşağıdaki özel davranışları içerir. Teslim satırı normal giriş içindir.

Tozda savrulma: Havalı robot 1 enerji harcar, bulunduğu hücrede kalır ve mevcut ileri komutunun kalanını iptal eder. Diğer gövdeler 2 enerjiyle hedef hücreye girer. Savrulma hareket olarak konumu değiştirmese de bir enerji işlemidir.

Kaya üzerinden sıçrama: Sıçrayabilen gövde kayayı aşarak onun bir hücre ötesine 2 enerjiyle iner. Bu, ileri komutunun tek adımıdır. İniş hücresi sınır dışında, dolu, duvar, kaya veya metan gölü ise sıçrama yapılmaz ve enerji harcanmaz. Özgün bataklık da inişe uygun değildir.

Buzda kayma: Kayabilen gövde kesintisiz buz hücrelerinde, arada dolu hücreye girmeden, son uygun buz hücresine kadar 1 enerjiyle ilerler. Kayma tek komut adımı sayılır. Buz dizisinin hemen ardından boş bir teslim rampası gelirse aynı adımda rampaya ulaşılır; toplam maliyet kayma ve teslim için 2 enerjidir. Diğer buz dışı hücrelere aynı kaymayla geçilmez.

Metan ve teslim: Metan gölüne yalnızca uçabilen gövde girer. Normal rampaya giriş 1 enerji gerektirir ve robotu TESLIM durumuna geçirir. Teslim edilen robot başka robotların geçişini engellemez; son konumu ve enerjisi sonuç çıktısında tutulur.

A. Enerji yetersizliği ve işlem sırası

Robot.EnerjiHarca önce robotun etkinliğini ve işlem maliyetini denetler. Enerji maliyetten azsa konum ve enerji değişmez, durum ENERJISIZ olur. Enerji yeterliyse maliyet düşülür; HareketEt ancak bu işlem başarılı olduktan sonra konumu günceller. Böylece yarım kalan bir hareketle enerjinin azaltılması önlenir.

Enerjinin tam olarak sıfıra inmesi, tek başına anında ENERJISIZ durumu oluşturmaz. Bir sonraki geçerli enerji gerektiren hareket karşılanamadığında durum değişir. Sınır veya doluluk nedeniyle zaten engellenmiş bir adımda enerji düşülmez. Bu ayrım sınır durum testlerinde ayrı ayrı ele alınmıştır.

B. Özgün hibrit gövde ve bataklık

HIBRIT, sıçrama ve kayma yeteneklerini birleştirir; uçma yeteneği yoktur. Kayayı 2 enerjiyle aşar ve buzda 1 enerjiyle kayar. Düz zeminde 1, tozda 2 enerji harcar. Metan gölüne giremez. Hibrit kayadan buza indiğinde sıçrama tamamlanır; aynı adım içinde kendiliğinden ikinci bir kayma başlamaz. Bir sonraki adımda önündeki buz hücresine girerse kayma uygulanır.

B sembollü Bataklik, uçabilen gövde için 1, diğer gövdeler için 3 enerji maliyetine sahiptir. Bataklık sıçrama inişine uygun değildir. Buz dizisinin ardından bataklık gelirse kayma son buz hücresinde biter. Normal bir sonraki adımda bataklığa girilebilir. Bu kurallar özgün tasarımın parçasıdır ve standart zeminlerin davranışlarını değiştirmez.

C. Birleşik teslim kuralları

Abdurrahman Gün’ün 9 Kasım 2026 tarihli forum açıklamasına göre kayadan doğrudan H rampasına sıçrama maliyeti 2 + 1 = 3 enerjidir. 15 Kasım tarihli açıklaması ise kaymanın teslim rampasında bitebileceğini ve kayma ile teslim maliyetlerinin toplanacağını belirtir. Buna göre buz üzerinden rampaya kayma tek ileri adımında 1 + 1 = 2 enerjiyle tamamlanır. Her iki kural hibrit gövdenin ilgili yeteneği için de geçerlidir.

Zemin üst sınıfındaki OzelHareketEkMaliyeti, rampanın ek teslim bedelini sağlar; KaymaBitisYuzeyiMi ise kaymanın bu hücrede tamamlanabileceğini belirtir. Hareket motoru tür adı karşılaştırmaz. Toplam maliyet hareketten önce denetlenir. Enerji yetmezse konum ve enerji korunur, robot ENERJISIZ olur. Başarılı hareketin ardından VarisSonrasiUygula teslimi gerçekleştirir. Eklenen 40 test enerji eşiklerini, dört yönü, hibrit gövdeyi ve dolu rampaları sınar.

V. DENEYSEL SONUÇLAR

Doğrulama, Tests projesindeki bağımsız C# konsol çalıştırıcısıyla yapılmıştır. Her kontrol başarı veya hata mesajı üretir; bir başarısızlık diğer kontrolleri durdurmaz. Beklenen maliyetler uygulamadaki sabitler okunarak üretilmez, test tablosunda bağımsız sayısal beklentiler olarak tanımlanır. Böylece yanlış bir sabitin hem uygulamayı hem beklentiyi aynı yönde değiştirmesi önlenir.

TABLO II. Doğrulama kapsamı ve sonuçları

Kontrol grubu | Sayı
5 gövde × 8 zemin | 40
Dört yönde hareketler | 16
Enerji, çarpışma ve özel kurallar | 74
Harita ve komut dosyaları | 28
Referanslar ve özgün harita | 4
Görünüm ve komut bildirimi | 2
Tür kaydı ve genişletme | 20
Ana uygulama ayrı süreç testleri | 4
Toplam başarılı / başarısız | 188 / 0

Üç standart senaryo şartnamedeki harita üzerinde çalıştırılmıştır. ILERI 11 sonucunda 2 teslim ve 43 toplam enerji; ILERI 6, SAG, ILERI 2, SOL, ILERI 11 sonucunda 3 teslim ve 33 enerji; SOL, ILERI 1, SAG, ILERI 11 sonucunda 4 teslim ve 26 enerji elde edilmiştir. Kontroller yalnızca toplamları değil, robotların konum, yön, enerji ve durumlarını da sınar.

Özgün örnekte her robotun önünde kaya, buz, bataklık ve teslim rampası bulunur. ILERI 8 sonunda beş robot da teslim eder. HIBRIT, SICRAYAN, KIZAKLI, HAVALI ve PALETLI sırasıyla 11, 8, 9, 12 ve 6 enerjiyle bitirir; toplam kalan enerji 46 olur. Bu örnek hem yetenek birleşimini hem yeni zeminin farklı gövdelere uygulanmasını gösterir.

Kaynaklar eski bin ve obj klasörleri olmadan ayrı bir klasörde Release olarak derlenmiş; 0 hata ve 0 uyarı alınmıştır. 188 kontrol bu temiz kopyada da geçmiştir. Son kaynak üzerinde 19 Kasım 2026 tarihinde yinelenen doğrulama yine 188 başarılı, 0 başarısız sonuç vermiştir.

A. Grafik arayüz ve hata senaryoları

Windows Forms projesindeki AnaForm dosya seçimini, yüklemeyi, tek komut ilerlemesini ve zamanlayıcıyla otomatik çalışmayı yönetir. HaritaPaneli renkli hücreleri, robot numaralarını ve yön oklarını çizer. Robot durumları tablo halinde, sonuç satırları ayrı sekmede gösterilir. Duraklat ve Baştan başlat düğmeleri sunumda kontrollü ilerlemeyi sağlar. Arayüz mevcut Simulasyon sınıfını kullanır; hareket kuralları tekrarlanmaz.

Testler görünümün simülasyon durumunu değiştirmediğini ve bildirimin robot başına değil komut sonunda yapıldığını kontrol eder. Ayrı süreçteki kontroller gerçek ana programı başlatır; resmî çıktı satırlarını, özgün tür kayıtlarını ve hatalı girişte simülasyonun başlamamasını sınar. Başarılı çalışmada çıkış kodu 0, yakalanan giriş hatasında 1 olur.

Dosya kontrolleri bilinmeyen türleri, yanlış satır boyunu, eksik robot konumunu, geçersiz komut sayısını ve çakışan kayıtları kapsar. İçerikle uyuşmayan aşırı büyük boyut tanımları da düzenli hata mesajıyla reddedilir. Bu kontroller bütün olası girdi ve kaynak tüketimi durumlarının kanıtı değildir.

VI. SONUÇ

Çalışma, farklı robotların aynı komut dizisini zemin ve yetenek kurallarına göre uygulamasını sağlayan genişletilebilir bir yapı ortaya koymuştur. Robot durumunun kapsüllenmesi, zemin etkileşimlerinin polimorfik metotlarda tutulması ve komut nesneleri, sorumlulukların ayrı incelenmesini sağlamıştır. Hibrit ve bataklık türleri, mevcut hareket motorunu değiştirmeden yeni davranışların eklenebildiğini göstermektedir.

188 kontrolün geçmesi ve üç standart örneğin eşleşmesi mevcut uygulamayı desteklemektedir. Bununla birlikte sunumda verilecek kişisel tohumlu haritalar henüz doğrulanmış değildir. Birleşik teslim maliyetleri öğretim elemanının paylaşılan forum açıklamalarıyla uyumludur. Windows Forms arayüzü komutlar arasında duraklatılabilir. Konsolun --goster seçeneği de korunmuştur. Grafik arayüzde standart örnek 3 teslim/33 enerji, hibrit örnek 5 teslim/46 enerjiyle doğrulanmıştır.

KAYNAKÇA

[1] Kocaeli Üniversitesi Bilgisayar Mühendisliği, “Programlama I Proje 2: Gezegen Postacıları,” güncel proje şartnamesi, 2026, ss. 1-5.
