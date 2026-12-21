using Tilde.Api.Domain;

namespace Tilde.Api.Data;

/// <summary>
/// Unidades de gramática aplicada y nivel avanzado para los 8 cursos oficiales.
/// </summary>
public static class SeedDataAdvanced
{
    public static void Apply(SeedDataBuffer store)
    {
        AddUnits(store, "en",
        [
            ("Gramática: matices y condicionales", "Conectores, hipótesis y tiempos compuestos en contexto.",
            [
                ("Provided that", "Siempre que / a condición de que", null, "We launch provided that tests pass", "Lanzamos siempre que pasen las pruebas", CardType.Gramatica, []),
                ("Had it not been for", "De no haber sido por", null, "Had it not been for your help we would have delayed", "De no haber sido por tu ayuda nos habríamos retrasado", CardType.Gramatica, []),
                ("Seldom do we", "Pocas veces / rara vez", null, "Seldom do we see such clarity", "Rara vez vemos tanta claridad", CardType.Gramatica, []),
                ("Albeit", "Aunque / si bien", null, "The fix is small albeit critical", "El arreglo es pequeño aunque crítico", CardType.Gramatica, []),
                ("Notwithstanding", "A pesar de / no obstante", null, "Notwithstanding the risk we proceeded", "A pesar del riesgo avanzamos", CardType.Gramatica, []),
                ("Were we to", "Si llegáramos a (condicional formal)", null, "Were we to scale we would shard", "Si llegáramos a escalar fragmentaríamos", CardType.Gramatica, [])
            ], ["Condicionales", "Inversión y énfasis", "Conectores formales"]),

            ("Registro avanzado: crisis y ética", "Argumentación, gobernanza y negociación de alto impacto.",
            [
                ("Accountability", "Rendición de cuentas", null, "Clear accountability prevents incidents", "La rendición de cuentas clara evita incidentes", CardType.Vocabulario, []),
                ("Mitigation plan", "Plan de mitigación", null, "Activate the mitigation plan now", "Activa el plan de mitigación ya", CardType.Vocabulario, []),
                ("Precedent", "Precedente", null, "This ruling sets a precedent", "Este fallo sienta un precedente", CardType.Vocabulario, []),
                ("Nuance", "Matiz", null, "Translate the legal nuance accurately", "Traduce el matiz legal con precisión", CardType.Vocabulario, []),
                ("Concede a point", "Dar la razón en un punto", null, "I concede that point on latency", "Te doy la razón en ese punto de latencia", CardType.Frase, []),
                ("Root cause", "Causa raíz", null, "Document the root cause postmortem", "Documenta la causa raíz en el postmortem", CardType.Vocabulario, [])
            ], ["Postmortem", "Debate", "Gobernanza"])
        ]);

        AddUnits(store, "ja",
        [
            ("Gramática: partículas y registro", "Matices de cortesía, condición y causa.",
            [
                ("〜てもいい", "Puede que / está bien si", "te mo ii", "しゃしん を とっても いい です か", "¿Puedo sacar una foto?", CardType.Gramatica, []),
                ("〜なければならない", "Tener que / ser obligatorio", "nakereba naranai", "きょう じゅう に おくらなければならない", "Tengo que enviarlo hoy", CardType.Gramatica, []),
                ("〜のに", "A pesar de que (con frustración)", "noni", "れんしゅう した のに むずかしい", "A pesar de haber practicado, es difícil", CardType.Gramatica, []),
                ("〜ば〜ほど", "Cuanto más..., más...", "ba hodo", "よむ ほど わかる", "Cuanto más lees, más entiendes", CardType.Gramatica, []),
                ("けいご", "Lenguaje honorífico (keigo)", "keigo", "かいぎ で けいご を つかう", "Usar lenguaje honorífico en la reunión", CardType.Vocabulario, []),
                ("たとえば", "Por ejemplo", "tatoeba", "たとえば この ほうほう", "Por ejemplo, este método", CardType.Gramatica, [])
            ], ["Permiso y deber", "Contraste y proporción", "Cortesía keigo"]),

            ("Nivel avanzado: ensayo y debate", "Expresión formal, hipótesis y síntesis.",
            [
                ("けんかい", "Postura / opinión formal", "kenkai", "せんもんか の けんかい", "La postura del especialista", CardType.Vocabulario, []),
                ("こんきょ", "Fundamento / evidencia", "konkyo", "データ に もとづく こんきょ", "Evidencia basada en datos", CardType.Vocabulario, []),
                ("かいぜん", "Mejora continua", "kaizen", "プロセス を かいぜん する", "Mejorar el proceso", CardType.Vocabulario, []),
                ("きょうゆう", "Compartir (información)", "kyouyuu", "しりょう を きょうゆう する", "Compartir el material", CardType.Vocabulario, []),
                ("せきにん", "Responsabilidad", "sekinin", "さいしゅうてきな せきにん", "Responsabilidad final", CardType.Vocabulario, []),
                ("けつろん", "Conclusión", "ketsuron", "けつろん を まとめる", "Resumir la conclusión", CardType.Vocabulario, [])
            ], ["Argumentos", "Análisis", "Cierre formal"])
        ]);

        AddUnits(store, "fr",
        [
            ("Gramática: subjonctif y nuances", "Hipótesis, concesión y subordinación.",
            [
                ("Bien que", "Aunque (+ subjuntivo)", null, "Bien que ce soit long c'est utile", "Aunque sea largo, es útil", CardType.Gramatica, []),
                ("À condition que", "Siempre que / a condición de que", null, "On avance à condition que tout soit prêt", "Avanzamos siempre que todo esté listo", CardType.Gramatica, []),
                ("Pourtant", "Sin embargo / no obstante", null, "C'est cher pourtant fiable", "Es caro, sin embargo fiable", CardType.Gramatica, []),
                ("D'ailleurs", "Por cierto / además", null, "D'ailleurs j'ai envoyé le lien", "Por cierto, ya envié el enlace", CardType.Gramatica, []),
                ("En revanche", "En cambio", null, "En revanche le délai est court", "En cambio, el plazo es corto", CardType.Gramatica, []),
                ("Il faudrait", "Haría falta / convendría", null, "Il faudrait vérifier les chiffres", "Convendría revisar las cifras", CardType.Gramatica, [])
            ], ["Subjuntivo", "Conectores", "Recomendación"]),

            ("Niveau avancé: débat et stratégie", "Síntesis, gobernanza y negociación.",
            [
                ("Un compromis", "Un compromiso", null, "Nous avons trouvé un compromis", "Encontramos un compromiso", CardType.Vocabulario, []),
                ("La gouvernance", "La gobernanza", null, "La gouvernance des données compte", "La gobernanza de datos importa", CardType.Vocabulario, []),
                ("Une nuance", "Un matiz", null, "Attention à cette nuance juridique", "Cuidado con ese matiz jurídico", CardType.Vocabulario, []),
                ("Faire valoir", "Hacer valer", null, "Il faut faire valoir nos critères", "Hay que hacer valer nuestros criterios", CardType.Frase, []),
                ("Un bilan", "Un balance / evaluación", null, "Faisons le bilan du trimestre", "Hagamos balance del trimestre", CardType.Vocabulario, []),
                ("La fiabilité", "La fiabilidad", null, "La fiabilité du système est haute", "La fiabilidad del sistema es alta", CardType.Vocabulario, [])
            ], ["Negociación", "Evaluación", "Estrategia"])
        ]);

        AddUnits(store, "es",
        [
            ("Gramática: subjuntivo y conectores", "Matices modales, concesión y precisión.",
            [
                ("A pesar de que", "Conector concesivo", null, "A pesar de que llueve salimos", "Conector para contrastar hechos", CardType.Gramatica, []),
                ("Salvo que", "Excepción condicional", null, "Salvo que haya aviso seguimos", "Marcar una salvedad", CardType.Gramatica, []),
                ("No obstante", "Marcador formal de contraste", null, "No obstante conviene revisar", "Oponer un argumento con formalidad", CardType.Gramatica, []),
                ("Cuanto antes", "Expresión temporal de urgencia", null, "Responde cuanto antes por favor", "Pedir rapidez", CardType.Gramatica, []),
                ("En función de", "Dependencia de criterio", null, "Decidimos en función del presupuesto", "Condicionar a un factor", CardType.Gramatica, []),
                ("Cabe destacar", "Fórmula expositiva", null, "Cabe destacar este avance", "Resaltar un dato clave", CardType.Frase, [])
            ], ["Concesivas", "Condicionales", "Marcadores"]),

            ("Nivel avanzado: debate y análisis", "Registro culto, ética y síntesis.",
            [
                ("Matiz", "Diferencia sutil de sentido", null, "Ese matiz cambia la interpretación", "Precisión léxica", CardType.Vocabulario, []),
                ("Criterio", "Norma o regla de decisión", null, "Definimos un criterio objetivo", "Base de evaluación", CardType.Vocabulario, []),
                ("Viabilidad", "Posibilidad real de ejecución", null, "Analiza la viabilidad técnica", "Factibilidad", CardType.Vocabulario, []),
                ("Contrapartida", "Consecuencia o coste asociado", null, "Toda mejora tiene contrapartida", "Efecto compensatorio", CardType.Vocabulario, []),
                ("Consenso", "Acuerdo generalizado", null, "Buscamos consenso en el comité", "Convergencia", CardType.Vocabulario, []),
                ("Sintetizar", "Reducir a lo esencial", null, "Conviene sintetizar las conclusiones", "Resumir con rigor", CardType.Vocabulario, [])
            ], ["Argumentación", "Evaluación", "Síntesis"])
        ]);

        AddUnits(store, "it",
        [
            ("Grammatica: congiuntivo e nessi", "Ipotesi, concessioni e registro formale.",
            [
                ("Sebbene", "Aunque (+ congiuntivo)", null, "Sebbene sia tardi partiamo", "Aunque sea tarde, salimos", CardType.Gramatica, []),
                ("Purché", "Siempre que (+ congiuntivo)", null, "Accetto purché sia chiaro", "Acepto siempre que sea claro", CardType.Gramatica, []),
                ("Invece", "En cambio", null, "Invece oggi lavoriamo da casa", "En cambio, hoy trabajamos desde casa", CardType.Gramatica, []),
                ("Comunque", "De todos modos", null, "Comunque inviamo la bozza", "De todos modos enviamos el borrador", CardType.Gramatica, []),
                ("A seconda di", "Según / en función de", null, "Scegliamo a seconda del budget", "Elegimos según el presupuesto", CardType.Gramatica, []),
                ("Bisognerebbe", "Convendría / habría que", null, "Bisognerebbe testare prima", "Convendría probar antes", CardType.Gramatica, [])
            ], ["Congiuntivo", "Connettori", "Ipotesi"]),

            ("Livello avanzato: dibattito e analisi", "Sintesi, etica e negoziazione.",
            [
                ("Il compromesso", "El compromiso", null, "Abbiamo raggiunto un compromesso", "Alcanzamos un compromiso", CardType.Vocabulario, []),
                ("La sfumatura", "El matiz", null, "Cogli questa sfumatura tecnica", "Capta este matiz técnico", CardType.Vocabulario, []),
                ("La fattibilità", "La viabilidad", null, "Verifichiamo la fattibilità", "Verificamos la viabilidad", CardType.Vocabulario, []),
                ("Il bilancio", "El balance", null, "Il bilancio annuale è positivo", "El balance anual es positivo", CardType.Vocabulario, []),
                ("Sostenere", "Defender una tesis", null, "Sosteniamo questa proposta", "Defendemos esta propuesta", CardType.Vocabulario, []),
                ("La trasparenza", "La transparencia", null, "La trasparenza è essenziale", "La transparencia es esencial", CardType.Vocabulario, [])
            ], ["Argomentazione", "Valutazione", "Strategia"])
        ]);

        AddUnits(store, "zh",
        [
            ("语法：关联词与假设", "Conectores complejos y matices en chino.",
            [
                ("虽然……但是……", "Aunque..., pero...", "suīrán... dànshì...", "虽然 累 但是 值得", "Aunque cansa, vale la pena", CardType.Gramatica, []),
                ("只要……就……", "Siempre que..., entonces...", "zhǐyào... jiù...", "只要 通过 就 发布", "Siempre que pase, se publica", CardType.Gramatica, []),
                ("不仅……而且……", "No solo..., sino también...", "bùjǐn... érqiě...", "不仅 快 而且 稳", "No solo rápido, sino estable", CardType.Gramatica, []),
                ("然而", "Sin embargo (formal)", "rán'ér", "然而 风险 仍 在", "Sin embargo, el riesgo sigue ahí", CardType.Gramatica, []),
                ("根据", "Según / en base a", "gēnjù", "根据 数据 调整", "Ajustar según los datos", CardType.Gramatica, []),
                ("也许", "Quizá / tal vez", "yěxǔ", "也许 明天 会 雨", "Quizá mañana llueva", CardType.Gramatica, [])
            ], ["Concesión", "Condición", "Énfasis"]),

            ("高级：辩论与治理", "Análisis, ética y negociación.",
            [
                ("妥协", "Compromiso / concesión", "tuǒxié", "达成 妥协", "Alcanzar un compromiso", CardType.Vocabulario, []),
                ("可行性", "Viabilidad", "kěxíngxìng", "评估 可行性", "Evaluar la viabilidad", CardType.Vocabulario, []),
                ("责任", "Responsabilidad", "zérèn", "明确 责任", "Clarificar responsabilidades", CardType.Vocabulario, []),
                ("细节", "Detalle / matiz", "xìjié", "注意 细节", "Atención a los detalles", CardType.Vocabulario, []),
                ("总结", "Resumen / síntesis", "zǒngjié", "做 阶段 总结", "Hacer un resumen de etapa", CardType.Vocabulario, []),
                ("共识", "Consenso", "gòngshí", "形成 共识", "Formar consenso", CardType.Vocabulario, [])
            ], ["Debate", "Evaluación", "Gobernanza"])
        ]);

        AddUnits(store, "ru",
        [
            ("Грамматика: союзы и условия", "Conectores, hipótesis y matices en ruso.",
            [
                ("Несмотря на", "A pesar de", "nesmotrya na", "Несмотря на риск идём", "A pesar del riesgo avanzamos", CardType.Gramatica, []),
                ("При условии что", "A condición de que", "pri uslovii chto", "При условии что готово", "A condición de que esté listo", CardType.Gramatica, []),
                ("Однако", "Sin embargo / no obstante", "odnako", "Однако есть нюанс", "Sin embargo, hay un matiz", CardType.Gramatica, []),
                ("В зависимости от", "En función de", "v zavisimosti ot", "В зависимости от задачи", "En función de la tarea", CardType.Gramatica, []),
                ("Тем не менее", "No obstante", "tem ne meneye", "Тем не менее проверим", "No obstante, comprobaremos", CardType.Gramatica, []),
                ("Стоило бы", "Convendría", "stoilo by", "Стоило бы уточнить", "Convendría precisar", CardType.Gramatica, [])
            ], ["Условия", "Контраст", "Рекомендации"]),

            ("Продвинутый уровень: анализ", "Debate, ética y síntesis formal.",
            [
                ("Компромисс", "Compromiso", "kompromiss", "Найти компромисс", "Encontrar un compromiso", CardType.Vocabulario, []),
                ("Нюанс", "Matiz", "nyuans", "Важный нюанс", "Un matiz importante", CardType.Vocabulario, []),
                ("Целесообразность", "Viabilidad / conveniencia", "tselesoobraznost", "Оценка целесообразности", "Evaluación de viabilidad", CardType.Vocabulario, []),
                ("Ответственность", "Responsabilidad", "otvetstvennost", "Зона ответственности", "Área de responsabilidad", CardType.Vocabulario, []),
                ("Консенсус", "Consenso", "konsensus", "Достичь консенсуса", "Alcanzar consenso", CardType.Vocabulario, []),
                ("Обобщить", "Sintetizar", "obobshchit", "Обобщить итоги", "Sintetizar los resultados", CardType.Vocabulario, [])
            ], ["Аргументы", "Оценка", "Итоги"])
        ]);

        AddUnits(store, "ar",
        [
            ("النحو: الروابط والشروط", "Conectores, condición y matices (RTL).",
            [
                ("رغم أن", "A pesar de que", "raghma anna", "رغم أن الوقت ضيق", "A pesar de que el tiempo es corto", CardType.Gramatica, []),
                ("بشرط أن", "A condición de que", "bisharti an", "بشرط أن يكتمل", "A condición de que se complete", CardType.Gramatica, []),
                ("ومع ذلك", "Sin embargo / no obstante", "wa ma'a dhalik", "ومع ذلك نراجع", "Sin embargo, revisamos", CardType.Gramatica, []),
                ("بحسب", "Según / en función de", "bihasab", "بحسب الميزانية", "Según el presupuesto", CardType.Gramatica, []),
                ("من الأفضل", "Sería preferible", "min al-afdal", "من الأفضل التأكد", "Es preferible confirmar", CardType.Gramatica, []),
                ("لا سيما", "Especialmente / sobre todo", "la siyyama", "لا سيما في الأمان", "Especialmente en seguridad", CardType.Gramatica, [])
            ], ["الشروط", "الاستدراك", "الأسلوب"]),

            ("المستوى المتقدم: النقاش والتحليل", "Debate, gobernanza y síntesis.",
            [
                ("تسوية", "Compromiso / acuerdo", "taswiya", "التوصل إلى تسوية", "Llegar a un acuerdo", CardType.Vocabulario, []),
                ("دقة", "Matiz / precisión", "diqqa", "دقة المصطلح", "Precisión del término", CardType.Vocabulario, []),
                ("جدوى", "Viabilidad", "jadwa", "دراسة الجدوى", "Estudio de viabilidad", CardType.Vocabulario, []),
                ("مساءلة", "Rendición de cuentas", "musa'ala", "مبدأ المساءلة", "Principio de rendición de cuentas", CardType.Vocabulario, []),
                ("توافق", "Consenso", "tawafuq", "توافق الآراء", "Consenso de opiniones", CardType.Vocabulario, []),
                ("خلاصة", "Síntesis / conclusión", "khulasa", "خلاصة التقرير", "Conclusión del informe", CardType.Vocabulario, [])
            ], ["الحجج", "التقييم", "الخلاصة"])
        ]);
    }

