# Gezegen Postacıları teslim ve çalıştırma yönergesi

**Öğrenci:** Burak Alp Aydoğmuş  
**Öğrenci numarası:** 26001119  
**Çalışma:** Tek kişilik proje  
**Paket tarihi:** 19 Kasım 2026

## Paket içeriği

- `GezegenPostacilari/`: Visual Studio çözümü, C# kaynakları, örnek girişler ve doğrulama projesi.
- `Belgeler/26001119_GezegenPostacilari_Rapor.pdf`: Özet, giriş, yöntem, UML özeti, tasarım gerekçeleri, özgün kurallar, deneysel sonuçlar, sonuç ve kaynakça içeren dört sayfalık rapor.
- `Belgeler/GezegenPostacilari_UML.pdf`: Temel ilişkiler ve alt sınıfları gösteren iki sayfalık ayrıntılı UML belgesi.
- `Belgeler/GezegenPostacilari_UML.puml`: Düzenlenebilir UML kaynağı.
- `Belgeler/Rapor_Duzenlenebilir_Metin.md`: Rapor metninin düzenlenebilir kopyası. PDF sayfa düzenini içermez.
- `Dogrulama/`: Paketteki kaynakların temiz Release derleme ve test kayıtları.

Paket `.git`, `.vs`, `bin` ve `obj` klasörlerini içermez. Kaynakların temel aldığı son commit `70c6919bff8b39aa500d561dd7340aa2744b42e8` değeridir. Birleşik teslim kurallarındaki kod düzeltmeleri, testler ve belgeler bu commit sonrasındaki yerel güncellemelerdir.

## Çalıştırma

Arayüzde sağ taraftaki pusula N/Kuzey, W/Batı, E/Doğu ve S/Güney yönlerini gösterir. Harita, pencere büyütülüp küçültüldüğünde kare hücre oranını koruyarak otomatik ölçeklenir ve ortalanır. Ekrana sığmayacak kadar büyük haritalar kaydırılabilir.

Grafik arayüz için Visual Studio'da **GezegenPostacilari.Arayuz** projesini başlangıç projesi yapıp F5'e basın. Alternatif olarak kaynak klasöründe:

```powershell
dotnet run --project WinForms/GezegenPostacilari.Arayuz.csproj
```

Windows Forms penceresinde harita/komut dosyalarını seçip Yükle'ye basın. Sonraki komut, Otomatik çalıştır, Duraklat ve Baştan başlat düğmelerini kullanabilirsiniz. Standart örnek ve Hibrit örnek hazırdır. Harita kaydırılabilir; robot durumları ve sonuç metni alt sekmelerdedir. Derleme .NET 8 SDK, arayüzün çalışması Windows ve .NET 8 Desktop Runtime gerektirir.

Geliştirme ve derleme için .NET 8 SDK gerekir. ZIP dosyasını çıkardıktan sonra terminali içindeki `GezegenPostacilari` klasöründe açın. Visual Studio kullanıyorsanız `GezegenPostacilari.sln` dosyasını açabilirsiniz.

```powershell
dotnet build GezegenPostacilari.sln -c Release
dotnet run --project GezegenPostacilari.csproj -c Release --no-build -- --goster
```

Kendi dosyalarınızla:

```powershell
dotnet run --project GezegenPostacilari.csproj -c Release --no-build -- "harita.txt" "komutlar.txt" --goster
```

Özgün hibrit ve bataklık örneği:

```powershell
dotnet run --project GezegenPostacilari.csproj -c Release --no-build -- "TestData/harita_gun7.txt" "TestData/komutlar_gun7.txt" --goster
```

Beklenen toplam: `TESLIM 5`, `KALAN_ENERJI 46`.

Doğrulama projesi:

```powershell
dotnet run --project Tests/GezegenPostacilari.Dogrulama.csproj -c Release --no-build
```

Beklenen son satır: `SONUC: 188 başarılı, 0 başarısız.` Çıkış kodu 0 olmalıdır.

Resmî sonuçları ayrı dosyaya almak için `--goster` olmadan çalıştırabilir veya standart çıktıyı yönlendirebilirsiniz. Görünüm ve hata mesajları standart hata kanalına, robot sonuçları standart çıktı kanalına yazılır. `--goster` son argüman olmalıdır.

## Teslim öncesindeki dış kontroller

1. Raporun ad, soyad ve öğrenci numarasını kontrol edin.
2. Rapor dört sayfa ve çift sütunlu IEEE düzeninde hazırlanmıştır. Şartnamede anılan önceki yıllara ait ders şablonu paylaşılmadığı için o şablonla birebir biçim eşleşmesi doğrulanmamıştır. Zorunlu şablon farklıysa teslimden önce uyarlanmalıdır.
3. Öğretim elemanının paylaşılan forum yanıtları uygulanmıştır: kayadan doğrudan rampaya sıçrama 3, buzdan rampaya kayma 2 enerjidir. Her ikisi tek ileri adımında tamamlanır. Toplam enerji yetmezse hareket ve enerji tüketimi olmaz, robot ENERJISIZ olur.
4. Sunumda verilecek özel tohumlu haritalarla resmî karşılaştırma henüz yapılamaz. 188 test, bütün olası girdilerin doğruluğunun kanıtı değildir.
5. E-destekteki ilgili ödevin dosya türü, boyut sınırı ve yükleme alanını kontrol edin. Ders tek ZIP istiyorsa hazırlanan arşivi; ayrı rapor istiyorsa ayrıca dört sayfalık raporu yükleyin. Bu dosyaların hazırlanması e-destek tesliminin yapıldığı anlamına gelmez.

## Sunum için kısa hazırlık

- `Robot` durum değişikliklerini ve enerji yetersizliğinde neden hareket edilmediğini açıklayın.
- `IleriKomutu` ile `Zemin.EtkilesimiUygula` arasındaki sorumluluk ayrımını gösterin.
- `HibritGovde` ve `Bataklik` içindeki `ModuleInitializer` kaydını gösterin.
- `KonsolGorunumu`nun sonuçları değiştirmeden durumu nasıl gösterdiğini açıklayın.
- Özgün örneği çalıştırıp sıçrama, kayma ve bataklık maliyetlerini takip edin.
- Yeni bir gövde veya zemin istendiğinde hangi alt sınıfın ekleneceğini ve hangi mevcut sınıfların değişmeyeceğini açıklayın.
