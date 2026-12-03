## Anexo A. Arquitectura de Software 2: modernizar y evolucionar

Arquitectura 2 enseña a sostener en el tiempo las decisiones que Arquitectura 1 enseña a tomar. Agrega cuatro temas: diseño guiado por el dominio en su parte estratégica, migración con datos vivos, contratación por etapas y evolución sin degradación. No se programa y se continúa el mismo caso; el hilo de IA pasa de ubicar el modelo a mantenerlo en el tiempo.

El curso se abre solo si Arquitectura 1 deja 25 personas aprobadas o más, en una o dos cohortes. Esa decisión se toma en el cuarto trimestre de 2027, después de impartir Arquitectura 1 en abril y mayo. Este anexo no pide aprobar el curso ahora: se presenta para que Educación Continua valore la línea completa de 40 horas.

### A.1 Ficha del curso

La ficha repite el formato, el horario y el precio de Arquitectura 1; cambian el nivel, el requisito de ingreso y la fecha.

| Campo | Detalle |
| --- | --- |
| Nombre | **Arquitectura de Software 2: modernizar y evolucionar** |
| Subtítulo | Fronteras, datos vivos, etapas contratables y reglas de evolución en instituciones públicas y empresas privadas de Costa Rica |
| Área | Desarrollo de software y gestión de TI |
| Modalidad | Virtual sincrónica, en el Campus CPIC (Moodle) con sesiones en Zoom o Teams |
| Duración | 20 horas: 6 sesiones sincrónicas de 3 horas más 2 horas asincrónicas |
| Horario | 6:30 a 9:30 p. m., un día por semana. Se recomienda el mismo día que tenga Arquitectura 1 (martes o miércoles) |
| Fechas | Por definir. La decisión de abrir se toma en el cuarto trimestre de 2027. La primera edición sería en el primer semestre de 2028 (estimación), sujeta a la condición de apertura |
| Nivel | Avanzado (nivel 2 de la línea) |
| Cupo | Mínimo 20; máximo por confirmar con Educación Continua (se recomienda 30) |
| Inversión sugerida | Igual a la de Arquitectura 1: ₡13.260 personas colegiadas; ₡50.000 ISACA y estudiantes; ₡67.000 público general. Se ajustaría a la tarifa vigente en 2028. Versión in house: ₡900.000 a ₡1.200.000 por grupo (estimación por confirmar) |
| Dirigido a | Personas que aprobaron Arquitectura 1 y participan en una modernización. Por ejemplo: líderes técnicos, arquitectos en funciones, analistas sénior, diseñadores de bases de datos y jefaturas de desarrollo |
| Requisito académico | Arquitectura de Software 1 aprobada. No se programa y no se exige Git. La admisión por experiencia equivalente queda por confirmar con el CPIC |
| Requisitos técnicos | Los mismos del nivel 1, sin herramientas nuevas. Computadora con navegador actual, micrófono y conexión estable. Programas: diagrams.net (gratuito) con las plantillas del nivel 2, un editor de Markdown y una hoja de cálculo. Correo personal. Prueba de verificación de 10 minutos 72 horas antes de la sesión 1 |
| Certificado | Aprovechamiento: nota de 80 o más y 80 % de asistencia. Participación: asistencia sin la nota mínima (regla por confirmar). Certificado global del programa de 40 horas: por confirmar |
| Servicio Civil | Una actividad de 20 horas se reconoce como participación. Con un certificado global, el programa de 40 horas superaría el mínimo de 30 horas de aprovechamiento (por confirmar). Consulte a su oficina de Recursos Humanos |
| Credencial afín | Afinidad temática parcial con los módulos DDD e IMPROVE de iSAQB CPSA-Advanced. El curso no está acreditado ni prepara para esos exámenes |
| Instructor | Jairo Alberto Zúñiga Gómez |

### A.2 Población meta y objetivos

El curso es para quien ya decide arquitectura y ahora debe conducir una modernización real. Esa persona debe mover datos, contratar por etapas y evitar que el sistema se degrade.

**Población meta**

- Personas que aprobaron Arquitectura 1 y participan en la modernización o el reemplazo de un sistema en operación.
- Líderes técnicos, arquitectos en funciones y analistas sénior que proponen el orden y las etapas del cambio.
- Diseñadores y administradores de bases de datos que deben trasladar datos sin detener el servicio.
- Jefaturas de desarrollo y de TI que reciben cada etapa de un proveedor y deciden si se avanza.
- Profesionales independientes y de auditoría de TI que revisan planes de modernización.

**No está dirigido a**

- Quien busca programar el diseño táctico del dominio: agregados, entidades y repositorios.
- Quien quiere implementar el patrón estrangulador o despliegues canarios; para eso está Microservicios III.
- Quien busca construir aplicaciones con IA; para eso está la ruta de IA.
- Quien necesita redactar un cartel o un contrato; para eso están Gobernanza de IA N2 y Derecho Informático.

**Objetivo general**

Que la persona participante planifique y defienda la modernización y la evolución de un sistema en operación, con fronteras, datos, etapas y reglas verificables. Lo hará bajo las restricciones de una institución pública o una empresa privada de Costa Rica. Incluye mantener en el tiempo un componente de inteligencia artificial.

**Objetivos específicos**

1. Clasificar los subdominios de una organización en centrales, de soporte y genéricos, y decidir qué se construye, se compra o se contrata.
2. Delimitar contextos y trazar un mapa de contextos que ubique al sistema heredado, a los sistemas externos y al proveedor de IA.
3. Planificar una migración con datos vivos: fuente de verdad por etapa, estrategia de traslado, conciliación con umbral, punto de no retorno y reversa.
4. Definir etapas contratables con objeto por desempeño, criterio de aceptación, puerta de decisión y condiciones de salida, incluido el cambio de proveedor de IA.
5. Establecer reglas de aptitud y un gobierno ligero de decisiones, y defender ante pares una hoja de ruta sometida a dos cambios imprevistos.

El hilo de IA atraviesa los cinco objetivos. En cada sesión se aplica el concepto al componente de IA del caso, sin construirlo.

### A.3 Contenidos por sesión

Cada sesión trata un tema, con tres conceptos centrales como máximo, ninguna herramienta nueva y un producto que entra al expediente final. En total son 17 conceptos. Las herramientas son las del nivel 1: diagrams.net, Markdown y una hoja de cálculo.

