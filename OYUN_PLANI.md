# Canavar Limanı

## Oyun fikri

Pip, Miso, Sprout, Frost, Ember ve Boo renkli yüklerin üzerinde mahsur kaldı. Oyuncu sandıkları patlatarak her birini aşağıdaki iskeleye indirir. Kurtarılan canavar kendi sesiyle karşılık verir ve iskelede arkadaşlarını bekler. Sonuncusu kurtulduğunda tüm ekip konfeti altında zıplar. Tahtada blok kalabilir.

Monster Pop ile aynı modelleri, ada çizimlerini ve sesleri kullanan ayrı bir dikey Android oyunu. Kendi paket adı, simgesi ve kayıtları var. İnternet gerektirmez.

## Bir tur

1. Aynı renk ve simgeyi taşıyan, kenardan bağlı en az iki bloğa dokun. Tüm grup tek hamlede patlar. Çaprazlar sayılmaz.
2. Aynı renkteki komşuya sürüklemek de grubu patlatır. Alternatif olarak bir bloğu yatay veya dikey bir komşusuna sürükle. İki farklı renk yer değiştirir. Yeni konumlardaki gruplar aynı anda patlar. Hiç grup oluşmazsa hamle harcanmaz. Canavarlar sürüklenemez.
3. Can simidini seçip tek bir bloğa dokunarak onu kaldırabilirsin. Bir hak ve bir hamle harcanır. Aynı hamlede en az altı blok patlatırsan bir hak kazanırsın. En fazla üç hak birikir.
4. Bloklar düşer. Boş sütunlar kapanır. Üstten yeni blok gelmez. En alt sıraya ulaşan canavar kurtulur. Bir sütunda peş peşe inen canavarlar da kurtulur.
5. Önce kurtarma hedefi kontrol edilir. Son hamlede bitirmek geçerlidir. Hedef tamamlanmadıysa ve hamle ya da yasal hareket kalmadıysa yeniden dene. Geri al ile son kararını değiştirebilirsin.

## Bölüm akışı

| Bölüm | Bölge | Tahta | Renk | Canavar | Tasarım amacı |
| --- | --- | --- | --- | --- | --- |
| 1–8 | Mercan Koyu | 6 × 7 | 3–4 | 2–3 | İlk tahtada iki kurtarma yolu açıkça görünür. Ardından büyük grupları bir araya getirmeyi öğren. |
| 9–16 | Çiçek Adası | 7 × 8 | 4 | 3–4 | Birden çok sütunu birlikte boşalt. Büyük patlamalarla simit biriktir. |
| 17–24 | Yıldız Geçidi | 8 × 9 | 5 | 4–6 | Sınırlı hamleleri, simitleri ve sütunların kayma sırasını planla. |

Bölümler sabittir. 24 bölümün her birinde yalnızca renk gruplarına dokunarak kazanılan bir yol saklanır. Takas ve simit kullanmak isteğe bağlıdır. Hamle bütçesi bu dizinin uzunluğuna eklenen ve ileri bölümlerde azalan toleranstan oluşur. Bu dizi en kısa yol garantisi vermez. Açılan bölümler, en iyi puan ve devam eden tur cihazda saklanır.

## Hamle algoritması

Tahtayı soldan sağa, yukarıdan aşağıya tek dizide tut. Hücre boş, renkli blok veya kimliği belli bir canavar olabilir. Her hamle için eski konumları sakla. Aynı veriyi animasyon ve geri alma için kullan.

1. Dokunmada başlangıçtan dört yönde, aynı renkteki hücrelere kuyrukla yayıl. Takasta önce komşuluğu doğrula, kopya üzerinde iki hücreyi değiştir ve iki uçtaki en az ikili kümelerin birleşimini al. Simit yalnızca işaretlenen bloğu hedefler.
2. Geçersiz hareketi reddet. Geçerliyse hamleyi bir azalt, hedefleri eşzamanlı sil. n blok için 10 × n² puan ver.
3. Her sütunu alttan yukarı tara. Yazma işaretçisi tabandayken gelen her canavarı kurtarma listesine aktar ve 250 puan ekle. Diğer nesneleri sıralarını koruyarak aşağı yerleştir. Dolu sütunları soldan sağa boşluk bırakmadan topla.
4. Canavar sayısı sıfırsa kutlamayı başlat. Hamle sayısı sıfırsa “Kaybettin” ekranını aç. Kalan blok sayısı 12 veya daha az olduğunda, son canavarın altında tek blok kaldığında ya da dokunulacak grup bulunmadığında olası devam yollarını denetle. Aynı tahta, hamle ve simit durumunda sonuçsuz kalan yolları tekrar arama. Arama 768 devam hamlesiyle sınırlıdır. Sınır aşılırsa oyuncuya devam etme imkânı ver. Çözüm olmadığı kesinleştiyse “Kaybettin” ekranını aç. Hiç grup kalmadıysa ve bir yardımcı hamle mümkünse “Son şans” ekranında simidi veya takası göster.
5. Görsel sıra takas, patlama, düşüş, iskeleye sıçrayış ve kutlamadır. Bu sırada ikinci giriş kabul edilmez. Animasyon kesilse bile kayıt çözülmüş son durumu içerir.

Grup taraması ve yerçekimi hücre sayısıyla doğrusal büyür. Tüm takasları deneyerek ipucu aramak en kötü durumda karesel maliyetlidir. En büyük tahtada 72 hücre vardır.

## Kabul denemeleri

Geçersiz dokunuş, çapraz bağlantı, sınır dışı takas, tek simit, çift patlama, boş sütun, üst üste kurtarma, hamlesiz kalma ve son hamlede kazanma kurallarını denetle. 24 çözümü baştan sona tekrar oynat. Android'de ilk kurtarma, geri alma, kutlama, bölüm geçişi ve kayıt yüklemeyi dene.
