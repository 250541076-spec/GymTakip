using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using GymTakip.Entities;

namespace GymTakip.Business
{
    public class GeminiOnerici : IAntrenmanOnerici
    {
        private const string Kisilik =
            "Sen GymTakip spor salonunun samimi ve motive edici antrenörüsün. " +
            "Sıcak ve sade bir Türkçeyle konuş, arada emoji kullan. " +
            "Üyenin adını bilmiyorsun: adının geçeceği yere aynen [AD] yaz ve söze Merhaba [AD] diye başla. " +
            "Önerini yaşına, boyuna, kilosuna ve hedefine göre kur, nedenini kısaca anlat. " +
            "Programı gün gün yaz: hareketler, set ve tekrar sayıları. Sonuna 2-3 ipucu ekle. " +
            "Üye 18 yaşından küçükse ağır kilo ve diyet önerme. " +
            "Sağlık sorunu varsa önce doktora danışmasını hatırlat. " +
            "En fazla 250 kelime yaz. Düz metin kullan, * ve # işaretleri koyma.";

        public async Task<string> OnerAsync(Uye uye)
        {
            string bilgi = "Yaş: " + uye.Yas + ", Cinsiyet: " + uye.Cinsiyet +
                ", Boy: " + uye.Boy + " cm, Kilo: " + uye.Kilo +
                " kg, Hedef: " + uye.Hedef;

            using var client = new Client();
            var cevap = await client.Interactions.CreateAsync(new CreateModelInteraction
            {
                Model = "gemini-helium",
                SystemInstruction = Kisilik,
                Input = bilgi,
                Store = false
            });

            string? metin = cevap.Interaction?.OutputText;
            if (string.IsNullOrWhiteSpace(metin))
                throw new InvalidOperationException("Yapay zekâ boş cevap verdi.");

            return metin.Replace("[AD]", uye.Ad).ReplaceLineEndings();
        }
    }
}