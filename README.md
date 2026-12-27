# TicTac (El Servicio)

Juego 2D de sigilo social, simulación de servicio y gestión ambientado en **Bogotá, Colombia**, desarrollado en **Unity 6 (`6000.3.27f1`, 2D URP)** con pixel art de alta densidad y estilo noir moderno.

## Premisa

El protagonista trabaja como mesero de catering en Bogotá y usa su uniforme como fachada para robar a los asistentes de cenas y eventos cada vez más exclusivos. Mientras cumple tareas reales de servicio para ganar reputación y acceder a mejores ofertas, debe evadir cámaras y guardias, resolver minijuegos contrarreloj cuando actúa frente a invitados, gestionar su capacidad de carga mediante una maleta ubicada en una **bodega aparte** y cubrir turnos completamente limpios cuando aumenta la sospecha de sus jefes.

El objetivo final es reunir el capital necesario, conseguir el contacto de documentos falsos y completar el golpe de la **Posesión Presidencial** para huir del país, descubriendo el costo emocional de quedarse sin familia ni amigos y vivir escondido.

Consulta el documento completo de diseño en [guion.md](guion.md).

## Niveles iniciales (4 escenarios en Bogotá)

Cada golpe cuenta con un plano arquitectónico distinto, progresivamente más grande, con más habitaciones conectadas por puertas, mayor cantidad de asistentes y una bodega aparte para guardar el botín:

1. **Evento Familiar Sencillo** — Barrio La Soledad, Teusaquillo (`22×14`, **4 habitaciones**, 6 invitados ambientales, `Bodega de servicio`).
2. **Evento Empresarial** — Centro Financiero, Calle 72 (`30×18`, **6 habitaciones**, 12 invitados ambientales, `Bodega de insumos`).
3. **Estreno VIP de Película** — Zona T, Chapinero Alto (`38×22`, **8 habitaciones**, 18 invitados ambientales, `Bodega de catering`).
4. **Posesión Presidencial (Golpe Final)** — Centro Histórico, Palacio de Nariño (`46×26`, **10 habitaciones**, 26 invitados ambientales, `Bodega del montacargas`).

Cada noche las ofertas generan un subconjunto aleatorio de botines, habitaciones asignadas y **horarios escalonados de aparición** (reloj nocturno iniciando a las `20:00`).

## Pantalla de inicio, guardado único y configuraciones

- **Pantalla de inicio (`StartMenuUI`):** fondo full-bleed noir con la ilustración del mesero robando un reloj de oro (`Resources/UI/StartMenuBackground.png`), título gráfico **TicTac** en dos tonos con emblema de reloj y tres botones:
  - **Nueva Partida:** inicia una carrera nueva en el único slot de guardado. Si ya existe una partida guardada, pide confirmación antes de borrarla y sobrescribirla.
  - **Cargar Partida:** muestra resumen compacto (`Noche · Dinero`) o permanece deshabilitada (`Sin datos`) si no existe guardado.
  - **Configuraciones:** panel con scroll y aplicación en vivo persistido en `tictac_settings.json` (**Audio**: Volumen general, Música, SFX; **Pantalla**: Modo Completa / Sin bordes / Ventana, Resolución, VSync, Límite FPS; **Jugabilidad**: Controles en pantalla, Suavizado de cámara y Tiempo en minijuegos `+25%`).

## Minijuegos compactos y resúmenes estilo créditos

- **Minijuegos de robo (`StealMinigameUI`):** tarjetas visuales con mínimo texto (fichas de teclas con progreso por color o pips de clic rápido + botón `ROBAR`) y barra de tiempo que vira a rojo por debajo del `35%`.
- **Resúmenes y final cinematográficos (`CinematicSummaryUI`):** pantallas centradas con barras letterbox, estética noir dorada y auto-scroll suave estilo **créditos de película** (2 columnas): balance de la noche, botín en maleta/confiscado, crónica cronológica completa (`ActivityLog`), consecuencias/mensajes nuevos y epílogo final.

