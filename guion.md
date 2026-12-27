# TicTac (El Servicio) — Documento de Diseño y Guion Narrativo

> Documento base de diseño sistémico, mecánicas, estructura de niveles, dirección visual, diseño sonoro y arco narrativo para el desarrollo en Unity 6 (2D URP).

---

## 1. Ficha Técnica y Premisa

| Campo | Detalle |
| :--- | :--- |
| **Título** | **TicTac** *(título de trabajo: El Servicio)* |
| **Género** | Sigilo social, simulación de servicio y gestión 2D |
| **Ambientación** | Bogotá, Colombia |
| **Estética** | Pixel art 2D de alto detalle |
| **Motor objetivo** | Unity 6 (2D URP) |
| **Alcance inicial** | 4 niveles jugables + apartamento personalizable + cierre narrativo |
| **Estructura narrativa** | Progresión escalonada por eventos con cierre narrativo único |

### Premisa central

El protagonista trabaja como mesero de catering en Bogotá y utiliza su uniforme como fachada para robar a los asistentes de las cenas y eventos a los que es invitado. Comienza en reuniones pequeñas y, gracias a su desempeño como trabajador y a las ganancias de sus robos, accede progresivamente a celebraciones corporativas, estrenos exclusivos y recepciones de alto perfil con botines cada vez más valiosos.

Al terminar cada jornada regresa a su apartamento, donde vende los artículos sustraídos, administra su dinero, mejora o cambia su vivienda y revisa las ofertas de trabajo y los mensajes de sus jefes. Su objetivo es reunir suficiente capital, conseguir un contacto para obtener documentos falsos, ejecutar el golpe final en la posesión presidencial y huir del país. Sin embargo, al cumplir su meta descubre el costo real de esa vida: no tiene familia ni amigos, vive escondido bajo otra identidad y carece de un futuro compartido con alguien.

---

## 2. Dirección Visual y Cámaras

El proyecto se apoya en pixel art 2D de alta densidad, definido y moderno (sin estilo retro de baja resolución), ambientado en distintos sectores y estratos de Bogotá. Se contemplan inicialmente dos configuraciones de cámara diferenciadas según la fase de juego:

1. **Fase Evento — Cámara enfocada en la habitación actual**
   - Cada golpe tiene un plano arquitectónico distinto, progresivamente más grande, con más habitaciones conectadas por puertas y mayor cantidad de personas.
   - La cámara se enfoca únicamente en el espacio donde se encuentra el jugador, atenuando las demás habitaciones para reforzar la tensión y el sigilo.
   - La maleta para descargar el botín se ubica en una **bodega aparte**, obligando al jugador a desplazarse entre habitaciones mientras evade guardias y cámaras.

2. **Fase Casa / Apartamento — 2D Isométrico (`Isometric Z As Y`)**
   - Perspectiva isométrica 2D vista desde una esquina superior del espacio.
   - La habitación incluye paredes altas con ventana nocturna de Bogotá, **camarote**, **escritorio con portátil**, **cocina integrada en la misma habitación** y espacio amplio para caminar.
   - El protagonista es un **hombre joven vestido de oscuro**.
   - Permite personalizar el espacio, adquirir mejoras y mudarse a viviendas más grandes y sofisticadas conforme aumenta el dinero disponible.
   - Funciona como un indicador visual silencioso de la historia: aunque el apartamento crece en tamaño y lujo, progresivamente transmite mayor frialdad y ausencia de compañía.

> **Nota de prototipado:** durante las primeras iteraciones se mantendrán ambas vistas en paralelo. Una vez validada la jugabilidad en ambos contextos, se evaluará si conservar el contraste entre proyecciones o unificar el estilo de cámara.

---

## 3. Core Loop (Ciclo Nocturno y de Evento)

El juego alterna continuamente entre dos fases complementarias: la **Fase Casa (preparación y gestión)** y la **Fase Evento (servicio, sigilo y robo)**.

### 3.1. Fase Casa y Preparación Nocturna

Cada noche, al regresar del evento anterior, el jugador gestiona su progreso y prepara el siguiente turno:

- **Portátil operativo (`BogotáOS`):** todas las gestiones de robos, compras y comunicaciones se realizan desde el portátil del escritorio, cuya interfaz con desplazamiento vertical se organiza en cuatro pestañas:
  - **`Trabajos`**: ofertas entrantes (o búsqueda manual tras perder reputación o ser despedido), preparación del golpe con escala del plano, bodega aparte y horarios previstos de botines, venta del botín guardado y compra de documentos falsos / huida.
  - **`Hogar`**: mejoras y decoración visibles en la habitación isométrica y mudanza entre apartamentos de Bogotá.
  - **`Personaje`**: resumen del perfil (bolsillos, mochila, reputación, sospecha) y catálogo rotativo de 3 artículos de equipamiento por noche.
  - **`Mensajes`**: bandeja de comunicaciones de los jefes (advertencias sobre irregularidades, sospecha directa o despido) y del contacto clandestino.
- **Descanso en el camarote (recarga nocturna):** interactuar con el camarote para ir a dormir avanza la noche, **recarga las ofertas de trabajo y renueva los artículos rotativos de `Personaje`**. Dormir no reduce la sospecha: para enfriarla sigue siendo obligatorio cubrir turnos completamente limpios.
- **Aleatorización de botines:** los objetos robables de cada nivel no son fijos. Cada vez que se genera una oferta o se repite un escenario, el juego selecciona aleatoriamente un subconjunto del catálogo de botines del nivel, distribuye sus habitaciones y escalona sus **horarios de aparición nocturna**.

### 3.2. Fase Evento (Servicio, Sigilo, Robo y Diálogos)

Dentro del evento el jugador cuenta con libertad de movimiento por todo el escenario y debe equilibrar constantemente su papel de mesero con sus actividades de robo.

- **Tareas de mesero (progresión obligatoria):** cumplir pedidos, servir mesas y atender requerimientos de los asistentes no es opcional. Un buen desempeño incrementa la **Reputación como Mesero**, requisito indispensable para acceder a contratos con mejores botines. Abandonar o descuidar tareas aumenta directamente la **Sospecha** y deteriora la calidad de futuras ofertas.
- **Sigilo y lectura del movimiento:** los NPCs circulan dinámicamente por el escenario, formando grupos y dejando espacios vacíos momentáneos donde resulta más seguro robar. El jugador debe leer esas ventanas de oportunidad mientras evita el campo de visión de cámaras de seguridad y guardias.
- **Robo de alto riesgo (minijuegos compactos):** aunque el enfoque ideal es actuar sin ser visto, el jugador puede intentar robar incluso frente a NPCs resolviendo **minijuegos visuales contrarreloj** sin párrafos largos: secuencia de fichas de teclas con progreso por color o precisión de clic con pips y barra de tiempo que pasa a rojo bajo el `35%`. La dificultad aumenta según el valor del objeto y existe la opción `+25%` de tiempo en Configuraciones.
- **Capacidad máxima, bodega aparte y horarios de botín:** el jugador solo puede transportar una cantidad limitada de objetos robados encima. Los botines aparecen en **momentos específicos de la noche**, por lo que debe leer el reloj nocturno, aprovechar las ventanas de oportunidad y desplazarse hasta una **bodega aparte** para guardar el botín en su maleta antes de continuar.
- **Diálogos con NPCs:** tanto invitados como miembros del personal disponen de diálogos interactivos. Conversar con ellos permite conocer el entorno y sostener la fachada, pero elegir momentos o respuestas inadecuadas también puede levantar sospecha.

---

## 4. Sistemas de Estadísticas, Sospecha y Consecuencias

El diseño apuesta por el **sigilo social y las consecuencias sistémicas**: los errores no provocan una pantalla de derrota artificial que obligue a recargar partida, sino que alteran el estatus del jugador dentro del mundo del juego.

### Tabla de estadísticas principales

| Estadística | Función | Cómo sube | Cómo baja / consecuencia |
| :--- | :--- | :--- | :--- |
| **Dinero** | Capital líquido para mejoras, mudanzas y la meta de huida. | Venta de botines, pago base del turno y propinas por buen servicio. | Gastos del apartamento, compras de preparación y requisitos del escape. |
| **Reputación como Mesero** | Determina la calidad y el nivel de las ofertas entrantes. | Completar tareas de servicio con puntualidad y mantener un perfil confiable. | Abandonar tareas, brindar mal servicio o ser expulsado de un evento. |
| **Sospecha** | Nivel de alerta de la empresa contratante sobre el protagonista. | Robos asociados a turnos donde trabajó, tareas abandonadas, diálogos comprometidos o exposición parcial. | Cubrir eventos completamente **en limpio** (sin robar) cumpliendo el trabajo de mesero. |
| **Índice de Pillado / Descubierto** | Registro acumulado de veces que fue detectado infraganti. | Ser sorprendido por guardias, invitados, cámaras de seguridad o diálogos imprudentes. | Degrada las ofertas disponibles, expulsa al jugador del evento actual y acerca el despido. |
| **Progreso de Huida** | Seguimiento de las condiciones para activar el cierre narrativo. | Acumular el dinero objetivo y avanzar con el contacto de documentos falsos. | Habilita la preparación del golpe final en la posesión presidencial y la salida del país. |