| Sesión | Tema | Contenidos | Producto de la sesión | Hilo de IA (15 min) |
| --- | --- | --- | --- | --- |
| S0 (asincrónica, 30 min) | Preparación | Lectura del caso, fase 2 (6 páginas). Repaso del expediente base del carril, que entrega el curso. Prueba de plantillas y elección del carril público o privado | Dos capturas de las plantillas abiertas y el carril elegido | — |
| S1 | Dónde está el valor: dominio y subdominios | Dominio y subdominios. Clasificación en central, de soporte y genérico. Inversión diferenciada: construir, comprar o contratar | Mapa de subdominios del carril: ocho subdominios clasificados, cada uno con una línea de justificación y una decisión | Qué se posee y qué se alquila. El modelo es genérico. Las instrucciones, la bitácora y el conjunto de referencia (casos ya revisados por personas) son propios |
| S2 | Dónde van las fronteras: contextos y mapa de contextos | Contexto delimitado y su lenguaje (un término, un significado). Mapa de contextos con cuatro relaciones: cliente-proveedor, conformista, capa anticorrupción y lenguaje publicado. El heredado en el mapa y la frontera de modernización | Mapa de contextos: 5 a 7 contextos, relaciones etiquetadas y frontera del heredado marcada | El proveedor del modelo como contexto externo: relación conformista y capa anticorrupción que aísla versión, instrucciones y formato de salida |
| S3 | Mover los datos sin apagar: migración con datos vivos | Fuente de verdad por dato y por etapa. Estrategias de traslado y convivencia: corte único, por tandas, copia en un sentido y operación en paralelo. Criterios de paso: conciliación con umbral y punto de no retorno | Plan de migración de datos de un contexto: fuente de verdad por etapa, estrategia, tres criterios de conciliación, punto de no retorno y reversa | El cambio de versión del modelo como una migración: dos versiones en paralelo, comparación con el conjunto de referencia y reversa |
| S4 | Contratar por etapas: de la etapa al contrato | Etapa contratable: objeto por funcionalidad y desempeño, con aceptación medible. Puertas de decisión y reparto del riesgo. Condiciones de salida y traspaso | Hoja de etapas contratables: tres etapas con objeto, criterio de aceptación, evidencia, puerta de decisión y condición de salida. La revisa un equipo del otro carril, en el papel de proveedor | Salida del proveedor de IA: aviso de retiro de versión, exportación de bitácoras, plazo de salida y plan B |
| S5 | Evolucionar sin degradar | Erosión de la arquitectura. Reglas de aptitud: medida, umbral, frecuencia, responsable y acción. Gobierno ligero de decisiones: ciclo de vida del ADR, deuda con fecha y calendario de vigencias | Tablero de evolución: cinco reglas de aptitud (una del componente de IA), calendario de vigencias con seis fechas y regla de revisión trimestral | Deriva: la regla de aptitud del componente de IA y el calendario de retiro de versiones |
| S6 | Evaluar y defender la evolución | Prueba de cambio: impacto de dos cambios imprevistos sobre el plan. Hoja de ruta de una página para quien decide. Voz invitada de 10 minutos | Hoja de ruta de una página y borrador del expediente de evolución revisado por pares | — (sin bloque propio: uno de los dos cambios de la prueba es del componente de IA) |

El hilo de IA aplica los conceptos de cada sesión al componente de IA y no agrega conceptos nuevos. Sus cinco bloques llenan una «ficha de vigencia del componente de IA», con una fila por sesión. La ficha se entrega una sola vez, con el tablero de evolución de la S5.

**Ganchos costarricenses por sesión**

Cada sesión usa una norma o un caso público de Costa Rica por carril. Las normas se usan como restricción de diseño; el curso no las interpreta ni sustituye el criterio legal.

| Sesión | Carril público | Carril privado |
| --- | --- | --- |
| S1 | CNTD 2026, capítulo 1, criterio IX: estándares abiertos para no quedar «encerrado en contratos difíciles de terminar». Capítulo 4: minimizar la dependencia de servicios contratados a terceros | CONASSIF 5-24, artículo 7 n): estrategia de adquisición, construcción e implementación de soluciones. Artículo 18 c): arquitecturas alineadas a la arquitectura de negocio |
| S2 | CNTD, capítulo 5: fuentes de datos definidas, diccionario de metadatos y modelo federado con datos en la institución fuente | CONASSIF 5-24, artículos 20 y 42: bases de datos, aplicaciones y sistemas declarados en el perfil tecnológico. Artículo 26: bienes y servicios de terceros identificados |
| S3 | Caso público del ERP de la CCSS: arranque único el 2 de junio de 2025 y reactivación de sistemas anteriores. Ley 8454 y Política de Formatos Oficiales v4.0: la imagen de un documento firmado no vale por sí sola; el archivo se migra íntegro. CNTD, capítulo 5: dejar huella de las migraciones | CONASSIF 5-24, artículo 45: comunicar los cambios significativos del perfil tecnológico. Lineamientos: valorar la migración de sistemas legados y ofuscar los datos fuera de producción. Ley 8968 y proyecto 25.826 |
| S4 | Ley 9986, artículo 33: no fragmentar para variar el procedimiento. Artículo 104: plazo ordinario máximo de cuatro años. Decreto 45763, como modelo: fases con indicadores y pago por fase. ATENA de Hacienda: de un piloto a cuatro salidas a producción. CNTD, capítulo 6: desglosar el proyecto en elementos mínimos | CONASSIF 5-24, artículo 29: cláusulas de continuidad para servicios críticos, incluso con contratos de adhesión. Lineamientos, sección V: reglas de terminación, metas de disponibilidad y penalidades |
| S5 | CNTD, capítulo 1, criterios IV, V y VI: documentar las opciones descartadas, iterar y evitar contratos que limiten la mejora. R-DC-17-2020: cada institución define su propio marco de gestión de TI | CONASSIF 5-24, artículo 18 d): controles para cambios por excepción o de emergencia. Artículo 42: perfil tecnológico actualizado cada año. Fin de soporte de .NET 8 el 10 de noviembre de 2026 |
| S6 | Defender la hoja de ruta ante jefatura, auditoría interna y Contraloría. El proyecto 25.826 como cambio imprevisto: cifrado y aviso de brechas en 72 horas | Defender ante el Comité de TI, el Órgano de Dirección y la auditoría externa de TI, que el artículo 48 fija cada tres años |

**Panorama no evaluado (10 minutos por sesión)**

El panorama muestra lo que el curso no enseña y remite al curso del CPIC que sí lo enseña.