## Cinemáticas entre golpes y audio dinámico `TicTac`

- **Cinemáticas en celular (`CutsceneOverlayUI`):** 5 escenas noir disparadas por hitos (primer robo familiar, evento empresarial, desbloqueo de contacto / estreno VIP, compra de documentos falsos y alerta de sospecha `>= 70`). Se presentan en una interfaz de smartphone noir con **notas de voz** cuyas cabeceras, avatares, colores, alineación y barras de onda animadas cambian según quien habla (`Protagonista`, `Coordinación`, `Portero`, `Contacto anónimo` y llamada entrante en rojo para `Número oculto`).
- **Voces y SFX:** 15 voces neurales en español masterizadas con `ffmpeg` (con EQ/filtros por contexto), ambiente nocturno de suspenso (`CutsceneSuspenseAmbience.ogg`) y efectos (sting noir, notificación, citófono, corte telefónico, pasos en el pasillo y pops de notas de voz).
- **Pulso dinámico `TicTac` (`TicTacAudioController`):** reloj mecánico alternando `tic`/`tac` (más un sub-pulso grave de ansiedad al subir el ritmo). Arranca lento en las primeras escenas (`44→54 BPM`) y en los primeros golpes (`36 BPM` base en Familiar) y se acelera progresivamente en cinemáticas (`hasta 136 BPM`), entre niveles (`36 / 52 / 70 / 88 BPM`) y dentro de cada golpe según tiempo transcurrido, botín encima, sospecha, tarea urgente y minijuego activo (`hasta 160 BPM`).

## Vistas y cámaras

- **Fase Evento:** cámara enfocada únicamente en la habitación actual donde se encuentra el jugador, atenuando el resto del edificio; paredes sólidas con puertas y maleta ubicada en una bodega aparte.
- **Fase Apartamento:** escena **2D Isométrico (`Isometric Z As Y`)** en pixel art moderno de alta densidad con paredes altas, ventana nocturna de Bogotá, **camarote**, **cocina integrada**, **escritorio con portátil**, espacio para caminar y protagonista hombre joven vestido de oscuro.
  - **Portátil (`BogotáOS`):** todas las gestiones de robos, compras y mensajes se abren desde el portátil del escritorio en una interfaz con scroll vertical dividida en **`Trabajos`**, **`Hogar`**, **`Personaje`** y **`Mensajes`**.
  - **Descanso en el camarote:** ir a dormir avanza la noche y recarga las ofertas de trabajo y los artículos rotativos de `Personaje`.

## Estructura del proyecto

