using UnityEngine;

// Each Android package has its own PlayerPrefs store. Keep language separate
// from the board so changing it never writes or replaces a saved game.
public static class GameText
{
    const string Key="ui.language";
    public static bool English { get; private set; }

    public static void LoadPreference()
    {
        English=PlayerPrefs.GetString(Key,"tr")=="en";
    }

    public static void Select(bool english)
    {
        English=english;
        PlayerPrefs.SetString(Key,english?"en":"tr");
        PlayerPrefs.Save();
    }

    static string Pick(string tr,string en)=>English?en:tr;

    public static string Settings=>Pick("AYARLAR", "SETTINGS");
    public static string Language=>Pick("Dil", "Language");
    public static string Coral=>Pick("Mercan Koyu", "Coral Cove");
    public static string Flower=>Pick("Çiçek Adası", "Flower Island");
    public static string Star=>Pick("Yıldız Geçidi", "Star Pass");
    public static string NoUndo=>Pick("Geri alınacak hamle yok.", "No move to undo.");
    public static string Level=>Pick("BÖLÜM ", "LEVEL ");
    public static string Moves=>Pick("HAMLE", "MOVES");
    public static string Saved=>Pick("KURTARILAN", "RESCUED");
    public static string Score=>Pick("PUAN", "SCORE");
    public static string Undo=>Pick("Geri al", "Undo");
    public static string Ring=>Pick("Simit ×", "Buoy ×");
    public static string Hint=>Pick("İpucu", "Hint");
    public static string FirstTip=>Pick("Aynı renkli bloklara dokun, canavarları indir.", "Tap matching blocks to lower the monsters.");
    public static string Vertical=>Pick("Üst üste duran aynı renkler de patlar.", "Matching blocks also pop in columns.");
    public static string SwapTip=>Pick("İstersen komşu blokları kaydırarak eşleştir.", "Slide a block to make a match.");
    public static string RingTip=>Pick("Tek kalan blok için can simidini kullan.", "Use a lifebuoy to clear a single block.");
    public static string BonusTip=>Pick("6 veya daha fazla blok patlat, bir simit kazan!", "Pop 6 or more blocks to earn a lifebuoy!");
    public static string PetTip=>Pick("{0} için altındaki blokları temizle.", "Clear the blocks under {0}.");
    public static string Adjacent=>Pick("Bir komşu bloğa kaydır.", "Swipe to a neighboring block.");
    public static string NoRing=>Pick("6 blok patlatarak yeni simit kazan.", "Pop 6 blocks to earn another lifebuoy.");
    public static string RingSelected=>Pick("Simit seçildi. Kaldırmak istediğin bloğa dokun.", "Lifebuoy ready. Tap a block to clear it.");
    public static string Right=>Pick("sağa", "right");
    public static string Left=>Pick("sola", "left");
    public static string Down=>Pick("aşağı", "down");
    public static string Up=>Pick("yukarı", "up");
    public static string Swipe=>Pick("Hareket eden bloğu {0} kaydır.", "Swipe the moving block {0}.");
    public static string RingHint=>Pick("Simit hazır. Hareket eden bloğa dokun.", "Lifebuoy ready. Tap the moving block.");
    public static string Tap=>Pick("Hareket eden bloğa dokun.", "Tap the moving block.");
    public static string SwapFail=>Pick("Takasla aynı renkten iki bloğu birleştir.", "Swap blocks to match two of the same color.");
    public static string Single=>Pick("Bu blok yalnız. Kaydır veya simit kullan.", "No match. Try a swap or use a lifebuoy.");
    public static string Earned=>Pick("Büyük patlama! Bir can simidi kazandın.", "Big pop! You earned a lifebuoy.");
    public static string Docked=>Pick(" iskeleye ulaştı!", " reached the dock!");
    public static string LevelHeading=>Pick("BÖLÜMLER", "LEVELS");
    public static string Back=>Pick("Geri", "Back");
    public static string Help=>Pick("En az iki komşu bloğa dokun veya bir bloğu\nyatay ya da dikey kaydırarak eşleştir.\nCanavarları iskeleye indir.\nSimit, seçtiğin tek bir bloğu kaldırır.", "Tap a group of matching blocks or swipe\nto make a match across or down.\nBring the monsters down to the dock.\nA lifebuoy clears one block of your choice.");
    public static string Resume=>Pick("Devam et", "Resume");
    public static string Restart=>Pick("Baştan oyna", "Restart");
    public static string Unmute=>Pick("Sesi aç", "Turn sound on");
    public static string Mute=>Pick("Sesi kapat", "Turn sound off");
    public static string Levels=>Pick("Bölümler", "Levels");
    public static string Final=>Pick("LİMAN TAMAMLANDI!", "HARBOR COMPLETE!");
    public static string AllSaved=>Pick("HEPSİ KURTULDU!", "ALL RESCUED!");
    public static string Summary=>Pick("{0}. bölüm   •   {1} canavar güvende", "Level {0}   •   {1} monsters safe");
    public static string Points=>Pick(" puan", " points");
    public static string Best=>Pick("En iyi  ", "Best score  ");
    public static string Next=>Pick("Sonraki bölüm", "Next level");
    public static string LastChance=>Pick("SON ŞANS", "LAST CHANCE");
    public static string LastRing=>Pick("Eşleşme kalmadı. Can simidiyle\ntek bir bloğu kırabilirsin.", "No matches left. Use a lifebuoy\nto clear a single block.");
    public static string LastSwap=>Pick("Eşleşme kalmadı. İki bloğu\nkaydırarak eşleştirebilirsin.", "No matches left. Swap two\nblocks to make a match.");
    public static string SelectRing=>Pick("Simidi seç", "Select lifebuoy");
    public static string ShowSwap=>Pick("Takası göster", "Show swap");
    public static string Retry=>Pick("Tekrar dene", "Try again");
    public static string Lost=>Pick("KAYBETTİN", "YOU LOST");
    public static string Out=>Pick("Hamlelerin bitti.", "You ran out of moves.");
    public static string Blocked=>Pick("Kurtarma yolu kalmadı.", "No rescue is possible.");
    public static string Safe=>Pick(" canavar güvende", " monsters safe");
}