| Sesión | Qué se muestra, sin evaluarlo | A dónde remite |
| --- | --- | --- |
| S1 | Cómo se lleva una frontera al código | Microservicios I a IV |
| S2 | Los otros patrones del mapa de contextos y la relación entre fronteras y equipos | Arquitectura 1 (S4) y Microservicios II (pasarela de API y mensajería) |
| S3 | Cómo se implementa una migración: estrangulador, descomposición de la base de datos, banderas de funcionalidad y canario | Microservicios III, sesión 6 |
| S4 | Cómo se redactan el cartel, las cláusulas y la evaluación de proveedores | Gobernanza de IA N2 y Derecho Informático |
| S5 | Cómo se automatiza una regla: integración continua, análisis estático, objetivos de nivel de servicio y presupuestos de error | Desarrollo N2, Introducción a DevOps y Microservicios II y III |
| S6 | Cómo se construye y se ejecuta la evaluación de un componente de IA | APIs de IA N1 y N2 |

**Presupuesto de tiempo.** Las seis sesiones suman 1.080 minutos. Se planifican 955 y quedan 125 de margen. El hilo de IA ocupa 75 minutos en total; el detalle por sesión está en la sección A.5.

### A.4 Caso integrador

El curso continúa el «Caso Puente: Crédito Semilla» en una segunda fase. La convocatoria ya se atendió y ahora hay que modernizar sin detener el servicio. El universo es el del nivel 1, con dos organizaciones ficticias: el IFOCAN (carril público) y CoopeSendero R. L. (carril privado).

**«Caso Puente, fase 2: el relevo» (ficticio)**

| Elemento | Descripción |
| --- | --- |
| Situación | La convocatoria 2027 de Crédito Semilla se atendió sin caídas. Hoy hay 9.400 créditos activos con pagos mensuales. Los dos sistemas heredados siguen en operación |
| Punto de partida | El curso entrega un expediente base de la fase 1 por carril: contexto, restricciones, escenarios, ADR 001 y 002 y plan en tres etapas. Nadie depende de su trabajo del nivel 1 |
| Disparadores | El soporte del motor de base de datos de Semillero vence el 30 de junio de 2029. El contrato de mantenimiento del núcleo de crédito vence el 31 de marzo de 2029. Tres cooperativas más colocarán el crédito desde la convocatoria de 2029 |
| Heredado del carril público | Semillero (2011) conserva las reglas de elegibilidad en procedimientos almacenados y la carga nocturna por lotes. La Junta Directiva del IFOCAN aprobó modernizarlo por etapas, sin arranque único |
| Heredado del carril privado | CoopeSendero reemplazará el núcleo de crédito de 2014 y conservará el portal en la nube. Los créditos activos no pueden perder un solo día de cobro |
| Componente de IA | La preclasificación de solicitudes opera desde 2027. La muestra semanal indica que el error subió de 3,8 % a 6,9 %; el umbral del escenario E6 es 5 %. El proveedor anunció que retirará la versión actual del modelo en 12 meses |
| Papel de cada carril | Público: moderniza Semillero. Además fija y verifica las condiciones que cumple toda cooperativa, incluidas las del componente de IA. Privado: reemplaza el núcleo y opera el componente de IA |
| Cambios imprevistos de la S6 | Dos cambios se revelan en clase: uno del componente de IA y otro de norma o de plazo. Cada persona prueba su hoja de ruta contra los dos |
| Cómo se trabaja | Cada persona elige un carril como rol, sin importar su sector real. Las plantillas son las mismas; cambia la hoja de restricciones. En la S4, un equipo del otro carril revisa las etapas en el papel de proveedor |
| Variante in house | El caso se sustituye por un sistema de la institución, sin datos reales |

Los nombres, las cifras y las fechas del caso son ficticios. Antes de publicar se verificará que los nombres no coincidan con entidades ni sistemas reales.

### A.5 Evaluación y presupuesto de minutos

La evaluación repite los pesos del nivel 1, y el presupuesto de minutos deja 125 de margen sobre 1.080.

**Instrumentos de evaluación**

| Instrumento | Peso | Cuándo | Tiempo fuera de clase |
| --- | --- | --- | --- |
| Productos de las sesiones 1 a 5 (6 % cada uno) | 30 % | En clase; entrega al cierre o en 48 horas | — |
| Tarea 1: ADR 003, qué contexto sale primero del heredado y dónde queda su frontera | 15 % | Después de la S2 | 1,5 h |
| Tarea 2: ADR 004, cambio de versión y salida del proveedor del componente de IA | 15 % | Después de la S4 | 1,5 h |
| Expediente de evolución (8 a 10 páginas) | 40 % | Borrador antes de la S6; entrega hasta 7 días después de la S6 | 3,5 a 4,25 h |
| Preparación (S0) y lecturas de 15 minutos | — | Antes de cada sesión | 1,75 h |
| **Total** | **100 %** | | **8,25 a 9 h** |

El tiempo total fuera de clase es de 8,25 a 9 horas, incluidas las 2 horas asincrónicas certificadas. Esas 2 horas son la S0 (30 minutos) y el borrador del expediente (90 minutos). La preparación suma la S0 más cinco lecturas de 15 minutos, antes de la S2 a la S6.

**Piezas del expediente de evolución**

1. Mapa de subdominios (S1).
2. Mapa de contextos (S2) y ADR 003 (Tarea 1).
3. Plan de migración de datos (S3).
4. Hoja de etapas contratables (S4) y ADR 004 (Tarea 2).
5. Tablero de evolución (S5), con la ficha de vigencia del componente de IA.
6. Hoja de ruta de una página (S6).

**Rúbrica del expediente de evolución**

| Criterio | Peso | Qué se valora |
| --- | --- | --- |
| Trazabilidad | 30 % | Cada frontera, etapa y regla remite a un subdominio, a un escenario o a una restricción del carril |
| Medibilidad | 25 % | Los criterios de conciliación y de aceptación y las reglas de aptitud tienen medida, umbral y responsable. Cada etapa tiene criterio de avance y de reversa |
| Respeto de las restricciones | 25 % | El plan cumple la hoja de restricciones del carril: norma, plazo, presupuesto y datos personales |
| Claridad de la hoja de ruta | 20 % | Una jefatura no técnica entiende qué se decide en cada puerta, cuánto cuesta y qué pasa si se devuelve |

**Reglas de evaluación**

