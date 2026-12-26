# El Servicio

Juego 2D de sigilo social, simulación de servicio y gestión ambientado en **Bogotá, Colombia**, desarrollado en **Unity 6 (`6000.3.27f1`, 2D URP)** con pixel art.

## Premisa

El protagonista trabaja como mesero de catering en Bogotá y usa su uniforme como fachada para robar a los asistentes de cenas y eventos cada vez más exclusivos. Mientras cumple tareas reales de servicio para ganar reputación y acceder a mejores ofertas, debe evadir cámaras y guardias, resolver minijuegos contrarreloj cuando actúa frente a invitados, gestionar su capacidad de carga mediante una mochila en zonas ocultas y cubrir turnos completamente limpios cuando aumenta la sospecha de sus jefes.

El objetivo final es reunir el capital necesario, conseguir el contacto de documentos falsos y completar el golpe de la **Posesión Presidencial** para huir del país, descubriendo el costo emocional de quedarse sin familia ni amigos y vivir escondido.

Consulta el documento completo de diseño en [guion.md](guion.md).

## Niveles iniciales (4 escenarios en Bogotá)

1. **Evento Familiar Sencillo** — Barrio La Soledad, Teusaquillo.
2. **Evento Empresarial** — Centro Financiero, Calle 72.
3. **Estreno VIP de Película** — Zona T, Chapinero Alto.
4. **Posesión Presidencial (Golpe Final)** — Centro Histórico, Palacio de Nariño.

Cada noche las ofertas generan un subconjunto aleatorio de botines y ubicaciones por nivel.

## Vistas y cámaras

- **Fase Evento:** cámara ortográfica estilo *Party Hard* (visión amplia del salón centrada en el jugador).
- **Fase Apartamento:** escena **2D Isométrico** (`Isometric Z As Y`) vista desde una esquina superior, con mejoras y mudanzas entre 4 viviendas en Bogotá.

## Estructura del proyecto

- `Assets/_Project/Scripts/Domain/` — Lógica pura en C# sin dependencias de `UnityEngine` (`ElServicio.Domain`): modelos, aleatorización de botines, generación/degradación de ofertas, sesiones de evento, progresión, sospecha, despido y snapshots de guardado.
- `Assets/_Project/Scripts/Data/` — Catálogo de Bogotá (`BogotaGameCatalog`), `ScriptableObjects` editables (`EventLevelSO`, `LootItemSO`, `ApartmentTierSO`) y persistencia JSON (`JsonFileSaveRepository`).
- `Assets/_Project/Scripts/Presentation/` — Vistas, controladores con New Input System (`Keyboard.current`), cámara estilo *Party Hard*, vista isométrica del apartamento, sensores de cámaras/guardias, NPCs con diálogo, minijuegos contrarreloj y UI Toolkit.
- `Assets/_Project/Scripts/Editor/` — Importador pixel art (`Point`, sin compresión), generador de assets/escenas (`ElServicioProjectBootstrap`) y pipeline de compilación Windows x64 (`ElServicioBuildPipeline`).
- `Assets/_Project/Data/` — Assets de niveles y apartamentos generados por el editor.
- `Assets/_Project/Scenes/` — Escenas `ApartmentHome.unity` y `EventLevel01_Family.unity`.
- `Assets/_Project/Tests/EditMode/` — Pruebas unitarias NUnit.

## Cómo ejecutar

1. Abre la carpeta raíz del proyecto con **Unity Hub** usando **Unity `6000.3.27f1`**.
2. Espera a que Unity importe los paquetes y compile los scripts.
3. Abre `Assets/_Project/Scenes/ApartmentHome.unity` y presiona **Play** (también se autoinicializa si ejecutas otra escena).
4. *(Opcional)* Desde el menú superior de Unity puedes regenerar los datos y escenas con:
   - **El Servicio → Setup → Create Default Data Assets**
   - **El Servicio → Setup → Build Vertical Slice Scenes**

### Controles en el evento

- **WASD / Flechas:** mover al mesero.
- **E:** completar tarea, guardar botín en la mochila, hablar con NPC o salir del evento.
- **F:** robar botín cercano (en sigilo o iniciando minijuego contrarreloj si un NPC está mirando).

## Cómo compilar (Windows x64)

Desde el menú superior de Unity ejecuta:

- **El Servicio → Build → Build Windows x64**

El ejecutable se genera en `Builds/Windows/ElServicio.exe`.

Para borrar el guardado local (`el_servicio_save.json`), usa:

- **El Servicio → Setup → Reset Local Save Data**

## Pruebas

Las pruebas unitarias están ubicadas en `Assets/_Project/Tests/EditMode/` y se ejecutan desde **Window → General → Test Runner (EditMode)** en Unity.
