using Tilde.Api.Domain;
using Tilde.Api.Services;

namespace Tilde.Api.Data;

/// <summary>
/// Datos semilla oficiales de los 8 idiomas (D-03, P-02, idiomas.md).
/// Múltiples unidades, temas, lecciones y tarjetas reales para alimentar todos los juegos y el examen inicial.
/// Sin etiquetas MCER ni rangos metálicos (D-02).
/// </summary>
public static class SeedData
{
    public const string SystemUserId = "user-system";
    public const string MartaUserId = "user-marta";

    private static readonly ActivityType[] LatinActivities =
    [
        ActivityType.Emparejamiento,
        ActivityType.ConstruccionFrases,
        ActivityType.ProblemaDelDia,
        ActivityType.Quiz,
        ActivityType.RellenarHueco,
        ActivityType.Dictado,
        ActivityType.VerdaderoFalso,
        ActivityType.Memoria,
        ActivityType.Anagrama
    ];

    private static readonly ActivityType[] HandwritingActivities =
    [
        ActivityType.Trazo,
        ActivityType.Emparejamiento,
        ActivityType.ConstruccionFrases,
        ActivityType.ProblemaDelDia,
        ActivityType.Quiz,
        ActivityType.RellenarHueco,
        ActivityType.Dictado,
        ActivityType.VerdaderoFalso,
        ActivityType.Memoria,
        ActivityType.Anagrama
    ];

    public static void Populate(SeedDataBuffer store)
    {
        var now = DateTimeOffset.UtcNow;
        var todayLocal = SystemClock.LocalDate(now, "Europe/Madrid");

        SeedUsers(store, now, todayLocal);
        SeedLanguages(store);
        SeedBadges(store, now);
        SeedStoreItems(store);
        SeedCoursesAndContent(store, now);
        SeedDataExpansion.Apply(store);
        SeedDataAdvanced.Apply(store);
        SeedDataKids.Apply(store);
        SeedMartaProgress(store, now);
        SeedDailyChallenges(store, todayLocal);
    }

    private static void SeedUsers(SeedDataBuffer store, DateTimeOffset now, DateOnly todayLocal)
    {
        // Cuenta de sistema para mazos y cursos oficiales (ROL-R03).
        store.Users.Add(new User
        {
            Id = SystemUserId,
            Name = "Tilde Oficial",
            Alias = "tilde-oficial",
            Email = "oficial@tilde.local",
            Role = UserRole.Administrador,
            CreatedAt = now.AddMonths(-12)
        });

        // Usuario principal para pruebas (coincide con prototipos HTML y /web/src/mocks/user.ts).
        store.Users.Add(new User
        {
            Id = MartaUserId,
            Name = "Marta",
            Alias = "marta_l",
            Email = "marta@tilde.local",
            Role = UserRole.Usuario,
            Preferences = new UserPreferences
            {
                InterfaceLanguage = "es",
                Theme = ThemeMode.Sistema,
                DailyGoalXp = 50,
                TimeZoneId = "Europe/Madrid",
                DailyReminder = true,
                SoundEffects = false,
                FocusMode = true,
                ShowInRanking = true,
                DailyNewCardsLimit = 20
            },
            CreatedAt = now.AddMonths(-2)
        });

        store.Stats[MartaUserId] = new UserStats
        {
            UserId = MartaUserId,
            TotalXp = new Xp(1480),
            WeeklyXp = new Xp(215),
            TodayXp = new Xp(30),
            Credits = new Credits(1240),
            StreakDays = 12,
            BestStreakDays = 19,
            StreakFreezes = 1,
            LastActivityLocalDate = todayLocal,
            LastDailyXpResetDate = todayLocal,
            TotalLessonsCompleted = 15,
            TotalReviews = 96,
            CorrectReviews = 84,
            TotalMinutesStudied = 240
        };

        var peers = new (string Id, string Name, string Alias, int WeeklyXp, int Streak, bool Visible)[]
        {
            ("user-diego", "Diego", "diego_k", 340, 21, true),
            ("user-lucia", "Lucía", "lucia.v", 285, 16, true),
            ("user-sora", "Sora", "sora_n", 190, 9, true),
            ("user-nico", "Nico", "nico_r", 155, 7, true),
            ("user-alba", "Alba", "alba_m", 120, 4, true),
            ("user-carlos", "Carlos", "carlos_oculto", 410, 30, false)
        };

        foreach (var (id, name, alias, weeklyXp, streak, visible) in peers)
        {
            store.Users.Add(new User
            {
                Id = id,
                Name = name,
                Alias = alias,
                Email = $"{alias}@tilde.local",
                Role = UserRole.Usuario,
                Preferences = new UserPreferences { ShowInRanking = visible },
                CreatedAt = now.AddMonths(-3)
            });

            store.Stats[id] = new UserStats
            {
                UserId = id,
                TotalXp = new Xp(weeklyXp * 6),
                WeeklyXp = new Xp(weeklyXp),
                TodayXp = new Xp(45),
                Credits = new Credits(600),
                StreakDays = streak,
                BestStreakDays = streak + 4,
                LastActivityLocalDate = todayLocal,
                LastDailyXpResetDate = todayLocal
            };
        }
    }

    private static void SeedLanguages(SeedDataBuffer store)
    {
        // Los 8 idiomas definidos en docs/01-dominio/idiomas.md (D-03).
        store.Languages.AddRange(
        [
            new Language { Code = "en", Name = "Inglés", Badge = "EN", ScriptName = "Latina", Direction = ScriptDirection.Ltr, SupportsHandwriting = false, SpeechLangTag = "en-GB", ApplicableActivities = [.. LatinActivities] },
            new Language { Code = "fr", Name = "Francés", Badge = "FR", ScriptName = "Latina", Direction = ScriptDirection.Ltr, SupportsHandwriting = false, SpeechLangTag = "fr-FR", ApplicableActivities = [.. LatinActivities] },
            new Language { Code = "es", Name = "Español", Badge = "ES", ScriptName = "Latina", Direction = ScriptDirection.Ltr, SupportsHandwriting = false, SpeechLangTag = "es-ES", ApplicableActivities = [.. LatinActivities] },
            new Language { Code = "it", Name = "Italiano", Badge = "IT", ScriptName = "Latina", Direction = ScriptDirection.Ltr, SupportsHandwriting = false, SpeechLangTag = "it-IT", ApplicableActivities = [.. LatinActivities] },
            new Language { Code = "ja", Name = "Japonés", Badge = "JA", ScriptName = "Hiragana, katakana, kanji", Direction = ScriptDirection.Ltr, SupportsHandwriting = true, AuxiliaryReadingLabel = "romaji", SpeechLangTag = "ja-JP", ApplicableActivities = [.. HandwritingActivities] },
            new Language { Code = "zh", Name = "Chino", Badge = "ZH", ScriptName = "Hanzi simplificado", Direction = ScriptDirection.Ltr, SupportsHandwriting = true, AuxiliaryReadingLabel = "pinyin", SpeechLangTag = "zh-CN", ApplicableActivities = [.. HandwritingActivities] },
            new Language { Code = "ru", Name = "Ruso", Badge = "RU", ScriptName = "Cirílica", Direction = ScriptDirection.Ltr, SupportsHandwriting = true, AuxiliaryReadingLabel = "transliteración", SpeechLangTag = "ru-RU", ApplicableActivities = [.. HandwritingActivities] },
            new Language { Code = "ar", Name = "Árabe", Badge = "AR", ScriptName = "Árabe", Direction = ScriptDirection.Rtl, SupportsHandwriting = true, AuxiliaryReadingLabel = "transliteración", SpeechLangTag = "ar-SA", ApplicableActivities = [.. HandwritingActivities] }
        ]);
    }

    private static void SeedBadges(SeedDataBuffer store, DateTimeOffset now)
    {
        // Medallas únicas sin jerarquía metálica (D-02, GAM-R15, GAM-R16).
        store.Badges.AddRange(
        [
            new Badge { Id = "badge-primera-leccion", Name = "Primera lección", Description = "Completa tu primera lección en cualquier curso.", Icon = "sparkles", ConditionKey = "lessons_completed", Threshold = 1, RewardCredits = new Credits(50) },
            new Badge { Id = "badge-racha-7", Name = "Racha de 7 días", Description = "Estudia durante 7 días consecutivos.", Icon = "flame", ConditionKey = "streak_days", Threshold = 7, RewardCredits = new Credits(100) },
            new Badge { Id = "badge-racha-30", Name = "Constancia mensual", Description = "Mantén tu racha durante 30 días seguidos.", Icon = "calendar-check", ConditionKey = "streak_days", Threshold = 30, RewardCredits = new Credits(250) },
            new Badge { Id = "badge-10-lecciones", Name = "Ritmo constante", Description = "Completa 10 lecciones en total.", Icon = "route", ConditionKey = "lessons_completed", Threshold = 10, RewardCredits = new Credits(120) },
            new Badge { Id = "badge-100-repasos", Name = "Memoria afilada", Description = "Realiza 100 repasos de tarjetas.", Icon = "brain", ConditionKey = "total_reviews", Threshold = 100, RewardCredits = new Credits(150) },
            new Badge { Id = "badge-examen-perfecto", Name = "Examen perfecto", Description = "Supera un examen de unidad con 100% de acierto.", Icon = "award", ConditionKey = "perfect_exam", Threshold = 1, RewardCredits = new Credits(200) }
        ]);

        store.UserBadges.AddRange(
        [
            new UserBadge(MartaUserId, "badge-primera-leccion", now.AddDays(-35)),
            new UserBadge(MartaUserId, "badge-racha-7", now.AddDays(-5)),
            new UserBadge(MartaUserId, "badge-10-lecciones", now.AddDays(-3))
        ]);
    }