- Aprovechamiento con nota de 80 o más, 80 % de asistencia, todas las tareas y la encuesta del curso.
- Entrega del expediente final hasta 7 días después de la S6.
- Sin presentaciones orales en plenaria: la revisión entre pares, en salas de 4 o 5 personas, ocupa 45 minutos de la S6.
- Uso de IA opcional y declarado en una línea. Se evalúa la decisión, no la redacción.
- Quien asista sin alcanzar la nota recibe certificado de participación (regla por confirmar con el CPIC).

**Presupuesto de minutos por sesión**

| Sesión | Arranque, panorama y cierre | Conceptos y demostración | Práctica en salas | Puesta en común o pares | Hilo de IA | Planificado | Margen |
| --- | --- | --- | --- | --- | --- | --- | --- |
| S1 | 35 | 50 | 50 | 10 | 15 | 160 | 20 |
| S2 | 25 | 55 | 55 | 15 | 15 | 165 | 15 |
| S3 | 25 | 50 | 55 | 15 | 15 | 160 | 20 |
| S4 | 25 | 45 | 60 | 15 | 15 | 160 | 20 |
| S5 | 25 | 55 | 50 | 15 | 15 | 160 | 20 |
| S6 | 30 | 50 | 25 | 45 | 0 | 150 | 30 |
| **Total** | **165** | **305** | **295** | **115** | **75** | **955** | **125** |

Cada fila suma 180 minutos entre lo planificado y el margen. Las cinco columnas de actividad suman 955 minutos: 165 + 305 + 295 + 115 + 75. Con los 125 de margen se completan los 1.080.

La práctica en salas y la revisión entre pares suman 410 minutos, el 43 % de lo planificado. La primera columna incluye los 10 minutos de panorama no evaluado de cada sesión. En la S6, la columna de conceptos incluye la voz invitada de 10 minutos.

Si una sesión se atrasa, su hilo de IA pasa a lectura previa de la sesión siguiente. La S2 es la más ajustada, con 15 minutos de margen.

Si el campus no ofrece salas simultáneas, la práctica se hace por parejas y la revisión entre pares pasa a un foro. Eso agrega 30 minutos fuera de clase y lleva el máximo a 9,5 horas.

### A.6 Diferenciación

Arquitectura 2 no repite el nivel 1 ni construye lo que enseñan Microservicios o la ruta de IA. Decide con más detalle y sin código.

**Frente a Arquitectura 1**

| Aspecto | Arquitectura 1 | Arquitectura 2 | Traslape y cómo se evita |
| --- | --- | --- | --- |
| Pregunta central | Qué arquitectura conviene y cómo defenderla | Cómo se llega a ella con el sistema en operación y cómo se mantiene | Ninguno |
| Límites | Límites, acoplamiento y cohesión dentro del sistema (S3) | Subdominios y contextos de la organización; mapa de contextos (S1 y S2) | Bajo: el diagrama de contenedores del nivel 1 es la entrada |
| Modernización | Evaluar el heredado; encapsular, estrangular o reemplazar; plan en tres etapas (S5) | Fuente de verdad por dato, conciliación y punto de no retorno (S3) | Medio en vocabulario. El plan del nivel 1 llega hecho en el expediente base y no se repite |
| Contratación | La Ley 9986 como restricción del plan (gancho de la S5) | Etapas contratables, puertas de decisión y condiciones de salida (S4) | Bajo: en el nivel 1 es un gancho; aquí es una sesión con producto |
| Integración | Ficha de integración entre dos organizaciones (S4) | Relaciones entre contextos, con el heredado y tres cooperativas nuevas (S2) | Bajo: la ficha del nivel 1 se usa como insumo |
| Evaluación | Evaluación ligera por escenarios y registro de riesgos (S6) | Reglas de aptitud y prueba de cambio sobre la hoja de ruta (S5 y S6) | Bajo: el nivel 1 evalúa una vez; el nivel 2 evalúa de forma periódica |
| Registro de decisiones | ADR 001 (estilo) y ADR 002 (componente de IA) | ADR 003 (frontera) y ADR 004 (versión y salida del proveedor); ciclo de vida del ADR | Ninguno: continúa la numeración |
| Componente de IA | Dónde vive el modelo y bajo qué controles | Qué se hace cuando un control se activa: deriva, cambio de versión y salida del proveedor | Bajo: el nivel 1 nombra los controles; el nivel 2 decide qué pasa cuando se activan |
| Producto final | Expediente de arquitectura | Expediente de evolución | Ninguno |

**Frente a la ruta de IA y al catálogo vigente**

| Curso o módulo | Qué enseña | Qué hace Arquitectura 2 | Traslape y cómo se evita |
| --- | --- | --- | --- |
| Curso 0 y Curso 1 (ruta de IA) | Alfabetización; prompts, salidas con esquema, README y ADR con IA | Usa el formato ADR para registrar decisiones de la persona | Bajo: comparten el formato. Aquí no se enseña a redactar con IA |
| Desarrollo N1 (ruta de IA) | Agentes de código, pruebas primero y refactorización de código heredado | Decide qué sale del heredado, en qué orden y con qué datos | Ninguno: misma palabra («heredado»), distinto nivel. No se toca código |
| Desarrollo N2 (ruta de IA) | Revisión de PR, integración continua, análisis estático y métricas DORA | Escribe reglas de aptitud en lenguaje llano | Bajo: automatizar la regla queda en el panorama de la S5, que remite a ese módulo |
| APIs de IA N1 (ruta de IA) | Llamadas a API, embeddings, RAG con citas y evaluación con preguntas de referencia | Decide qué medir, con qué umbral y qué decisión dispara | Bajo: allá se construye y se ejecuta la evaluación; aquí se decide qué hacer con el resultado |
| APIs de IA N2 (ruta de IA) | Agentes, MCP, mínimo privilegio y trazas | Solo se menciona en el panorama de la S6 | Ninguno en contenido. Mismo público: no programar en el mismo trimestre |
| Gobernanza de IA N1 | CNTD capítulo 7, inventario, riesgos y política institucional | No toca el capítulo 7. Usa los capítulos 1, 4, 5 y 6 | Ninguno: reparto por capítulos |
| Gobernanza de IA N2 | OWASP LLM, especificaciones de contratación de IA en SICOP, proveedores y CONASSIF 5-24, auditoría de un sistema de IA | Produce el insumo técnico: etapas, criterios de aceptación y condiciones de salida | Medio: misma norma y mismo proveedor. Aquí no se redacta el cartel, no se evalúa al proveedor y no se audita. Calendarios separados |
| IA para datos | SQL, datos sintéticos y Power BI | Nada | Ninguno |
| Aceleración del desarrollo con IA para equipos (propuesto) | Llevar un pendiente a un cambio revisado sobre código heredado, con C# y Git | Decide el orden y las fronteras del cambio | Ninguno: aquí no hay código |
| Microservicios I a IV | Construir un estilo en .NET y AWS | Ubica las fronteras antes de elegir el estilo | Ninguno: no se construye |
| Microservicios III, sesión 6 | Implementar el patrón estrangulador, la descomposición de la base de datos, las banderas de funcionalidad y el canario | Decide el dueño de cada dato por etapa, el criterio de conciliación y el punto de no retorno | Medio en vocabulario. No se implementa ningún patrón ni se usa herramienta. El panorama de la S3 remite a ese curso |
| Microservicios II y III (objetivos de nivel de servicio y resiliencia) | Medir y operar servicios en AWS | Usa una medida y un umbral como regla de aptitud, sin plataforma | Bajo: se cita como panorama en la S5 |
| Derecho Informático I a VII | Marco legal de TI | Usa artículos como restricción de diseño; no redacta cláusulas | Bajo a medio, por verificar: comparten contratos y datos personales. Se coordinará el temario antes de abrir |
| Introducción a DevOps | Prácticas de entrega continua | Las reglas de aptitud se escriben sin herramienta | Bajo: se cita como panorama en la S5 |
| Desarrollo de Software con IA y Aplicaciones con IA | Construir con asistentes de IA | Mantener en el tiempo un componente de IA ya decidido | Ninguno |