### Mensajes de los jefes y eventos limpios

Conforme aumenta la estadística de **Sospecha**, la empresa contratante comienza a notar irregularidades recurrentes en los eventos asignados al protagonista. Esto se comunica mediante mensajes directos de sus jefes en la fase de casa: primero observaciones sutiles sobre pérdidas inexplicables, luego advertencias explícitas de vigilancia y finalmente sospechas directas hacia su comportamiento.

Para reducir el nivel de sospecha y conservar el acceso a contratos de alto valor, el jugador está obligado a alternar golpes con **eventos limpios**, cubriendo el turno únicamente como mesero normal, completando sus tareas sin sustraer objetos y cuidando sus conversaciones.

### Detección, pérdida de ofertas y despido

- **Detección en el evento:** si una cámara, un guardia, un invitado o un diálogo fallido deja al jugador expuesto, aumenta su estadística de **Pillado**, es expulsado del evento en curso y pierde las recompensas pendientes del turno.
- **Impacto en las ofertas:** tras ser descubierto, deja de recibir ofertas entrantes de buena calidad y debe salir a buscar trabajos por su cuenta. Estos turnos manuales ofrecen peor remuneración y botines de mucho menor valor.
- **Despido:** acumular incidentes o cruzar el umbral crítico deriva en el despido de la empresa. En términos jugables, el despido funciona como un reinicio práctico de la escalera de ofertas: el jugador conserva su entorno y el estado actual del apartamento, pero vuelve a comenzar desde los eventos más básicos para reconstruir su reputación.

---

## 5. Estructura de los 4 Niveles (Progresión en Bogotá)

El alcance inicial contempla cuatro escenarios principales que escalan en tamaño, complejidad de servicio, presencia de seguridad y valor del botín.

### Tabla comparativa de niveles

| Nivel | Evento | Escala y densidad | Seguridad y vigilancia | Exigencia de servicio | Valor del botín |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **1** | **Evento Familiar Sencillo** | 4 habitaciones (`22×14`); pocos invitados y ritmo pausado. | Mínima; sin cámaras o vigilancia casi nula. | Básica; pedidos simples y tolerancia moderada. | Bajo (objetos cotidianos). |
| **2** | **Evento Empresarial** | 6 habitaciones (`30×18`); mayor circulación de personas. | Cámaras fijas y guardias atentos a áreas clave. | Media; atención puntual a mesas y grupos ejecutivos. | Medio (artículos ejecutivos y personales). |
| **3** | **Evento VIP — Estreno de Película** | 8 habitaciones (`38×22`); alta densidad de asistentes y prensa. | Seguridad reforzada, cámaras móviles/cruzadas y zonas restringidas. | Alta; servicio rápido bajo mayor presión social. | Alto (piezas de lujo y exclusivos). |
| **4** | **Posesión Presidencial (Golpe Final)** | 10 habitaciones (`46×26`); múltiples salones y gran concurrencia. | Máxima vigilancia; escoltas, múltiples cámaras y tolerancia mínima. | Muy alta; estricto cumplimiento de protocolo. | Muy alto (objetos únicos y de altísimo valor). |

### Fichas de nivel

#### Nivel 1 — Evento Familiar Sencillo
- **Contexto:** reunión doméstica o celebración privada sencilla en Bogotá.
- **Rol jugable:** sirve como introducción a todas las mecánicas centrales: movimiento libre, tareas básicas de mesero, observación de patrones de NPCs, uso de la mochila en un punto oculto, diálogos cotidianos y primeros robos con minijuegos simples.
- **Pool aleatorio de botines (ejemplos):** relojes sencillos, anillos o cadenas pequeñas, dinero en efectivo, billeteras, perfumes o adornos menores de valor modesto.

#### Nivel 2 — Evento Empresarial
- **Contexto:** cóctel corporativo o cena de empresa en un salón de eventos.
- **Rol jugable:** introduce el verdadero equilibrio entre sigilo y servicio. Aparecen las primeras cámaras de seguridad, personal de vigilancia y conversaciones más tensas con asistentes atentos al protocolo. Un descuido en las mesas dispara rápidamente la sospecha.
- **Pool aleatorio de botines (ejemplos):** relojes ejecutivos, teléfonos o dispositivos portátiles, accesorios de marca, bolígrafos finos, sobres con efectivo o tarjetas de regalo.

