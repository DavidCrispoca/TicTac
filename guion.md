# El Servicio — Documento de Diseño y Guion Narrativo

> Documento base de diseño sistémico, mecánicas, estructura de niveles, dirección visual y arco narrativo para el desarrollo en Unity 6 (2D URP).

---

## 1. Ficha Técnica y Premisa

| Campo | Detalle |
| :--- | :--- |
| **Título provisional** | *El Servicio* |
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

El proyecto se apoya en pixel art 2D de alto detalle, con escenarios amplios y una identidad urbana ambientada en distintos sectores y estratos de Bogotá. Se contemplan inicialmente dos configuraciones de cámara diferenciadas según la fase de juego:

1. **Fase Evento — Cámara estilo *Party Hard***
   - Ofrece una vista amplia del escenario completo para leer rutas de seguridad, flujo de invitados y ubicaciones clave.
   - Mantiene el foco visual y la atención en la zona donde se encuentra el jugador.
   - Prioriza escenarios más grandes y con mayor detalle ambiental que las referencias clásicas del género.

2. **Fase Casa / Apartamento — 2D Isométrico (`Isometric Z As Y`)**
   - Perspectiva isométrica 2D vista desde una esquina superior del espacio.
   - Permite visualizar y organizar el mobiliario con claridad para personalizar la habitación, mejorar el equipamiento o mudarse a una vivienda superior a medida que aumenta el dinero disponible.
   - Funciona como un indicador visual silencioso de la historia: aunque el apartamento crece en tamaño y lujo, progresivamente transmite mayor frialdad y ausencia de compañía.

> **Nota de prototipado:** durante las primeras iteraciones se mantendrán ambas vistas en paralelo. Una vez validada la jugabilidad en ambos contextos, se evaluará si conservar el contraste entre proyecciones o unificar el estilo de cámara.

---

## 3. Core Loop (Ciclo Nocturno y de Evento)

El juego alterna continuamente entre dos fases complementarias: la **Fase Casa (preparación y gestión)** y la **Fase Evento (servicio, sigilo y robo)**.

### 3.1. Fase Casa y Preparación Nocturna

Cada noche, al regresar del evento anterior, el jugador gestiona su progreso y prepara el siguiente turno:

- **Recepción y búsqueda de ofertas:** si mantiene una buena reputación como mesero, recibe invitaciones entrantes de mejor nivel y con botines más atractivos. Si su reputación cae o es despedido, deja de recibir ofertas buenas y debe buscar turnos manualmente, generalmente con peor paga y menor valor potencial.
- **Preparación del golpe:** antes de aceptar e iniciar un evento, el jugador puede inspeccionar el **mapa del escenario** y revisar la lista de **posibles botines** que estarán disponibles esa noche.
- **Aleatorización de botines:** los objetos robables de cada nivel no son fijos. Cada vez que se genera una oferta o se repite un escenario, el juego selecciona aleatoriamente un subconjunto del catálogo de botines del nivel y distribuye sus ubicaciones. Esto evita que el recorrido sea idéntico entre intentos y mantiene interesante repetir eventos (tanto para jugar limpio como tras perder acceso a ofertas superiores).
- **Venta de artículos robados:** los objetos guardados en la mochila durante el evento se comercializan desde casa para convertir el botín en liquidez.
- **Gestión del apartamento:** inversión en personalización, mejoras funcionales o estéticas y mudanza a viviendas más amplias o exclusivas.
- **Mensajes y contactos:** lectura de comunicaciones de los jefes (advertencias sobre irregularidades, avisos de sospecha o confirmación de ascensos) y seguimiento de contactos clandestinos para desbloquear la documentación falsa.

### 3.2. Fase Evento (Servicio, Sigilo, Robo y Diálogos)

Dentro del evento el jugador cuenta con libertad de movimiento por todo el escenario y debe equilibrar constantemente su papel de mesero con sus actividades de robo.

