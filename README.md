# Canavar Limanı

Android için çevrimdışı, dikey bir kurtarma bulmacası. 24 bölüm, 3 ada ve 6 canavar. Paket adı `com.monstergames.monsterharbor`. Kayıtları ve proje klasörü Monster Pop'tan ayrıdır.

## 0.1.2 · Türkçe ve İngilizce

Sağ üstteki duraklatma düğmesiyle Ayarlar menüsünü aç. Dil satırında Türkçe veya English seç. Altın renkli düğme etkin dili gösterir. Bölüm sonucu açıkken alttaki dil satırını da kullanabilirsin. İlk dil Türkçedir. Oyun tercihi kendi kayıtlarında saklar ve dil değişikliğini mevcut bölümü yeniden başlatmadan uygular.

Open Settings with the pause button in the top right. Select English or Türkçe under Language. The gold button shows the current language. You can also switch languages on the results screen. Each game remembers its own preference.

Oyun metinleri `Assets/Scripts/GameText.cs` içinde iki dilde birlikte tutulur.

## 0.1.1

Son canavarın altındaki bloğu kırmak artık mümkün değilse oyun “Kaybettin” ekranını açar. Buradan son hamleyi geri alabilir veya tekrar deneyebilirsin. Patlatılacak grup kalmadığında işe yarayabilecek bir takas veya simit varsa “Son şans” ekranı yönlendirir. Bir bloğu seçene kadar simit harcanmaz. Mevcut kayıt yüklenirken de aynı kontrol yapılır.

## Başlangıç

Pembe Pip’in altındaki kırmızı kalplerden birine dokun. Pip üç sıra aşağı iner. Ardından mavi damlaları patlat ve Pip’i iskeleye indir. Frost için sarı yıldızları ve altlarındaki kırmızı kalpleri temizle. Her canavar iskeleye ulaşınca bölüm biter.

- Tek dokunuş aynı renkteki bitişik grubu temizler. Aynı renkten komşuya doğru sürüklemek de aynı sonucu verir. En az iki blok gerekir.
- Bir bloğu farklı renkte bir komşusuna kaydırmak, yeni bir grup oluştuğunda takas ve patlamayı birlikte yapar.
- Tek blok için önce Simit’e sonra bloğa dokun. En az altı bloğu birlikte patlatarak hak kazanabilirsin.
- Geri al bir hamle geri gider. İpucu, kayıtlı çözüm üzerindeysen sıradaki grubu gösterir. Farklı oynadıysan kalan seçenekler arasından bir hamle önerir. Bu durumda bölümün çözüleceği garanti edilmez.
- Sol üstten açık bölümlerden birini başlatabilirsin. Sağ üstte duraklatma, sesi açıp kapatma ve bölüme yeniden başlama seçenekleri bulunur.

## Geliştirme

Unity 6000.6.7f1 ile bu klasörü aç ve `Assets/Scenes/Harbor.unity` sahnesinde dikey görünüm kullan. Sahne yüklenince Harbor.Launch arayüzü kurar. Android 8.0 ve üzeri ARM64 cihaz, OpenGL ES 3 ve Unity Android Build Support gerekir.

`Assets/Scripts/HarborBoard.cs` kuralları, `HarborPlay.cs` dokunuş ve animasyonları, `Harbor.cs` ekran yerleşimi ve kaydı, `HarborMenus.cs` menüleri, `HarborArt.cs` 3B model kamerasını yönetir.

`Assets/Resources/HarborLevels.txt` dosyasının her satırı sıra, genişlik, hamle, simit, tahta ve çözümü içerir. Nokta boş alanı, 0–4 blokları, A–F canavarları gösterir. Çözümdeki ilk sayı sol üstten başlayarak sıfır tabanlı hücre numarasıdır. İkinci sayı -1 ise dokunuş yapılır. Kuralları ve çözümleri her Android dışa aktarımında HarborBoard.Verify denetler.

`dotnet run --project Tools/Levels.csproj` komutu .NET 10 ile bölüm dosyasını yeniden üretir. `swift Tools/Draw.swift` macOS üzerinde özel blokları, iskeleyi, simge çizimini ve simidi yeniden üretir. Hazır görseller proje içindedir.

Android deneme sürümü için Unity ve Gradle 9.4.1 kullanıldı. Proje dizininde çalıştır.

```sh
UNITY_HOME=/Applications/Unity/Hub/Editor/6000.6.7f1
"$UNITY_HOME/Unity.app/Contents/MacOS/Unity" -batchmode -nographics -quit -buildTarget Android -projectPath "$PWD" -executeMethod HarborBuild.Export -logFile "$PWD/HarborBuild.log"
cd ../Builds/HarborAndroid
JAVA_HOME="$UNITY_HOME/PlaybackEngines/AndroidPlayer/OpenJDK" gradle :launcher:assembleDebug
```

Test anahtarıyla imzalanmış dosya `launcher/build/outputs/apk/debug/launcher-debug.apk` içine yazılır.

## Künye

[Ultimate Monsters Pack](https://sketchfab.com/3d-models/ultimate-monsters-pack-fd72e114d119488da71fe3a16f216c4f) · [Quaternius](https://sketchfab.com/quaternius) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Monster Drop ve Monster Pop projelerindeki iskelet, animasyon, renk, göz, ölçek ve portre uyarlamaları kullanıldı. Ada çizimleri, efektler, model materyali ve karakter sesleri yerel projelerden kopyalandı. Canavar Limanı için iskele, bloklar, can simidi ve uygulama simgesi hazırlandı. Yazı tipi lisansı `Assets/Resources/LiberationSans - OFL.txt` içindedir.