    private static void SeedStoreItems(SeedDataBuffer store)
    {
        store.StoreItems.AddRange(
        [
            new StoreItem { Id = "item-congelar-racha", Name = "Congelar racha", Description = "Protege tu racha si te saltas un día de estudio.", Kind = StoreItemKind.CongelarRacha, PriceCredits = new Credits(200), Icon = "snowflake", Consumable = true },
            new StoreItem { Id = "item-tema-tinta", Name = "Marco Tinta", Description = "Un marco limpio para tu tarjeta de perfil en el ranking.", Kind = StoreItemKind.Cosmetico, PriceCredits = new Credits(350), Icon = "frame", Consumable = false },
            new StoreItem { Id = "item-insignia-buho", Name = "Pegatina Nocturna", Description = "Decora tu perfil con una pegatina para sesiones de tarde.", Kind = StoreItemKind.Cosmetico, PriceCredits = new Credits(180), Icon = "moon", Consumable = false }
        ]);
    }

    private static void SeedCoursesAndContent(SeedDataBuffer store, DateTimeOffset now)
    {
        AddEnglishCourse(store, now);
        AddJapaneseCourse(store, now);
        AddMultiUnitCourse(store, now, "fr", "Francés cotidiano", "Conversaciones esenciales, viajes y trabajo en francés.", "Principiante",
            [
                ("Primeros pasos", "Saludos, presentaciones y cortesía diaria.",
                [
                    ("Bonjour", "Hola / Buenos días", null, "Bonjour comment allez-vous", "Hola, ¿cómo está?", CardType.Vocabulario, []),
                    ("Merci beaucoup", "Muchas gracias", null, "Merci beaucoup pour votre aide", "Muchas gracias por tu ayuda", CardType.Frase, []),
                    ("S'il vous plaît", "Por favor", null, "Un café s'il vous plaît", "Un café, por favor", CardType.Frase, []),
                    ("Au revoir", "Adiós", null, "Au revoir et à demain", "Adiós y hasta mañana", CardType.Vocabulario, []),
                    ("Je m'appelle", "Me llamo", null, "Je m'appelle Marta et j'apprends", "Me llamo Marta y estoy aprendiendo", CardType.Frase, []),
                    ("Enchanté", "Encantado", null, "Enchanté de vous rencontrer", "Encantado de conocerte", CardType.Vocabulario, [])
                ], ["Saludos y cortesía", "Presentarse", "Despedidas"]),
                ("Vida diaria y café", "Pide comida, horarios y planes sencillos.",
                [
                    ("L'addition", "La cuenta", null, "Je voudrais l'addition maintenant", "Quisiera la cuenta ahora", CardType.Vocabulario, []),
                    ("Combien ça coûte", "¿Cuánto cuesta?", null, "Excusez-moi combien ça coûte", "Disculpe, ¿cuánto cuesta?", CardType.Frase, []),
                    ("À quelle heure", "¿A qué hora?", null, "À quelle heure ouvre le musée", "¿A qué hora abre el museo?", CardType.Frase, []),
                    ("Une table", "Una mesa", null, "Une table pour deux personnes", "Una mesa para dos personas", CardType.Vocabulario, []),
                    ("J'aimerais", "Me gustaría", null, "J'aimerais réserver une table", "Me gustaría reservar una mesa", CardType.Gramatica, []),
                    ("Aujourd'hui", "Hoy", null, "Je travaille à la maison aujourd'hui", "Hoy trabajo en casa", CardType.Vocabulario, [])
                ], ["En la cafetería", "Precios y compras", "Horarios y hoy"]),
                ("Viajes y trabajo", "Muévete por la ciudad y acuerda reuniones.",
                [
                    ("La gare", "La estación de tren", null, "Où est la gare centrale", "¿Dónde está la estación central?", CardType.Vocabulario, []),
                    ("Le billet", "El billete", null, "J'ai acheté le billet hier", "Compré el billete ayer", CardType.Vocabulario, []),
                    ("Tout droit", "Todo recto", null, "Continuez tout droit jusqu'au parc", "Siga todo recto hasta el parque", CardType.Frase, []),
                    ("La réunion", "La réunion", null, "La réunion commence à dix heures", "La reunión empieza a las diez", CardType.Vocabulario, []),
                    ("Le délai", "El plazo", null, "Nous devons respecter le délai", "Debemos respetar el plazo", CardType.Vocabulario, []),
                    ("Envoyer un message", "Enviar un mensaje", null, "Je vais envoyer un message ce soir", "Voy a enviar un mensaje esta noche", CardType.Frase, [])
                ], ["Transporte y rutas", "Reuniones", "Plazos y correos"])
            ]);

        AddMultiUnitCourse(store, now, "es", "Español esencial", "Expresiones claras para conversar, viajar y trabajar.", "Principiante",
            [
                ("Primeros pasos", "Saludos, agradecimientos y preguntas básicas.",
                [
                    ("Buenos días", "Saludo formal por la mañana", null, "Buenos días a todo el equipo", "Saludo matutino cordial", CardType.Frase, []),
                    ("Gracias", "Expresión de agradecimiento", null, "Muchas gracias por tu tiempo", "Agradecer la atención", CardType.Vocabulario, []),
                    ("Por favor", "Fórmula de cortesía", null, "Un vaso de agua por favor", "Pedir con amabilidad", CardType.Vocabulario, []),
                    ("Hasta luego", "Despedida informal", null, "Nos vemos pronto hasta luego", "Despedida cercana", CardType.Frase, []),
                    ("Encantado", "Saludo al conocer a alguien", null, "Encantado de trabajar contigo", "Alegría al presentarse", CardType.Vocabulario, []),
                    ("Disculpe", "Pedir atención con respeto", null, "Disculpe dónde está la salida", "Llamar la atención educadamente", CardType.Vocabulario, [])
                ], ["Saludos", "Cortesía", "Presentaciones"]),
                ("Día a día", "Comida, horarios y peticiones cotidianas.",
                [
                    ("La cuenta", "Total a pagar en restaurante", null, "Nos trae la cuenta por favor", "Pedir el ticket al final", CardType.Vocabulario, []),
                    ("Reservar", "Apartar mesa o cita", null, "Quiero reservar para esta noche", "Asegurar una plaza", CardType.Vocabulario, []),
                    ("El horario", "Horas de apertura o trabajo", null, "Consulta el horario de mañana", "Revisar las horas disponibles", CardType.Vocabulario, []),
                    ("A tiempo", "Puntual, sin retraso", null, "Llegamos justo a tiempo hoy", "Llegar puntualmente", CardType.Frase, []),
                    ("Me gustaría", "Expresar un deseo amable", null, "Me gustaría aprender más idiomas", "Petición educada", CardType.Gramatica, []),
                    ("De acuerdo", "Aceptar una propuesta", null, "De acuerdo empezamos el lunes", "Mostrar conformidad", CardType.Frase, [])
                ], ["En el restaurante", "Agenda", "Acuerdos"]),
                ("Trabajo y proyectos", "Coordina tareas, plazos e informes claros.",
                [
                    ("Fecha límite", "Momento final de entrega", null, "La fecha límite es el viernes", "Tope para terminar", CardType.Vocabulario, []),
                    ("Prórroga", "Extensión de tiempo", null, "Necesitamos pedir una prórroga breve", "Solicitar más plazo", CardType.Vocabulario, []),
                    ("Resumen", "Síntesis de lo principal", null, "Prepara un resumen del informe", "Versión breve y clara", CardType.Vocabulario, []),
                    ("Propuesta", "Idea formal para evaluar", null, "Enviamos la propuesta por correo", "Planteamiento a revisar", CardType.Vocabulario, []),
                    ("Prioridad", "Lo más urgente e importante", null, "Esta tarea es nuestra prioridad", "Orden de importancia", CardType.Vocabulario, []),
                    ("Seguimiento", "Controlar el avance", null, "Haremos seguimiento la próxima semana", "Revisar el progreso", CardType.Vocabulario, [])
                ], ["Plazos", "Informes", "Planificación"])
            ]);

        AddMultiUnitCourse(store, now, "it", "Italiano práctico", "Vocabulario y frases reales para hablar, comer y viajar.", "Principiante",
            [
                ("Primeros pasos", "Saludos y fórmulas de cortesía.",
                [
                    ("Ciao", "Hola / Adiós informal", null, "Ciao come stai oggi", "Hola, ¿cómo estás hoy?", CardType.Vocabulario, []),
                    ("Grazie mille", "Muchas gracias", null, "Grazie mille per l'invito", "Muchas gracias por la invitación", CardType.Frase, []),
                    ("Per favore", "Por favor", null, "Un caffè macchiato per favore", "Un café cortado, por favor", CardType.Frase, []),
                    ("Buongiorno", "Buenos días", null, "Buongiorno a tutti quanti", "Buenos días a todos", CardType.Vocabulario, []),
                    ("Arrivederci", "Hasta la vista", null, "Arrivederci e buona giornata", "Hasta la vista y buen día", CardType.Vocabulario, []),
                    ("Mi chiamo", "Me llamo", null, "Mi chiamo Marta e studio", "Me llamo Marta y estudio", CardType.Frase, [])
                ], ["Saludos", "Presentarse", "Cortesía"]),
                ("Comida y ciudad", "Pide en una trattoria y orientate fácilmente.",
                [
                    ("Il conto", "La cuenta", null, "Possiamo avere il conto ora", "¿Podemos tener la cuenta ahora?", CardType.Vocabulario, []),
                    ("Acqua", "Agua", null, "Una bottiglia di acqua fresca", "Una botella de agua fresca", CardType.Vocabulario, []),
                    ("Quanto costa", "¿Cuánto cuesta?", null, "Scusi quanto costa questo libro", "Disculpe, ¿cuánto cuesta este libro?", CardType.Frase, []),
                    ("La stazione", "La estación", null, "La stazione è vicino al centro", "La estación está cerca del centro", CardType.Vocabulario, []),
                    ("A destra", "A la derecha", null, "Gira a destra dopo la piazza", "Gira a la derecha tras la plaza", CardType.Frase, []),
                    ("A sinistra", "A la izquierda", null, "Il museo è a sinistra", "El museo está a la izquierda", CardType.Frase, [])
                ], ["En la mesa", "Compras", "Direcciones"]),
                ("Planes y trabajo", "Habla de reuniones, fechas y acuerdos.",
                [
                    ("Riunione", "Reunión", null, "La riunione inizia alle nove", "La reunión empieza a las nueve", CardType.Vocabulario, []),
                    ("Scadenza", "Fecha límite", null, "Dobbiamo spostare la scadenza", "Debemos mover la fecha límite", CardType.Vocabulario, []),
                    ("Messaggio", "Mensaje", null, "Ti mando un messaggio domani", "Te mando un mensaje mañana", CardType.Vocabulario, []),
                    ("Progetto", "Proyecto", null, "Questo progetto è molto chiaro", "Este proyecto está muy claro", CardType.Vocabulario, []),
                    ("D'accordo", "De acuerdo", null, "D'accordo ci sentiamo venerdì", "De acuerdo, hablamos el viernes", CardType.Frase, []),
                    ("Relazione", "Informe", null, "Ho finito la relazione finale", "He terminado el informe final", CardType.Vocabulario, [])
                ], ["Reuniones", "Plazos", "Informes"])
            ]);

        AddMultiUnitCourse(store, now, "zh", "Chino inicial", "Hanzi simplificado, pinyin, trazos y expresiones reales.", "Principiante",
            [
                ("Saludos y caracteres", "Primeros hanzi con guía de trazo y pinyin.",
                [
                    ("你好", "Hola", "nǐ hǎo", "你 好", "Hola", CardType.Vocabulario, ["你: izquierda a derecha", "好: 女 primero, luego 子"]),
                    ("谢谢", "Gracias", "xièxie", "谢谢 你", "Gracias a ti", CardType.Vocabulario, ["谢: radical de palabra a la izquierda"]),
                    ("再见", "Adiós", "zàijiàn", "明天 再见", "Hasta mañana", CardType.Vocabulario, ["再: trazo horizontal superior primero"]),
                    ("请", "Por favor", "qǐng", "请 坐", "Siéntate por favor", CardType.Caracter, ["请: radical 讠 y parte derecha 青"]),
                    ("水", "Agua", "shuǐ", "我 想 喝 水", "Quiero beber agua", CardType.Caracter, ["Trazo vertical central primero", "Lateral izquierdo", "Dos trazos derechos"]),
                    ("我叫", "Me llamo", "wǒ jiào", "我叫 玛塔", "Me llamo Marta", CardType.Frase, ["我: trazo inclinado superior primero"])
                ], ["Saludos", "Cortesía", "Primeros hanzi"]),
                ("Comida y números", "Pide bebida, pregunta el precio y cuenta.",
                [
                    ("茶", "Té", "chá", "我 喝 茶", "Bebo té", CardType.Caracter, ["Radical superior de hierba 艹"]),
                    ("咖啡", "Café", "kāfēi", "一 杯 咖啡", "Una taza de café", CardType.Vocabulario, ["Radical 口 a la izquierda"]),
                    ("多少钱", "¿Cuánto cuesta?", "duōshao qián", "这个 多少钱", "¿Cuánto cuesta esto?", CardType.Frase, ["少 empieza con el vertical central"]),
                    ("一", "Uno", "yī", "一 杯 水", "Un vaso de agua", CardType.Caracter, ["Un único trazo horizontal"]),
                    ("二", "Dos", "èr", "二 月", "Febrero (mes dos)", CardType.Caracter, ["Dos trazos horizontales, inferior más largo"]),
                    ("三", "Tres", "sān", "三 个", "Tres unidades", CardType.Caracter, ["Horizontal corto, medio y largo"])
                ], ["Bebidas", "Precios", "Números"]),
                ("Viajes y agenda", "Orientación básica y horarios en ciudad.",
                [
                    ("车站", "Estación", "chēzhàn", "火车 车站", "Estación de tren", CardType.Vocabulario, ["车: trazo vertical al final"]),
                    ("今天", "Hoy", "jīntiān", "今天 很 好", "Hoy está muy bien", CardType.Vocabulario, ["今: techo inclinado superior"]),
                    ("明天", "Mañana", "míngtiān", "明天 见", "Nos vemos mañana", CardType.Vocabulario, ["明: sol 日 y luna 月"]),
                    ("工作", "Trabajo", "gōngzuò", "我 去 工作", "Voy a trabajar", CardType.Vocabulario, ["工: tres trazos simétricos"]),
                    ("时间", "Tiempo / hora", "shíjiān", "没有 时间", "No hay tiempo", CardType.Vocabulario, ["间: puerta 门 rodeando 日"]),
                    ("会议", "Reunión", "huìyì", "开始 会议", "Empezar la reunión", CardType.Vocabulario, ["会: techo superior primero"])
                ], ["Ciudad", "Días", "Trabajo"])
            ]);

        AddMultiUnitCourse(store, now, "ru", "Ruso inicial", "Alfabeto cirílico, transliteración y diálogos prácticos.", "Principiante",
            [
                ("Saludos y cirílico", "Primeras expresiones y letras clave.",
                [
                    ("Привет", "Hola (informal)", "privet", "Привет как дела", "Hola, ¿cómo estás?", CardType.Vocabulario, ["П: dos verticales y techo"]),
                    ("Спасибо", "Gracias", "spasibo", "Большое спасибо за помощь", "Muchas gracias por la ayuda", CardType.Vocabulario, ["С: curva abierta a la derecha"]),
                    ("Пожалуйста", "Por favor / De nada", "pozhaluysta", "Кофе пожалуйста", "Un café, por favor", CardType.Vocabulario, ["П: trazos rectos"]),
                    ("Да", "Sí", "da", "Да я понимаю", "Sí, entiendo", CardType.Vocabulario, ["Д: base con dos patas pequeñas"]),
                    ("Нет", "No", "net", "Нет спасибо", "No, gracias", CardType.Vocabulario, ["Н: dos verticales y puente"]),
                    ("Меня зовут", "Me llamo", "menya zovut", "Меня зовут Марта", "Me llamo Marta", CardType.Frase, ["М: curva interior en V"])
                ], ["Saludos", "Respuestas", "Presentarse"]),
                ("Café y compras", "Pide bebidas y pregunta por precios.",
                [
                    ("Вода", "Agua", "voda", "Стакан воды пожалуйста", "Un vaso de agua, por favor", CardType.Vocabulario, ["В: vertical y dos bucles"]),
                    ("Чай", "Té", "chay", "Горячий чай с лимоном", "Té caliente con limón", CardType.Vocabulario, ["Ч: curva izquierda y vertical"]),
                    ("Сколько стоит", "¿Cuánto cuesta?", "skolko stoit", "Сколько стоит билет", "¿Cuánto cuesta el billete?", CardType.Frase, ["С: trazo curvo abierto"]),
                    ("Счёт", "La cuenta", "schyot", "Принесите счёт пожалуйста", "Tráiganos la cuenta, por favor", CardType.Vocabulario, ["Щ: tres verticales con cola"]),
                    ("Сегодня", "Hoy", "segodnya", "Сегодня хорошая погода", "Hoy hace buen tiempo", CardType.Vocabulario, ["Т: techo horizontal arriba"]),
                    ("Завтра", "Mañana", "zavtra", "До встречи завтра", "Hasta mañana", CardType.Vocabulario, ["З: curva doble"])
                ], ["Bebidas", "Precios", "Tiempo"]),
                ("Ciudad y trabajo", "Transporte, reuniones y plazos.",
                [
                    ("Вокзал", "Estación de tren", "vokzal", "Где находится вокзал", "¿Dónde está la estación?", CardType.Vocabulario, ["К: vertical y dos diagonales"]),
                    ("Билет", "Billete", "bilet", "Мне нужен билет", "Necesito un billete", CardType.Vocabulario, ["Б: vertical y techo"]),
                    ("Встреча", "Reunión", "vstrecha", "Встреча начинается в десять", "La reunión empieza a las diez", CardType.Vocabulario, ["Р: vertical y bucle superior"]),
                    ("Срок", "Plazo", "srok", "Это наш главный срок", "Este es nuestro plazo principal", CardType.Vocabulario, ["О: óvalo cerrado"]),
                    ("Отчёт", "Informe", "otchyot", "Я пишу отчёт сейчас", "Estoy escribiendo el informe", CardType.Vocabulario, ["Ч: curva superior"]),
                    ("Договорились", "Trato hecho / De acuerdo", "dogovorilis", "Отлично договорились на пятницу", "Perfecto, quedamos el viernes", CardType.Frase, ["Д: base recta"])
                ], ["Transporte", "Reuniones", "Plazos"])
            ]);

        AddMultiUnitCourse(store, now, "ar", "Árabe inicial", "Escritura de derecha a izquierda (RTL), trazos y conversación.", "Principiante",
            [
                ("Saludos esenciales", "Expresiones de bienvenida y cortesía (RTL).",
                [
                    ("مرحبا", "Hola", "marhaban", "مرحبا كيف حالك", "Hola, ¿cómo estás?", CardType.Vocabulario, ["Se escribe de derecha a izquierda"]),
                    ("شكرا", "Gracias", "shukran", "شكرا جزيلا على مساعدتك", "Muchas gracias por tu ayuda", CardType.Vocabulario, ["ش lleva tres puntos arriba"]),
                    ("من فضلك", "Por favor", "min fadlik", "كوب ماء من فضلك", "Un vaso de agua, por favor", CardType.Frase, ["Empieza con م a la derecha"]),
                    ("نعم", "Sí", "na'am", "نعم أفهم جيدا", "Sí, entiendo bien", CardType.Vocabulario, ["ن tiene un punto arriba"]),
                    ("لا", "No", "la", "لا شكرا", "No, gracias", CardType.Vocabulario, ["Ligadura ل + ا"]),
                    ("اسمي", "Me llamo", "ismi", "اسمي مارتا", "Me llamo Marta", CardType.Frase, ["ا vertical inicial a la derecha"])
                ], ["Saludos", "Cortesía", "Presentarse"]),
                ("Bebidas y días", "Vocabulario para la mesa y organizar tu semana.",
                [
                    ("ماء", "Agua", "ma'", "أريد ماء باردا", "Quiero agua fría", CardType.Vocabulario, ["م inicial conectada a ا"]),
                    ("شاي", "Té", "shay", "شاي ساخن من فضلك", "Té caliente, por favor", CardType.Vocabulario, ["ش con tres puntos"]),
                    ("قهوة", "Café", "qahwa", "أشرب قهوة في الصباح", "Bebo café por la mañana", CardType.Vocabulario, ["ق con dos puntos arriba"]),
                    ("اليوم", "Hoy", "alyawm", "لدي اجتماع اليوم", "Tengo una reunión hoy", CardType.Vocabulario, ["ا ل inicial unida"]),
                    ("غدا", "Mañana", "ghadan", "أراك غدا صباحا", "Te veo mañana por la mañana", CardType.Vocabulario, ["غ con un punto arriba"]),
                    ("كم الثمن", "¿Cuánto cuesta?", "kam althaman", "كم الثمن من فضلك", "¿Cuánto cuesta, por favor?", CardType.Frase, ["ك al inicio"])
                ], ["Café y bebidas", "Días", "Precios"]),
                ("Viajes y trabajo", "Ubicación, reuniones y acuerdos.",
                [
                    ("محطة", "Estación", "mahatta", "أين محطة القطار", "¿Dónde está la estación de tren?", CardType.Vocabulario, ["م inicial a la derecha"]),
                    ("تذكرة", "Billete", "tadhkira", "أحتاج تذكرة سفر", "Necesito un billete de viaje", CardType.Vocabulario, ["ت con dos puntos"]),
                    ("اجتماع", "Reunión", "ijtima'", "يبدأ الاجتماع الآن", "La reunión empieza ahora", CardType.Vocabulario, ["ج con punto debajo"]),
                    ("موعد", "Plazo / cita", "maw'id", "نريد تغيير الموعد", "Queremos cambiar el plazo", CardType.Vocabulario, ["م inicial redonda"]),
                    ("تقرير", "Informe", "taqrir", "أكتب التقرير النهائي", "Escribo el informe final", CardType.Vocabulario, ["ر desciende suavemente"]),
                    ("موافق", "De acuerdo", "muwafiq", "أنا موافق على الخطة", "Estoy de acuerdo con el plan", CardType.Vocabulario, ["ف con un punto arriba"])
                ], ["Transporte", "Reuniones", "Acuerdos"])
            ]);
    }

