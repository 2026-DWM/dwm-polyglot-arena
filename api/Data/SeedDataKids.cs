using Tilde.Api.Domain;

namespace Tilde.Api.Data;

/// <summary>
/// Unidad temática lúdica (animales, colores y cuentos cortos) para los 8 cursos.
/// </summary>
public static class SeedDataKids
{
    public static void Apply(SeedDataBuffer store)
    {
        AddKidUnit(store, "en", "Animales, colores y cuentos", "Vocabulario visual y frases cortas para empezar jugando.",
        [
            ("Puppy", "Perrito", null, "The puppy likes yellow balls", "Al perrito le gustan las pelotas amarillas", CardType.Vocabulario, ["Mascota"]),
            ("Rainbow", "Arcoíris", null, "Look at the rainbow after rain", "Mira el arcoíris tras la lluvia", CardType.Vocabulario, ["Colores"]),
            ("Dragon", "Dragón", null, "The friendly dragon reads books", "El dragón amigable lee libros", CardType.Vocabulario, ["Cuento"]),
            ("Star", "Estrella", null, "One bright star in the sky", "Una estrella brillante en el cielo", CardType.Vocabulario, ["Noche"]),
            ("Ice cream", "Helado", null, "Let's share strawberry ice cream", "Compartamos helado de fresa", CardType.Vocabulario, ["Merienda"]),
            ("Jump", "Saltar", null, "Can you jump like a frog", "¿Puedes saltar como una rana?", CardType.Frase, ["Juego"])
        ]);

        AddKidUnit(store, "ja", "どうぶつ と いろ", "Animales, colores y mini-cuentos con hiragana.",
        [
            ("いぬ", "Perro", "inu", "ちいさい いぬ が はしる", "El perro pequeño corre", CardType.Vocabulario, ["Animal"]),
            ("ねこ", "Gato", "neko", "しろい ねこ が ねる", "El gato blanco duerme", CardType.Vocabulario, ["Animal"]),
            ("あか", "Rojo", "aka", "あかい りんご", "Manzana roja", CardType.Vocabulario, ["Color"]),
            ("あお", "Azul", "ao", "あおい そら", "Cielo azul", CardType.Vocabulario, ["Color"]),
            ("ほし", "Estrella", "hoshi", "きらきら ほし", "Estrella brillante", CardType.Vocabulario, ["Cuento"]),
            ("あそぶ", "Jugar", "asobu", "みんなで あそぶ", "Jugamos todos juntos", CardType.Frase, ["Juego"])
        ]);

        AddKidUnit(store, "fr", "Animaux, couleurs et contes", "Palabras alegres y frases cortas.",
        [
            ("Le chaton", "Gatito", null, "Le chaton joue avec la laine", "El gatito juega con la lana", CardType.Vocabulario, ["Animal"]),
            ("L'arc-en-ciel", "Arcoíris", null, "Un grand arc-en-ciel", "Un gran arcoíris", CardType.Vocabulario, ["Color"]),
            ("L'étoile", "Estrella", null, "Une étoile brille", "Una estrella brilla", CardType.Vocabulario, ["Cuento"]),
            ("La glace", "Helado", null, "Une glace au chocolat", "Un helado de chocolate", CardType.Vocabulario, ["Merienda"]),
            ("Sauter", "Saltar", null, "Saute comme un lapin", "Salta como un conejo", CardType.Frase, ["Juego"]),
            ("Le dragon", "Dragón", null, "Le dragon est gentil", "El dragón es simpático", CardType.Vocabulario, ["Cuento"])
        ]);

        AddKidUnit(store, "es", "Animales, colores y cuentos", "Palabras divertidas y frases breves.",
        [
            ("Perrito", "Cachorro de perro", null, "El perrito mueve la cola", "Mascota juguetona", CardType.Vocabulario, ["Animal"]),
            ("Arcoíris", "Franja de colores en el cielo", null, "Vimos un arcoíris doble", "Fenómeno colorido", CardType.Vocabulario, ["Color"]),
            ("Dragón", "Criatura fantástica de cuento", null, "El dragón guardaba un libro", "Personaje mágico", CardType.Vocabulario, ["Cuento"]),
            ("Estrella", "Luz en el cielo nocturno", null, "Pide un deseo a la estrella", "Astro brillante", CardType.Vocabulario, ["Noche"]),
            ("Helado", "Postre frío de sabores", null, "Comimos helado en el parque", "Merienda dulce", CardType.Vocabulario, ["Comida"]),
            ("Adivina", "Invitación a jugar pensando", null, "Adivina qué color tengo", "Reto lúdico", CardType.Frase, ["Juego"])
        ]);

        AddKidUnit(store, "it", "Animali, colori e fiabe", "Parole semplici e giochi rapidi.",
        [
            ("Il cucciolo", "Perrito", null, "Il cucciolo corre felice", "El perrito corre feliz", CardType.Vocabulario, ["Animal"]),
            ("L'arcobaleno", "Arcoíris", null, "Guarda l'arcobaleno", "Mira el arcoíris", CardType.Vocabulario, ["Color"]),
            ("La stella", "Estrella", null, "Una stella luminosa", "Una estrella luminosa", CardType.Vocabulario, ["Cuento"]),
            ("Il gelato", "Helado", null, "Un gelato al limone", "Un helado de limón", CardType.Vocabulario, ["Merenda"]),
            ("Saltare", "Saltar", null, "Prova a saltare", "Intenta saltar", CardType.Frase, ["Gioco"]),
            ("Il drago", "Dragón", null, "Il drago è buono", "El dragón es bueno", CardType.Vocabulario, ["Fiaba"])
        ]);

        AddKidUnit(store, "zh", "动物、颜色和童话", "Vocabulario visual con pinyin.",
        [
            ("小狗", "Perrito", "xiǎogǒu", "可爱 的 小狗", "Perrito adorable", CardType.Vocabulario, ["Animal"]),
            ("彩虹", "Arcoíris", "cǎihóng", "天边 的 彩虹", "Arcoíris en el cielo", CardType.Vocabulario, ["Color"]),
            ("星星", "Estrella", "xīngxing", "明亮 的 星星", "Estrella brillante", CardType.Vocabulario, ["Cuento"]),
            ("冰淇淋", "Helado", "bīngqílín", "吃 冰淇淋", "Comer helado", CardType.Vocabulario, ["Merienda"]),
            ("跳一跳", "Saltar un poco", "tiào yi tiào", "一起 跳一跳", "Saltemos juntos", CardType.Frase, ["Juego"]),
            ("小龙", "Dragoncito", "xiǎolóng", "友好 的 小龙", "Dragoncito amable", CardType.Vocabulario, ["Cuento"])
        ]);

        AddKidUnit(store, "ru", "Животные, цвета и сказки", "Весёлые слова и короткие фразы.",
        [
            ("Щенок", "Perrito", "shchenok", "Весёлый щенок", "Perrito alegre", CardType.Vocabulario, ["Animal"]),
            ("Радуга", "Arcoíris", "raduga", "Яркая радуга", "Arcoíris brillante", CardType.Vocabulario, ["Color"]),
            ("Звезда", "Estrella", "zvezda", "Ночная звезда", "Estrella nocturna", CardType.Vocabulario, ["Сказка"]),
            ("Мороженое", "Helado", "morozhenoye", "Вкусное мороженое", "Helado rico", CardType.Vocabulario, ["Juego"]),
            ("Прыгать", "Saltar", "prygať", "Прыгать как мячик", "Saltar como una pelota", CardType.Frase, ["Игра"]),
            ("Дракон", "Dragón", "drakon", "Добрый дракон", "Dragón bueno", CardType.Vocabulario, ["Сказка"])
        ]);

        AddKidUnit(store, "ar", "الحيوانات والألوان والحكايات", "كلمات مرحة وقراءات قصيرة.",
        [
            ("جرو", "Perrito", "jarw", "جرو صغير يلعب", "Un perrito juega", CardType.Vocabulario, ["حيوان"]),
            ("قوس قزح", "Arcoíris", "qaws quzah", "قوس قزح جميل", "Un arcoíris bonito", CardType.Vocabulario, ["لون"]),
            ("نجمة", "Estrella", "najma", "نجمة في السماء", "Una estrella en el cielo", CardType.Vocabulario, ["حكاية"]),
            ("مثلجات", "Helado", "muthallajat", "مثلجات باردة", "Helado frío", CardType.Vocabulario, ["حلوى"]),
            ("اقفز", "Salta", "iqfiz", "اقفز بفرح", "Salta con alegría", CardType.Frase, ["لعبة"]),
            ("تنين", "Dragón", "tinnin", "تنين لطيف", "Dragón amable", CardType.Vocabulario, ["حكاية"])
        ]);
    }

