# Tic Tac

Juego narrativo 2D en pixel art desarrollado con **Unity 6 (`6000.3.27f1`, 2D URP)** e inspirado en *Papers, Please* y la estética cálida de *Stardew Valley*.

## Premisa

El protagonista trabaja como clasificador de préstamos junto a **Tic Tac**, un reloj de escritorio que lo guía a lo largo de cuatro estaciones (**Primavera → Verano → Otoño → Invierno**). Cada día decide entre trabajar la jornada completa (más dinero y mayor desgaste) o saltarla (protege la salud con ingresos reducidos), administra cuatro estadísticas (**Salud Física**, **Salud Mental**, **Dinero** y **Vínculos**) y atraviesa el paso acelerado del tiempo hasta que la bandeja queda vacía y el reloj se detiene.

Consulta el documento completo de diseño en [guion.md](guion.md).

## Estructura del proyecto

- `Assets/_Project/Scripts/Domain/` — Lógica pura en C# sin dependencias de `UnityEngine` (progresión, estadísticas, evaluación de préstamos, instantáneas de guardado).
- `Assets/_Project/Scripts/Data/` — `ScriptableObjects`, catálogo completo de 4 actos (`FullStoryCatalog`), catálogo del vertical slice y repositorio JSON de guardado (`JsonSaveRepository`).
- `Assets/_Project/Scripts/Presentation/` — Interfaz construida con Unity UI Toolkit (menú principal, selector de capítulo, pausa, escritorio con documentos arrastrables, sellos, bandeja «MAÑANA», audio adaptativo y epílogos).
- `Assets/_Project/Scripts/Editor/` — Importador automático para pixel art (`Point`, sin compresión), generador de escena y pipeline de build para Windows x64.
- `Assets/_Project/Resources/` — Arte pixel art estacional y audio/SFX procedurales.
- `Assets/_Project/Tests/EditMode/` — Pruebas unitarias NUnit.

## Cómo ejecutar

1. Abre la carpeta raíz del proyecto con **Unity Hub** usando **Unity `6000.3.27f1`**.
2. Espera a que Unity importe los paquetes y assets.
3. Presiona **Play** directamente (el proyecto inicia la escena y el menú principal automáticamente).
4. *(Opcional)* Para generar y guardar la escena editable en el editor, ejecuta **TicTac → Setup → Build Vertical Slice Scene**.

## Cómo compilar (Windows x64)

Desde el menú superior de Unity ejecuta:

- **TicTac → Build → Build Windows x64**

El ejecutable se genera en `Builds/Windows/TicTac.exe`.

Para reiniciar los datos de guardado local, usa **TicTac → Setup → Reset Local Save Data**.

## Pruebas

Las pruebas unitarias están ubicadas en `Assets/_Project/Tests/EditMode/` y se pueden ejecutar desde **Window → General → Test Runner (EditMode)** en Unity.
