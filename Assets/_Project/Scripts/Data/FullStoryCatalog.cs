using System.Collections.Generic;
using TicTac.Domain;

namespace TicTac.Data
{
    public readonly struct PersonalLetterEntry
    {
        public string Title { get; }
        public string Sender { get; }
        public string Body { get; }
        public string TicTacRemark { get; }

        public PersonalLetterEntry(string title, string sender, string body, string ticTacRemark)
        {
            Title = title;
            Sender = sender;
            Body = body;
            TicTacRemark = ticTacRemark;
        }
    }

    public readonly struct ActInterludeNarrative
    {
        public string Headline { get; }
        public string TimeJumpCaption { get; }
        public string Body { get; }
        public string CorporateMemo { get; }

        public ActInterludeNarrative(string headline, string timeJumpCaption, string body, string corporateMemo)
        {
            Headline = headline;
            TimeJumpCaption = timeJumpCaption;
            Body = body;
            CorporateMemo = corporateMemo;
        }
    }

    public static class FullStoryCatalog
    {
        public static IReadOnlyList<LoanCase> CreateCasesForAct(SeasonAct act)
        {
            switch (act)
            {
                case SeasonAct.Spring:
                    return CreateSpringCases();
                case SeasonAct.Summer:
                    return CreateSummerCases();
                case SeasonAct.Autumn:
                    return CreateAutumnCases();
                case SeasonAct.Winter:
                    return CreateWinterCases();
                default:
                    return CreateSpringCases();
            }
        }

        private static IReadOnlyList<LoanCase> CreateSpringCases()
        {
            return new List<LoanCase>
            {
                new LoanCase(
                    "PR-101", "Elena Morales", 2400, false, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Elena Morales", "SOL-101", false, false, false,
                            "Solicita $2.400 para ampliar una pequeña panadería de barrio. Plazo: 18 meses."),
                        new LoanDocument(DocumentType.Identification, "Elena Morales", "ID-448912", false, false, false,
                            "Identificación vigente hasta 2029. Nombre y firma coinciden."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Elena Morales", "ING-8821", false, false, false,
                            "Ingresos mensuales estables de $1.450 verificados por contabilidad.")
                    },
                    "Todos los documentos estaban vigentes y completos; correspondía APROBAR."),

