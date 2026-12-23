# GymTakip

Spor salonları için üye, üyelik ve ödeme takip programı.
YMH219 Nesne Tabanlı Programlama dersi dönem projesi.

## Özellikler

- Üye ekleme, güncelleme, silme ve listeleme
- Üyelik başlatma: üye ve paket seçilir, bitiş tarihi otomatik hesaplanır
- Ödeme alma (nakit, havale, kart) ve kalan borç takibi
- Üye ve üyelik listelerini önizleme, PDF ve Excel olarak kaydetme
- Yapay zekâ ile kişiye özel antrenman önerisi
- Hatalı girişlerde uyarı mesajları

## Kullanılan Teknolojiler

| Teknoloji | Ne için kullanıldı |
|---|---|
| C#, .NET 10, WinForms | Masaüstü uygulaması |
| DevExpress WinForms 26.1 | Tablo, menü, form bileşenleri, PDF ve Excel çıktısı |
| Entity Framework Core 10, SQLite | Veritabanı |
| Google Gemini | Antrenman önerisi |
| Inno Setup 7 | Kurulum dosyası |

## Katmanlar

| Proje | Görevi |
|---|---|
| GymTakip.Entities | Uye, Paket, Uyelik, Odeme gibi sınıflar |
| GymTakip.DataAccess | Veritabanı bağlantısı (GymContext) |
| GymTakip.Business | Kurallar, hesaplamalar ve yapay zekâ bağlantısı |
| GymTakip.UI | Formlar |

## Nesne Tabanlı Programlama

- **Soyut sınıf ve kalıtım:** `Uye` ve `Antrenor`, soyut `Kisi` sınıfından türer.
- **Interface ve çok biçimlilik:** `GeminiOnerici` ve `YedekOnerici`, `IAntrenmanOnerici` arayüzünü uygular.
- **Kapsülleme:** Bilgi kontrolü `UyeService` içindeki private `Dogrula` metodundadır.
- **Generic yapılar:** `List<Odeme>`, `DbSet<Uye>`
- **Hata yönetimi:** Kurallara uymayan girişlerde hata fırlatılır, formlarda `try/catch` ile yakalanır.

## Çalıştırma

1. `GymTakip/GymTakip.slnx` dosyasını Visual Studio 2026 ile açın. DevExpress WinForms 26.1 kurulu olmalıdır.
2. Başlangıç projesi olarak `GymTakip.UI` seçip çalıştırın.
3. Veritabanı ve hazır paketler ilk açılışta otomatik oluşur.

### Yapay Zekâ Anahtarı

Google AI Studio'dan alınan anahtar, Windows'ta `GEMINI_API_KEY` adlı ortam değişkenine yazılır.
Anahtar kodda ve bu depoda yer almaz. Anahtar ya da internet yoksa program yedek öneriyi gösterir.

Yapay zekâya üyenin adı, soyadı ve telefonu gönderilmez. Yalnızca yaş, cinsiyet, boy, kilo ve hedef gönderilir.

## Not

Kodlar yapay zekâ desteğiyle, adım adım geliştirildi.