    private static void AddUnits(
        SeedDataBuffer store,
        string langCode,
        IReadOnlyList<(string UnitTitle, string UnitDesc, (string Front, string Back, string? Reading, string Example, string ExampleEs, CardType Type, string[] Hints)[] Cards, string[] LessonTitles)> unitSpecs)
    {
        var course = store.Courses.FirstOrDefault(c => c.LanguageCode == langCode);
        var deck = store.Decks.FirstOrDefault(d => d.LanguageCode == langCode);
        if (course is null || deck is null) return;

        var nextUnitNumber = course.Units.Count == 0 ? 1 : course.Units.Max(u => u.Number) + 1;
        var cardCounter = store.Cards.Count(c => c.LanguageCode == langCode) + 500;

        foreach (var spec in unitSpecs)
        {
            var unitNumber = nextUnitNumber++;
            var unitId = $"{langCode}-u{unitNumber}";
            var unitCardIds = new List<string>();

            foreach (var e in spec.Cards)
            {
                var cardId = $"{langCode}-ca{cardCounter++}";
                unitCardIds.Add(cardId);
                store.Cards.Add(new Card
                {
                    Id = cardId,
                    DeckId = deck.Id,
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
                    EstimatedMinutes = 8 + lIdx,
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
                EstimatedMinutes = 7,
                IsMilestone = true,
                CardIds = unitCardIds
            });

            course.Units.Add(new Unit
            {
                Id = unitId,
                CourseId = course.Id,
                Number = unitNumber,
                Title = spec.UnitTitle,
                Description = spec.UnitDesc,
                ExamTimeLimitSeconds = 300,
                ExamPassPercent = 75,
                Lessons = lessons
            });
        }
    }
}