Los traslapes de nivel medio son de vocabulario o de norma compartida. Se evitan con productos distintos, con el panorama que remite al otro curso y con calendarios separados.

### A.7 Muestra simulada

Esta muestra es el producto de la S3 que entregaría una participante del carril público, con la retroalimentación del instructor. Todo es simulado: la persona, las organizaciones, las cifras y las fechas son ficticias.

**Entrega simulada (producto de la S3, carril público)**

> **Plan de migración de datos: contexto «Seguimiento de créditos»**
>
> IFOCAN (institución ficticia). Equipo 3, carril público. Fecha simulada: 21 de marzo de 2028.
>
> Origen: Semillero. Destino: servicio nuevo de seguimiento. Se relaciona con el mapa de contextos (S2) y el ADR 003.
>
> Escenario de integridad del expediente base: ningún pago perdido ni duplicado. Restricciones del carril: documentos firmados (Ley 8454) y datos personales (Ley 8968).

*1. Fuente de verdad por dato y por etapa*

| Dato | Etapa 1: copia en un sentido (meses 1 a 3) | Etapa 2: operación en paralelo (meses 4 y 5) | Etapa 3: corte (mes 6) |
| --- | --- | --- | --- |
| Saldo y plan de pagos | Semillero. El servicio nuevo solo lee | Semillero manda. El nuevo calcula y se compara cada noche | Servicio nuevo |
| Pagos recibidos | Semillero | Semillero manda. Los dos reciben la carga nocturna | Servicio nuevo |
| Estado del crédito | Semillero | Semillero | Servicio nuevo |
| Resoluciones firmadas digitalmente | Semillero. Se copian íntegras, sin convertir | Semillero. Se valida la firma de cada copia | Servicio nuevo. Semillero queda en solo lectura |
| Datos personales del productor | Semillero. Pasa solo lo necesario | Semillero | Servicio nuevo |

*2. Estrategia*

Por tandas, por cantón. La primera tanda son los tres cantones con menos créditos: 612 de 9.400. Se descarta el corte único, porque un error afectaría los 9.400 créditos en el mismo día de cobro.

*3. Criterios de conciliación*

| N.º | Qué se compara | Umbral | Frecuencia | Responsable |
| --- | --- | --- | --- | --- |
| C1 | Cantidad de créditos activos por cantón | Diferencia de 0 | Cada noche | Jefatura de Crédito |
| C2 | Suma de saldos por cantón | Diferencia menor que ₡1.000 | Cada noche | Jefatura Financiera |
| C3 | Resoluciones firmadas | 100 % de las copias con firma válida | Por tanda | Archivo Institucional |

*4. Punto de no retorno y reversa*

| Elemento | Definición |
| --- | --- |
| Punto de no retorno | Primer día del mes 6: el servicio nuevo registra pagos que Semillero ya no recibe |
| Condición para cruzarlo | 30 noches seguidas con C1 y C2 dentro del umbral y C3 en 100 % |
| Reversa antes del punto | Se detiene la copia y Semillero sigue como fuente. Costo: una noche de carga |
| Reversa después del punto | Sin definir |
| Fecha límite | El corte debe ocurrir antes del 30 de junio de 2029, cuando vence el soporte del motor de Semillero |

*Uso de IA declarado:* se usó un asistente de IA para revisar la redacción de la tabla 1. Las decisiones son del equipo.

**Retroalimentación del instructor (simulada)**

| Criterio | Peso | Puntaje simulado | Retroalimentación |
| --- | --- | --- | --- |
| Trazabilidad | 30 | 27 | Cada dato remite al contexto del mapa y a una restricción. Falta ligar la estrategia por tandas con el escenario de integridad |
| Medibilidad | 25 | 19 | C1 a C3 tienen umbral, frecuencia y responsable. La reversa después del punto de no retorno quedó sin definir. El umbral de ₡1.000 no se justifica |
| Respeto de las restricciones | 25 | 23 | Las resoluciones firmadas se copian íntegras (Ley 8454). «Solo lo necesario» no dice qué datos personales pasan ni con qué finalidad (Ley 8968) |
| Claridad para la jefatura | 20 | 17 | La tabla 1 se entiende sin explicación. Falta una frase con el costo de operar dos sistemas durante dos meses |
| **Total** | **100** | **86** | **Aprobado** |

Tres indicaciones para la siguiente versión:

1. Defina la reversa después del punto de no retorno. Indique quién la decide, en cuántas horas y cómo vuelven a Semillero los pagos registrados solo en el servicio nuevo.
2. Indique con qué datos se prueba cada tanda. Use datos sintéticos u ofuscados, no una copia de producción.
3. Lleve la condición de las 30 noches a la hoja de etapas de la S4: será la puerta de decisión de la etapa 3.

El producto vale 6 % de la nota. La rúbrica del expediente se aplica aquí con fin formativo, para que el plan llegue corregido al expediente final.

**Pregunta de revisión entre pares (S6)**

Cada sala responde, sobre el expediente de otra persona: «El proveedor adelanta el retiro de la versión del modelo: quedan 90 días. ¿Qué etapa, qué regla y qué contrato cambian, quién lo decide y antes de qué fecha?».