    private static void AddEnglishCourse(SeedDataBuffer store, DateTimeOffset now)
    {
        const string courseId = "course-en";
        const string deckId = "deck-en-office";

        store.Decks.Add(new Deck
        {
            Id = deckId,
            LanguageCode = "en",
            Title = "Inglés completo: vida diaria, viajes y oficina",
            Description = "Cuatro unidades progresivas con vocabulario real y frases completas.",
            AuthorUserId = SystemUserId,
            Visibility = DeckVisibility.Publico,
            Origin = ContentOrigin.Oficial,
            Tags = ["saludos", "viajes", "oficina", "plazos"],
            CreatedAt = now.AddMonths(-6)
        });

        var cards = new List<Card>
        {
            // Unidad 1: Primeros pasos
            new() { Id = "en-c1", DeckId = deckId, LanguageCode = "en", Front = "Good morning, everyone", Back = "Buenos días a todos", ExampleSentence = "Good morning everyone thanks for joining", ExampleTranslation = "Buenos días a todos, gracias por unirse", Type = CardType.Frase, Tags = ["saludos"] },
            new() { Id = "en-c2", DeckId = deckId, LanguageCode = "en", Front = "Nice to meet you", Back = "Encantado de conocerte", ExampleSentence = "Nice to meet you in person", ExampleTranslation = "Encantado de conocerte en persona", Type = CardType.Frase, Tags = ["saludos"] },
            new() { Id = "en-c14", DeckId = deckId, LanguageCode = "en", Front = "How are you doing?", Back = "¿Qué tal te va?", ExampleSentence = "Hi Anna how are you doing today", ExampleTranslation = "Hola Anna, ¿qué tal te va hoy?", Type = CardType.Frase, Tags = ["saludos"] },
            new() { Id = "en-c15", DeckId = deckId, LanguageCode = "en", Front = "Excuse me", Back = "Disculpa / Perdón", ExampleSentence = "Excuse me where is the exit", ExampleTranslation = "Disculpe, ¿dónde está la salida?", Type = CardType.Vocabulario, Tags = ["cortesia"] },
            new() { Id = "en-c16", DeckId = deckId, LanguageCode = "en", Front = "Thank you so much", Back = "Muchas gracias", ExampleSentence = "Thank you so much for your help", ExampleTranslation = "Muchas gracias por tu ayuda", Type = CardType.Frase, Tags = ["cortesia"] },
            new() { Id = "en-c17", DeckId = deckId, LanguageCode = "en", Front = "See you tomorrow", Back = "Nos vemos mañana", ExampleSentence = "Have a great evening see you tomorrow", ExampleTranslation = "Que tengas buena tarde, nos vemos mañana", Type = CardType.Frase, Tags = ["despedidas"] },
            // Unidad 2: Vida diaria y viajes
            new() { Id = "en-c3", DeckId = deckId, LanguageCode = "en", Front = "Let's check the agenda", Back = "Revisemos el orden del día", ExampleSentence = "Let's check the agenda before we start", ExampleTranslation = "Revisemos el orden del día antes de empezar", Type = CardType.Frase, Tags = ["agenda"] },
            new() { Id = "en-c4", DeckId = deckId, LanguageCode = "en", Front = "Schedule a meeting", Back = "Programar una reunión", ExampleSentence = "Can we schedule a meeting for Tuesday", ExampleTranslation = "¿Podemos programar una reunión para el martes?", Type = CardType.Vocabulario, Tags = ["agenda"] },
            new() { Id = "en-c18", DeckId = deckId, LanguageCode = "en", Front = "Check the bill", Back = "Pedir la cuenta", ExampleSentence = "Could we have the bill please", ExampleTranslation = "¿Nos trae la cuenta, por favor?", Type = CardType.Frase, Tags = ["comida"] },
            new() { Id = "en-c19", DeckId = deckId, LanguageCode = "en", Front = "Window seat", Back = "Asiento de ventanilla", ExampleSentence = "I would prefer a window seat today", ExampleTranslation = "Preferiría un asiento de ventanilla hoy", Type = CardType.Vocabulario, Tags = ["viajes"] },
            new() { Id = "en-c20", DeckId = deckId, LanguageCode = "en", Front = "Boarding pass", Back = "Tarjeta de embarque", ExampleSentence = "Show your boarding pass at the gate", ExampleTranslation = "Muestra tu tarjeta de embarque en la puerta", Type = CardType.Vocabulario, Tags = ["viajes"] },
            new() { Id = "en-c21", DeckId = deckId, LanguageCode = "en", Front = "Book a table", Back = "Reservar una mesa", ExampleSentence = "We want to book a table for four", ExampleTranslation = "Queremos reservar una mesa para cuatro", Type = CardType.Frase, Tags = ["comida"] },
            // Unidad 3: En la oficina (coincide con prototipo HTML)
            new() { Id = "en-c5", DeckId = deckId, LanguageCode = "en", Front = "Please find attached", Back = "Adjunto te envío", ExampleSentence = "Please find attached the updated budget", ExampleTranslation = "Adjunto te envío el presupuesto actualizado", Type = CardType.Frase, Tags = ["correo"] },
            new() { Id = "en-c6", DeckId = deckId, LanguageCode = "en", Front = "Look forward to", Back = "Quedar a la espera de", ExampleSentence = "I look forward to your reply", ExampleTranslation = "Quedo a la espera de tu respuesta", Type = CardType.Gramatica, Tags = ["correo"] },
            new() { Id = "en-c7", DeckId = deckId, LanguageCode = "en", Front = "Deadline", Back = "Fecha límite / plazo", ExampleSentence = "We need to move the deadline to Friday", ExampleTranslation = "Necesitamos mover el plazo al viernes", Type = CardType.Vocabulario, Tags = ["plazos"] },
            new() { Id = "en-c8", DeckId = deckId, LanguageCode = "en", Front = "Negotiate a timeline", Back = "Negociar un calendario", ExampleSentence = "Let's negotiate a realistic timeline together", ExampleTranslation = "Negociemos juntos un calendario realista", Type = CardType.Frase, Tags = ["plazos"] },
            new() { Id = "en-c9", DeckId = deckId, LanguageCode = "en", Front = "Could we push it back?", Back = "¿Podríamos posponerlo?", ExampleSentence = "Could we push it back by two days", ExampleTranslation = "¿Podríamos posponerlo dos días?", Type = CardType.Frase, Tags = ["plazos"] },
            new() { Id = "en-c10", DeckId = deckId, LanguageCode = "en", Front = "Extension", Back = "Prórroga", ExampleSentence = "I would like to request an extension", ExampleTranslation = "Me gustaría solicitar una prórroga", Type = CardType.Vocabulario, Tags = ["prorroga"] },
            new() { Id = "en-c11", DeckId = deckId, LanguageCode = "en", Front = "Short notice", Back = "Poco tiempo de aviso", ExampleSentence = "Sorry for the short notice", ExampleTranslation = "Disculpa el poco tiempo de aviso", Type = CardType.Vocabulario, Tags = ["prorroga"] },
            new() { Id = "en-c12", DeckId = deckId, LanguageCode = "en", Front = "Executive summary", Back = "Resumen ejecutivo", ExampleSentence = "Start the report with an executive summary", ExampleTranslation = "Empieza el informe con un resumen ejecutivo", Type = CardType.Vocabulario, Tags = ["informe"] },
            new() { Id = "en-c13", DeckId = deckId, LanguageCode = "en", Front = "Key takeaways", Back = "Conclusiones principales", ExampleSentence = "Here are the key takeaways from the quarter", ExampleTranslation = "Estas son las conclusiones principales del trimestre", Type = CardType.Frase, Tags = ["informe"] },
            // Unidad 4: Presentaciones y acuerdos
            new() { Id = "en-c22", DeckId = deckId, LanguageCode = "en", Front = "Walk you through", Back = "Explicar paso a paso", ExampleSentence = "Let me walk you through the main figures", ExampleTranslation = "Déjame explicarte paso a paso las cifras", Type = CardType.Frase, Tags = ["presentaciones"] },
            new() { Id = "en-c23", DeckId = deckId, LanguageCode = "en", Front = "Feedback", Back = "Comentarios / retroalimentación", ExampleSentence = "We appreciate your honest feedback on this", ExampleTranslation = "Agradecemos tus comentarios sinceros sobre esto", Type = CardType.Vocabulario, Tags = ["presentaciones"] },
            new() { Id = "en-c24", DeckId = deckId, LanguageCode = "en", Front = "Next steps", Back = "Próximos pasos", ExampleSentence = "Let's agree on the next steps today", ExampleTranslation = "Acordemos hoy los próximos pasos", Type = CardType.Vocabulario, Tags = ["presentaciones"] },
            new() { Id = "en-c25", DeckId = deckId, LanguageCode = "en", Front = "Milestone", Back = "Hito importante", ExampleSentence = "Friday marks our first project milestone", ExampleTranslation = "El viernes marca nuestro primer hito", Type = CardType.Vocabulario, Tags = ["proyectos"] },
            new() { Id = "en-c26", DeckId = deckId, LanguageCode = "en", Front = "On the same page", Back = "De acuerdo / alineados", ExampleSentence = "We are all on the same page now", ExampleTranslation = "Ahora todos estamos alineados", Type = CardType.Frase, Tags = ["proyectos"] },
            new() { Id = "en-c27", DeckId = deckId, LanguageCode = "en", Front = "Follow up", Back = "Hacer seguimiento", ExampleSentence = "I will follow up next Monday morning", ExampleTranslation = "Haré seguimiento el próximo lunes", Type = CardType.Vocabulario, Tags = ["proyectos"] }
        };
        store.Cards.AddRange(cards);

        var unit1 = new Unit
        {
            Id = "en-u1", CourseId = courseId, Number = 1, Title = "Primeros pasos",
            Description = "Saludos, presentaciones y cortesía esencial.",
            Lessons =
            [
                new Lesson { Id = "en-u1-l1", UnitId = "en-u1", Order = 1, Title = "Saludos", TopicLower = "saludos", EstimatedMinutes = 5, IsMilestone = false, CardIds = ["en-c1", "en-c2", "en-c14"] },
                new Lesson { Id = "en-u1-l2", UnitId = "en-u1", Order = 2, Title = "Cortesía básica", TopicLower = "cortesía básica", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["en-c15", "en-c16", "en-c17"] },
                new Lesson { Id = "en-u1-l3", UnitId = "en-u1", Order = 3, Title = "Repaso inicial", TopicLower = "repaso inicial", EstimatedMinutes = 5, IsMilestone = false, CardIds = ["en-c1", "en-c14", "en-c16"] },
                new Lesson { Id = "en-u1-exam", UnitId = "en-u1", Order = 4, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["en-c1", "en-c2", "en-c14", "en-c15", "en-c16", "en-c17"] }
            ]
        };

        var unit2 = new Unit
        {
            Id = "en-u2", CourseId = courseId, Number = 2, Title = "Vida diaria y viajes",
            Description = "Organiza agendas, comidas y desplazamientos.",
            Lessons =
            [
                new Lesson { Id = "en-u2-l1", UnitId = "en-u2", Order = 1, Title = "Agenda y horarios", TopicLower = "agenda y horarios", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["en-c3", "en-c4"] },
                new Lesson { Id = "en-u2-l2", UnitId = "en-u2", Order = 2, Title = "En el restaurante", TopicLower = "en el restaurante", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["en-c18", "en-c21"] },
                new Lesson { Id = "en-u2-l3", UnitId = "en-u2", Order = 3, Title = "Aeropuerto y vuelos", TopicLower = "aeropuerto y vuelos", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["en-c19", "en-c20"] },
                new Lesson { Id = "en-u2-exam", UnitId = "en-u2", Order = 4, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["en-c3", "en-c4", "en-c18", "en-c19", "en-c20", "en-c21"] }
            ]
        };

        var unit3 = new Unit
        {
            Id = "en-u3", CourseId = courseId, Number = 3, Title = "En la oficina",
            Description = "Comunica plazos y acuerdos con claridad.",
            ExamTimeLimitSeconds = 300, ExamPassPercent = 70,
            Lessons =
            [
                new Lesson { Id = "saludos", UnitId = "en-u3", Order = 1, Title = "Saludos formales", TopicLower = "saludos formales", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["en-c1", "en-c2", "en-c16"] },
                new Lesson { Id = "reuniones", UnitId = "en-u3", Order = 2, Title = "Reuniones", TopicLower = "reuniones", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["en-c3", "en-c4", "en-c22"] },
                new Lesson { Id = "correo", UnitId = "en-u3", Order = 3, Title = "Correo electrónico", TopicLower = "correo electrónico", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["en-c5", "en-c6", "en-c27"] },
                new Lesson { Id = "plazos", UnitId = "en-u3", Order = 4, Title = "Negociar plazos", TopicLower = "negociar plazos", EstimatedMinutes = 8, IsMilestone = false, CardIds = ["en-c7", "en-c8", "en-c9"] },
                new Lesson { Id = "prorroga", UnitId = "en-u3", Order = 5, Title = "Pedir una prórroga", TopicLower = "pedir una prórroga", EstimatedMinutes = 8, IsMilestone = false, CardIds = ["en-c10", "en-c11", "en-c9"] },
                new Lesson { Id = "informe", UnitId = "en-u3", Order = 6, Title = "Escribir un informe", TopicLower = "escribir un informe", EstimatedMinutes = 9, IsMilestone = false, CardIds = ["en-c12", "en-c13", "en-c25"] },
                new Lesson { Id = "en-u3-exam", UnitId = "en-u3", Order = 7, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["en-c5", "en-c6", "en-c7", "en-c9", "en-c10", "en-c12"] }
            ]
        };

        var unit4 = new Unit
        {
            Id = "en-u4", CourseId = courseId, Number = 4, Title = "Presentaciones y acuerdos",
            Description = "Expón ideas, recoge comentarios y cierra compromisos.",
            ExamTimeLimitSeconds = 300, ExamPassPercent = 70,
            Lessons =
            [
                new Lesson { Id = "en-u4-l1", UnitId = "en-u4", Order = 1, Title = "Abrir la charla", TopicLower = "abrir la charla", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["en-c22", "en-c12", "en-c1"] },
                new Lesson { Id = "en-u4-l2", UnitId = "en-u4", Order = 2, Title = "Pedir feedback", TopicLower = "pedir feedback", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["en-c23", "en-c26"] },
                new Lesson { Id = "en-u4-l3", UnitId = "en-u4", Order = 3, Title = "Cerrar con acción", TopicLower = "cerrar con acción", EstimatedMinutes = 8, IsMilestone = false, CardIds = ["en-c24", "en-c25", "en-c27"] },
                new Lesson { Id = "en-u4-exam", UnitId = "en-u4", Order = 4, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["en-c22", "en-c23", "en-c24", "en-c25", "en-c26", "en-c27"] }
            ]
        };

        store.Courses.Add(new Course
        {
            Id = courseId, LanguageCode = "en", Title = "Inglés profesional",
            Description = "Comunicación clara para entornos de trabajo, viajes y día a día.",
            DescriptiveLevel = "Intermedio", AuthorUserId = SystemUserId, Status = CourseStatus.Publicado,
            Units = [unit1, unit2, unit3, unit4]
        });
    }

