using Tilde.Api.Domain;

namespace Tilde.Api.Data;

/// <summary>
/// Expansión de unidades, lecciones y tarjetas para los 8 cursos oficiales.
/// </summary>
public static class SeedDataExpansion
{
    public static void Apply(SeedDataBuffer store)
    {
        AddExtraUnits(store, "en",
        [
            ("Viajes y hotel", "Reservas, llegadas y desplazamientos en ciudad.",
            [
                ("Check-in counter", "Mostrador de facturación", null, "The check-in counter closes soon", "El mostrador de facturación cierra pronto", CardType.Vocabulario, []),
                ("Luggage claim", "Recogida de equipaje", null, "Go straight to luggage claim", "Ve directo a la recogida de equipaje", CardType.Vocabulario, []),
                ("Late check-out", "Salida tardía", null, "Could we request late check-out", "¿Podríamos pedir salida tardía?", CardType.Frase, []),
                ("Room service", "Servicio de habitaciones", null, "Room service is open all night", "El servicio de habitaciones abre toda la noche", CardType.Vocabulario, []),
                ("Round trip", "Ida y vuelta", null, "I booked a round trip ticket", "Reservé un billete de ida y vuelta", CardType.Vocabulario, []),
                ("Missed flight", "Vuelo perdido", null, "We rebooked the missed flight", "Reprogramamos el vuelo perdido", CardType.Frase, [])
            ], ["Aeropuerto", "Hotel", "Incidencias"]),

            ("Negociación y clientes", "Acuerdos, presupuestos y soporte profesional.",
            [
                ("Quote", "Presupuesto", null, "Please send the final quote", "Por favor envía el presupuesto final", CardType.Vocabulario, []),
                ("Discount", "Descuento", null, "We offer a ten percent discount", "Ofrecemos un diez por ciento de descuento", CardType.Vocabulario, []),
                ("Terms and conditions", "Términos y condiciones", null, "Read the terms and conditions carefully", "Lee los términos y condiciones con atención", CardType.Frase, []),
                ("Scope creep", "Ampliación del alcance", null, "Let's avoid scope creep this month", "Evitemos la ampliación del alcance este mes", CardType.Vocabulario, []),
                ("SLA agreement", "Acuerdo de nivel de servicio", null, "The SLA agreement guarantees uptime", "El acuerdo de servicio garantiza disponibilidad", CardType.Frase, []),
                ("Win-win", "Beneficio mutuo", null, "We want a win-win solution", "Queremos una solución de beneficio mutuo", CardType.Vocabulario, [])
            ], ["Presupuestos", "Contratos", "Acuerdos"]),

            ("Liderazgo y tecnología", "Retrospectivas, arquitectura y decisiones de equipo.",
            [
                ("Bottleneck", "Cuello de botella", null, "Database queries are our main bottleneck", "Las consultas a base de datos son nuestro cuello de botella", CardType.Vocabulario, []),
                ("Roadmap", "Hoja de ruta", null, "Let's review the product roadmap", "Revisemos la hoja de ruta del producto", CardType.Vocabulario, []),
                ("Trade-off", "Compromiso / equilibrio", null, "Every design has a trade-off", "Cada diseño tiene un compromiso", CardType.Vocabulario, []),
                ("Action items", "Tareas pendientes", null, "Share the action items after lunch", "Comparte las tareas pendientes después de comer", CardType.Frase, []),
                ("Take ownership", "Asumir responsabilidad", null, "She decided to take ownership early", "Ella decidió asumir responsabilidad pronto", CardType.Frase, []),
                ("Deploy to production", "Desplegar en producción", null, "We deploy to production on Tuesday", "Desplegamos en producción el martes", CardType.Frase, [])
            ], ["Equipos", "Estrategia", "Producto"])
        ]);

        AddExtraUnits(store, "ja",
        [
            ("Compras y restaurante", "Pide comida, paga y pregunta por tallas.",
            [
                ("メニュー", "Menú", "menyuu", "メニュー を みせて ください", "Muéstreme el menú, por favor", CardType.Vocabulario, []),
                ("おかいけい", "La cuenta", "okaikei", "おかいけい を おねがいします", "La cuenta, por favor", CardType.Frase, []),
                ("おいしい", "Delicioso", "oishii", "この ラーメン は おいしい", "Este ramen está delicioso", CardType.Vocabulario, []),
                ("クレジットカード", "Tarjeta de crédito", "kurejitto kaado", "クレジットカード で はらいます", "Pago con tarjeta de crédito", CardType.Vocabulario, []),
                ("レシート", "Recibo / ticket", "reshiito", "レシート は いります か", "¿Necesita el recibo?", CardType.Vocabulario, []),
                ("おすすめ", "Recomendación", "osusume", "おすすめ は なん です か", "¿Cuál es la recomendación?", CardType.Vocabulario, [])
            ], ["En la mesa", "Pagos", "Recomendaciones"]),

            ("Salud y emergencias", "Frases clave para pedir ayuda o ir al médico.",
            [
                ("びょういん", "Hospital", "byouin", "びょういん は どこ です か", "¿Dónde está el hospital?", CardType.Vocabulario, []),
                ("くすり", "Medicina", "kusuri", "くすり を のみます", "Tomo la medicina", CardType.Vocabulario, []),
                ("いたい", "Me duele", "itai", "あたま が いたい です", "Me duele la cabeza", CardType.Vocabulario, []),
                ("たすけて", "¡Ayuda!", "tasukete", "だれか たすけて ください", "Por favor, que alguien ayude", CardType.Frase, []),
                ("けいさつ", "Policía", "keisatsu", "けいさつ を よんで ください", "Llame a la policía, por favor", CardType.Vocabulario, []),
                ("だいじょうぶ", "Estoy bien / No pasa nada", "daijoubu", "はい だいじょうぶ です", "Sí, estoy bien", CardType.Frase, [])
            ], ["Farmacia", "Síntomas", "Emergencias"]),

            ("Tecnología y oficina", "Vocabulario moderno de estudio y trabajo.",
            [
                ("パソコン", "Ordenador", "pasokon", "パソコン を つかいます", "Uso el ordenador", CardType.Vocabulario, []),
                ("メール", "Correo electrónico", "meeru", "メール を おくります", "Envío un correo", CardType.Vocabulario, []),
                ("しめきり", "Fecha límite", "shimekiri", "しめきり は あした です", "La fecha límite es mañana", CardType.Vocabulario, []),
                ("よやく", "Reserva", "yoyaku", "かいぎしつ を よやく します", "Reservo la sala de reuniones", CardType.Vocabulario, []),
                ("しつもん", "Pregunta", "shitsumon", "しつもん が あります", "Tengo una pregunta", CardType.Vocabulario, []),
                ("せつめい", "Explicación", "setsumei", "せつめい おねがいします", "Una explicación, por favor", CardType.Vocabulario, [])
            ], ["Oficina", "Plazos", "Comunicación"])
        ]);

        AddExtraUnits(store, "fr",
        [
            ("Hotel y aeropuerto", "Check-in, equipaje e indicaciones de viaje.",
            [
                ("L'enregistrement", "Facturación", null, "L'enregistrement ouvre à sept heures", "La facturación abre a las siete", CardType.Vocabulario, []),
                ("Les bagages", "El equipaje", null, "Où sont les bagages", "¿Dónde está el equipaje?", CardType.Vocabulario, []),
                ("Une chambre", "Una habitación", null, "Je réserve une chambre double", "Reservo una habitación doble", CardType.Vocabulario, []),
                ("Aller-retour", "Ida y vuelta", null, "Un billet aller-retour pour Lyon", "Un billete de ida y vuelta para Lyon", CardType.Vocabulario, []),
                ("En retard", "Con retraso", null, "Le train est en retard", "El tren lleva retraso", CardType.Frase, []),
                ("La clé", "La llave", null, "Voici la clé de votre chambre", "Aquí tiene la llave de su habitación", CardType.Vocabulario, [])
            ], ["Aeropuerto", "Hotel", "Imprevistos"]),

            ("Salud y farmacia", "Describe cómo te sientes y pide ayuda.",
            [
                ("La pharmacie", "La farmacia", null, "La pharmacie est ouverte", "La farmacia está abierta", CardType.Vocabulario, []),
                ("Le médecin", "El médico", null, "Je dois voir le médecin", "Debo ver al médico", CardType.Vocabulario, []),
                ("J'ai mal", "Me duele", null, "J'ai mal à la tête", "Me duele la cabeza", CardType.Frase, []),
                ("Un médicament", "Un medicamento", null, "Je prends un médicament", "Tomo un medicamento", CardType.Vocabulario, []),
                ("Au secours", "¡Socorro!", null, "Au secours appelez vite", "¡Socorro, llamad rápido!", CardType.Frase, []),
                ("Ça va mieux", "Me siento mejor", null, "Merci ça va mieux aujourd'hui", "Gracias, hoy me siento mejor", CardType.Frase, [])
            ], ["Síntomas", "Farmacia", "Urgencias"]),

            ("Opinión y tecnología", "Argumenta ideas y trabaja en equipo.",
            [
                ("Je pense que", "Pienso que", null, "Je pense que c'est clair", "Pienso que está claro", CardType.Frase, []),
                ("L'ordinateur", "El ordenador", null, "L'ordinateur redémarre maintenant", "El ordenador se reinicia ahora", CardType.Vocabulario, []),
                ("Le mot de passe", "La contraseña", null, "Change le mot de passe", "Cambia la contraseña", CardType.Vocabulario, []),
                ("Le projet", "El proyecto", null, "Nous finissons le projet demain", "Terminamos el proyecto mañana", CardType.Vocabulario, []),
                ("Une question", "Una pregunta", null, "J'ai une question importante", "Tengo una pregunta importante", CardType.Vocabulario, []),
                ("Félicitations", "¡Enhorabuena!", null, "Félicitations pour ce résultat", "Enhorabuena por este resultado", CardType.Vocabulario, [])
            ], ["Opiniones", "Tecnología", "Equipo"])
        ]);

        AddExtraUnits(store, "es",
        [
            ("Viajes y alojamiento", "Reservas, llegadas y transporte cotidiano.",
            [
                ("Facturación", "Registro de maletas y vuelo", null, "La facturación cierra en diez minutos", "Trámite previo al embarque", CardType.Vocabulario, []),
                ("Equipaje", "Maletas y bolsos de viaje", null, "Recoge tu equipaje en la cinta dos", "Objetos personales del viaje", CardType.Vocabulario, []),
                ("Habitación", "Cuarto en hotel o vivienda", null, "La habitación tiene ventana exterior", "Espacio para alojarse", CardType.Vocabulario, []),
                ("Ida y vuelta", "Billete para ir y regresar", null, "Compré un billete de ida y vuelta", "Trayecto completo", CardType.Frase, []),
                ("Retraso", "Demora sobre la hora prevista", null, "El vuelo sufre un retraso breve", "Llegar más tarde", CardType.Vocabulario, []),
                ("Andén", "Zona donde para el tren", null, "El tren sale del andén cuatro", "Plataforma ferroviaria", CardType.Vocabulario, [])
            ], ["Aeropuerto", "Hotel", "Estación"]),

            ("Salud y bienestar", "Expresiones útiles para farmacia y consulta.",
            [
                ("Farmacia", "Establecimiento de medicamentos", null, "La farmacia de guardia está cerca", "Tienda de salud", CardType.Vocabulario, []),
                ("Cita médica", "Turno con un profesional sanitario", null, "Tengo cita médica el martes", "Visita programada", CardType.Frase, []),
                ("Síntoma", "Señal física de malestar", null, "Anota cualquier síntoma nuevo", "Indicio de salud", CardType.Vocabulario, []),
                ("Receta", "Prescripción del médico", null, "Necesito receta para este medicamento", "Documento médico", CardType.Vocabulario, []),
                ("Descanso", "Tiempo para recuperar energía", null, "Necesitas descanso suficiente hoy", "Pausa y reposo", CardType.Vocabulario, []),
                ("Recuperarse", "Volver a estar bien", null, "Espero recuperarse pronto de la gripe", "Mejorar de salud", CardType.Vocabulario, [])
            ], ["Consulta", "Farmacia", "Cuidado"]),

            ("Tecnología y opinión", "Expresa argumentos y coordina software.",
            [
                ("Contraseña", "Clave privada de acceso", null, "Usa una contraseña larga y única", "Credencial de seguridad", CardType.Vocabulario, []),
                ("Copia de seguridad", "Respaldo de archivos importantes", null, "Haz una copia de seguridad hoy", "Guardado preventivo", CardType.Frase, []),
                ("En mi opinión", "Fórmula para expresar un punto de vista", null, "En mi opinión esta opción es mejor", "Introducir una idea", CardType.Frase, []),
                ("Sin embargo", "Conector para contrastar ideas", null, "Es rápido sin embargo cuesta más", "Matiz o contraste", CardType.Gramatica, []),
                ("Objetivo", "Meta concreta a alcanzar", null, "Nuestro objetivo es terminar el viernes", "Fin propuesto", CardType.Vocabulario, []),
                ("Enhorabuena", "Expresión de felicitación", null, "Enhorabuena por aprobar el examen", "Celebrar un logro", CardType.Vocabulario, [])
            ], ["Seguridad", "Conectores", "Metas"])
        ]);

        AddExtraUnits(store, "it",
        [
            ("Hotel e aeroporto", "Viaggi, prenotazioni e spostamenti.",
            [
                ("Il bagaglio", "El equipaje", null, "Dove prendo il bagaglio", "¿Dónde recojo el equipaje?", CardType.Vocabulario, []),
                ("Una camera", "Una habitación", null, "Vorrei una camera singola", "Quisiera una habitación individual", CardType.Vocabulario, []),
                ("Andata e ritorno", "Ida y vuelta", null, "Un biglietto andata e ritorno", "Un billete de ida y vuelta", CardType.Frase, []),
                ("In ritardo", "Con retraso", null, "Il treno è in ritardo", "El tren va con retraso", CardType.Frase, []),
                ("La chiave", "La llave", null, "Ecco la chiave della stanza", "Aquí está la llave de la habitación", CardType.Vocabulario, []),
                ("Il binario", "El andén", null, "Il treno parte dal binario tre", "El tren sale del andén tres", CardType.Vocabulario, [])
            ], ["Aeroporto", "Albergo", "Stazione"]),

            ("Salute e farmacia", "Chiedi aiuto ed esprimi come stai.",
            [
                ("La farmacia", "La farmacia", null, "La farmacia è aperta oggi", "La farmacia está abierta hoy", CardType.Vocabulario, []),
                ("Il medico", "El médico", null, "Devo chiamare il medico", "Debo llamar al médico", CardType.Vocabulario, []),
                ("Ho mal di testa", "Me duele la cabeza", null, "Oggi ho mal di testa", "Hoy me duele la cabeza", CardType.Frase, []),
                ("La ricetta", "La receta", null, "Serve la ricetta medica", "Hace falta receta médica", CardType.Vocabulario, []),
                ("Riposo", "Descanso", null, "Hai bisogno di riposo", "Necesitas descanso", CardType.Vocabulario, []),
                ("Sto meglio", "Estoy mejor", null, "Grazie ora sto meglio", "Gracias, ahora estoy mejor", CardType.Frase, [])
            ], ["Sintomi", "Farmacia", "Emergenze"]),

            ("Tecnologia e opinioni", "Lavoro moderno e discussioni chiare.",
            [
                ("Il computer", "El ordenador", null, "Uso il computer al lavoro", "Uso el ordenador en el trabajo", CardType.Vocabulario, []),
                ("La password", "La contraseña", null, "Cambia la tua password", "Cambia tu contraseña", CardType.Vocabulario, []),
                ("Secondo me", "En mi opinión", null, "Secondo me funziona bene", "En mi opinión funciona bien", CardType.Frase, []),
                ("Tuttavia", "Sin embargo", null, "È utile tuttavia è caro", "Es útil, sin embargo es caro", CardType.Gramatica, []),
                ("L'obiettivo", "El objetivo", null, "Il nostro obiettivo è chiaro", "Nuestro objetivo está claro", CardType.Vocabulario, []),
                ("Complimenti", "¡Enhorabuena!", null, "Complimenti per il tuo esame", "Enhorabuena por tu examen", CardType.Vocabulario, [])
            ], ["Tecnologia", "Connettori", "Risultati"])
        ]);

        AddExtraUnits(store, "zh",
        [
            ("酒店与机场", "Reservas, hotel y equipaje en chino.",
            [
                ("行李", "Equipaje", "xíngli", "我 的 行李", "Mi equipaje", CardType.Vocabulario, []),
                ("房间", "Habitación", "fángjiān", "预订 房间", "Reservar una habitación", CardType.Vocabulario, []),
                ("机场", "Aeropuerto", "jīchǎng", "去 机场", "Ir al aeropuerto", CardType.Vocabulario, []),
                ("护照", "Pasaporte", "hùzhào", "这 是 我 的 护照", "Este es mi pasaporte", CardType.Vocabulario, []),
                ("钥匙", "Llave", "yàoshi", "房间 钥匙", "Llave de la habitación", CardType.Vocabulario, []),
                ("晚点", "Retraso", "wǎndiǎn", "飞机 晚点 了", "El avión lleva retraso", CardType.Vocabulario, [])
            ], ["Aeropuerto", "Hotel", "Imprevistos"]),

            ("健康与药店", "Salud, síntomas y farmacia.",
            [
                ("医院", "Hospital", "yīyuàn", "去 医院", "Ir al hospital", CardType.Vocabulario, []),
                ("药店", "Farmacia", "yàodiàn", "附近 有 药店", "Hay una farmacia cerca", CardType.Vocabulario, []),
                ("医生", "Médico", "yīshēng", "看 医生", "Ver al médico", CardType.Vocabulario, []),
                ("头疼", "Dolor de cabeza", "tóuténg", "我 头疼", "Me duele la cabeza", CardType.Vocabulario, []),
                ("休息", "Descansar", "xiūxi", "好好 休息", "Descansa bien", CardType.Vocabulario, []),
                ("没关系", "No pasa nada", "méi guānxi", "没关系", "No pasa nada", CardType.Frase, [])
            ], ["Hospital", "Síntomas", "Cuidado"]),

            ("科技与观点", "Tecnología, estudio y opiniones.",
            [
                ("电脑", "Ordenador", "diànnǎo", "我 用 电脑", "Uso el ordenador", CardType.Vocabulario, []),
                ("密码", "Contraseña", "mìmǎ", "输入 密码", "Introduce la contraseña", CardType.Vocabulario, []),
                ("问题", "Pregunta / problema", "wèntí", "有 一 个 问题", "Tengo una pregunta", CardType.Vocabulario, []),
                ("觉得", "Opinar / sentir", "juéde", "我 觉得 很 好", "Opino que está muy bien", CardType.Vocabulario, []),
                ("目标", "Objetivo", "mùbiāo", "我 的 目标", "Mi objetivo", CardType.Vocabulario, []),
                ("恭喜", "¡Enhorabuena!", "gōngxǐ", "恭喜 你", "Enhorabuena a ti", CardType.Frase, [])
            ], ["Tecnología", "Opiniones", "Metas"])
        ]);

        AddExtraUnits(store, "ru",
        [
            ("Отель и аэропорт", "Viajes, hotel y equipaje en ruso.",
            [
                ("Багаж", "Equipaje", "bagazh", "Где мой багаж", "¿Dónde está mi equipaje?", CardType.Vocabulario, []),
                ("Номер", "Habitación de hotel", "nomer", "Свободный номер", "Habitación libre", CardType.Vocabulario, []),
                ("Аэропорт", "Aeropuerto", "aeroport", "Я еду в аэропорт", "Voy al aeropuerto", CardType.Vocabulario, []),
                ("Паспорт", "Pasaporte", "pasport", "Вот мой паспорт", "Aquí está mi pasaporte", CardType.Vocabulario, []),
                ("Ключ", "Llave", "klyuch", "Ключ от номера", "La llave de la habitación", CardType.Vocabulario, []),
                ("Опоздание", "Retraso", "opozdanie", "Небольшое опоздание", "Un pequeño retraso", CardType.Vocabulario, [])
            ], ["Aeropuerto", "Hotel", "Estación"]),

            ("Здоровье и аптека", "Médico, farmacia y bienestar.",
            [
                ("Аптека", "Farmacia", "apteka", "Аптека рядом", "La farmacia está cerca", CardType.Vocabulario, []),
                ("Врач", "Médico", "vrach", "Мне нужен врач", "Necesito un médico", CardType.Vocabulario, []),
                ("Болит голова", "Me duele la cabeza", "bolit golova", "У меня болит голова", "Me duele la cabeza", CardType.Frase, []),
                ("Лекарство", "Medicina", "lekarstvo", "Купить лекарство", "Comprar medicina", CardType.Vocabulario, []),
                ("Отдых", "Descanso", "otdykh", "Нужен отдых", "Hace falta descanso", CardType.Vocabulario, []),
                ("Помощь", "Ayuda", "pomoshch", "Спасибо за помощь", "Gracias por la ayuda", CardType.Vocabulario, [])
            ], ["Síntomas", "Farmacia", "Ayuda"]),

            ("Технологии и мнение", "Ordenador, trabajo y opiniones.",
            [
                ("Компьютер", "Ordenador", "kompyuter", "Новый компьютер", "Ordenador nuevo", CardType.Vocabulario, []),
                ("Пароль", "Contraseña", "parol", "Введите пароль", "Introduce la contraseña", CardType.Vocabulario, []),
                ("Вопрос", "Pregunta", "vopros", "У меня есть вопрос", "Tengo una pregunta", CardType.Vocabulario, []),
                ("Я думаю", "Yo pienso", "ya dumayu", "Я думаю это важно", "Pienso que esto es importante", CardType.Frase, []),
                ("Цель", "Objetivo", "tsel", "Наша главная цель", "Nuestro objetivo principal", CardType.Vocabulario, []),
                ("Поздравляю", "¡Enhorabuena!", "pozdravlyayu", "Поздравляю тебя", "Te felicito", CardType.Vocabulario, [])
            ], ["Tecnología", "Opiniones", "Metas"])
        ]);

        AddExtraUnits(store, "ar",
        [
            ("الفندق والمطار", "Viajes, hotel y equipaje en árabe (RTL).",
            [
                ("أمتعة", "Equipaje", "amti'a", "أين أمتعتي", "¿Dónde está mi equipaje?", CardType.Vocabulario, []),
                ("غرفة", "Habitación", "ghurfa", "أريد غرفة هادئة", "Quiero una habitación tranquila", CardType.Vocabulario, []),
                ("مطار", "Aeropuerto", "matar", "أذهب إلى المطار", "Voy al aeropuerto", CardType.Vocabulario, []),
                ("جواز سفر", "Pasaporte", "jawaz safar", "هذا جواز سفري", "Este es mi pasaporte", CardType.Vocabulario, []),
                ("مفتاح", "Llave", "miftah", "مفتاح الغرفة", "La llave de la habitación", CardType.Vocabulario, []),
                ("تأخير", "Retraso", "ta'khir", "هناك تأخير بسيط", "Hay un pequeño retraso", CardType.Vocabulario, [])
            ], ["Aeropuerto", "Hotel", "Imprevistos"]),

            ("الصحة والصيدلية", "Salud, farmacia y emergencias.",
            [
                ("صيدلية", "Farmacia", "saydaliya", "أين الصيدلية", "¿Dónde está la farmacia?", CardType.Vocabulario, []),
                ("طبيب", "Médico", "tabib", "أحتاج طبيبا", "Necesito un médico", CardType.Vocabulario, []),
                ("دواء", "Medicina", "dawa'", "هذا الدواء مفيد", "Esta medicina es útil", CardType.Vocabulario, []),
                ("صداع", "Dolor de cabeza", "suda'", "أشعر بصداع", "Siento dolor de cabeza", CardType.Vocabulario, []),
                ("راحة", "Descanso", "raha", "أحتاج إلى راحة", "Necesito descanso", CardType.Vocabulario, []),
                ("مساعدة", "Ayuda", "musa'ada", "شكرا على المساعدة", "Gracias por la ayuda", CardType.Vocabulario, [])
            ], ["Síntomas", "Farmacia", "Ayuda"]),

            ("التقنية والرأي", "Tecnología, equipo y opiniones.",
            [
                ("حاسوب", "Ordenador", "hasub", "أستخدم الحاسوب", "Uso el ordenador", CardType.Vocabulario, []),
                ("كلمة المرور", "Contraseña", "kalimat al-murur", "غير كلمة المرور", "Cambia la contraseña", CardType.Vocabulario, []),
                ("سؤال", "Pregunta", "su'al", "لدي سؤال", "Tengo una pregunta", CardType.Vocabulario, []),
                ("أعتقد", "Opino / creo", "a'taqid", "أعتقد أنه واضح", "Creo que está claro", CardType.Vocabulario, []),
                ("هدف", "Objetivo", "hadaf", "هدفنا واضح", "Nuestro objetivo está claro", CardType.Vocabulario, []),
                ("مبروك", "¡Enhorabuena!", "mabruk", "مبروك على النجاح", "Enhorabuena por el éxito", CardType.Vocabulario, [])
            ], ["Tecnología", "Opiniones", "Metas"])
        ]);
    }

