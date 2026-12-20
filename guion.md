# Tic Tac — Documento de Diseño y Guion Narrativo

> Documento base de diseño narrativo, mecánicas, estructura y dirección artística para el desarrollo en Unity 2D.

---

## 1. Ficha Técnica y Premisa

| Campo | Detalle |
| :--- | :--- |
| **Título provisional** | *Tic Tac* |
| **Género** | Simulación burocrática narrativa / Drama cotidiano 2D |
| **Estética** | Pixel art 2D nostálgico estilo *Stardew Valley* (cálido al inicio, progresivamente desaturado) |
| **Referencia jugable** | *Papers, Please* (escritorio táctil y verificación de documentos) + diorama ambiental vivo |
| **Duración objetivo** | 90 a 120 minutos (máximo 2 horas) |
| **Estructura narrativa** | Historia lineal con toma de decisiones acotada y finales convergentes |
| **Motor objetivo** | Unity 2D (URP + Pixel Perfect Camera) |

### Premisa central

El protagonista comienza una vida tranquila trabajando como clasificador de préstamos en una gran corporación financiera. Su único compañero constante en el escritorio es **Tic Tac**, un reloj de mesa expresivo que lo guía en sus jornadas, organiza sus pendientes y celebra cada avance.

Con el paso de las semanas, los meses y los años, el jugador descubre —sin que el juego se lo advierta mediante un discurso— que cada decisión orientada a sostener la rutina consume lo único irrecuperable: el tiempo. Al final de la partida, todos los caminos convergen en el mismo escenario: días cada vez más cortos, colores opacos, salud deteriorada y ausencia de visitas. Cuando la bandeja de entrada queda finalmente vacía y Tic Tac se detiene, el protagonista comprende que el tiempo era el recurso más valioso.

---

## 2. Personajes y Entorno

### El Protagonista
Un joven recién contratado como analista clasificador en el departamento de créditos de una corporación muy importante. No tiene grandes ambiciones ni es un héroe: quiere estabilidad, tranquilidad y cumplir con su trabajo. A lo largo de la historia nunca se convierte en una caricatura; simplemente aprende a postergar su propia vida.

### Tic Tac (Compañero Reloj)
Un reloj de escritorio de estilo clásico en pixel art, con manecillas y gestos sutiles que reaccionan al ritmo del jugador (alegre, concentrado, apresurado, cansado, inmóvil).
- **Rol narrativo**: No es un villano. Representa el hábito cotidiano de medir el valor de cada día en tareas resueltas y repetir *"primero termina esto y después descansas"*.
- **Evolución**:
  - En los primeros actos es cálido, paciente y alentador.
  - En los actos intermedios acelera su tono y promueve la eficiencia y el cumplimiento de metas.
  - En el acto final su pulso se vuelve pesado y constante hasta detenerse por completo cuando no queda ningún correo por clasificar.

### El Entorno (Pantalla Dividida)
La partida transcurre en una única habitación vista desde un ángulo fijo, dividida en dos capas que dialogan constantemente:

1. **La Ventana y la Habitación (~35% superior)**
   - Diorama pixel art vivo que refleja el paso del tiempo sin necesidad de texto.
   - Muestra el ciclo solar, las cuatro estaciones, el clima, una planta de interior que crece o se marchita, fotografías en la pared y las visitas esporádicas de amigos o vecinos.
   - Conforme avanzan los actos, la luz se apaga, los detalles cálidos pierden color y la ventana se vuelve cada vez más silenciosa.

2. **El Escritorio de Trabajo (~65% inferior)**
   - Zona táctil inspirada en *Papers, Please*.
   - Contiene la bandeja de correos/expedientes, el espacio de inspección de documentos, el manual de políticas de la empresa, los cuatro sellos o bandejas de resolución y a **Tic Tac**.
   - Una bandeja lateral acumula físicamente los recordatorios personales y cartas pospuestas a lo largo de toda la partida.

---

## 3. Sistema de Estadísticas

El jugador gestiona cuatro estadísticas interdependientes. Las tres primeras sostienen el ciclo económico y de desgaste; la cuarta funciona como indicador silencioso de la trampa narrativa.