    private static void AddJapaneseCourse(SeedDataBuffer store, DateTimeOffset now)
    {
        const string courseId = "course-ja";
        const string deckId = "deck-ja-kana";

        store.Decks.Add(new Deck
        {
            Id = deckId, LanguageCode = "ja",
            Title = "Japonés esencial: kana, comida y ciudad",
            Description = "Cuatro unidades progresivas con hiragana, romaji y guía de trazos.",
            AuthorUserId = SystemUserId, Visibility = DeckVisibility.Publico, Origin = ContentOrigin.Oficial,
            Tags = ["hiragana", "saludos", "trazo", "viajes"],
            CreatedAt = now.AddMonths(-6)
        });

        var cards = new List<Card>
        {
            // Unidad 1: Vocales y saludos
            new() { Id = "ja-c1", DeckId = deckId, LanguageCode = "ja", Front = "あ", Back = "Vocal a", AuxiliaryReading = "a", ExampleSentence = "あさ", ExampleTranslation = "Mañana (asa)", Type = CardType.Caracter, Tags = ["hiragana"], StrokeHints = ["Trazo horizontal de izquierda a derecha", "Trazo vertical ligeramente curvo", "Lazo final en sentido horario"] },
            new() { Id = "ja-c2", DeckId = deckId, LanguageCode = "ja", Front = "い", Back = "Vocal i", AuxiliaryReading = "i", ExampleSentence = "いぬ", ExampleTranslation = "Perro (inu)", Type = CardType.Caracter, Tags = ["hiragana"], StrokeHints = ["Trazo izquierdo curvo con gancho", "Trazo derecho más corto"] },
            new() { Id = "ja-c3", DeckId = deckId, LanguageCode = "ja", Front = "う", Back = "Vocal u", AuxiliaryReading = "u", ExampleSentence = "うみ", ExampleTranslation = "Mar (umi)", Type = CardType.Caracter, Tags = ["hiragana"], StrokeHints = ["Pequeño trazo superior inclinado", "Arco inferior hacia la izquierda"] },
            new() { Id = "ja-c11", DeckId = deckId, LanguageCode = "ja", Front = "え", Back = "Vocal e", AuxiliaryReading = "e", ExampleSentence = "えき", ExampleTranslation = "Estación (eki)", Type = CardType.Caracter, Tags = ["hiragana"], StrokeHints = ["Trazo corto superior", "Zigzag suave hacia abajo"] },
            new() { Id = "ja-c12", DeckId = deckId, LanguageCode = "ja", Front = "お", Back = "Vocal o", AuxiliaryReading = "o", ExampleSentence = "おと", ExampleTranslation = "Sonido (oto)", Type = CardType.Caracter, Tags = ["hiragana"], StrokeHints = ["Horizontal, vertical con lazo y punto derecho"] },
            new() { Id = "ja-c4", DeckId = deckId, LanguageCode = "ja", Front = "こんにちは", Back = "Hola / Buenas tardes", AuxiliaryReading = "konnichiwa", ExampleSentence = "こんにちは げんき です か", ExampleTranslation = "Hola, ¿cómo estás?", Type = CardType.Frase, Tags = ["saludos"], StrokeHints = ["Practícalo sílaba a sílaba: こ・ん・に・ち・は"] },
            new() { Id = "ja-c5", DeckId = deckId, LanguageCode = "ja", Front = "ありがとう", Back = "Gracias", AuxiliaryReading = "arigatou", ExampleSentence = "きょう は ありがとう", ExampleTranslation = "Gracias por hoy", Type = CardType.Vocabulario, Tags = ["saludos"], StrokeHints = ["Mantén proporciones cuadradas en cada kana"] },
            new() { Id = "ja-c6", DeckId = deckId, LanguageCode = "ja", Front = "すみません", Back = "Disculpe / Perdón", AuxiliaryReading = "sumimasen", ExampleSentence = "すみません えき は どこ です か", ExampleTranslation = "Disculpe, ¿dónde está la estación?", Type = CardType.Frase, Tags = ["saludos"], StrokeHints = ["す comienza con trazo horizontal"] },
            // Unidad 2: Bebidas, comida y números
            new() { Id = "ja-c7", DeckId = deckId, LanguageCode = "ja", Front = "みず", Back = "Agua", AuxiliaryReading = "mizu", ExampleSentence = "みず を ください", ExampleTranslation = "Agua, por favor", Type = CardType.Vocabulario, Tags = ["comida"], StrokeHints = ["み tiene un lazo y un corte diagonal"] },
            new() { Id = "ja-c8", DeckId = deckId, LanguageCode = "ja", Front = "おちゃ", Back = "Té", AuxiliaryReading = "ocha", ExampleSentence = "あたたかい おちゃ です", ExampleTranslation = "Es té caliente", Type = CardType.Vocabulario, Tags = ["comida"], StrokeHints = ["や pequeño indica sílaba combinada"] },
            new() { Id = "ja-c13", DeckId = deckId, LanguageCode = "ja", Front = "ごはん", Back = "Arroz / Comida", AuxiliaryReading = "gohan", ExampleSentence = "ごはん を たべます", ExampleTranslation = "Como arroz / comida", Type = CardType.Vocabulario, Tags = ["comida"], StrokeHints = ["ご lleva dos marcas dakuten arriba"] },
            new() { Id = "ja-c9", DeckId = deckId, LanguageCode = "ja", Front = "いち", Back = "Uno (1)", AuxiliaryReading = "ichi", ExampleSentence = "いち じ です", ExampleTranslation = "Es la una", Type = CardType.Vocabulario, Tags = ["numeros"], StrokeHints = ["い + ち de izquierda a derecha"] },
            new() { Id = "ja-c10", DeckId = deckId, LanguageCode = "ja", Front = "に", Back = "Dos (2)", AuxiliaryReading = "ni", ExampleSentence = "りんご が に こ", ExampleTranslation = "Dos manzanas", Type = CardType.Vocabulario, Tags = ["numeros"], StrokeHints = ["Vertical izquierdo y dos horizontales derechos"] },
            new() { Id = "ja-c14", DeckId = deckId, LanguageCode = "ja", Front = "さん", Back = "Tres (3)", AuxiliaryReading = "san", ExampleSentence = "さん じ です", ExampleTranslation = "Son las tres", Type = CardType.Vocabulario, Tags = ["numeros"], StrokeHints = ["さ se traza arriba antes del arco"] },
            // Unidad 3: En la ciudad y viajes
            new() { Id = "ja-c15", DeckId = deckId, LanguageCode = "ja", Front = "えき", Back = "Estación", AuxiliaryReading = "eki", ExampleSentence = "えき は どこ です か", ExampleTranslation = "¿Dónde está la estación?", Type = CardType.Vocabulario, Tags = ["ciudad"], StrokeHints = ["き tiene dos trazos horizontales"] },
            new() { Id = "ja-c16", DeckId = deckId, LanguageCode = "ja", Front = "でんしゃ", Back = "Tren", AuxiliaryReading = "densha", ExampleSentence = "でんしゃ に のります", ExampleTranslation = "Subo al tren", Type = CardType.Vocabulario, Tags = ["ciudad"], StrokeHints = ["しゃ combina し + ゃ pequeño"] },
            new() { Id = "ja-c17", DeckId = deckId, LanguageCode = "ja", Front = "きっぷ", Back = "Billete", AuxiliaryReading = "kippu", ExampleSentence = "きっぷ を かいます", ExampleTranslation = "Compro un billete", Type = CardType.Vocabulario, Tags = ["ciudad"], StrokeHints = ["っ pequeño duplica la consonante p"] },
            new() { Id = "ja-c18", DeckId = deckId, LanguageCode = "ja", Front = "いくら", Back = "¿Cuánto cuesta?", AuxiliaryReading = "ikura", ExampleSentence = "これ は いくら です か", ExampleTranslation = "¿Cuánto cuesta esto?", Type = CardType.Frase, Tags = ["compras"], StrokeHints = ["い + く + ら en línea"] },
            // Unidad 4: Tiempo y trabajo
            new() { Id = "ja-c19", DeckId = deckId, LanguageCode = "ja", Front = "きょう", Back = "Hoy", AuxiliaryReading = "kyou", ExampleSentence = "きょう は いそがしい です", ExampleTranslation = "Hoy estoy ocupado", Type = CardType.Vocabulario, Tags = ["tiempo"], StrokeHints = ["きょ combina き + ょ"] },
            new() { Id = "ja-c20", DeckId = deckId, LanguageCode = "ja", Front = "あした", Back = "Mañana", AuxiliaryReading = "ashita", ExampleSentence = "あした かいぎ です", ExampleTranslation = "Mañana hay reunión", Type = CardType.Vocabulario, Tags = ["tiempo"], StrokeHints = ["あ + し + た"] },
            new() { Id = "ja-c21", DeckId = deckId, LanguageCode = "ja", Front = "しごと", Back = "Trabajo", AuxiliaryReading = "shigoto", ExampleSentence = "しごと を します", ExampleTranslation = "Hago mi trabajo", Type = CardType.Vocabulario, Tags = ["trabajo"], StrokeHints = ["し es una curva simple hacia arriba"] },
            new() { Id = "ja-c22", DeckId = deckId, LanguageCode = "ja", Front = "かいぎ", Back = "Reunión", AuxiliaryReading = "kaigi", ExampleSentence = "かいぎ は ごご です", ExampleTranslation = "La reunión es por la tarde", Type = CardType.Vocabulario, Tags = ["trabajo"], StrokeHints = ["ぎ lleva dakuten"] }
        };
        store.Cards.AddRange(cards);

        var unit1 = new Unit
        {
            Id = "ja-u1", CourseId = courseId, Number = 1, Title = "Primeros pasos",
            Description = "Vocales hiragana, saludos y cortesía esencial.",
            Lessons =
            [
                new Lesson { Id = "ja-u1-l1", UnitId = "ja-u1", Order = 1, Title = "Vocales あいう", TopicLower = "vocales hiragana", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["ja-c1", "ja-c2", "ja-c3"] },
                new Lesson { Id = "ja-u1-l2", UnitId = "ja-u1", Order = 2, Title = "Vocales えお", TopicLower = "vocales えお", EstimatedMinutes = 5, IsMilestone = false, CardIds = ["ja-c11", "ja-c12", "ja-c1"] },
                new Lesson { Id = "ja-u1-l3", UnitId = "ja-u1", Order = 3, Title = "Saludos básicos", TopicLower = "saludos básicos", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["ja-c4", "ja-c5", "ja-c6"] },
                new Lesson { Id = "ja-u1-exam", UnitId = "ja-u1", Order = 4, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["ja-c1", "ja-c2", "ja-c3", "ja-c4", "ja-c5", "ja-c6"] }
            ]
        };

        var unit2 = new Unit
        {
            Id = "ja-u2", CourseId = courseId, Number = 2, Title = "Comida y números",
            Description = "Pide bebidas, comida y cuenta hasta tres.",
            Lessons =
            [
                new Lesson { Id = "ja-u2-l1", UnitId = "ja-u2", Order = 1, Title = "Bebidas y arroz", TopicLower = "bebidas y arroz", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["ja-c7", "ja-c8", "ja-c13"] },
                new Lesson { Id = "ja-u2-l2", UnitId = "ja-u2", Order = 2, Title = "Primeros números", TopicLower = "primeros números", EstimatedMinutes = 5, IsMilestone = false, CardIds = ["ja-c9", "ja-c10", "ja-c14"] },
                new Lesson { Id = "ja-u2-exam", UnitId = "ja-u2", Order = 3, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["ja-c7", "ja-c8", "ja-c13", "ja-c9", "ja-c10", "ja-c14"] }
            ]
        };

        var unit3 = new Unit
        {
            Id = "ja-u3", CourseId = courseId, Number = 3, Title = "En la ciudad",
            Description = "Transporte, estaciones y compras básicas.",
            Lessons =
            [
                new Lesson { Id = "ja-u3-l1", UnitId = "ja-u3", Order = 1, Title = "Tren y estación", TopicLower = "tren y estación", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["ja-c15", "ja-c16", "ja-c17"] },
                new Lesson { Id = "ja-u3-l2", UnitId = "ja-u3", Order = 2, Title = "Preguntar precios", TopicLower = "preguntar precios", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["ja-c18", "ja-c6", "ja-c17"] },
                new Lesson { Id = "ja-u3-exam", UnitId = "ja-u3", Order = 3, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["ja-c15", "ja-c16", "ja-c17", "ja-c18"] }
            ]
        };

        var unit4 = new Unit
        {
            Id = "ja-u4", CourseId = courseId, Number = 4, Title = "Tiempo y trabajo",
            Description = "Días, reuniones y frases de oficina en japonés.",
            Lessons =
            [
                new Lesson { Id = "ja-u4-l1", UnitId = "ja-u4", Order = 1, Title = "Hoy y mañana", TopicLower = "hoy y mañana", EstimatedMinutes = 6, IsMilestone = false, CardIds = ["ja-c19", "ja-c20"] },
                new Lesson { Id = "ja-u4-l2", UnitId = "ja-u4", Order = 2, Title = "En el trabajo", TopicLower = "en el trabajo", EstimatedMinutes = 7, IsMilestone = false, CardIds = ["ja-c21", "ja-c22"] },
                new Lesson { Id = "ja-u4-exam", UnitId = "ja-u4", Order = 3, Title = "Hito: examen de unidad", TopicLower = "examen de unidad", EstimatedMinutes = 5, IsMilestone = true, CardIds = ["ja-c19", "ja-c20", "ja-c21", "ja-c22"] }
            ]
        };

        store.Courses.Add(new Course
        {
            Id = courseId, LanguageCode = "ja", Title = "Japonés desde cero",
            Description = "Hiragana, lectura romaji, trazos y frases cotidianas.",
            DescriptiveLevel = "Principiante", AuthorUserId = SystemUserId, Status = CourseStatus.Publicado,
            Units = [unit1, unit2, unit3, unit4]
        });
    }