#### Nivel 3 — Evento VIP de Estreno de Película
- **Contexto:** gala privada de estreno cinematográfico con invitados de alto perfil en Bogotá.
- **Rol jugable:** escenario amplio y dinámico con múltiples puntos de interés, vigilancia coordinada y áreas de acceso limitado. Los minijuegos de robo frente a NPCs se vuelven considerablemente más exigentes. Es el tramo clave para acumular capital, mejorar el apartamento y acercarse al contacto de documentos falsos.
- **Pool aleatorio de botines (ejemplos):** joyas de diseñador, relojes de gama alta, cámaras o accesorios exclusivos, bolsos de lujo, piezas de colección y dinero de alto monto.

#### Nivel 4 — Posesión Presidencial (Golpe Final)
- **Contexto:** recepción oficial de gala tras la posesión presidencial en Bogotá.
- **Rol jugable:** prueba definitiva de todas las habilidades adquiridas. Exige precisión tanto en el protocolo de servicio como en la lectura de patrullas, cámaras y ventanas de robo. Los diálogos equivocados o las demoras en las tareas acarrean penalizaciones severas.
- **Pool aleatorio de botines (ejemplos):** joyería ceremonial y de gala, piezas históricas o de colección restringida, relojes de altísima gama, artículos diplomáticos exclusivos y fondos de alto valor.

### Sistema de aleatorización de botines

Para garantizar rejugabilidad en un catálogo inicial acotado a cuatro niveles:
1. Cada nivel define un **pool curado de artículos** con rangos de valor y dificultad de minijuego asociados.
2. En cada oferta nocturna, el sistema selecciona aleatoriamente qué artículos aparecerán esa noche, los ubica en habitaciones distintas a la bodega aparte y les asigna un **horario escalonado de aparición** a lo largo de la noche (reloj iniciando a las `20:00`).
3. La pantalla de preparación en el portátil muestra el resumen del plano (habitaciones, personas estimadas y bodega aparte) junto con los posibles botines y sus horarios para planear las rutas o decidir si conviene cubrir el evento en limpio.

---

## 6. Apartamento Isométrico, Economía y Requisitos de Huida

El apartamento 2D isométrico funciona como base operativa y espejo emocional del protagonista:

- **Personalización y mejoras:** el dinero obtenido al vender botines permite adquirir muebles, decoración y mejoras visuales o funcionales para el espacio.
- **Cambio de vivienda:** al alcanzar determinados niveles económicos, el jugador puede mudarse a apartamentos cada vez más amplios y sofisticados en mejores zonas de Bogotá.
- **Lectura visual de la soledad:** pese a la mejora constante del entorno físico, el apartamento permanece silencioso y sin visitas. Ningún vínculo real acompaña el ascenso económico.

### Condiciones para habilitar el final

Para cerrar el arco principal y escapar del país, el jugador debe cumplir tres requisitos concurrentes:
1. Acumular el **capital objetivo** necesario para retirarse y sostener una nueva vida en el exterior.
2. Conseguir y costear el **contacto de documentos falsos** para poder salir de Bogotá bajo otra identidad.
3. Completar el golpe en la **Posesión Presidencial** y abandonar el evento con éxito.

---

## 7. Arco Narrativo, Cinemáticas y Final

A lo largo de la partida, el jugador no solo escala en lujo y riesgo: también profundiza gradualmente en un estilo de vida definido por el secreto, el cálculo constante y la desconfianza. Sus únicas conversaciones frecuentes ocurren por interés —mensajes de advertencia de jefes, intercambios funcionales con compradores, contactos clandestinos o diálogos superficiales con desconocidos en los eventos—.

### 7.1. Pantalla de inicio, guardado único y resúmenes estilo créditos

- **Pantalla de inicio (`TicTac`):** presentación full-bleed noir con la ilustración del mesero deslizando un reloj de oro en su chaleco mientras sostiene la bandeja de champaña, título gráfico en dos tonos con emblema de reloj y tres botones: `Nueva Partida` (único slot; confirma antes de borrar la partida previa), `Cargar Partida` (resumen compacto o deshabilitada si no hay datos) y `Configuraciones` (audio, pantalla, VSync, FPS, controles visibles, suavizado de cámara y tiempo en minijuegos).
- **Resúmenes de turno y final:** pantallas centradas con marco cinematográfico (letterbox y estética noir dorada) en formato de **créditos de película** (2 columnas y auto-scroll suave interactivo). Registran balance de la noche, botín guardado y confiscado, crónica cronológica completa de lo ocurrido (`Service`, `Theft`, `Stash`, `Dialogue`, `Alert`), consecuencias/mensajes nuevos y balance final de la carrera.