| Estadística | Rango | Función principal | Comportamiento a lo largo del juego |
| :--- | :--- | :--- | :--- |
| **Salud Física** | 0 – 100 | Energía y bienestar corporal. | Se reduce al trabajar jornadas completas. El límite máximo recuperable desciende en los actos avanzados. |
| **Salud Mental** | 0 – 100 | Lucidez, ánimo y tolerancia al estrés. | Cae ante jornadas extensas, casos moralmente incómodos, presión de tiempo y monotonía. |
| **Dinero** | ≥ 0 | Estabilidad económica para gastos fijos y actividades. | Aumenta con salario base y bonos por precisión. Es necesario para costear mejoras reales durante los fines de semana. |
| **Vínculos / Plenitud** *(propuesta adicional)* | 0 – 100 | Vida fuera del trabajo (relaciones, descanso genuino, aficiones). | Sube lentamente con eventos positivos y planes de fin de semana, pero se erosiona con la rutina laboral. Al caer, reduce la frecuencia de visitas aleatorias en la ventana. |

### Regla de desgaste progresivo
La intención del sistema no es permitir una partida "perfecta" donde todas las barras permanezcan llenas. El balance económico y la reducción gradual del máximo recuperable empujan de manera orgánica al jugador a sacrificar una estadística para sostener otra, haciendo visible que trabajar más para "vivir después" rara vez alcanza para recuperar lo perdido.

---

## 4. Dinámicas de Juego

### 4.1. Ciclo semanal
Cada semana se compone de:
1. **Días laborables (lunes a viernes)**: el jugador decide si trabaja el día completo o si lo omite en modo mínimo.
2. **Eventos aleatorios**: breves interrupciones durante la jornada o al cierre del día.
3. **Fin de semana (sábado y domingo)**: fase corta de elección entre oportunidades personales y obligaciones, generalmente con costo económico.

### 4.2. Trabajo diario: Clasificación de préstamos
El jugador recibe correos con expedientes de personas que solicitan un préstamo. Cada expediente incluye una combinación de documentos manipulables:
- **Cartas de solicitud**: explican el motivo del préstamo y los datos declarados.
- **Identificaciones**: nombre, fotografía, número de documento y fecha de vigencia.
- **Pasaportes**: requeridos en solicitudes internacionales, montos altos o verificación adicional de identidad.
- **Certificados**: comprobantes de ingresos, constancias de domicilio, avales, antigüedad laboral o historial crediticio.

El jugador contrasta los documentos entre sí y frente al **Manual de Políticas** vigente (que se actualiza y endurece en cada acto) para ejecutar una de **cuatro acciones**:

| Acción | Cuándo corresponde | Consecuencia inmediata |
| :--- | :--- | :--- |
| **Aprobar** | Todos los datos coinciden y el solicitante cumple las políticas actuales. | Bono por precisión; posible alivio emocional en casos humanos legítimos. |
| **Denegar** | Incumple criterios obligatorios, existen falsificaciones o inconsistencias graves. | Bono por cumplimiento; puede generar desgaste mental cuando el caso es duro pero reglamentario. |
| **Escalar a un superior** | Casos ambiguos, montos fuera del límite autorizado, alertas de riesgo o clientes especiales. | Transfiere la responsabilidad fuera del rango del jugador; requiere detectar correctamente la excepción. |
| **Devolver** | Falta algún documento, un certificado está vencido o existe un error formal subsanable. | Permite solicitar corrección al cliente sin cerrar el expediente definitivamente. |

Los errores generan descuentos en el bono diario y comentarios breves de Tic Tac; los aciertos sostienen el ingreso y aceleran la sensación de dominio.

### 4.3. Decisión de jornada: Trabajar o saltar el día
Antes de abrir la bandeja de entrada de cada día laboral, el jugador cuenta con dos opciones:

- **Trabajar día completo**
  - Se juega la tanda completa de expedientes.
  - Genera el salario íntegro más bonos por precisión y volumen.
  - Reduce de forma notable la **Salud Física** y la **Salud Mental**, y desgasta lentamente **Vínculos / Plenitud**.