    private static void AddMultiUnitCourse(
        SeedDataBuffer store,
        DateTimeOffset now,
        string langCode,
        string title,
        string description,
        string level,
        IReadOnlyList<(string UnitTitle, string UnitDesc, (string Front, string Back, string? Reading, string Example, string ExampleEs, CardType Type, string[] Hints)[] Cards, string[] LessonTitles)> unitSpecs)
    {
        var courseId = $"course-{langCode}";
        var deckId = $"deck-{langCode}-base";

        store.Decks.Add(new Deck
        {
            Id = deckId,
            LanguageCode = langCode,
            Title = title,
            Description = description,
            AuthorUserId = SystemUserId,
            Visibility = DeckVisibility.Publico,
            Origin = ContentOrigin.Oficial,
            Tags = ["inicial", "vocabulario", "viajes"],
            CreatedAt = now.AddMonths(-5)
        });

        var units = new List<Unit>();
        var cardCounter = 1;

        for (var uIdx = 0; uIdx < unitSpecs.Count; uIdx++)
        {
            var spec = unitSpecs[uIdx];
            var unitNumber = uIdx + 1;
            var unitId = $"{langCode}-u{unitNumber}";
            var unitCardIds = new List<string>();

            foreach (var e in spec.Cards)
            {
                var cardId = $"{langCode}-c{cardCounter++}";
                unitCardIds.Add(cardId);
                store.Cards.Add(new Card
                {
                    Id = cardId,
                    DeckId = deckId,
                    LanguageCode = langCode,
                    Front = e.Front,
                    Back = e.Back,
                    AuxiliaryReading = e.Reading,
                    ExampleSentence = e.Example,
                    ExampleTranslation = e.ExampleEs,
                    Type = e.Type,
                    Tags = [spec.UnitTitle.ToLowerInvariant()],
                    StrokeHints = [.. e.Hints]
                });
            }

            var lessons = new List<Lesson>();
            var chunkSize = Math.Max(2, (int)Math.Ceiling(unitCardIds.Count / (double)spec.LessonTitles.Length));
            for (var lIdx = 0; lIdx < spec.LessonTitles.Length; lIdx++)
            {
                var lessonCards = unitCardIds.Skip(lIdx * chunkSize).Take(chunkSize).ToList();
                if (lessonCards.Count == 0) lessonCards = unitCardIds.Take(2).ToList();
                lessons.Add(new Lesson
                {
                    Id = $"{unitId}-l{lIdx + 1}",
                    UnitId = unitId,
                    Order = lIdx + 1,
                    Title = spec.LessonTitles[lIdx],
                    TopicLower = spec.LessonTitles[lIdx].ToLowerInvariant(),
                    EstimatedMinutes = 5 + lIdx,
                    IsMilestone = false,
                    CardIds = lessonCards
                });
            }

            lessons.Add(new Lesson
            {
                Id = $"{unitId}-exam",
                UnitId = unitId,
                Order = lessons.Count + 1,
                Title = "Hito: examen de unidad",
                TopicLower = "examen de unidad",
                EstimatedMinutes = 5,
                IsMilestone = true,
                CardIds = unitCardIds
            });

            units.Add(new Unit
            {
                Id = unitId,
                CourseId = courseId,
                Number = unitNumber,
                Title = spec.UnitTitle,
                Description = spec.UnitDesc,
                ExamTimeLimitSeconds = 240,
                ExamPassPercent = 70,
                Lessons = lessons
            });
        }

        store.Courses.Add(new Course
        {
            Id = courseId,
            LanguageCode = langCode,
            Title = title,
            Description = description,
            DescriptiveLevel = level,
            AuthorUserId = SystemUserId,
            Status = CourseStatus.Publicado,
            Units = units
        });
    }