    private static void AddKidUnit(
        SeedDataBuffer store,
        string langCode,
        string title,
        string desc,
        (string Front, string Back, string? Reading, string Example, string ExampleEs, CardType Type, string[] Hints)[] cards)
    {
        var course = store.Courses.FirstOrDefault(c => c.LanguageCode == langCode);
        var deck = store.Decks.FirstOrDefault(d => d.LanguageCode == langCode);
        if (course is null || deck is null) return;

        var nextNum = course.Units.Count == 0 ? 1 : course.Units.Max(u => u.Number) + 1;
        var unitId = $"{langCode}-u{nextNum}";
        var counter = store.Cards.Count(c => c.LanguageCode == langCode) + 900;
        var ids = new List<string>();

        foreach (var e in cards)
        {
            var id = $"{langCode}-ck{counter++}";
            ids.Add(id);
            store.Cards.Add(new Card
            {
                Id = id,
                DeckId = deck.Id,
                LanguageCode = langCode,
                Front = e.Front,
                Back = e.Back,
                AuxiliaryReading = e.Reading,
                ExampleSentence = e.Example,
                ExampleTranslation = e.ExampleEs,
                Type = e.Type,
                Tags = ["infantil", "juego"],
                StrokeHints = [.. e.Hints]
            });
        }

        course.Units.Add(new Unit
        {
            Id = unitId,
            CourseId = course.Id,
            Number = nextNum,
            Title = title,
            Description = desc,
            ExamTimeLimitSeconds = 240,
            ExamPassPercent = 70,
            Lessons =
            [
                new Lesson
                {
                    Id = $"{unitId}-l1",
                    UnitId = unitId,
                    Order = 1,
                    Title = "Juego de palabras y colores",
                    TopicLower = "juego de palabras y colores",
                    EstimatedMinutes = 5,
                    IsMilestone = false,
                    CardIds = ids.Take(3).ToList()
                },
                new Lesson
                {
                    Id = $"{unitId}-l2",
                    UnitId = unitId,
                    Order = 2,
                    Title = "Mini-cuento y acción",
                    TopicLower = "mini-cuento y acción",
                    EstimatedMinutes = 5,
                    IsMilestone = false,
                    CardIds = ids.Skip(3).Take(3).ToList()
                },
                new Lesson
                {
                    Id = $"{unitId}-exam",
                    UnitId = unitId,
                    Order = 3,
                    Title = "Hito: examen de unidad",
                    TopicLower = "examen de unidad",
                    EstimatedMinutes = 5,
                    IsMilestone = true,
                    CardIds = ids
                }
            ]
        });
    }
}