- **Saltar día de trabajo (jornada mínima automática)**
  - El día se resuelve de forma resumida sin jugar la clasificación completa.
  - Protege considerablemente la **Salud Física** y la **Salud Mental**.
  - Otorga un ingreso muy reducido (sin bonos y con riesgo de no cubrir gastos fijos o planes de fin de semana).

Esta bifurcación mantiene la toma de decisiones simple y comprensible, pero refuerza el dilema cotidiano: la energía se protege perdiendo dinero, y el dinero se gana entregando el día.

### 4.4. Eventos aleatorios
Ocurren de manera breve entre tandas o al final de la jornada. Pueden ser:
- Una visita rápida o un saludo de un amigo/vecino a través de la ventana.
- Un correo personal mezclado entre los expedientes laborales.
- Un detalle nostálgico (una canción lejana, lluvia tranquila, un café caliente, un recuerdo de infancia).
- Un imprevisto menor (un gasto doméstico, un mal día, una dolencia pasajera).

Los eventos positivos otorgan pequeños impulsos a **Salud Física**, **Salud Mental**, **Vínculos** o **Dinero**. Sin embargo, su probabilidad de aparición disminuye en cada acto y se reduce aún más cuando la estadística de **Vínculos / Plenitud** es baja.

### 4.5. Fines de semana
Al terminar la semana laboral aparece una pantalla breve sobre el escritorio/ventana con **2 o 3 oportunidades** (sin mapas explorables ni menús extensos). Ejemplos:
- **Reunión con amigos o familia**: alto impulso en Vínculos y Salud Mental; costo moderado de Dinero.
- **Consulta médica, gimnasio o actividad física**: mejora importante de Salud Física; costo de Dinero.
- **Retomar un pasatiempo o escapada corta**: recupera Salud Mental y Plenitud; costo alto de Dinero.
- **Descansar en casa**: recuperación leve y gratuita, insuficiente para revertir una semana muy dura.
- **Turno extra / horas adicionales**: ingreso extra de Dinero a cambio de sacrificar salud y vínculos.

La economía está calibrada para que las actividades que realmente nutren al protagonista casi siempre cuesten dinero, reforzando el círculo vicioso que justifica seguir trabajando.

---

## 5. Guion y Estructura en 4 Actos (El Caos del Tiempo)

La historia avanza en cuatro actos asociados a las estaciones del año. La progresión visual, temporal y sonora deteriora gradualmente la calidez inicial hasta desembocar en el caos del tiempo.

### Tabla de progresión por acto

| Acto | Estación | Duración aprox. | Duración del día | Paleta y atmósfera | Techo de salud | Visitas aleatorias | Reglas activas |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **I** | Primavera | ~25 min | Pausada / holgada | Cálida, luminosa, estilo *Stardew Valley* | 100% | Frecuentes | Aprobar, Denegar, Devolver |
| **II** | Verano | ~30 min | Media, con metas claras | Vibrante pero más intensa y contrastada | 90% | Moderadas | Las 4 acciones (se enfatiza Escalar) |
| **III** | Otoño | ~30 min | Corta, con saltos de calendario | Ocre apagado, sombras largas, fría | 75% | Escasas | Políticas estrictas, contradicciones y volumen alto |
| **IV** | Invierno | ~15–20 min | Fugaz / acelerada | Gris azulado, nocturna, muy desaturada | 55% | Casi nulas | Rutina mínima hasta quedar sin expedientes |

---

### Acto I — Primavera: Vida Tranquila (~25 min)
- **Contexto narrativo**: Primeras semanas en el nuevo puesto. El escritorio huele a madera nueva, la ventana deja entrar sol de mañana y una pequeña planta recién colocada acompaña la jornada.
- **Tic Tac**: Se presenta con calidez. Explica las herramientas básicas, celebra los primeros aciertos y anima al jugador a mantener un buen ritmo.
- **Jugabilidad**: Expedientes sencillos (carta de solicitud + identificación + un certificado básico). Se introducen **Aprobar**, **Denegar** y **Devolver**. El ritmo permite leer cada historia con calma y disfrutar los fines de semana.
- **Hito narrativo**: Al cerrar el acto, llega la primera carta personal de un amigo invitando a verse pronto. Tic Tac sugiere dejarla en la bandeja lateral *"para el fin de semana"* y continuar con el último expediente del día.