                new LoanCase(
                    "PR-102", "Tomás Herrera", 4200, false, LoanDecision.ReturnForCorrection, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Tomás Herrera", "SOL-102", false, false, false,
                            "Solicita $4.200 para reparar el techo de su vivienda familiar."),
                        new LoanDocument(DocumentType.Identification, "Tomás Herrera", "ID-710203", false, false, false,
                            "Identificación vigente. Datos personales correctos."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Tomás Herrera", "DOM-3309", true, false, false,
                            "Constancia de domicilio VENCIDA hace cuatro meses. Requiere actualización.")
                    },
                    "La constancia de domicilio estaba vencida; correspondía DEVOLVER."),

                new LoanCase(
                    "PR-103", "Martín Vega", 3800, true, LoanDecision.Deny, -6,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Martín Vega", "SOL-103", false, false, false,
                            "Antiguo compañero de escuela. Solicita ayuda urgente para gastos médicos de su madre."),
                        new LoanDocument(DocumentType.Identification, "Martín Vega", "ID-193844", false, false, false,
                            "Identificación vigente y legible."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Martín A. Vega", "ING-0041", false, false, true,
                            "ALERTA: sello de empresa alterado y monto tachado manualmente.")
                    },
                    "El certificado presentaba alteración manual; según el manual correspondía DENEGAR."),

                new LoanCase(
                    "PR-104", "Lucía Paredes", 1900, false, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Lucía Paredes", "SOL-104", false, false, false,
                            "Solicita $1.900 para adquirir herramientas de carpintería."),
                        new LoanDocument(DocumentType.Identification, "Lucía Paredes", "ID-605218", false, false, false,
                            "Identificación vigente y legible."),
                        new LoanDocument(DocumentType.GuarantorCertificate, "Pedro Paredes", "AV-2190", false, false, false,
                            "Aval solidario validado y sin deudas previas.")
                    },
                    "Documentación completa y aval validado; correspondía APROBAR."),

                new LoanCase(
                    "PR-105", "Jorge Salgado", 3100, false, LoanDecision.ReturnForCorrection, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Jorge Salgado", "SOL-105", false, false, false,
                            "Solicita $3.100 para renovar el mobiliario de su estudio de fotografía."),
                        new LoanDocument(DocumentType.Identification, "Jorge Salgado", "ID-512087", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Jorge Salgado", "NO ADJUNTO", false, true, false,
                            "Falta el certificado de ingresos obligatorio para aprobar el crédito.")
                    },
                    "Faltaba el certificado de ingresos; correspondía DEVOLVER para subsanar."),

                new LoanCase(
                    "PR-106", "Clara Mendoza", 2800, false, LoanDecision.Deny, -3,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Clara Mendoza", "SOL-106", false, false, false,
                            "Solicita $2.800 para abrir una pequeña florería."),
                        new LoanDocument(DocumentType.Identification, "C. Mendoza", "ID-992014", false, false, true,
                            "ALERTA: número de identificación duplicado en otro expediente activo."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Clara Mendoza", "DOM-4410", false, false, false,
                            "Domicilio verificado.")
                    },
                    "La identificación tenía bandera de duplicado/falsificación; correspondía DENEGAR.")
            };
        }

        private static IReadOnlyList<LoanCase> CreateSummerCases()
        {
            return new List<LoanCase>
            {
                new LoanCase(
                    "PR-201", "Sofía Delgado", 18500, false, LoanDecision.EscalateToSuperior, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Sofía Delgado", "SOL-201", false, false, false,
                            "Solicita $18.500 (supera el límite de $10.000 autorizado en Verano)."),
                        new LoanDocument(DocumentType.Passport, "Sofía Delgado", "PAS-88412", false, false, false,
                            "Pasaporte internacional vigente para operación en el extranjero."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Sofía Delgado", "ING-7723", false, false, false,
                            "Ingresos corporativos validados sin alertas.")
                    },
                    "El monto excedía el límite de $10.000; correspondía ESCALAR a un superior."),

                new LoanCase(
                    "PR-202", "Diego Navarro", 6500, false, LoanDecision.ReturnForCorrection, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Diego Navarro", "SOL-202", false, false, false,
                            "Operación con garantía internacional por $6.500."),
                        new LoanDocument(DocumentType.Identification, "Diego Navarro", "ID-551908", false, false, false,
                            "Identificación nacional vigente."),
                        new LoanDocument(DocumentType.Passport, "Diego Navarro", "NO ADJUNTO", false, true, false,
                            "Falta pasaporte obligatorio para préstamos con garantía exterior.")
                    },
                    "Faltaba el pasaporte obligatorio; correspondía DEVOLVER."),

                new LoanCase(
                    "PR-203", "Valeria Soto", 9200, false, LoanDecision.Deny, -4,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Valeria Soto", "SOL-203", false, false, false,
                            "Solicita $9.200 para refinanciar deudas personales."),
                        new LoanDocument(DocumentType.Identification, "V. R. Soto", "ID-309122", false, false, true,
                            "ALERTA: discrepancia de identidad y fotografía alterada."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Valeria Soto", "DOM-9104", false, false, false,
                            "Domicilio registrado en área urbana.")
                    },
                    "Se detectó falsificación en la identificación; correspondía DENEGAR."),

                new LoanCase(
                    "PR-204", "Andrés Castillo", 12000, false, LoanDecision.EscalateToSuperior, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Andrés Castillo", "SOL-204", false, false, false,
                            "Cliente especial con solicitud de $12.000 por encima del rango estándar."),
                        new LoanDocument(DocumentType.Passport, "Andrés Castillo", "PAS-20419", false, false, false,
                            "Pasaporte vigente y validado."),
                        new LoanDocument(DocumentType.GuarantorCertificate, "Inversiones Norte", "AV-9901", false, false, false,
                            "Aval corporativo sujeto a revisión de dirección.")
                    },
                    "Cliente especial y monto superior a $10.000; correspondía ESCALAR."),

                new LoanCase(
                    "PR-205", "Elena Morales", 5600, true, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Elena Morales", "SOL-205", false, false, false,
                            "Regresa un año después: pide $5.600 para un segundo horno en la panadería."),
                        new LoanDocument(DocumentType.Identification, "Elena Morales", "ID-448912", false, false, false,
                            "Identificación vigente. Historial impecable."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Elena Morales", "ING-9904", false, false, false,
                            "Ingresos crecientes y pagos anteriores cumplidos.")
                    },
                    "Todos los requisitos estaban en regla y dentro del límite; correspondía APROBAR."),

                new LoanCase(
                    "PR-206", "Mateo Cabrera", 7400, false, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Mateo Cabrera", "SOL-206", false, false, false,
                            "Solicita $7.400 para equipamiento de laboratorio clínico."),
                        new LoanDocument(DocumentType.Identification, "Mateo Cabrera", "ID-820341", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.GuarantorCertificate, "Clínica Central", "AV-5510", false, false, false,
                            "Aval institucional vigente y verificado.")
                    },
                    "Monto dentro del límite y documentación válida; correspondía APROBAR.")
            };
        }

        private static IReadOnlyList<LoanCase> CreateAutumnCases()
        {
            return new List<LoanCase>
            {
                new LoanCase(
                    "PR-301", "Tomás Herrera", 4900, true, LoanDecision.Deny, -7,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Tomás Herrera", "SOL-301", false, false, false,
                            "Varios años después: necesita $4.900 por cierre de su taller familiar."),
                        new LoanDocument(DocumentType.Identification, "Tomás Herrera", "ID-710203", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Tomás Herrera", "ING-1122", false, false, true,
                            "ALERTA: ingresos declarados inconsistentes y sello sin validar por auditoría.")
                    },
                    "El certificado presentaba inconsistencia grave; las políticas exigían DENEGAR."),

                new LoanCase(
                    "PR-302", "Inmobiliaria del Este", 8900, false, LoanDecision.EscalateToSuperior, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Inmobiliaria del Este", "SOL-302", false, false, false,
                            "Solicita $8.900. Supera el nuevo límite reducido de $7.000 de Otoño."),
                        new LoanDocument(DocumentType.Passport, "Carlos Méndez", "PAS-55210", false, false, false,
                            "Pasaporte corporativo vigente."),
                        new LoanDocument(DocumentType.GuarantorCertificate, "Grupo del Este", "AV-7741", false, false, false,
                            "Aval empresarial en revisión.")
                    },
                    "En Otoño el límite baja a $7.000; correspondía ESCALAR a un superior."),

                new LoanCase(
                    "PR-303", "Paula Ríos", 3200, false, LoanDecision.ReturnForCorrection, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Paula Ríos", "SOL-303", false, false, false,
                            "Solicita $3.200 para gastos escolares y mudanza."),
                        new LoanDocument(DocumentType.Identification, "Paula Ríos", "ID-441209", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Paula Ríos", "DOM-0842", true, false, false,
                            "Certificado de domicilio VENCIDO bajo la nueva norma trimestral.")
                    },
                    "Domicilio vencido según la norma trimestral; correspondía DEVOLVER."),

                new LoanCase(
                    "PR-304", "Fernando Ortiz", 6100, false, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Fernando Ortiz", "SOL-304", false, false, false,
                            "Refinanciamiento estándar por $6.100 (bajo el límite de $7.000)."),
                        new LoanDocument(DocumentType.Identification, "Fernando Ortiz", "ID-667410", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Fernando Ortiz", "ING-4319", false, false, false,
                            "Ingresos verificados automáticamente.")
                    },
                    "Cumple el límite y las validaciones de Otoño; correspondía APROBAR."),

                new LoanCase(
                    "PR-305", "Nadia Benítez", 7800, false, LoanDecision.EscalateToSuperior, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Nadia Benítez", "SOL-305", false, false, false,
                            "Solicita $7.800 para tratamiento especializado en el exterior."),
                        new LoanDocument(DocumentType.Passport, "Nadia Benítez", "PAS-77801", false, false, false,
                            "Pasaporte vigente."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Nadia Benítez", "ING-3008", false, false, false,
                            "Ingresos estables y verificados.")
                    },
                    "Supera el tope de $7.000 de Otoño; correspondía ESCALAR."),

                new LoanCase(
                    "PR-306", "Héctor Silva", 2600, false, LoanDecision.Deny, -5,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Héctor Silva", "SOL-306", false, false, false,
                            "Solicita $2.600 para cubrir atrasos de alquiler."),
                        new LoanDocument(DocumentType.Identification, "H. Silva", "ID-221908", false, false, true,
                            "ALERTA: documento reportado como inválido en el registro central."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Héctor Silva", "DOM-5512", false, false, false,
                            "Domicilio coincidente.")
                    },
                    "La identificación tenía reporte de invalidez; correspondía DENEGAR.")
            };
        }

        private static IReadOnlyList<LoanCase> CreateWinterCases()
        {
            return new List<LoanCase>
            {
                new LoanCase(
                    "PR-401", "Elena Morales", 2100, true, LoanDecision.Approve, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Elena Morales", "SOL-401", false, false, false,
                            "Han pasado décadas. La antigua panadería ya cerró; solicita $2.100 para reparaciones de hogar."),
                        new LoanDocument(DocumentType.Identification, "Elena Morales", "ID-448912", false, false, false,
                            "Identificación renovada y vigente. Una fotografía mucho más antigua en el historial."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Elena Morales", "ING-9990", false, false, false,
                            "Pensión mensual verificada sin observaciones.")
                    },
                    "Última documentación en regla; correspondía APROBAR."),

                new LoanCase(
                    "PR-402", "Expediente Automatizado 884", 11500, false, LoanDecision.EscalateToSuperior, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Cuenta Corporativa 884", "SOL-402", false, false, false,
                            "Solicitud impersonal por $11.500. Ya nadie escribe una carta personal."),
                        new LoanDocument(DocumentType.Passport, "Representante Legal", "PAS-00912", false, false, false,
                            "Pasaporte vigente."),
                        new LoanDocument(DocumentType.GuarantorCertificate, "Holding Central", "AV-0008", false, false, false,
                            "Aval sujeto a autorización superior.")
                    },
                    "Supera el tope de $7.000; correspondía ESCALAR."),

                new LoanCase(
                    "PR-403", "Rosa Álvarez", 1800, false, LoanDecision.ReturnForCorrection, 0,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Rosa Álvarez", "SOL-403", false, false, false,
                            "Solicita $1.800 para calefacción de invierno."),
                        new LoanDocument(DocumentType.Identification, "Rosa Álvarez", "ID-109445", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.ResidenceCertificate, "Rosa Álvarez", "DOM-0122", false, true, false,
                            "Falta constancia actualizada exigida por el sistema.")
                    },
                    "Faltaba la constancia de domicilio; correspondía DEVOLVER."),

                new LoanCase(
                    "PR-404", "Samuel Vega", 3000, false, LoanDecision.Deny, -8,
                    new[]
                    {
                        new LoanDocument(DocumentType.ApplicationLetter, "Samuel Vega", "SOL-404", false, false, false,
                            "Sobrino de Martín Vega. Su solicitud lleva el mismo apellido que viste al comienzo."),
                        new LoanDocument(DocumentType.Identification, "Samuel Vega", "ID-884012", false, false, false,
                            "Identificación vigente."),
                        new LoanDocument(DocumentType.IncomeCertificate, "Samuel Vega", "ING-4002", false, false, true,
                            "ALERTA: discrepancia detectada en verificación bancaria.")
                    },
                    "Alerta bancaria activa en el certificado; correspondía DENEGAR.")
            };
        }

        public static IReadOnlyList<PersonalLetterEntry> CreatePersonalLetters()
        {
            return new List<PersonalLetterEntry>
            {
                new PersonalLetterEntry(
                    "Invitación a cenar",
                    "Marta",
                    "\"Hace meses que empezaste en esa oficina. ¿Nos vemos este viernes sin hablar de trabajo?\"",
                    "\"Terminemos la tanda de hoy y la dejamos en la bandeja para mañana.\""),
                new PersonalLetterEntry(
                    "Dos entradas para el concierto",
                    "Lucas",
                    "\"Conseguí entradas para la banda que nos gustaba. El sábado a las ocho, te guardo una.\"",
                    "\"Mejor no perder el ritmo esta semana. Ya habrá otra fecha.\""),
                new PersonalLetterEntry(
                    "Postales de viaje",
                    "Marta",
                    "\"Te envié unas fotos de la costa. Habríamos pasado una gran tarde ahí.\"",
                    "\"Qué lindas vistas. Guardémoslas aquí para revisarlas después.\""),
                new PersonalLetterEntry(
                    "Aviso de mudanza",
                    "Lucas",
                    "\"Nos mudamos a otra ciudad el próximo mes. Pásate cuando puedas antes de que cierren las cajas.\"",
                    "\"Ahora mismo la bandeja está llena. Apílemosla para el fin de semana.\""),
                new PersonalLetterEntry(
                    "Mensaje tras años de silencio",
                    "Marta",
                    "\"Encontré una foto vieja de nosotros en un cajón. Espero que estés bien y descansando.\"",
                    "\"El reloj no se detiene. Sigamos con los expedientes.\""),
                new PersonalLetterEntry(
                    "Recordatorio sin abrir",
                    "Sistema postal",
                    "\"Una tarjeta devuelta con el sello borroso. Ya no queda remitente en la dirección anterior.\"",
                    "\"Colócala encima del resto.\"")
            };
        }

        public static IReadOnlyList<RandomEvent> CreateRandomEvents()
        {
            return new List<RandomEvent>
            {
                new RandomEvent("EV-SP-1", "Saludo en la ventana", "Un vecino se detiene frente al vidrio para saludarte con una sonrisa.", true, new StatDelta(2, 6, 0, 8), SeasonAct.Spring, SeasonAct.Summer),
                new RandomEvent("EV-SP-2", "Café recién hecho", "Alguien deja una taza humeante junto al escritorio antes de salir.", true, new StatDelta(4, 5, 0, 5), SeasonAct.Spring, SeasonAct.Summer),
                new RandomEvent("EV-SP-3", "Aroma de panadería", "El viento de primavera trae olor a pan recién horneado desde la esquina.", true, new StatDelta(2, 6, 0, 4), SeasonAct.Spring, SeasonAct.Spring),
                new RandomEvent("EV-SP-4", "Lluvia tranquila", "Unas gotas suaves golpean la ventana y bajan la tensión del día.", true, new StatDelta(2, 7, 0, 2), SeasonAct.Spring, SeasonAct.Autumn),
                new RandomEvent("EV-SU-1", "Mensaje de un amigo", "Un breve mensaje te recuerda una tarde compartida hace años.", true, new StatDelta(0, 6, 0, 7), SeasonAct.Summer, SeasonAct.Autumn),
                new RandomEvent("EV-SU-2", "Atardecer dorado", "La luz de verano cruza todo el escritorio por unos minutos.", true, new StatDelta(2, 5, 0, 2), SeasonAct.Summer, SeasonAct.Summer),
                new RandomEvent("EV-SU-3", "Bono de puntualidad", "La corporación añade un pequeño incentivo por entregas consecutivas.", false, new StatDelta(-2, -2, 30, -2), SeasonAct.Summer, SeasonAct.Autumn),
                new RandomEvent("EV-SU-4", "Ajuste de servicios", "Llega una factura inesperada del edificio que reduce tus ahorros.", false, new StatDelta(0, -4, -30, 0), SeasonAct.Summer, SeasonAct.Winter),
                new RandomEvent("EV-AU-1", "Hojas secas en el marco", "Observas caer hojas ocres en silencio durante un segundo.", true, new StatDelta(0, 4, 0, 0), SeasonAct.Autumn, SeasonAct.Autumn),
                new RandomEvent("EV-AU-2", "Gasto médico", "El cansancio acumulado obliga a comprar medicamentos.", false, new StatDelta(4, -3, -40, 0), SeasonAct.Autumn, SeasonAct.Winter),
                new RandomEvent("EV-AU-3", "Calle silenciosa", "Miras por la ventana y ya no pasa nadie que reconozcas.", false, new StatDelta(-2, -6, 0, -5), SeasonAct.Autumn, SeasonAct.Winter),
                new RandomEvent("EV-AU-4", "Recordatorio automático", "Un aviso bancario reemplaza las cartas personales que solían llegar.", false, new StatDelta(0, -4, 0, -4), SeasonAct.Autumn, SeasonAct.Winter),
                new RandomEvent("EV-WI-1", "Nieve sin huellas", "La acera permanece vacía bajo la luz gris del atardecer.", false, new StatDelta(-2, -5, 0, -4), SeasonAct.Winter, SeasonAct.Winter),
                new RandomEvent("EV-WI-2", "Fotografía descolorida", "Encuentras una foto vieja al mover una carpeta. Te detienes un instante.", true, new StatDelta(0, 3, 0, 2), SeasonAct.Winter, SeasonAct.Winter)
            };
        }

        public static IReadOnlyList<WeekendActivity> CreateWeekendActivitiesForAct(SeasonAct act)
        {
            switch (act)
            {
                case SeasonAct.Spring:
                    return new List<WeekendActivity>
                    {
                        new WeekendActivity("WK-FRIENDS-SP", "Reunión con amigos", "Cena tranquila lejos de los expedientes.", 55, new StatDelta(4, 14, 0, 16)),
                        new WeekendActivity("WK-HEALTH-SP", "Chequeo médico y parque", "Atención física y caminata al aire libre.", 45, new StatDelta(18, 6, 0, 2)),
                        new WeekendActivity("WK-REST-SP", "Descansar en casa", "Pausa sencilla sin costo para recuperar algo de energía.", 0, new StatDelta(8, 8, 0, 2)),
                        new WeekendActivity("WK-OT-SP", "Turno extra de fin de semana", "Más dinero a cambio de salud y vínculos.", 0, new StatDelta(-10, -10, 75, -8))
                    };
                case SeasonAct.Summer:
                    return new List<WeekendActivity>
                    {
                        new WeekendActivity("WK-FRIENDS-SU", "Salir con amigos", "Una tarde compartida; todo cuesta un poco más ahora.", 70, new StatDelta(4, 13, 0, 14)),
                        new WeekendActivity("WK-HEALTH-SU", "Consulta y ejercicio", "Mantener el cuerpo en pie frente a la carga laboral.", 60, new StatDelta(16, 6, 0, 2)),
                        new WeekendActivity("WK-REST-SU", "Descansar en casa", "Sin costo, aunque el cansancio empieza a durar más.", 0, new StatDelta(6, 6, 0, 1)),
                        new WeekendActivity("WK-OT-SU", "Horas extra de cierre", "Despacha pendientes atrasados por un pago adicional.", 0, new StatDelta(-12, -11, 95, -10))
                    };
                case SeasonAct.Autumn:
                    return new List<WeekendActivity>
                    {
                        new WeekendActivity("WK-FRIENDS-AU", "Intentar reunirse", "Pocos tienen tiempo libre, pero ayuda a recordar.", 85, new StatDelta(2, 10, 0, 10)),
                        new WeekendActivity("WK-HEALTH-AU", "Tratamiento médico", "Cuesta caro aliviar el desgaste acumulado.", 75, new StatDelta(14, 4, 0, 0)),
                        new WeekendActivity("WK-REST-AU", "Quedarse en silencio", "Sin costo; apenas alcanza para sostener la semana.", 0, new StatDelta(4, 4, 0, 0)),
                        new WeekendActivity("WK-OT-AU", "Turno extra nocturno", "Ingreso urgente a costa de un fuerte desgaste.", 0, new StatDelta(-14, -13, 110, -10))
                    };
                case SeasonAct.Winter:
                    return new List<WeekendActivity>
                    {
                        new WeekendActivity("WK-FRIENDS-WI", "Llamada breve a un conocido", "Apenas unos minutos antes de volver al silencio.", 40, new StatDelta(0, 6, 0, 6)),
                        new WeekendActivity("WK-HEALTH-WI", "Descanso médico", "Solo alivia el cansancio más superficial.", 65, new StatDelta(10, 3, 0, 0)),
                        new WeekendActivity("WK-REST-WI", "Mirar la nieve", "Sin costo. El tiempo corre igual de rápido.", 0, new StatDelta(2, 2, 0, 0)),
                        new WeekendActivity("WK-OT-WI", "Último turno extra", "Más números en la cuenta, menos fuerza en el cuerpo.", 0, new StatDelta(-14, -12, 95, -8))
                    };
                default:
                    return VerticalSliceCatalog.CreateWeekendActivities();
            }
        }

        public static ActInterludeNarrative GetActInterlude(SeasonAct fromAct, SeasonAct toAct)
        {
            if (toAct == SeasonAct.Summer)
            {
                return new ActInterludeNarrative(
                    "Acto II — Verano",
                    "Han pasado varias semanas desde tu primer día...",
                    "Recibes un pequeño ascenso y el escritorio se llena más rápido. La luz del verano es intensa, pero los días comienzan a medirse en metas y bonos.",
                    "Nueva política: se habilita ESCALAR A UN SUPERIOR (montos mayores a $10.000) y se exige PASAPORTE en operaciones internacionales.");
            }

            if (toAct == SeasonAct.Autumn)
            {
                return new ActInterludeNarrative(
                    "Acto III — Otoño",
                    "El calendario ya salta meses enteros...",
                    "Las hojas cambian de color y los rostros afuera se vuelven extraños. El descanso no rinde igual que antes y el sonido del reloj empieza a llenar toda la habitación.",
                    "Nueva política: el límite de autorización se reduce a $7.000. Las excepciones deben escalarse de inmediato.");
            }

            return new ActInterludeNarrative(
                "Acto IV — Invierno",
                "Los años se escurrieron sin hacer ruido...",
                "La luz se apaga temprano, la planta de la ventana se secó y la bandeja recibe apenas unos pocos expedientes aislados. Cada jornada pasa en un suspiro.",
                "Sin nuevos memorandos. Solo queda terminar la última tanda.");
        }

        public static string GetPolicyManualText(SeasonAct act)
        {
            string common =
                "MANUAL DE POLÍTICAS CORPORATIVAS\n\n" +
                "• APROBAR: documentos completos, vigentes, sin alertas y dentro del límite de autorización.\n\n" +
                "• DENEGAR: alerta de falsificación, documento alterado, inválido o inconsistente.\n\n" +
                "• DEVOLVER: falta un documento obligatorio o algún certificado está vencido (error subsanable).";

            switch (act)
            {
                case SeasonAct.Spring:
                    return common + "\n\nActo I (Primavera): aún no es necesario escalar casos.";
                case SeasonAct.Summer:
                    return common +
                           "\n\n• ESCALAR A UN SUPERIOR: montos mayores a $10.000 o clientes especiales.\n\n" +
                           "Acto II (Verano): los préstamos internacionales exigen PASAPORTE vigente.";
                case SeasonAct.Autumn:
                    return common +
                           "\n\n• ESCALAR A UN SUPERIOR: montos mayores a $7.000 o clientes especiales.\n\n" +
                           "Acto III (Otoño): el tope autorizado bajó a $7.000. Normas trimestrales estrictas.";
                case SeasonAct.Winter:
                    return common +
                           "\n\n• ESCALAR A UN SUPERIOR: montos mayores a $7.000 o cuentas corporativas.\n\n" +
                           "Acto IV (Invierno): quedan pocos expedientes antes del cierre.";
                default:
                    return common;
            }
        }

        public static string GetTicTacFeedback(SeasonAct act, LoanCase loanCase, LoanEvaluationResult result)
        {
            if (result.IsCorrect)
            {
                switch (act)
                {
                    case SeasonAct.Spring:
                        return $"¡Excelente trabajo! Bono aplicado: +${result.Delta.Money}. Sigamos con calma.";
                    case SeasonAct.Summer:
                        return $"Correcto (+${result.Delta.Money}). Buen ritmo, mantengamos la precisión.";
                    case SeasonAct.Autumn:
                        return $"Registrado (+${result.Delta.Money}). Siguiente expediente.";
                    case SeasonAct.Winter:
                        return $"Hecho (+${result.Delta.Money}). Queda poco tiempo.";
                    default:
                        return $"Correcto (+${result.Delta.Money}).";
                }
            }

            string reason = string.IsNullOrWhiteSpace(loanCase.FeedbackReason)
                ? "Revisa las reglas del manual."
                : loanCase.FeedbackReason;

            return $"Descuento: -${System.Math.Abs(result.Delta.Money)}. {reason}";
        }
    }
}