    private static void SeedMartaProgress(SeedDataBuffer store, DateTimeOffset now)
    {
        store.Enrollments.Add(new Enrollment
        {
            UserId = MartaUserId,
            CourseId = "course-en",
            LanguageCode = "en",
            Status = EnrollmentStatus.EnCurso,
            CurrentUnitNumber = 3,
            StartedAt = now.AddDays(-40)
        });

        store.Enrollments.Add(new Enrollment
        {
            UserId = MartaUserId,
            CourseId = "course-ja",
            LanguageCode = "ja",
            Status = EnrollmentStatus.EnCurso,
            CurrentUnitNumber = 1,
            StartedAt = now.AddDays(-10)
        });

        foreach (var lessonId in new[]
                 {
                     "en-u1-l1", "en-u1-l2", "en-u1-l3", "en-u1-exam",
                     "en-u2-l1", "en-u2-l2", "en-u2-l3", "en-u2-exam",
                     "saludos", "reuniones", "correo"
                 })
        {
            store.LessonProgresses.Add(new LessonProgress
            {
                UserId = MartaUserId,
                LessonId = lessonId,
                Completed = true,
                BestScorePercent = 90,
                ActivitiesCompleted = 2,
                CompletedAt = now.AddDays(-2)
            });
        }

        store.CardProgresses.AddRange(
        [
            new CardProgress { UserId = MartaUserId, CardId = "en-c1", State = SrsState.Dominada, EaseFactor = 2.6, IntervalDays = 25, Repetitions = 5, DueAt = now.AddDays(10), LastReviewedAt = now.AddDays(-15) },
            new CardProgress { UserId = MartaUserId, CardId = "en-c2", State = SrsState.EnRepaso, EaseFactor = 2.5, IntervalDays = 6, Repetitions = 2, DueAt = now.AddHours(-2), LastReviewedAt = now.AddDays(-6) },
            new CardProgress { UserId = MartaUserId, CardId = "en-c3", State = SrsState.EnRepaso, EaseFactor = 2.4, IntervalDays = 4, Repetitions = 2, DueAt = now.AddHours(-1), LastReviewedAt = now.AddDays(-4) },
            new CardProgress { UserId = MartaUserId, CardId = "en-c5", State = SrsState.EnAprendizaje, EaseFactor = 2.1, IntervalDays = 1, Repetitions = 1, Lapses = 2, DueAt = now.AddMinutes(-30), LastReviewedAt = now.AddDays(-1) },
            new CardProgress { UserId = MartaUserId, CardId = "en-c7", State = SrsState.Nueva, EaseFactor = 2.5, IntervalDays = 0, Repetitions = 0, DueAt = now }
        ]);
    }

