using System;
using System.Collections.Generic;
using UnityEngine;

public enum Language { En = 0, Ru = 1, Kk = 2 }

/// <summary>
/// Small built-in localization table for Kazakh, Russian and English.
/// The chosen language is stored in ProgressData.language ("en"/"ru"/"kk"); empty means "follow the phone".
/// </summary>
public static class Loc
{
    public static event Action Changed;
    public static Language Current { get; private set; } = Language.En;
    static bool initialized;

    static readonly string[] Codes = { "en", "ru", "kk" };

    //                    key                     English                                   Русский                                       Қазақша
    static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]> {
        { "menu.title",       new[]{ "PIRATE BOMBS",                              "PIRATE BOMBS",                                "PIRATE BOMBS" } },
        { "menu.title.pause", new[]{ "Pirate Bombs - Levels & Settings",          "Pirate Bombs — уровни и настройки",           "Pirate Bombs — деңгейлер мен баптаулар" } },
        { "menu.play",        new[]{ "Play / Continue",                           "Играть / Продолжить",                         "Ойнау / Жалғастыру" } },
        { "menu.resume",      new[]{ "Resume",                                    "Продолжить",                                  "Жалғастыру" } },
        { "menu.main",        new[]{ "Main Menu",                                 "Главное меню",                                "Басты мәзір" } },
        { "menu.levels",      new[]{ "Levels / Settings",                         "Уровни / Настройки",                          "Деңгейлер / Баптаулар" } },
        { "menu.pause",       new[]{ "Pause / Menu",                              "Пауза / Меню",                                "Үзіліс / Мәзір" } },
        { "menu.back",        new[]{ "Back",                                      "Назад",                                       "Артқа" } },
        { "menu.credits",     new[]{ "Audio Credits",                             "Авторы звуков",                               "Дыбыс авторлары" } },
        { "menu.privacy",     new[]{ "Privacy Policy",                            "Конфиденциальность",                          "Құпиялылық саясаты" } },
        { "menu.hint",        new[]{ "Move, Jump and Bomb: use the on-screen controls", "Бег, прыжок и бомба — кнопки на экране", "Жүгіру, секіру және бомба — экрандағы түймелер" } },
        { "settings.music",   new[]{ "Music Volume",                              "Громкость музыки",                            "Музыка дыбысы" } },
        { "settings.sfx",     new[]{ "SFX Volume",                                "Громкость звуков",                            "Дыбыс әсерлері" } },
        { "settings.juice",   new[]{ "Juice Effects",                             "Визуальные эффекты",                          "Визуалды әсерлер" } },
        { "reset.button",     new[]{ "Reset Progress",                            "Сбросить прогресс",                           "Прогресті тазарту" } },
        { "reset.question",   new[]{ "Reset all progress?",                       "Сбросить весь прогресс?",                     "Бүкіл прогресті тазарту керек пе?" } },
        { "reset.explain",    new[]{ "Levels, Music, SFX and Juice Effects return to defaults.", "Уровни, музыка, звуки и эффекты вернутся к начальным.", "Деңгейлер, музыка, дыбыстар мен әсерлер бастапқы күйге оралады." } },
        { "reset.yes",        new[]{ "Yes, Reset",                                "Да, сбросить",                                "Иә, тазарту" } },
        { "reset.cancel",     new[]{ "Cancel",                                    "Отмена",                                      "Болдырмау" } },
        { "level.n",          new[]{ "Level {0}",                                 "Уровень {0}",                                 "{0}-деңгей" } },
        { "level.done",       new[]{ " - Done",                                   " — пройден",                                  " — өтілді" } },
        { "level.locked",     new[]{ " - Locked",                                 " — закрыт",                                   " — жабық" } },
        { "level.name.1",     new[]{ "First Watch",                               "Первая вахта",                                "Алғашқы күзет" } },
        { "level.name.2",     new[]{ "Boarding Party",                            "Абордаж",                                     "Абордаж" } },
        { "level.name.3",     new[]{ "Captain Challenge",                         "Битва с капитаном",                           "Капитанмен шайқас" } },
        { "hud",              new[]{ "Level {0} - {1}\nEnemies left: {2}",        "Уровень {0} — {1}\nОсталось врагов: {2}",     "{0}-деңгей — {1}\nҚалған жаулар: {2}" } },
        { "progress",         new[]{ "Unlocked: {0}/3    Completed: {1}/3",       "Открыто: {0}/3    Пройдено: {1}/3",           "Ашық: {0}/3    Өтілді: {1}/3" } },
        { "save.ok",          new[]{ "Progress saved automatically",              "Прогресс сохраняется автоматически",          "Прогресс автоматты түрде сақталады" } },
        { "save.fail",        new[]{ "Could not save. Check available storage.",  "Не удалось сохранить. Проверьте память.",     "Сақталмады. Жадтағы бос орынды тексеріңіз." } },
        { "result.win",       new[]{ "Level complete!",                           "Уровень пройден!",                            "Деңгей өтілді!" } },
        { "result.all",       new[]{ "All three levels complete!",                "Все три уровня пройдены!",                    "Үш деңгейдің бәрі өтілді!" } },
        { "result.lose",      new[]{ "Defeated - try again",                      "Поражение — попробуйте снова",                "Жеңілдіңіз — қайта көріңіз" } },
        { "result.retry",     new[]{ "Replay level",                              "Переиграть",                                  "Қайта ойнау" } },
        { "result.next",      new[]{ "Next level",                                "Следующий уровень",                           "Келесі деңгей" } },
        { "ad.reward.button", new[]{ "Watch ad: +1 heart",                        "Реклама: +1 сердце",                          "Жарнама: +1 жүрек" } },
        { "ad.reward.got",    new[]{ "+1 heart! Reward received",                 "+1 сердце! Награда получена",                 "+1 жүрек! Сыйлық алынды" } },
        { "ad.reward.full",   new[]{ "Health is already full",                    "Здоровье уже полное",                         "Денсаулық толық" } },
        { "ad.reward.none",   new[]{ "Ad closed early - no reward",               "Реклама закрыта рано — без награды",          "Жарнама ерте жабылды — сыйлық жоқ" } },
        { "ad.notready",      new[]{ "Ad is not ready yet",                       "Реклама ещё не готова",                       "Жарнама әлі дайын емес" } },
        { "ad.test",          new[]{ "TEST AD",                                   "ТЕСТОВАЯ РЕКЛАМА",                            "ТЕСТ ЖАРНАМАСЫ" } },
        { "ad.close",         new[]{ "Close",                                     "Закрыть",                                     "Жабу" } },
        { "ad.wait",          new[]{ "Reward in {0} s",                           "Награда через {0} с",                         "Сыйлыққа {0} с" } },
        { "ad.rewarded",      new[]{ "Rewarded video",                            "Видео с наградой",                            "Сыйлықты бейне" } },
        { "ad.interstitial",  new[]{ "Between levels",                            "Между уровнями",                              "Деңгейлер арасында" } },
        { "ad.banner",        new[]{ "Test banner 320×50",                        "Тестовый баннер 320×50",                      "Тест баннері 320×50" } },
        { "credits.title",    new[]{ "AUDIO CREDITS",                             "АВТОРЫ ЗВУКОВ",                               "ДЫБЫС АВТОРЛАРЫ" } },
        { "credits.unmodified", new[]{ "Unmodified audio",                        "Аудио без изменений",                         "Аудио өзгертілмеген" } },
        { "credits.sfx",      new[]{ "Sound effects by Kenney - CC0",             "Звуковые эффекты: Kenney — CC0",              "Дыбыс әсерлері: Kenney — CC0" } },
        { "credits.font",     new[]{ "Font: Liberation Sans - SIL OFL 1.1",       "Шрифт: Liberation Sans — SIL OFL 1.1",        "Қаріп: Liberation Sans — SIL OFL 1.1" } },
    };

    /// <summary>English source text found in the scene → key. Used by the editor setup to attach LocalizedText.</summary>
    public static string KeyForEnglish(string english)
    {
        if (string.IsNullOrEmpty(english)) return null;
        if (english.StartsWith("AUDIO CREDITS")) return "credits.body";
        foreach (var pair in Table) if (pair.Value[0] == english) return pair.Key;
        return null;
    }

    public static bool HasKey(string key) => key == "credits.body" || Table.ContainsKey(key);

    public static string T(string key)
    {
        EnsureInitialized();
        if (key == "credits.body") return Credits();
        if (key == null || !Table.TryGetValue(key, out var row)) return key;
        return row[(int)Current];
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);

    public static string LevelName(int level) => T("level.name." + level);

    static string Credits() =>
        T("credits.title") + "\n\n" +
        "Pirate Music (mutiny_2_2.mp3)\nby migfus20 - CC BY 4.0\n" + T("credits.unmodified") + "\n" +
        "opengameart.org/content/pirate-music\ncreativecommons.org/licenses/by/4.0/\n\n" +
        "Pirate Indenture (loop)\nby Eldritch Grim - CC0\nopengameart.org/content/pirate-indenture\n\n" +
        T("credits.sfx") + "\nkenney.nl/assets/digital-audio\nkenney.nl/assets/impact-sounds\nkenney.nl/assets/music-jingles\n\n" +
        T("credits.font");

    public static void EnsureInitialized()
    {
        if (initialized || LevelSession.Store == null) return;
        initialized = true;
        Current = FromCode(LevelSession.Store.Data.language) ?? FromSystem(Application.systemLanguage);
    }

    public static void Set(Language language)
    {
        initialized = true;
        Current = language;
        if (LevelSession.Store != null)
        {
            LevelSession.Store.Data.language = Codes[(int)language];
            LevelSession.Store.Save("language changed");
        }
        Changed?.Invoke();
    }

    static Language? FromCode(string code)
    {
        int index = Array.IndexOf(Codes, code);
        return index < 0 ? (Language?)null : (Language)index;
    }

    // Unity's SystemLanguage has no Kazakh value, so a Kazakh phone falls back to Russian or English
    // until the player taps "Қаз" once; the choice is then saved.
    static Language FromSystem(SystemLanguage system) =>
        system == SystemLanguage.Russian || system == SystemLanguage.Belarusian || system == SystemLanguage.Ukrainian
            ? Language.Ru : Language.En;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Changed = null; initialized = false; Current = Language.En; }
}