- `Assets/_Project/Scripts/Domain/` — Lógica pura en C# sin dependencias de `UnityEngine` (`ElServicio.Domain`): modelos de niveles, planos multi-habitación (`EventLayoutModels`), botines con horario (`LootModels`), aleatorización (`LootRandomizerService`), ofertas (`OfferGenerationService`), rotación de artículos (`ShopRotationService`), sesiones con crónica cronológica (`EventSessionService`), progresión/sospecha/despido (`CareerProgressionService`), configuraciones (`GameSettingsData`), cinemáticas y disparadores (`CutsceneModels`, `CutsceneTriggerService`), calculadora de tempo (`TicTacTempoCalculator`) y snapshots de guardado (`GameSaveSnapshot`).
- `Assets/_Project/Scripts/Data/` — Catálogo de Bogotá (`BogotaGameCatalog`), planos de los 4 edificios (`EventFloorplanCatalog`), catálogo de las 5 cinemáticas (`CutsceneCatalog`), `ScriptableObjects` editables (`EventLevelSO`, `LootItemSO`, `ApartmentTierSO`), persistencia JSON de partida y slot único (`JsonFileSaveRepository`, `GameSaveSlotService`) y persistencia de configuraciones (`JsonFileSettingsRepository`).
- `Assets/_Project/Scripts/Presentation/` — Vistas y controladores con New Input System (`Keyboard.current`): pantalla de inicio y configuraciones (`StartMenuUI`, `GameSettingsApplier`), minijuegos compactos (`StealMinigameUI`), resúmenes y final estilo créditos (`CinematicSummaryUI`), cinemáticas en celular y audio (`CutsceneOverlayUI`, `CutsceneAudioPlayer`, `TicTacAudioController`), fábrica de pixel art de alta densidad (`HighResPixelArtFactory`), constructor de edificios multi-habitación (`EventVenueBuilder`), cámara enfocada por habitación (`PartyHardCameraController`), apartamento isométrico con colisiones (`ApartmentIsometricView`), interfaz del portátil con scroll (`LaptopOverlayUI`), NPCs/guardias/cámaras y flujo principal (`ElServicioGameController`).
- `Assets/_Project/Scripts/Editor/` — Importador pixel art (`Point` para sprites y `Bilinear` sin compresión para `Resources/UI/`), generador de assets/escenas (`ElServicioProjectBootstrap`) y pipeline de compilación Windows x64 (`ElServicioBuildPipeline`).
- `Assets/_Project/Resources/UI/` — Ilustración de fondo del menú (`StartMenuBackground.png`) y 5 ilustraciones noir 16:9 de cinemáticas (`Cutscenes/`).
- `Assets/_Project/Resources/Audio/Cutscenes/` — 26 clips `.ogg` (15 voces neurales, ambiente de suspenso en loop sin tick fijo, SFX narrativos, `sfx_tic`, `sfx_tac`, `sfx_tictac_sub`, `sfx_voicenote_in` y `sfx_voicenote_out`).
- `Assets/_Project/Data/` — Assets de niveles y apartamentos generados por el editor.
- `Assets/_Project/Scenes/` — Escenas `ApartmentHome.unity` y `EventLevel01_Family.unity`.
- `Assets/_Project/Tests/EditMode/` — Pruebas unitarias NUnit (incluye escalado de planos, bodega aparte, horarios de botín, ofertas, rotación de tienda, progresión, persistencia, slot único, configuraciones, crónica de sesión, disparadores de cinemáticas y cálculo de BPM `TicTac`).

## Cómo ejecutar

1. Abre la carpeta raíz del proyecto con **Unity Hub** usando **Unity `6000.3.27f1`**.
2. Espera a que Unity importe los paquetes y compile los scripts.
3. Abre `Assets/_Project/Scenes/ApartmentHome.unity` y presiona **Play** (también se autoinicializa si ejecutas otra escena).
4. *(Opcional)* Desde el menú superior de Unity puedes regenerar los datos y escenas con:
   - **El Servicio → Setup → Create Default Data Assets**
   - **El Servicio → Setup → Build Vertical Slice Scenes**

### Controles

**En el apartamento:**
- **WASD / Flechas:** caminar por la habitación.
- **E:** abrir el portátil (`BogotáOS`), ir a dormir en el camarote (recarga ofertas y artículos de personaje) o revisar la cocina.
- **Esc:** cerrar el portátil o volver a la pantalla de inicio (guardando progreso).

**En cinemáticas:**
- **Clic / Espacio / Enter:** revelar la línea completa o avanzar a la siguiente nota de voz.
- **Esc:** saltar cinemática.

**En el evento:**
- **WASD / Flechas:** mover al mesero entre habitaciones.
- **E:** completar tarea, guardar botín en la maleta (en la bodega aparte), hablar con NPC o salir del evento.
- **F:** robar botín cercano (en sigilo o iniciando minijuego contrarreloj si un NPC está mirando).

## Cómo compilar (Windows x64)

Desde el menú superior de Unity ejecuta:

- **El Servicio → Build → Build Windows x64**

El ejecutable se genera en `Builds/Windows/ElServicio.exe`.

Para borrar el guardado local (`el_servicio_save.json`), usa:

- **El Servicio → Setup → Reset Local Save Data**

## Pruebas

Las pruebas unitarias están ubicadas en `Assets/_Project/Tests/EditMode/` y se ejecutan desde **Window → General → Test Runner (EditMode)** en Unity.