### 7.2. Cinemáticas entre golpes (Notas de voz en celular)

Entre los hitos principales se reproducen cinemáticas cortas en una interfaz de **smartphone noir centrado** sobre ilustraciones 16:9 con zoom lento Ken Burns. Cada línea llega como **nota de voz** con cabecera, avatar, color, alineación y barras de onda animadas que cambian según quien habla (y tarjeta de llamada entrante en rojo para el número oculto).

1. **«El uniforme invisible»** (`cs_01_uniform`) — *Tras el primer robo exitoso en Evento Familiar (La Soledad).*  
   - **Celular:** `01:12 a.m.` · `Notas · Chapinero` · **`TicTac` `44 → 54 BPM`** · Fondo: ventana bajo aguacero contando billetes.
   - **Protagonista:** *"Con este chaleco uno es invisible, parce. La gente solo mira la copa, nunca al chino que la sirve."*
   - **Coordinación · Nota de voz:** *"Buen turno anoche. Un invitado preguntó por un mesero por un reloj embolatado, pero ni se acordaba de tu cara."*
   - **Protagonista:** *"Qué visaje... igual ya coroné."*

2. **«Esos no son tombos»** (`cs_02_not_cops`) — *Tras completar Evento Empresarial (Calle 72).*  
   - **Celular:** `02:05 a.m.` · `Portería Edificio` · **`TicTac` `60 → 76 BPM`** · Fondo: camioneta negra polarizada frente al portón bajo lluvia.
   - **Portero · Citófono:** *"Oiga, chino, bajaron dos manes encorbatados preguntando por el pelado de catering."*
   - **Protagonista:** *"¿Eran tombos o qué, vecino?"*
   - **Portero · Citófono:** *"Qué tombos ni qué nada, esos no cargan placa. Les metí el cuento de que usted ni duerme acá, pero ábrase porque eso huele feo."*
   - **Protagonista:** *"En la 72 me metí con los que no ponen denuncio. Se calentó el parche."*

3. **«Coger la curva o desaparecer»** (`cs_03_no_return`) — *Al desbloquear el contacto de documentos falsos o completar Estreno VIP (Zona T).*  
   - **Celular:** `12:48 a.m.` · `Contacto Cifrado` · **`TicTac` `78 → 98 BPM`** · Fondo: silueta en café vacío con sobre manila.
   - **Contacto anónimo:** *"Vea, llave, no se haga el bobo. Los duros de la 72 y los de la Zona T pagan la misma vuelta de seguridad privada. Ya cruzaron las listas de meseros."*
   - **Protagonista:** *"Pues me pierdo unos meses, dejo de camellar y ya."*
   - **Contacto anónimo:** *"¿Usted es bobo o qué? Ya tienen su jeta fichada. Si sigue dando papaya en Bogotá, lo desaparecen."*
   - **Contacto anónimo:** *"Reúna las lucas, pague los papeles y cójase un avión. Aquí ya está muerto."*

4. **«La última vuelta»** (`cs_04_last_night`) — *Al comprar los documentos falsos (antes de la Posesión Presidencial).*  
   - **Celular:** `03:19 a.m.` · `Número Oculto` (llamada entrante) · **`TicTac` `100 → 126 BPM`** · Fondo: pasaporte nuevo sobre escritorio y carro esperando abajo.
   - **Número oculto:** *"Bonito apartamento. Qué lástima que no lo vas a estrenar."* *(corte telefónico)*
   - **Protagonista:** *"Ya nos pillaron la guarida. Pasaporte listo... un último camello en Palacio, corono lo que falta y vuelo derecho pa' El Dorado."*
   - **Protagonista:** *"Mañana este man ya no existe."*

5. **«Pasos en el pasillo»** (`cs_05_hallway_steps`) — *Dinámica opcional si la sospecha alcanza `>= 70` antes del final.*  
   - **Celular:** `02:51 a.m.` · `Nota de voz · Alerta` · **`TicTac` `108 → 136 BPM`** · Fondo: sombra de unos zapatos detenida bajo la rendija de la puerta.
   - **Protagonista:** *"Me están respirando en la nuca, qué gonorrea. O me pongo juicioso a cubrir turnos limpios pa' bajar el visaje... o acelero la fuga ya."*