- **Tareas de mesero (progresión obligatoria):** cumplir pedidos, servir mesas y atender requerimientos de los asistentes no es opcional. Un buen desempeño incrementa la **Reputación como Mesero**, requisito indispensable para acceder a contratos con mejores botines. Abandonar o descuidar tareas aumenta directamente la **Sospecha** y deteriora la calidad de futuras ofertas.
- **Sigilo y lectura del movimiento:** los NPCs circulan dinámicamente por el escenario, formando grupos y dejando espacios vacíos momentáneos donde resulta más seguro robar. El jugador debe leer esas ventanas de oportunidad mientras evita el campo de visión de cámaras de seguridad y guardias.
- **Robo de alto riesgo (minijuegos):** aunque el enfoque ideal es actuar sin ser visto, el jugador puede intentar robar incluso frente a NPCs resolviendo **minijuegos breves contrarreloj** (pulsación de secuencias específicas de teclas o precisión con el mouse). La dificultad del minijuego aumenta en función del valor del objeto.
- **Capacidad máxima y mochila:** el jugador solo puede transportar una cantidad limitada de objetos robados encima. Cuando alcanza el límite (o antes de exponerse demasiado), debe evadir cámaras y seguridad para desplazarse a un punto oculto del escenario y guardar el botín en su **mochila**, liberando espacio para continuar.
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
| **1** | **Evento Familiar Sencillo** | Compacto; pocos invitados y ritmo pausado. | Mínima; sin cámaras o vigilancia casi nula. | Básica; pedidos simples y tolerancia moderada. | Bajo (objetos cotidianos). |
| **2** | **Evento Empresarial** | Mediano; circulación constante entre zonas. | Cámaras fijas y guardias atentos a áreas clave. | Media; atención puntual a mesas y grupos ejecutivos. | Medio (artículos ejecutivos y personales). |
| **3** | **Evento VIP — Estreno de Película** | Grande; alta densidad de asistentes y prensa. | Seguridad reforzada, cámaras móviles/cruzadas y zonas restringidas. | Alta; servicio rápido bajo mayor presión social. | Alto (piezas de lujo y exclusivos). |
| **4** | **Posesión Presidencial (Golpe Final)** | Muy grande; múltiples salones y áreas protocolares. | Máxima vigilancia; escoltas, múltiples cámaras y tolerancia mínima. | Muy alta; estricto cumplimiento de protocolo. | Muy alto (objetos únicos y de altísimo valor). |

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
2. En cada oferta nocturna, el sistema selecciona aleatoriamente qué artículos aparecerán esa noche y en qué puntos o portadores del mapa se ubicarán.
3. La pantalla de preparación muestra una vista previa del mapa y de los posibles botines de ese turno para que el jugador decida si vale la pena arriesgarse, cómo planear sus rutas hacia la mochila o si le conviene realizar el evento en limpio.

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

## 7. Arco Narrativo y Final

A lo largo de la partida, el jugador no solo escala en lujo y riesgo: también profundiza gradualmente en un estilo de vida definido por el secreto, el cálculo constante y la desconfianza. Sus únicas conversaciones frecuentes ocurren por interés —mensajes de advertencia de jefes, intercambios funcionales con compradores, contactos clandestinos o diálogos superficiales con desconocidos en los eventos—.

Al reunir el dinero necesario, asegurar sus documentos falsos y completar el golpe de la posesión presidencial, el protagonista decide mudarse a otro país para retirarse con el capital acumulado. Desde una perspectiva estrictamente económica, logra su objetivo. Sin embargo, el desenlace se centra en el momento posterior a la huida: una vez a salvo y rodeado de lo que consiguió, comprende que no tiene familia ni amigos, que debe vivir escondido y que no construyó un futuro real con nadie.

---

## 8. Notas de Arquitectura y Alcance (Unity 6 — 2D URP)

Para mantener el proyecto manejable, escalable y limpio durante el desarrollo en Unity 6:

- **Arquitectura dirigida por datos (*Data-Driven*):** definir mediante `ScriptableObjects` o archivos JSON los cuatro niveles, los mapas de preparación, los pools aleatorios de botines, los diálogos de NPCs, las plantillas de mensajes de los jefes y el catálogo de personalización/mejoras del apartamento.
- **Separación de responsabilidades:**
  - *Dominio (lógica pura en C#):* economía, cálculo de sospecha, reputación, índice de pillado, generación y degradación de ofertas, condiciones de despido, aleatorización de botines y requisitos de huida.
  - *Presentación:* escena de evento con cámara estilo *Party Hard*, IA de movimiento de NPCs/guardias/cámaras, sistema de minijuegos contrarreloj, UI de diálogos y escena independiente de apartamento en tilemap `Isometric Z As Y`.
- **Estrategia de *Vertical Slice*:** construir y validar primero el ciclo completo entre el **Nivel 1 (Evento Familiar Sencillo)** y el **Apartamento Isométrico** (preparación con mapa y botines aleatorios, servicio básico, robo con mochila, venta, mensajes de sospecha y mejora simple de habitación) antes de escalar a los tres niveles restantes.