---

## Notas de diseño (no van al CPIC)

Estas notas explican cómo se diseñó el anexo, qué falta confirmar y qué podría fallar. No forman parte de la propuesta.

### N.1 Decisiones de diseño y alternativas descartadas

Las quince decisiones siguientes son propias del diseño; las siete decisiones del instructor no se reabrieron.

| N.º | Decisión | Alternativa descartada | Motivo |
| --- | --- | --- | --- |
| 1 | El diseño guiado por el dominio ocupa dos sesiones: subdominios (S1) y contextos (S2) | Una sola sesión con todo el diseño estratégico | Rompe la regla de tres conceptos. El mapa de contextos necesita 55 minutos de práctica |
| 2 | Se enseñan cuatro relaciones del mapa de contextos | Todos los patrones de relación de la literatura | Es demasiada carga para 3 horas. Los demás pasan a la lectura de 15 minutos y al panorama |
| 3 | Orden: valor, fronteras, datos, contrato, evolución y defensa | Empezar por la migración, que es el gancho más fuerte | El plan de migración necesita saber qué contexto sale primero. Esa decisión nace en la S1 y la S2 |
| 4 | El hilo de IA aplica los conceptos de la sesión y no agrega conceptos | Una sesión completa sobre operación de modelos | Pisaría APIs de IA N1 y N2 y sumaría conceptos. Así se mantienen 17 conceptos y 75 minutos |
| 5 | La S6 no tiene bloque de IA propio; uno de los dos cambios de la prueba es de IA | Repetir el esquema del nivel 1, que deja la S5 sin hilo | En la S5 la deriva se vuelve regla de aptitud. La S6 necesita 45 minutos para pares |
| 6 | Todos parten de un expediente base que entrega el curso | Que cada persona continúe su expediente del nivel 1 | Evita arrastrar errores, iguala dos cohortes y permite admitir experiencia equivalente |
| 7 | Mismos pesos y mismos criterios de rúbrica que el nivel 1 | Subir el expediente final a 50 % | En Microservicios 1, el 29 % no entregó el proyecto final (informe, sección de riesgos). El 60 % de la nota se gana antes |
| 8 | Las dos tareas son ADR (003 y 004) | Tareas que pulen los mapas de la S1 y la S2 | El ADR obliga a comparar opciones. Los mapas ya se califican como productos de sesión |
| 9 | «Contratar por etapas» se enseña dentro de una contratación planificada como un todo | Presentar la compra pública innovadora como la vía para modernizar | El Decreto 45763 aplica a soluciones que el mercado aún no ofrece. Sirve como modelo de redacción de fases |
| 10 | No se usa el artículo 59 de la Ley 9986 | Usar la «licitación mayor por etapas» como gancho | Es otra figura: trata de no revelar las especificaciones desde el inicio. No es entrega por etapas |
| 11 | Las reglas de aptitud se escriben en lenguaje llano, sin herramienta | Automatizarlas con integración continua | El curso es agnóstico y no se programa. La automatización es materia de Desarrollo N2 y DevOps |
| 12 | La muestra es de la S3 y del carril público | Mostrar la hoja de etapas de la S4 | La migración es el producto más distintivo. El nivel 1 ya mostró el carril privado |
| 13 | 955 minutos planificados y 125 de margen | Planificar 975, como el nivel 1 | La S2, la S3 y la S4 son densas, y la revisión entre pares suele alargarse |
| 14 | Práctica de 60 minutos en la S4: 40 para la hoja y 20 para la revisión cruzada | Negociación completa entre carriles, como en la S4 del nivel 1 | Repetiría la dinámica del nivel 1. El papel de proveedor es nuevo y cabe en 20 minutos |
| 15 | El producto final se denomina «expediente de evolución» | Ampliar el expediente de arquitectura del nivel 1 | Un nombre distinto evita confundir los dos entregables y los dos certificados |

**Equivalencias de términos usadas.** Se eligió un solo término en español por concepto, para no sumar jerga.

| Término del curso | Término en inglés | Nota |
| --- | --- | --- |
| Contexto delimitado | Bounded context | El «lenguaje ubicuo» se presenta como «un término, un significado» |
| Mapa de contextos | Context map | Solo cuatro relaciones |
| Capa anticorrupción | Anticorruption layer | Se reutiliza en el hilo de IA de la S2 |
| Lenguaje publicado | Published language | Liga con el diccionario de metadatos del CNTD |
| Fuente de verdad | Source of truth | Se define por dato y por etapa |
| Corte | Cutover | «Arranque único» se usa para el corte de todo a la vez |
| Regla de aptitud | Fitness function | En la literatura en español aparece como «función de aptitud» |
| Erosión de la arquitectura | Architecture erosion | Diferencia entre lo decidido y lo construido |
| Conjunto de referencia | Reference set | Único término de apoyo del hilo de IA: casos ya revisados por personas, con respuesta conocida |

### N.2 Puntos nuevos por confirmar con el CPIC

Estos puntos se agregan a la lista de la sección 10 de la propuesta; los cinco primeros condicionan la apertura.

- [ ] Admisión por experiencia equivalente: si se acepta y cómo se verifica. Propuesta: prueba de ingreso de 20 minutos sobre el expediente base.
- [ ] Conteo de las 25 personas aprobadas: si suma dos cohortes y quién lo certifica.
- [ ] Regla de apertura: si rige la misma del nivel 1 (lista en el día −21 y 20 matrículas pagadas en el día −7).
- [ ] Pregunta de intención de matrícula del nivel 2 en la encuesta final de Arquitectura 1.
- [ ] Certificado global de 40 horas: nombre del programa, requisitos y plazo máximo entre los dos niveles.
- [ ] Asistencia mínima para el certificado global: 80 % del CPIC o 90 % que pide el Servicio Civil.
- [ ] Fechas de 2028 y día de la semana. Semana Santa de 2028 va del 10 al 16 de abril.
- [ ] Tarifa de 2028 y precio del programa de 40 horas en modalidad in house.
- [ ] Entrega del expediente base de la fase 1 a quien no llevó el nivel 1.
- [ ] Voz invitada de 10 minutos en la S6: quién la invita y si requiere aprobación.
- [ ] Mención de los módulos DDD e IMPROVE de iSAQB en la publicidad, solo como afinidad.
- [ ] Calendario separado de Gobernanza de IA N2, Derecho Informático y Microservicios III.
- [ ] Temario de Derecho Informático: no se revisó; el nivel de traslape queda sin verificar.
- [ ] Salas simultáneas con cambio de sala entre carriles, para la revisión cruzada de la S4.
- [ ] Pausa dentro de la sesión: si el CPIC la exige, sale del margen.

