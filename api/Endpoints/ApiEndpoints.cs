using Tilde.Api.Contracts;
using Tilde.Api.Services;

namespace Tilde.Api.Endpoints;

public static class ApiEndpoints
{
    public static void MapTildeEndpoints(this WebApplication app)
    {
        app.MapGet("/health", () => TypedResults.Ok(new HealthResponse("ok")))
            .WithName("GetHealth")
            .WithTags("Sistema")
            .WithSummary("Comprueba que la API está en marcha.");

        var v1 = app.MapGroup("/api/v1");

        MapUser(v1);
        MapCourses(v1);
        MapStudy(v1);
        MapActivities(v1);
        MapExams(v1);
        MapGamification(v1);
    }

    private static void MapUser(RouteGroupBuilder v1)
    {
        var group = v1.MapGroup("/me").WithTags("Usuario");

        group.MapGet("/", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetCurrentUserAsync(ct)))
            .WithName("GetCurrentUser")
            .WithSummary("Resumen del usuario actual (nombre, racha, créditos y rol).");

        group.MapGet("/settings", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetSettingsAsync(ct)))
            .WithName("GetUserSettings")
            .WithSummary("Preferencias del usuario (tema, meta diaria, zona horaria, concentración).");

        group.MapPatch("/settings", async (UpdateUserSettingsRequest request, UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.UpdateSettingsAsync(request, ct)))
            .WithName("UpdateUserSettings")
            .WithSummary("Actualiza las preferencias del usuario.");

        group.MapGet("/profile", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetProfileAsync(ct)))
            .WithName("GetUserProfile")
            .WithSummary("Mi perfil: resumen, estadísticas, Mis cursos y Logros.");

        group.MapGet("/dashboard", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetDashboardAsync(ct)))
            .WithName("GetUserDashboard")
            .WithSummary("Dashboard del usuario con rendimiento, dominio SRS y puntos débiles.");

        group.MapGet("/badges", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetBadgesAsync(ct)))
            .WithName("GetUserBadges")
            .WithSummary("Catálogo de medallas con estado de desbloqueo del usuario.");
    }

    private static void MapCourses(RouteGroupBuilder v1)
    {
        v1.MapGet("/languages", async (CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetLanguagesAsync(ct)))
            .WithName("GetLanguages")
            .WithTags("Idiomas")
            .WithSummary("Lista los 8 idiomas soportados con escritura, dirección y actividades aplicables.");

        var group = v1.MapGroup("/courses").WithTags("Cursos");

        group.MapGet("/", async (CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetCoursesAsync(ct)))
            .WithName("GetCourses")
            .WithSummary("Lista todos los cursos publicados y el progreso del usuario si tiene sesión.");

        group.MapPost("/{lang}/start", async (string lang, CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.StartCourseAsync(lang, ct)))
            .WithName("StartCourse")
            .WithSummary("Empieza un curso nuevo en la Unidad 1.");

        group.MapGet("/{lang}/unit", async (string lang, CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetCurrentUnitAsync(lang, ct)))
            .WithName("GetCurrentUnit")
            .WithSummary("Unidad actual y ruta de nodos del curso.");

        group.MapGet("/{lang}/units", async (string lang, CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetUnitsAsync(lang, ct)))
            .WithName("GetCourseUnits")
            .WithSummary("Todas las unidades de un curso con estado de desbloqueo.");

        group.MapGet("/{lang}/lessons/{lessonId}", async (string lang, string lessonId, CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetLessonDetailAsync(lang, lessonId, ct)))
            .WithName("GetLessonDetail")
            .WithSummary("Detalle de una lección, estado, tarjetas pendientes y actividades aplicables.");

        group.MapGet("/{lang}/decks", async (string lang, CourseService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetDecksByLanguageAsync(lang, ct)))
            .WithName("GetDecksByLanguage")
            .WithSummary("Mazos públicos y propios de un idioma.");
    }

    private static void MapStudy(RouteGroupBuilder v1)
    {
        var group = v1.MapGroup("/study").WithTags("Estudio y SRS");

        group.MapGet("/lessons/{lessonId}/queue", async (string lessonId, StudyService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetStudyQueueAsync(lessonId, ct)))
            .WithName("GetStudyQueue")
            .WithSummary("Cola de tarjetas SRS de una lección (vencidas primero, luego nuevas).");

        group.MapPost("/lessons/{lessonId}/reviews", async (string lessonId, SubmitReviewRequest request, StudyService service, CancellationToken ct) =>
                TypedResults.Ok(await service.SubmitReviewAsync(lessonId, request, ct)))
            .WithName("SubmitCardReview")
            .WithSummary("Registra un repaso SM-2, guarda el evento inmutable y actualiza XP/racha/medallas.");

        group.MapPost("/lessons/{lessonId}/complete", async (string lessonId, StudyService service, CancellationToken ct) =>
                TypedResults.Ok(await service.CompleteLessonAsync(lessonId, ct)))
            .WithName("CompleteLesson")
            .WithSummary("Completa una lección, concede XP/créditos y desbloquea la siguiente.");

        v1.MapPost("/decks/{deckId}/clone", async (string deckId, CourseService service, CancellationToken ct) =>
                TypedResults.Created($"/api/v1/decks/{deckId}", await service.CloneDeckAsync(deckId, ct)))
            .WithName("CloneDeck")
            .WithTags("Estudio y SRS")
            .WithSummary("Clona un mazo público como copia independiente con SRS desde cero.");
    }

    private static void MapActivities(RouteGroupBuilder v1)
    {
        var group = v1.MapGroup("/activities").WithTags("Actividades");

        group.MapGet("/lessons/{lessonId}/matching", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetMatchingActivityAsync(lessonId, ct)))
            .WithName("GetMatchingActivity")
            .WithSummary("Genera una partida de emparejamiento a partir de las tarjetas de la lección.");

        group.MapGet("/lessons/{lessonId}/sentence-builder", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetSentenceBuilderActivityAsync(lessonId, ct)))
            .WithName("GetSentenceBuilderActivity")
            .WithSummary("Genera ejercicios de construcción de frases a partir de la lección.");

        group.MapGet("/lessons/{lessonId}/tracing", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetTracingActivityAsync(lessonId, ct)))
            .WithName("GetTracingActivity")
            .WithSummary("Genera práctica guiada de trazos si aplica al idioma.");

        group.MapGet("/lessons/{lessonId}/quiz", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetQuizActivityAsync(lessonId, ct)))
            .WithName("GetQuizActivity")
            .WithSummary("Genera un quiz rápido de opción múltiple a partir de las tarjetas.");

        group.MapGet("/lessons/{lessonId}/cloze", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetClozeActivityAsync(lessonId, ct)))
            .WithName("GetClozeActivity")
            .WithSummary("Genera ejercicios de rellenar el hueco sobre frases reales.");

        group.MapGet("/lessons/{lessonId}/dictation", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetDictationActivityAsync(lessonId, ct)))
            .WithName("GetDictationActivity")
            .WithSummary("Genera ejercicios de dictado / escucha con opciones.");

        group.MapGet("/lessons/{lessonId}/true-false", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetTrueFalseActivityAsync(lessonId, ct)))
            .WithName("GetTrueFalseActivity")
            .WithSummary("Genera parejas rápidas de verdadero o falso.");

        group.MapGet("/lessons/{lessonId}/memory", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetMemoryActivityAsync(lessonId, ct)))
            .WithName("GetMemoryActivity")
            .WithSummary("Genera un juego de memoria de parejas ocultas.");

        group.MapGet("/lessons/{lessonId}/anagram", async (string lessonId, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetAnagramActivityAsync(lessonId, ct)))
            .WithName("GetAnagramActivity")
            .WithSummary("Genera un juego de letras desordenadas para reconstruir palabras.");

        group.MapPost("/attempts", async (SubmitActivityAttemptRequest request, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.SubmitActivityAttemptAsync(request, ct)))
            .WithName("SubmitActivityAttempt")
            .WithSummary("Registra el resultado de una actividad y debilita tarjetas falladas repetidamente.");

        v1.MapGet("/courses/{lang}/daily-challenge", async (string lang, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetDailyChallengeAsync(lang, ct)))
            .WithName("GetDailyChallenge")
            .WithTags("Actividades")
            .WithSummary("Obtiene el Problema del día del idioma.");

        v1.MapPost("/courses/{lang}/daily-challenge/submit", async (string lang, SubmitDailyChallengeRequest request, ActivityService service, CancellationToken ct) =>
                TypedResults.Ok(await service.SubmitDailyChallengeAsync(lang, request, ct)))
            .WithName("SubmitDailyChallenge")
            .WithTags("Actividades")
            .WithSummary("Valida el Problema del día y concede +15 XP extra una vez al día.");

        v1.MapPost("/translate", async (TranslateRequest request, TranslationService translator, CancellationToken ct) =>
                TypedResults.Ok(await translator.TranslateAsync(request, ct)))
            .WithName("TranslateText")
            .WithTags("Actividades")
            .WithSummary("Traduce texto usando tarjetas del curso y servicio externo (sin XP).");
    }

    private static void MapExams(RouteGroupBuilder v1)
    {
        var group = v1.MapGroup("/").WithTags("Exámenes");

        group.MapPost("/courses/{lang}/units/{unitNumber:int}/exam/start", async (string lang, int unitNumber, ExamService examService, CancellationToken ct) =>
                TypedResults.Ok(await examService.StartUnitExamAsync(lang, unitNumber, ct)))
            .WithName("StartUnitExam")
            .WithSummary("Inicia un examen de unidad cronometrado validado en el servidor.");

        group.MapPost("/exams/attempts/{attemptId}/submit", async (string attemptId, SubmitExamRequest request, ExamService examService, CancellationToken ct) =>
                TypedResults.Ok(await examService.SubmitExamAsync(attemptId, request, ct)))
            .WithName("SubmitUnitExam")
            .WithSummary("Corrige el examen en servidor, devuelve puntos débiles y desbloquea la siguiente unidad si aprueba.");

        group.MapGet("/exams/attempts/{attemptId}", async (string attemptId, ExamService examService, CancellationToken ct) =>
                TypedResults.Ok(await examService.GetAttemptAsync(attemptId, ct)))
            .WithName("GetExamAttempt")
            .WithSummary("Consulta el resultado de un intento de examen.");

        group.MapPost("/courses/{lang}/placement/start", async (string lang, ExamService examService, CancellationToken ct) =>
                TypedResults.Ok(await examService.StartPlacementExamAsync(lang, ct)))
            .WithName("StartPlacementExam")
            .WithSummary("Inicia el examen inicial de colocación para recomendar unidad de inicio.");

        group.MapPost("/courses/{lang}/placement/{attemptId}/submit", async (string lang, string attemptId, SubmitPlacementRequest request, ExamService examService, CancellationToken ct) =>
                TypedResults.Ok(await examService.SubmitPlacementExamAsync(attemptId, request, ct)))
            .WithName("SubmitPlacementExam")
            .WithSummary("Corrige el examen inicial, devuelve la unidad recomendada y coloca al usuario.");
    }

    private static void MapGamification(RouteGroupBuilder v1)
    {
        var group = v1.MapGroup("/").WithTags("Gamificación");

        group.MapGet("/daily-goal", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetDailyGoalAsync(ct)))
            .WithName("GetDailyGoal")
            .WithSummary("Meta diaria en XP y avance actual.");

        group.MapGet("/courses/{lang}/ranking", async (string lang, UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetRankingAsync(lang, ct)))
            .WithName("GetRanking")
            .WithSummary("Ranking semanal por XP (alias visibles y respeto a privacidad).");

        group.MapGet("/store", async (StoreService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetStoreItemsAsync(ct)))
            .WithName("GetStoreItems")
            .WithSummary("Artículos canjeables por créditos (no XP).");

        group.MapPost("/store/{itemId}/purchase", async (string itemId, StoreService service, CancellationToken ct) =>
                TypedResults.Ok(await service.PurchaseStoreItemAsync(itemId, ct)))
            .WithName("PurchaseStoreItem")
            .WithSummary("Compra un artículo de la tienda descontando créditos.");

        group.MapGet("/badges", async (UserService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetBadgesAsync(ct)))
            .WithName("GetBadges")
            .WithSummary("Catálogo de medallas y estado para el usuario actual.");
    }
}