using System.Collections.Generic;
using TicTac.Domain;

namespace TicTac.Data
{
    public readonly struct EndingNarrative
    {
        public string Title { get; }
        public string Body { get; }

        public EndingNarrative(string title, string body)
        {
            Title = title;
            Body = body;
        }
    }

    public static class VerticalSliceCatalog
    {
        public static IReadOnlyList<LoanCase> CreateSampleCases()
        {
            return new List<LoanCase>
            {
                new LoanCase(
                    caseId: "PR-101",
                    applicantName: "Elena Morales",
                    requestedAmount: 2400,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.Approve,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Elena Morales",
                            "SOL-101",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Solicita $2.400 para ampliar una pequeña panadería de barrio. Plazo: 18 meses."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "Elena Morales",
                            "ID-448912",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Identificación vigente hasta 2029. Nombre y firma coinciden."),
                        new LoanDocument(
                            DocumentType.IncomeCertificate,
                            "Elena Morales",
                            "ING-8821",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Ingresos mensuales estables de $1.450 verificados por contabilidad.")
                    }),

                new LoanCase(
                    caseId: "PR-102",
                    applicantName: "Tomás Herrera",
                    requestedAmount: 4200,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.ReturnForCorrection,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Tomás Herrera",
                            "SOL-102",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Solicita $4.200 para reparar el techo de su vivienda familiar."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "Tomás Herrera",
                            "ID-710203",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Identificación vigente. Datos personales correctos."),
                        new LoanDocument(
                            DocumentType.ResidenceCertificate,
                            "Tomás Herrera",
                            "DOM-3309",
                            isExpired: true,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Constancia de domicilio VENCIDA hace cuatro meses. Requiere actualización.")
                    }),

                new LoanCase(
                    caseId: "PR-103",
                    applicantName: "Martín Vega",
                    requestedAmount: 3800,
                    isPersonalConnection: true,
                    expectedDecision: LoanDecision.Deny,
                    moralMentalDelta: -6,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Martín Vega",
                            "SOL-103",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Antiguo compañero de escuela. Pide ayuda urgente para cubrir gastos médicos de su madre."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "Martín Vega",
                            "ID-193844",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Identificación vigente."),
                        new LoanDocument(
                            DocumentType.IncomeCertificate,
                            "Martín A. Vega",
                            "ING-0041",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: true,
                            summary: "ALERTA: sello de empresa alterado y monto tachado manualmente.")
                    }),

                new LoanCase(
                    caseId: "PR-104",
                    applicantName: "Lucía Paredes",
                    requestedAmount: 1900,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.Approve,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Lucía Paredes",
                            "SOL-104",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Solicita $1.900 para comprar herramientas de carpintería."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "Lucía Paredes",
                            "ID-605218",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Identificación vigente y legible."),
                        new LoanDocument(
                            DocumentType.GuarantorCertificate,
                            "Pedro Paredes",
                            "AV-2190",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Aval solidario validado y sin deudas previas.")
                    }),

                new LoanCase(
                    caseId: "PR-201",
                    applicantName: "Sofía Delgado",
                    requestedAmount: 18500,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.EscalateToSuperior,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Sofía Delgado",
                            "SOL-201",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Solicita $18.500 (supera el límite de $10.000 autorizado para analistas)."),
                        new LoanDocument(
                            DocumentType.Passport,
                            "Sofía Delgado",
                            "PAS-88412",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Pasaporte internacional vigente para operación en el extranjero."),
                        new LoanDocument(
                            DocumentType.IncomeCertificate,
                            "Sofía Delgado",
                            "ING-7723",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Ingresos corporativos validados sin alertas.")
                    }),

                new LoanCase(
                    caseId: "PR-202",
                    applicantName: "Diego Navarro",
                    requestedAmount: 6500,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.ReturnForCorrection,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Diego Navarro",
                            "SOL-202",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Operación con garantía internacional por $6.500."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "Diego Navarro",
                            "ID-551908",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Identificación nacional vigente."),
                        new LoanDocument(
                            DocumentType.Passport,
                            "Diego Navarro",
                            "NO ADJUNTO",
                            isExpired: false,
                            isMissing: true,
                            hasForgeryFlag: false,
                            summary: "Falta pasaporte obligatorio para préstamos con garantía exterior.")
                    }),

                new LoanCase(
                    caseId: "PR-203",
                    applicantName: "Valeria Soto",
                    requestedAmount: 9200,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.Deny,
                    moralMentalDelta: -4,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Valeria Soto",
                            "SOL-203",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Solicita $9.200 para refinanciar deudas personales."),
                        new LoanDocument(
                            DocumentType.Identification,
                            "V. R. Soto",
                            "ID-309122",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: true,
                            summary: "ALERTA: discrepancia de identidad y fotografía duplicada en archivo."),
                        new LoanDocument(
                            DocumentType.ResidenceCertificate,
                            "Valeria Soto",
                            "DOM-9104",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Domicilio registrado en área urbana.")
                    }),

                new LoanCase(
                    caseId: "PR-204",
                    applicantName: "Andrés Castillo",
                    requestedAmount: 12000,
                    isPersonalConnection: false,
                    expectedDecision: LoanDecision.EscalateToSuperior,
                    moralMentalDelta: 0,
                    documents: new[]
                    {
                        new LoanDocument(
                            DocumentType.ApplicationLetter,
                            "Andrés Castillo",
                            "SOL-204",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Cliente especial con solicitud de $12.000 por encima del rango estándar."),
                        new LoanDocument(
                            DocumentType.Passport,
                            "Andrés Castillo",
                            "PAS-20419",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Pasaporte vigente y validado."),
                        new LoanDocument(
                            DocumentType.GuarantorCertificate,
                            "Inversiones Norte",
                            "AV-9901",
                            isExpired: false,
                            isMissing: false,
                            hasForgeryFlag: false,
                            summary: "Aval corporativo sujeto a revisión de dirección.")
                    })
            };
        }

        public static IReadOnlyList<RandomEvent> CreateRandomEvents()
        {
            return new List<RandomEvent>
            {
                new RandomEvent(
                    eventId: "EV-SPRING-WINDOW",
                    title: "Saludo en la ventana",
                    description: "Un vecino detiene su paso para saludarte y desearte una buena tarde.",
                    isPositiveVisit: true,
                    delta: new StatDelta(2, 6, 0, 8),
                    minAct: SeasonAct.Spring,
                    maxAct: SeasonAct.Summer),
                new RandomEvent(
                    eventId: "EV-COFFEE-BREAK",
                    title: "Café compartido",
                    description: "Un colega deja una taza caliente en tu escritorio antes de retirarse.",
                    isPositiveVisit: true,
                    delta: new StatDelta(4, 5, 0, 5),
                    minAct: SeasonAct.Spring,
                    maxAct: SeasonAct.Autumn),
                new RandomEvent(
                    eventId: "EV-NOSTALGIC-RAIN",
                    title: "Lluvia sobre el vidrio",
                    description: "Una lluvia tranquila suaviza el ritmo del día por unos instantes.",
                    isPositiveVisit: true,
                    delta: new StatDelta(2, 7, 0, 2),
                    minAct: SeasonAct.Spring,
                    maxAct: SeasonAct.Autumn),
                new RandomEvent(
                    eventId: "EV-OLD-FRIEND-CALL",
                    title: "Mensaje inesperado",
                    description: "Un viejo amigo te recuerda una tarde de hace años. Sonríes frente a la bandeja.",
                    isPositiveVisit: true,
                    delta: new StatDelta(0, 6, 0, 7),
                    minAct: SeasonAct.Summer,
                    maxAct: SeasonAct.Autumn),
                new RandomEvent(
                    eventId: "EV-UTILITY-FEE",
                    title: "Gasto imprevisto",
                    description: "Llega un ajuste de servicios del edificio que reduce tus ahorros.",
                    isPositiveVisit: false,
                    delta: new StatDelta(0, -4, -25, 0),
                    minAct: SeasonAct.Summer,
                    maxAct: SeasonAct.Winter),
                new RandomEvent(
                    eventId: "EV-WINTER-MEMORY",
                    title: "Silencio en la acera",
                    description: "Miras hacia afuera esperando ver a alguien conocido, pero la calle está vacía.",
                    isPositiveVisit: false,
                    delta: new StatDelta(-2, -5, 0, -4),
                    minAct: SeasonAct.Autumn,
                    maxAct: SeasonAct.Winter)
            };
        }

        public static IReadOnlyList<WeekendActivity> CreateWeekendActivities()
        {
            return new List<WeekendActivity>
            {
                new WeekendActivity(
                    activityId: "WEEKEND_FRIENDS",
                    title: "Reunión con amigos",
                    description: "Cena tranquila y conversación lejos de los expedientes.",
                    moneyCost: 55,
                    delta: new StatDelta(4, 14, 0, 16)),
                new WeekendActivity(
                    activityId: "WEEKEND_HEALTH",
                    title: "Chequeo médico y caminata",
                    description: "Atención física y aire libre para recuperar fuerzas.",
                    moneyCost: 45,
                    delta: new StatDelta(18, 6, 0, 2)),
                new WeekendActivity(
                    activityId: "WEEKEND_REST",
                    title: "Descansar en casa",
                    description: "Pausa sencilla sin costo. Alivia un poco el cansancio semanal.",
                    moneyCost: 0,
                    delta: new StatDelta(6, 6, 0, 2)),
                new WeekendActivity(
                    activityId: "WEEKEND_OVERTIME",
                    title: "Turno extra de fin de semana",
                    description: "Cubre expedientes atrasados a cambio de salud y vida personal.",
                    moneyCost: 0,
                    delta: new StatDelta(-10, -10, 75, -8))
            };
        }

        public static string GetActDisplayName(SeasonAct act)
        {
            switch (act)
            {
                case SeasonAct.Spring:
                    return "Acto I · Primavera";
                case SeasonAct.Summer:
                    return "Acto II · Verano";
                case SeasonAct.Autumn:
                    return "Acto III · Otoño";
                case SeasonAct.Winter:
                    return "Acto IV · Invierno";
                default:
                    return act.ToString();
            }
        }

        public static string GetDayDisplayName(WorkWeekDay day)
        {
            switch (day)
            {
                case WorkWeekDay.Monday:
                    return "Lunes";
                case WorkWeekDay.Tuesday:
                    return "Martes";
                case WorkWeekDay.Wednesday:
                    return "Miércoles";
                case WorkWeekDay.Thursday:
                    return "Jueves";
                case WorkWeekDay.Friday:
                    return "Viernes";
                case WorkWeekDay.Weekend:
                    return "Fin de semana";
                default:
                    return day.ToString();
            }
        }

        public static string GetDocumentTypeLabel(DocumentType type)
        {
            switch (type)
            {
                case DocumentType.ApplicationLetter:
                    return "CARTA DE SOLICITUD";
                case DocumentType.Identification:
                    return "IDENTIFICACIÓN";
                case DocumentType.Passport:
                    return "PASAPORTE";
                case DocumentType.IncomeCertificate:
                    return "CERTIFICADO DE INGRESOS";
                case DocumentType.ResidenceCertificate:
                    return "CERTIFICADO DE DOMICILIO";
                case DocumentType.GuarantorCertificate:
                    return "CERTIFICADO DE AVAL";
                default:
                    return type.ToString().ToUpperInvariant();
            }
        }

        public static string GetPolicyManualText(SeasonAct act)
        {
            string baseRules =
                "MANUAL DE POLÍTICAS CORPORATIVAS\n\n" +
                "• APROBAR: todos los documentos están vigentes, completos, sin alertas de falsificación y dentro del monto permitido.\n\n" +
                "• DENEGAR: existe una alerta de falsificación, identidad inconsistente o alteración manual en cualquier documento.\n\n" +
                "• DEVOLVER: falta un documento obligatorio o algún certificado se encuentra vencido (error subsanable).";

            if (act == SeasonAct.Spring)
            {
                return baseRules + "\n\nNota Acto I: la acción ESCALAR se habilitará a partir de Verano.";
            }

            return baseRules +
                   "\n\n• ESCALAR A UN SUPERIOR: el monto supera $10.000 o se trata de un cliente especial que requiere revisión de dirección.\n\n" +
                   "Nota: los préstamos internacionales o de monto alto exigen PASAPORTE vigente.";
        }

        public static string GetMorningGreeting(SeasonAct act, WorkWeekDay day)
        {
            string dayName = GetDayDisplayName(day);
            switch (act)
            {
                case SeasonAct.Spring:
                    return $"¡Buenos días! Hoy es {dayName}. Tenemos una mañana tranquila; revisemos los expedientes con calma.";
                case SeasonAct.Summer:
                    return $"{dayName} en marcha. El ritmo sube este trimestre, pero mantener los días completos rinde mejor.";
                case SeasonAct.Autumn:
                    return $"{dayName}. El calendario avanza rápido. Despachemos la tanda antes de que caiga la tarde.";
                case SeasonAct.Winter:
                    return $"{dayName}. Quedan pocos correos en la bandeja. El tiempo se siente cada vez más corto.";
                default:
                    return $"Buenos días. {dayName}.";
            }
        }

        public static EndingNarrative GetEndingNarrative(EndingVariant variant)
        {
            switch (variant)
            {
                case EndingVariant.GoldenArchive:
                    return new EndingNarrative(
                        "El Archivo Dorado",
                        "La bandeja está vacía y por primera vez Tic Tac se detiene. Los ahorros se acumulan en silencio, pero la habitación quedó desierta. Todas las cartas marcadas para \"mañana\" siguen sin abrirse. El tiempo era lo único que no podías comprar.");
                case EndingVariant.WornMachine:
                    return new EndingNarrative(
                        "La Maquinaria Gastada",
                        "La bandeja está vacía y por primera vez Tic Tac se detiene. El cuerpo y la mente cedieron sosteniendo una rutina que siempre pedía un esfuerzo más. Afuera ya anochece y nadie llama a la ventana. El tiempo se fue sin esperar a que descansaras.");
                case EndingVariant.LateAttempt:
                    return new EndingNarrative(
                        "El Intento Tardío",
                        "La bandeja está vacía y por primera vez Tic Tac se detiene. Conservas pequeños recuerdos cálidos de las pausas que te permitiste, pero los años pasaron igual de rápido. Miras la ventana en silencio: incluso cuidando el paso, el tiempo sigue siendo el recurso más valioso.");
                default:
                    return new EndingNarrative(
                        "Silencio",
                        "Tic Tac se detuvo. El tiempo era lo más valioso.");
            }
        }
    }
}