### N.3 Fuentes usadas

Cada dato real del anexo viene del informe (identificador F) o de una dirección verificada el 3 de diciembre de 2026. Las marcas son: [V] verificado en la fuente, [S] fuente secundaria, [E] estimación y [NV] no verificado.

| Dato usado | Fuente | Fecha de consulta | Marca |
| --- | --- | --- | --- |
| Formato, pesos, caso y reglas del nivel 1 | Propuesta «Línea de Arquitectura de Software», del 2 de diciembre de 2026 | 03-12-2026 | Documento del instructor |
| Catálogo y términos del CPIC | F1 y F2 | 02-12-2026 | [V] |
| Precios y temario de Microservicios II y de Microservicios III, sesión 6 | F3 y F4 | 02-12-2026 | [V] |
| Introducción a DevOps y cursos de IA del catálogo | F5 y F6 | 02-12-2026 | [V] |
| Servicio Civil: aprovechamiento con 30 horas o más, nota de 80 y 90 % de las horas; certificado global | F28 (artículos 16 y 23) | 02-12-2026 | [V] |
| CNTD 2026: capítulo 1 (criterios IV, V, VI y IX), capítulos 4, 5 y 6 | F35; texto completo leído | 03-12-2026 | [V] |
| CNTD de acatamiento obligatorio | F36 | 02-12-2026 | [V] |
| CONASSIF 5-24, versión 3: considerando XXII. Artículos 7 n), 18 c) y d), 20, 26, 27, 29, 42, 45, 46 y 48. Lineamientos, secciones IV y V | F37; texto completo leído | 03-12-2026 | [V] |
| R-DC-17-2020 y marco propio de gestión de TI | F38 | 02-12-2026 | [S] |
| Proyecto 25.826: cifrado y aviso de brechas en 72 horas | F40 | 02-12-2026 | [S]; es proyecto, no ley |
| Decreto 45763: fases, indicadores y pago por fase | F42 | 03-12-2026 | [S] |
| Reformas de 2026 a la Ley 9986 | F43 | 02-12-2026 | [S] |
| ATENA: cuatro salidas a producción | F45 | 02-12-2026 | [S] |
| ERP de la CCSS: arranque único y sistemas reactivados | F46 | 02-12-2026 | [S] |
| Ley 8454 | F49 | 02-12-2026 | [S]; extracto de una copia oficial |
| Fin de soporte de .NET 8 | F50 | 02-12-2026 | [V] |
| Módulos de la ruta de IA | F76 | 03-12-2026 | Documento del instructor |
| Ley 9986, artículo 33, texto de los dos párrafos | https://fundauna.org/preguntas-frecuentes/ (transcripción) y fragmentos de SINALEVI | 03-12-2026 | [S]; cotejar en SINALEVI |
| Ley 9986, artículo 104: plazo ordinario de cuatro años | Fragmentos de SINALEVI, de Hacienda y de https://faolex.fao.org/docs/pdf/cos240872.pdf | 03-12-2026 | [S]; cotejar en SINALEVI |
| Ley 9986, artículo 59: figura distinta, no usada | https://cimenta.io/documentacion/ley-general-contratacion-publica-9986 | 03-12-2026 | [S] |
| Política de Formatos Oficiales v4.0, del 9 de setiembre de 2025 | https://mifirmadigital.micitt.go.cr/docs/normativa/DCFD-Politica-de-Formato-Oficiales.-v4-firmado.pdf | 03-12-2026 | [V] |
| Módulos DDD e IMPROVE de iSAQB CPSA-Advanced | https://www.isaqb.org/certifications/cpsa-certifications/cpsa-advanced-level/ddd-domain-driven-design/ y https://www.isaqb.org/certifications/cpsa-certifications/cpsa-advanced-level/improve/ | 03-12-2026 | [V] páginas oficiales leídas; currículos no usados. El módulo DDD incluye diseño táctico, que este curso no cubre |
| Semana Santa de 2028 | Cálculo de calendario: Domingo de Resurrección el 16 de abril de 2028 | 03-12-2026 | Cálculo propio |
| Conceptos de dominio, migración y evolución | Conocimiento general del área; no se citó ningún texto | — | [NV]; falta elegir bibliografía |

Tres avisos sobre las fuentes:

1. El segundo párrafo del artículo 33 habla de «segmentos de obra pública». No se usa para justificar etapas de software.
2. El Decreto 45763 se conoce por una fuente secundaria. Antes de publicar conviene leer el texto en La Gaceta.
3. Los hechos de la CCSS y de Hacienda vienen de prensa que cita a la Contraloría. En clase se presentan como «según informes públicos».

### N.4 Revisión adversarial

Se buscaron las formas más probables de que el curso falle; la tabla dice cómo se mitigó cada una y qué riesgo queda.