    private static void AddExtraUnits(
        SeedDataBuffer store,
        string langCode,
        IReadOnlyList<(string UnitTitle, string UnitDesc, (string Front, string Back, string? Reading, string Example, string ExampleEs, CardType Type, string[] Hints)[] Cards, string[] LessonTitles)> unitSpecs)
    {
        var course = store.Courses.FirstOrDefault(c => c.LanguageCode == langCode);
        var deck = store.Decks.FirstOrDefault(d => d.LanguageCode == langCode);
        if (course is null || deck is null) return;

        var nextUnitNumber = course.Units.Count == 0 ? 1 : course.Units.Max(u => u.Number) + 1;
        var cardCounter = store.Cards.Count(c => c.LanguageCode == langCode) + 100;

        foreach (var spec in unitSpecs)
        {
            var unitNumber = nextUnitNumber++;
            var unitId = $"{langCode}-u{unitNumber}";
            var unitCardIds = new List<string>();

            foreach (var e in spec.Cards)
            {
                var cardId = $"{langCode}-cx{cardCounter++}";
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
                    EstimatedMinutes = 6 + lIdx,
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
                EstimatedMinutes = 6,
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
                ExamTimeLimitSeconds = 240,
                ExamPassPercent = 70,
                Lessons = lessons
            });
        }
    }
}