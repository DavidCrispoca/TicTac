using System;
using System.Collections.Generic;
using ElServicio.Domain;

namespace ElServicio.Data
{
    public static class CutsceneCatalog
    {
        private const string AmbientPath = "Audio/Cutscenes/CutsceneSuspenseAmbience";
        private static readonly IReadOnlyList<CutsceneDefinition> CutscenesCache = BuildCutscenes();

        public static IReadOnlyList<CutsceneDefinition> GetAll() => CutscenesCache;

        public static CutsceneDefinition GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            for (int i = 0; i < CutscenesCache.Count; i++)
            {
                if (string.Equals(CutscenesCache[i].Id, id, StringComparison.Ordinal))
                {
                    return CutscenesCache[i];
                }
            }

            return null;
        }

        private static IReadOnlyList<CutsceneDefinition> BuildCutscenes()
        {
            return new[]
            {
                new CutsceneDefinition(
                    id: CutsceneTriggerService.UniformId,
                    chapterEyebrow: "ACTO I  ·  CHAPINERO",
                    title: "El uniforme invisible",
                    sceneDescription: "Llueve sobre el cuarto. Sobre el escritorio, el primer dinero mal habido.",
                    backgroundResourcePath: "UI/Cutscenes/Cutscene_01_RainWindow",
                    ambientResourcePath: AmbientPath,
                    startTickBpm: 44f,
                    endTickBpm: 54f,
                    phoneClockTime: "01:12 a.m.",
                    chatHeaderTitle: "Notas · Chapinero",
                    lines: new[]
                    {
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Con este chaleco uno es invisible, parce. La gente solo mira la copa, nunca al chino que la sirve.",
                            "Audio/Cutscenes/cs01_01",
                            pauseAfterSeconds: 0.7f),
                        new CutsceneLine(
                            "Coordinación · Nota de voz",
                            CutsceneSpeakerRole.AgencyMessage,
                            "Buen turno anoche. Un invitado preguntó por un mesero por un reloj embolatado, pero ni se acordaba de tu cara.",
                            "Audio/Cutscenes/cs01_02",
                            preSfxResourcePath: "Audio/Cutscenes/sfx_msg_chime",
                            pauseAfterSeconds: 0.75f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Qué visaje... igual ya coroné.",
                            "Audio/Cutscenes/cs01_03",
                            pauseAfterSeconds: 1.0f)
                    }),

                new CutsceneDefinition(
                    id: CutsceneTriggerService.NotCopsId,
                    chapterEyebrow: "ACTO II  ·  CALLE 72",
                    title: "Esos no son tombos",
                    sceneDescription: "Una camioneta negra polarizada frena frente al portón bajo el aguacero.",
                    backgroundResourcePath: "UI/Cutscenes/Cutscene_02_BlackSuv",
                    ambientResourcePath: AmbientPath,
                    startTickBpm: 60f,
                    endTickBpm: 76f,
                    phoneClockTime: "02:05 a.m.",
                    chatHeaderTitle: "Portería Edificio",
                    lines: new[]
                    {
                        new CutsceneLine(
                            "Portero · Citófono",
                            CutsceneSpeakerRole.Doorman,
                            "Oiga, chino, bajaron dos manes encorbatados preguntando por el pelado de catering.",
                            "Audio/Cutscenes/cs02_01",
                            preSfxResourcePath: "Audio/Cutscenes/sfx_intercom_beep",
                            pauseAfterSeconds: 0.55f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "¿Eran tombos o qué, vecino?",
                            "Audio/Cutscenes/cs02_02",
                            pauseAfterSeconds: 0.5f),
                        new CutsceneLine(
                            "Portero · Citófono",
                            CutsceneSpeakerRole.Doorman,
                            "Qué tombos ni qué nada, esos no cargan placa. Les metí el cuento de que usted ni duerme acá, pero ábrase porque eso huele feo.",
                            "Audio/Cutscenes/cs02_03",
                            pauseAfterSeconds: 0.8f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "En la 72 me metí con los que no ponen denuncio. Se calentó el parche.",
                            "Audio/Cutscenes/cs02_04",
                            pauseAfterSeconds: 1.0f)
                    }),

                new CutsceneDefinition(
                    id: CutsceneTriggerService.NoReturnId,
                    chapterEyebrow: "ACTO III  ·  MEDIANOCHE",
                    title: "Coger la curva o desaparecer",
                    sceneDescription: "Un café vacío. Un sobre manila sin nombre sobre la madera.",
                    backgroundResourcePath: "UI/Cutscenes/Cutscene_03_MidnightCafe",
                    ambientResourcePath: AmbientPath,
                    startTickBpm: 78f,
                    endTickBpm: 98f,
                    phoneClockTime: "12:48 a.m.",
                    chatHeaderTitle: "Contacto Cifrado",
                    lines: new[]
                    {
                        new CutsceneLine(
                            "Contacto anónimo",
                            CutsceneSpeakerRole.AnonymousContact,
                            "Vea, llave, no se haga el bobo. Los duros de la 72 y los de la Zona T pagan la misma vuelta de seguridad privada. Ya cruzaron las listas de meseros.",
                            "Audio/Cutscenes/cs03_01",
                            pauseAfterSeconds: 0.65f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Pues me pierdo unos meses, dejo de camellar y ya.",
                            "Audio/Cutscenes/cs03_02",
                            pauseAfterSeconds: 0.55f),
                        new CutsceneLine(
                            "Contacto anónimo",
                            CutsceneSpeakerRole.AnonymousContact,
                            "¿Usted es bobo o qué? Ya tienen su jeta fichada. Si sigue dando papaya en Bogotá, lo desaparecen.",
                            "Audio/Cutscenes/cs03_03",
                            pauseAfterSeconds: 0.7f),
                        new CutsceneLine(
                            "Contacto anónimo",
                            CutsceneSpeakerRole.AnonymousContact,
                            "Reúna las lucas, pague los papeles y cójase un avión. Aquí ya está muerto.",
                            "Audio/Cutscenes/cs03_04",
                            pauseAfterSeconds: 1.1f)
                    }),

                new CutsceneDefinition(
                    id: CutsceneTriggerService.LastNightId,
                    chapterEyebrow: "ACTO IV  ·  EL ÚLTIMO TURNO",
                    title: "La última vuelta",
                    sceneDescription: "Pasaporte nuevo sobre el escritorio. Abajo, un carro espera con las luces prendidas.",
                    backgroundResourcePath: "UI/Cutscenes/Cutscene_04_PassportCar",
                    ambientResourcePath: AmbientPath,
                    startTickBpm: 100f,
                    endTickBpm: 126f,
                    phoneClockTime: "03:19 a.m.",
                    chatHeaderTitle: "Número Oculto",
                    lines: new[]
                    {
                        new CutsceneLine(
                            "Número oculto",
                            CutsceneSpeakerRole.HiddenPhone,
                            "Bonito apartamento. Qué lástima que no lo vas a estrenar.",
                            "Audio/Cutscenes/cs04_01",
                            postSfxResourcePath: "Audio/Cutscenes/sfx_phone_hangup",
                            pauseAfterSeconds: 0.9f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Ya nos pillaron la guarida. Pasaporte listo... un último camello en Palacio, corono lo que falta y vuelo derecho pa' El Dorado.",
                            "Audio/Cutscenes/cs04_02",
                            pauseAfterSeconds: 0.75f),
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Mañana este man ya no existe.",
                            "Audio/Cutscenes/cs04_03",
                            pauseAfterSeconds: 1.1f)
                    }),

                new CutsceneDefinition(
                    id: CutsceneTriggerService.HallwayStepsId,
                    chapterEyebrow: "ALERTA  ·  SOSPECHA CRÍTICA",
                    title: "Pasos en el pasillo",
                    sceneDescription: "Dos zapatos frenan al otro lado de la puerta.",
                    backgroundResourcePath: "UI/Cutscenes/Cutscene_05_DoorShadow",
                    ambientResourcePath: AmbientPath,
                    startTickBpm: 108f,
                    endTickBpm: 136f,
                    phoneClockTime: "02:51 a.m.",
                    chatHeaderTitle: "Nota de voz · Alerta",
                    lines: new[]
                    {
                        new CutsceneLine(
                            "Protagonista",
                            CutsceneSpeakerRole.Protagonist,
                            "Me están respirando en la nuca, qué gonorrea. O me pongo juicioso a cubrir turnos limpios pa' bajar el visaje... o acelero la fuga ya.",
                            "Audio/Cutscenes/cs05_01",
                            preSfxResourcePath: "Audio/Cutscenes/sfx_footsteps_hallway",
                            pauseAfterSeconds: 1.2f)
                    })
            };
        }
    }
}