### Acto II — Verano: La Ilusión de Progreso (~30 min)
- **Contexto narrativo**: El protagonista recibe un pequeño ascenso y un aumento de responsabilidades. Los ingresos mejoran, pero también aumentan los gastos fijos y la presión por rendir.
- **Tic Tac**: Comienza a premiar la velocidad y los días trabajados sin interrupciones. Sus comentarios siguen siendo amables, pero normalizan posponer los descansos.
- **Jugabilidad**: Se suman **pasaportes**, múltiples certificados y la acción **Escalar a un superior** para casos ambiguos o montos altos. Aparecen los primeros expedientes emocionalmente incómodos (personas conocidas o solicitudes urgentes que chocan con la letra fría del manual).
- **Fines de semana**: Las oportunidades más valiosas se vuelven más caras; el jugador empieza a sentir la tentación de saltar salidas o hacer horas extra para "ahorrar un poco más".
- **Hito narrativo**: Un evento de ventana muestra una despedida o un momento importante que ocurre afuera mientras la bandeja sigue acumulando correos.

### Acto III — Otoño: La Aceleración (~30 min)
- **Contexto narrativo**: Comienza de forma evidente el **caos del tiempo**. El calendario de la pared ya no avanza solo de día en día: tras cada cierre semanal empieza a saltar semanas enteras, luego meses y finalmente años.
- **Tic Tac**: Se vuelve más breve y mecánico. Las pausas desaparecen y el sonido del segundero comienza a imponerse sobre la melodía.
- **Jugabilidad**:
  - Los días laborables tienen una duración mucho más corta y mayor carga burocrática.
  - Los colores del escritorio y la ventana se vuelven opacos y fríos; la planta del alféizar se debilita.
  - El límite máximo de Salud Física y Salud Mental desciende; incluso al descansar o saltar días, el protagonista ya no se recupera igual.
  - Las visitas aleatorias se vuelven excepcionales. Los correos personales se reducen a avisos automáticos, recordatorios médicos o tarjetas antiguas sin responder.
  - Las políticas de la empresa cambian con rapidez y se vuelven contradictorias o absurdamente frías.
- **Hito narrativo**: El jugador nota que en la ventana ya no pasa nadie que reconozca. Las fotografías de la pared se ven gastadas.

### Acto IV — Invierno: La Bandeja Vacía (~15–20 min)
- **Contexto narrativo**: La habitación está en penumbra invernal. La paleta es casi monocromática, las sombras dominan el escritorio y los días se consumen en segundos. El jugador siente el peso acumulado de la salud frágil y el silencio exterior.
- **Jugabilidad**: Llegan apenas unos pocos expedientes aislados. Las acciones siguen funcionando, pero se sienten mecánicas y lentas. Incluso saltar un día apenas alivia el cansancio.
- **Clímax**: En una jornada aparentemente normal, la bandeja de entrada deja de recibir correos. No hay sonido de notificación. No hay penalización ni objetivo nuevo. Por primera vez en todo el juego, **Tic Tac se detiene**.
- **Secuencia final**: El jugador puede hacer clic con total calma en los pocos objetos del escritorio envejecido: la planta seca, las fotos descoloridas, la bandeja lateral repleta de cartas y recuerdos marcados para "más adelante", y el resumen silencioso de su trayectoria (expedientes clasificados frente a días compartidos).

---

## 6. Finales Convergentes

Aunque el jugador decide si trabaja días completos o los salta, cómo resuelve cada expediente y en qué invierte sus fines de semana, la estructura es lineal y **todos los finales convergen en el caos del tiempo**: días breves, colores opacos, salud mermada, menos visitas y el silencio final cuando Tic Tac se detiene.

No existe un final "ganador" que permita derrotar al tiempo; existen **tres matices de epílogo** que reflejan el saldo de las estadísticas al llegar al invierno:

1. **El Archivo Dorado** *(Dinero alto, Vínculos y Salud bajos)*
   - El escritorio está ordenado y los ahorros sobran, pero la habitación está completamente vacía. Los documentos de la bandeja lateral nunca llegaron a abrirse. El protagonista consiguió seguridad material cuando ya no tenía con quién ni con qué energía disfrutarla.
2. **La Maquinaria Gastada** *(Salud Física y/o Mental colapsadas, Dinero justo)*
   - El cuerpo y la mente cedieron sosteniendo una rutina que exigía siempre un poco más. La ventana muestra una ciudad ajena y los últimos meses transcurren entre pausas forzadas y correos fríos.
3. **El Intento Tardío** *(Alta proporción de días saltados, Vínculos/Descanso relativamente cuidados)*
   - El protagonista logra conservar pequeños recuerdos cálidos y un poco más de calma, pero la precariedad económica y la inercia del entorno tampoco frenan el paso de los años. Llega al final con menos arrepentimiento material, pero con la misma certeza de que el tiempo se escurrió demasiado rápido.

### Cierre común
En los tres matices, la pantalla se funde suavemente hacia la ventana en silencio tras la última frase breve de Tic Tac. El mensaje queda contenido en la propia experiencia vivida por el jugador: el tiempo nunca vuelve atrás y era lo único verdaderamente valioso.

---

## 7. Dirección Visual y Sonora (Base para Assets)

### Evolución visual (Pixel Art 2D)
- **Resolución y estilo**: Inspiración *Stardew Valley* con sprites legibles, bordes cálidos y texturas suaves de madera, papel y luz filtrada.
- **Primavera**: Verdes suaves, madera cálida, luz dorada de mañana, cielo despejado y lluvia ocasional acogedora.
- **Verano**: Tonos más saturados y cálidos, sombras más marcadas, sensación de actividad y urgencia.
- **Otoño**: Ocres apagados, marrones secos, luz de atardecer tardío y menor contraste afectivo.
- **Invierno**: Azules grisáceos, desaturación casi total, iluminación puntual de lámpara de escritorio y nieve o noche exterior.

### Dirección sonora adaptativa
- **Música por capas**: Un tema principal nostálgico y sencillo que va perdiendo instrumentos (calidez melódica, cuerdas/piano) a medida que avanzan los actos, hasta dejar casi únicamente el pulso rítmico del reloj.
- **El sonido de Tic Tac**: Cálido y discreto al principio; nítido y apremiante en otoño; pesado y solitario en invierno; silencio absoluto en el cierre.
- **SFX táctiles**: Arrastre y cruce de papel, apertura de correos, estampado de los cuatro sellos (Aprobar, Denegar, Escalar, Devolver), paso de páginas del manual, lluvia sobre el vidrio y pequeños avisos de ventana.

---

## 8. Notas de Alcance para Producción (Unity 2D)

Para sostener una duración de 90 a 120 minutos sin desbordar la producción individual:

- **Un único escenario principal**: Toda la partida ocurre en la vista Escritorio + Ventana. Los cambios de acto se construyen mediante capas intercambiables, tintes de iluminación y estados de props (planta, calendario, fotos, pila lateral).
- **Arquitectura dirigida por datos (*Data-Driven*)**: Los expedientes, cartas, reglas de validación, eventos aleatorios, actividades de fin de semana y diálogos de Tic Tac se definen mediante `ScriptableObjects` o archivos JSON, permitiendo redactar y ajustar contenido sin modificar la lógica central.
- **Reutilización inteligente de mecánicas**: Los cuatro actos comparten el mismo sistema de inspección y clasificación de documentos; la variedad nace de nuevas combinaciones de documentos, reglas evolutivas, dilemas narrativos y presión temporal.
- **Estrategia por *Vertical Slice***: Antes de producir los cuatro actos completos, validar una semana completa jugable (días laborables con decisión de trabajar/saltar, los cuatro tipos de documento, las cuatro acciones, un evento aleatorio y un fin de semana) para asegurar el ritmo y la sensación táctil.
