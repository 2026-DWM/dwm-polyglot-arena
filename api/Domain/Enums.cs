namespace Tilde.Api.Domain;

/// <summary>Roles del sistema (D-01, MOD-R07). Visitante no es un rol: es la ausencia de sesión.</summary>
public enum UserRole
{
    Usuario,
    Profesor,
    Administrador
}

/// <summary>Dirección de escritura del idioma (IDI-R04).</summary>
public enum ScriptDirection
{
    Ltr,
    Rtl
}

/// <summary>Tipo de tarjeta de vocabulario o estudio.</summary>
public enum CardType
{
    Caracter,
    Vocabulario,
    Frase,
    Gramatica
}

/// <summary>Estado SRS de una tarjeta para un usuario concreto (FLC-R01).</summary>
public enum SrsState
{
    Nueva,
    EnAprendizaje,
    EnRepaso,
    Dominada
}

/// <summary>Valoración del recuerdo tras revisar una tarjeta (FLC-R02).</summary>
public enum ReviewRating
{
    OtraVez,
    Dificil,
    Bien,
    Facil
}

/// <summary>Estado visual y lógico de un nodo en la ruta de unidad (CUR-R07).</summary>
public enum LessonNodeState
{
    Done,
    Active,
    Locked,
    Milestone
}

/// <summary>Estado de la inscripción de un usuario a un curso.</summary>
public enum EnrollmentStatus
{
    Inscrito,
    EnCurso,
    Completado,
    Abandonado
}

/// <summary>Estado de publicación de un curso (CON-R09).</summary>
public enum CourseStatus
{
    Borrador,
    Publicado
}

/// <summary>Visibilidad de un mazo (CON-R10).</summary>
public enum DeckVisibility
{
    Privado,
    NoListado,
    Publico
}

/// <summary>Origen de un mazo o contenido (D-04).</summary>
public enum ContentOrigin
{
    Oficial,
    Comunidad
}

/// <summary>Tipo de actividad de práctica activa.</summary>
public enum ActivityType
{
    Trazo,
    Emparejamiento,
    ConstruccionFrases,
    ProblemaDelDia,
    Quiz,
    RellenarHueco,
    Dictado,
    VerdaderoFalso,
    Memoria,
    Anagrama
}

/// <summary>Resultado de un intento de examen.</summary>
public enum ExamOutcome
{
    EnCurso,
    Aprobado,
    Suspendido,
    Expirado
}

/// <summary>Tema visual de la interfaz (TEM-R01).</summary>
public enum ThemeMode
{
    Sistema,
    Claro,
    Oscuro
}

/// <summary>Tipo de evento de actividad emitido por los módulos.</summary>
public enum DomainEventType
{
    TarjetaRepasada,
    LeccionCompletada,
    ActividadCompletada,
    ExamenAprobado,
    ExamenSuspendido,
    ProblemaDelDiaCompletado,
    CursoIniciado,
    MedallaObtenida,
    CompraTienda,
    MazoClonado
}

/// <summary>Tipo de artículo en la tienda (P-13 provisional).</summary>
public enum StoreItemKind
{
    CongelarRacha,
    Cosmetico
}