| Qué podría fallar | Por qué | Mitigación incluida | Riesgo que queda |
| --- | --- | --- | --- |
| No se alcanza el mínimo de 20 matrículas | 25 personas aprobadas no son 25 matrículas. Con una continuidad de 60 % a 70 % [E] habría 15 a 18 | Admisión por experiencia equivalente, expediente base, dos cohortes y variante in house. Lista de interés desde la encuesta final del nivel 1 | Alto si el CPIC no acepta la experiencia equivalente |
| «Contratar por etapas» se lee como fragmentar | El artículo 33 prohíbe fragmentar para variar el procedimiento | Las etapas se trabajan dentro de una contratación planificada. El curso produce un insumo técnico, no el cartel | Medio. Conviene que una persona experta en contratación pública revise la S4 |
| Se confunde la entrega por etapas con otras figuras | El artículo 59 y la compra pública innovadora suenan parecido | Decisiones 9 y 10; aviso expreso en la S4 | Bajo |
| El dominio sin código se percibe como jerga | Son siete términos nuevos en dos sesiones | Cada concepto termina en una tabla o un mapa del caso. La clasificación lleva a una decisión de dinero | Medio en perfiles muy técnicos |
| La S2 no cabe | Tiene 165 minutos planificados y 15 de margen | Plantilla con los contextos ya nombrados; cuatro relaciones; su hilo de IA puede pasar a lectura | Medio |
| El margen no incluye una pausa | El nivel 1 tampoco la presupuesta | Queda como punto por confirmar. Con una pausa de 10 minutos, la S2 queda con 5 | Medio |
| El campus no tiene salas simultáneas | Dato aún sin confirmar | Práctica por parejas y revisión entre pares en foro; suma 30 minutos fuera de clase | Bajo. La carga máxima sube a 9,5 horas |
| La revisión cruzada de la S4 queda desbalanceada | Un carril puede tener muchas más personas que el otro | El instructor arma las salas. Si falta un carril, un equipo usa la hoja del otro carril | Bajo |
| Traslape con Gobernanza N2, Derecho Informático y Microservicios III | Comparten norma, proveedor o vocabulario | Productos distintos, panorama que remite y calendarios separados | Medio con Derecho Informático: su temario no se revisó [NV] |
| El hilo de IA envejece | Las condiciones de los proveedores cambian cada pocos meses | No hay marcas ni identificadores. Los plazos de 12 meses y de 90 días son datos del caso, no datos reales | Bajo. Revisar una semana antes de cada edición |
| La S3 lleva cuatro ideas en tres conceptos | «Criterios de paso» agrupa la conciliación y el punto de no retorno | La plantilla trae la conciliación a medio llenar. La reversa se practica en la misma tabla | Medio |
| El carril público queda sin práctica de IA | El componente de IA lo opera el carril privado | El carril público define qué evidencia exige a cada cooperativa: bitácora, muestra y aviso de cambio de versión | Bajo |
| Quien no llevó el nivel 1 llega sin el caso | Admisión equivalente o un año entre niveles | S0 con el expediente base y 15 minutos de arranque en la S1 | Bajo |
| Cambian las normas antes de 2028 | Proyecto 25.826, reformas a la Ley 9986 y nueva versión del CNTD | Los ganchos citan artículos por tema. Revisión una semana antes de cada edición | Medio |
| Un dato de fuente secundaria resulta inexacto | CCSS, ATENA, Decreto 45763 y artículos 33 y 104 | Marcados [S] en N.3. Cotejar en la fuente oficial antes de publicar | Medio hasta cotejar |
| El nombre del heredado se confundía con un sistema real | El informe menciona un sistema real de la CCSS con sigla parecida | Resuelto: el sistema se renombró «Semillero» en la propuesta | Cerrado |
| La voz invitada no llega | Depende de una persona externa | Sus 10 minutos pasan al margen o a la lectura de un informe público | Bajo |
| La prueba de cambio se vive como examen oral | Se hace frente a otras personas | Es escrita, en salas de 4 o 5 y sobre el expediente de otra persona | Bajo |
| La Tarea 2 se junta con el borrador | Las dos caen entre la S4 y la S6 | El ADR 004 es una pieza del expediente. El borrador solo reúne productos ya hechos | Medio. Vigilar la entrega en la primera edición |
| Las cifras de la muestra se leen como reales | Tienen formato de dato real | Todo está marcado como ficticio o simulado | Bajo |
| El material no está listo a tiempo | Hay que preparar el caso de 6 páginas, dos expedientes base y seis plantillas a medio llenar | Se reutilizan las plantillas del nivel 1. El expediente base sale del material del nivel 1 | Medio. Empezar al cerrar la primera cohorte del nivel 1 |

### N.5 Verificación aritmética y de reglas

Las sumas del presupuesto cuadran por fila, por columna y en el total; esta tabla desglosa cada sesión por actividad.

| Sesión | Arranque | Conceptos | Demostración y voz invitada | Práctica | Puesta en común o pares | Hilo de IA | Panorama | Cierre | Planificado |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| S1 | 15 | 40 | 10 | 50 | 10 | 15 | 10 | 10 | 160 |
| S2 | 5 | 40 | 15 | 55 | 15 | 15 | 10 | 10 | 165 |
| S3 | 5 | 40 | 10 | 55 | 15 | 15 | 10 | 10 | 160 |
| S4 | 5 | 35 | 10 | 60 | 15 | 15 | 10 | 10 | 160 |
| S5 | 5 | 40 | 15 | 50 | 15 | 15 | 10 | 10 | 160 |
| S6 | 5 | 30 | 20 | 25 | 45 | 0 | 10 | 15 | 150 |
| **Total** | **40** | **225** | **80** | **295** | **115** | **75** | **60** | **65** | **955** |

| Comprobación | Cálculo | Resultado |
| --- | --- | --- |
| Tiempo sincrónico | 6 × 180 | 1.080 |
| Planificado por sesión | 160 + 165 + 160 + 160 + 160 + 150 | 955 |
| Planificado por actividad | 165 + 305 + 295 + 115 + 75 | 955 |
| Margen | 20 + 15 + 20 + 20 + 20 + 30 | 125 |
| Planificado más margen | 955 + 125 | 1.080 |
| Arranque, panorama y cierre | 40 + 60 + 65 | 165 |
| Conceptos y demostración | 225 + 80 | 305 |
| Hilo de IA | 5 × 15 | 75 |
| Práctica y pares | 295 + 115 = 410; 410 ÷ 955 | 43 % |
| Conceptos | 3 + 3 + 3 + 3 + 3 + 2 | 17 |
| Pesos de la evaluación | 30 + 15 + 15 + 40 | 100 |
| Pesos de la rúbrica | 30 + 25 + 25 + 20 | 100 |
| Puntaje de la muestra | 27 + 19 + 23 + 17 | 86 |
| Fuera de clase, mínimo | 1,5 + 1,5 + 3,5 + 1,75 | 8,25 h |
| Fuera de clase, máximo | 1,5 + 1,5 + 4,25 + 1,75 | 9 h |
| Preparación | 30 + 5 × 15 = 105 minutos | 1,75 h |
| Horas asincrónicas | 30 + 90 = 120 minutos | 2 h |

Las reglas del nivel 1 se cumplen. Hay tres conceptos como máximo por sesión, ninguna herramienta nueva, un producto por sesión y 10 minutos de panorama. La carga fuera de clase queda entre 8,25 y 9 horas, dentro del rango de 8 a 9,5.

### N.6 Cumplimiento de las restricciones

El anexo usa solo fuentes públicas y tres documentos del propio instructor: la propuesta, el informe y la ruta de IA.

- No se abrió ni se usó el estudio excluido por la restricción ética, ni sus perfiles.
- Las personas, las organizaciones, las cifras y las fechas de los ejemplos son ficticias y están marcadas.
- No hay direcciones de correo ni identificadores de modelos de IA.
- El diseño anterior de Arquitectura 2 (secciones A.5 y B.10 del informe) no se siguió.