    private static void SeedDailyChallenges(SeedDataBuffer store, DateOnly today)
    {
        var challenges = new (string Lang, string Title, string Prompt, string[] Expected, string Translation)[]
        {
            ("en", "Ordena la frase correcta", "Ordena las palabras para decir «Necesitamos mover el plazo al viernes».", ["We", "need", "to", "move", "the", "deadline", "to", "Friday"], "Necesitamos mover el plazo al viernes"),
            ("fr", "Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por tu ayuda».", ["Merci", "beaucoup", "pour", "votre", "aide"], "Muchas gracias por tu ayuda"),
            ("es", "Ordena la frase correcta", "Ordena las palabras para decir «La fecha límite es el viernes».", ["La", "fecha", "límite", "es", "el", "viernes"], "La fecha límite es el viernes"),
            ("it", "Ordena la frase correcta", "Ordena las palabras para decir «¿Podemos tener la cuenta ahora?».", ["Possiamo", "avere", "il", "conto", "ora"], "¿Podemos tener la cuenta ahora?"),
            ("ja", "Ordena la frase correcta", "Ordena las piezas para pedir agua en japonés.", ["みず", "を", "ください"], "Agua, por favor"),
            ("zh", "Ordena la frase correcta", "Ordena las piezas para decir «Quiero beber agua».", ["我", "想", "喝", "水"], "Quiero beber agua"),
            ("ru", "Ordena la frase correcta", "Ordena las palabras para decir «Muchas gracias por la ayuda».", ["Большое", "спасибо", "за", "помощь"], "Muchas gracias por la ayuda"),
            ("ar", "Ordena la frase correcta", "Ordena las palabras para decir «Un vaso de agua, por favor».", ["كوب", "ماء", "من", "فضلك"], "Un vaso de agua, por favor")
        };

        foreach (var (lang, title, prompt, expected, translation) in challenges)
        {
            var shuffled = expected.Length >= 2
                ? expected.Skip(1).Reverse().Append(expected[0]).ToList()
                : expected.ToList();

            store.DailyChallenges.Add(new DailyChallengeRecord
            {
                Id = $"dc-{lang}-{today:yyyyMMdd}",
                LanguageCode = lang,
                Date = today,
                Title = title,
                Minutes = 3,
                RewardXp = new Xp(15),
                Prompt = prompt,
                Tokens = shuffled,
                ExpectedOrder = [.. expected],
                Translation = translation
            });
        }
    }
}