### 7.3. Diseño sonoro `TicTac` (aceleración y ansiedad)

El reloj mecánico `TicTac` actúa como hilo conductor de tensión entre la narrativa y la jugabilidad:
- **En cinemáticas:** el ambiente nocturno (drone en Re menor y lluvia bogotana) corre separado de `sfx_tic` y `sfx_tac`. El BPM sube tanto de una escena a la siguiente como dentro de cada una (`44→54`, `60→76`, `78→98`, `100→126` y `108→136 BPM`), acompañado de un pulso visual en el marco superior.
- **En los golpes:** arranca muy lento en el primer nivel y acelera progresivamente con el riesgo:
  - **Base por nivel:** Familiar `36 BPM` · Empresarial `52 BPM` · VIP `70 BPM` · Presidencial `88 BPM`.
  - **Aceleración en vivo:** tiempo transcurrido (hasta `+18`), botín en bolsillos (`+10` por objeto, tope `+30`), sospecha de la sesión (hasta `+22`), tarea urgente `< 10s` (`+12`) y minijuego de robo activo (`+28`). Clampeado a `32–160 BPM`.
  - **Sub-pulso grave:** cuando la ansiedad supera el `30%`, se suma `sfx_tictac_sub` sobre el `TIC` para acentuar la sensación de urgencia.

### 7.4. Desenlace

Al reunir el dinero necesario, asegurar sus documentos falsos y completar el golpe de la posesión presidencial, el protagonista decide mudarse a otro país para retirarse con el capital acumulado. Desde una perspectiva estrictamente económica, logra su objetivo. Sin embargo, el desenlace se centra en el momento posterior a la huida: una vez a salvo y rodeado de lo que consiguió, comprende que no tiene familia ni amigos, que debe vivir escondido y que no construyó un futuro real con nadie.

---

## 8. Notas de Arquitectura y Alcance (Unity 6 — 2D URP)

Para mantener el proyecto manejable, escalable y limpio durante el desarrollo en Unity 6:

- **Arquitectura dirigida por datos (*Data-Driven*):** definir mediante `ScriptableObjects` o archivos JSON los cuatro niveles, los mapas de preparación, los pools aleatorios de botines, los diálogos de NPCs, las plantillas de mensajes de los jefes y el catálogo de personalización/mejoras del apartamento.
- **Separación de responsabilidades:**
  - *Dominio (lógica pura en C#):* economía, cálculo de sospecha, reputación, índice de pillado, generación y degradación de ofertas, rotación nocturna de artículos (`ShopRotationService`), planos multi-habitación (`EventFloorplanDefinition`), crónica de eventos (`EventLogEntry`), configuraciones (`GameSettingsData`), modelos/disparadores de cinemáticas (`CutsceneModels`, `CutsceneTriggerService`), cálculo dinámico de BPM (`TicTacTempoCalculator`), condiciones de despido, aleatorización y horarios de botines y requisitos de huida.
  - *Datos:* catálogos (`BogotaGameCatalog`, `EventFloorplanCatalog`, `CutsceneCatalog`), `ScriptableObjects`, persistencia JSON con slot único (`JsonFileSaveRepository`, `GameSaveSlotService`) y persistencia de configuraciones (`JsonFileSettingsRepository`).
  - *Presentación:* menú de inicio y configuraciones (`StartMenuUI`, `GameSettingsApplier`), minijuegos compactos (`StealMinigameUI`), pantallas estilo créditos de película (`CinematicSummaryUI`), cinemáticas en smartphone con notas de voz (`CutsceneOverlayUI`), reproductores de audio (`CutsceneAudioPlayer`, `TicTacAudioController`), generación de escenarios multi-habitación con paredes y puertas (`EventVenueBuilder`), cámara enfocada en la habitación actual con atenuación de salas inactivas, fábrica de pixel art de alta densidad (`HighResPixelArtFactory`), pantalla de portátil con scroll vertical (`LaptopOverlayUI`), IA de NPCs/guardias/cámaras y escena independiente de apartamento en tilemap `Isometric Z As Y`.
- **Estrategia de *Vertical Slice*:** construir y validar primero el ciclo completo entre el **Nivel 1 (Evento Familiar Sencillo)** y el **Apartamento Isométrico** (preparación con mapa y botines aleatorios, servicio básico, robo con mochila, venta, mensajes de sospecha y mejora simple de habitación) antes de escalar a los tres niveles restantes.
