# Ideas de curso del Vivero CPIC: descripción y temario

Corte: 2026-12-03 · 31 ideas, ordenadas por pertinencia. Vivero en línea: https://claude.ai/artifact/4sY5ii9kcrMB8Kvsr3erGB

Los ejemplos marcados «ilustrativo» o «ficticio» no son casos documentados. La pertinencia es juicio de un solo evaluador (léase por franjas).

## V-006 · Cédula jurídica alfanumérica: cambiar un identificador sin romper producción (SQL Server y C#)

**89/100** · curso 20 h · etapa explorada

- **Qué es:** Taller en SQL Server y C# para que un sistema en producción acepte cédulas jurídicas con letras. Sobre un ERP ficticio que guarda la cédula como número en 43 tablas, el participante inventaría el impacto, cambia el tipo por fases, reescribe la validación, ajusta el código y las integraciones, y ensaya la salida a producción con reversa.
- **Problema que resuelve:** El consecutivo numérico de las cédulas jurídicas se agota y las nuevas llevarán letras (3-101-A00001). Muchos sistemas guardan la cédula como número, la validan con «solo dígitos» o la pasan por hojas de cálculo. Ejemplo ficticio: una distribuidora cuyo ERP no puede registrar al primer cliente nuevo con letra en la cédula, ni facturarle ni incluirlo en el archivo de pagos del banco.
- **Para quién:** Desarrolladores C# y administradores de bases de datos que mantienen ERP, sistemas de crédito, facturación o registros de clientes en empresas, cooperativas, bancos e instituciones; analistas de calidad que deben probar el cambio. Requiere T-SQL y C# intermedios.
- **Con qué sale el participante:** Un repositorio con cinco piezas: inventario de impacto priorizado, guiones T-SQL de migración por fases con reversa, biblioteca de validación con pruebas, pruebas de contrato de tres integraciones y plan de salida a producción con ensayo cronometrado.
- **Por qué vale la pena:** Es un cambio con fecha, que afecta a casi todo sistema que registre personas jurídicas, y Hacienda ya ajustó los anexos 4.4 vigentes desde el 2026-11-01. Además la técnica (expandir y contraer) sirve para cualquier cambio de identificador o de tipo de dato en una base viva, así que el curso no caduca con la coyuntura.
- **En qué se diferencia:** Ningún curso del catálogo trata el cambio de un identificador en producción. El más cercano es «SQL Server y Power BI», que enseña bases de datos y analítica, no migraciones de esquema sin tiempo fuera. Frente a V-002 y V-008, aquí no se cambia de plataforma sino un dato dentro del sistema actual.
- **Riesgos:** La ventana es corta: si el curso llega después de que las cédulas con letra circulen, la mayoría ya habrá resuelto a la carrera. La fecha oficial de entrada no estaba publicada en la última fuente consultada, y la regla exacta del formato (qué posiciones admiten letra) está por confirmar; un laboratorio construido sobre un formato equivocado perdería credibilidad.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas a los miembros del CPIC que mantienen sistemas con clientes o proveedores: cómo guardan la cédula jurídica, si ya hicieron el cambio y si tienen fecha para hacerlo. En paralelo, confirmar con el Registro Nacional la fecha y el formato.

**Temario**

1. **Dónde vive un identificador.** Se rastrean los supuestos numéricos escondidos en datos, código, integraciones y reportes usando las vistas de catálogo. Producto: inventario de impacto priorizado del sistema del caso.
2. **Cambiar el tipo sin detener el sistema.** Se aplica el patrón expandir y contraer con columna paralela sincronizada y relleno por lotes. Producto: guion de migración de la tabla maestra y dos dependientes, con reversa probada.
3. **Validación y forma canónica.** Se define el formato oficial, su normalización y las restricciones equivalentes en la base. Producto: biblioteca de validación con casos de borde y restricciones CHECK.
4. **El identificador en C#.** Se reemplaza el long o string por un tipo de valor propio con sus conversores para datos y JSON. Producto: módulo de clientes refactorizado con el tipo CedulaJuridica y sus pruebas.
5. **Integraciones que asumen números.** Se revisan el XML 4.4, los archivos planos de ancho fijo y los CSV que viajan con la cédula. Producto: pruebas de contrato para el XML, el archivo del banco ficticio y el CSV de gerencia.
6. **Salir a producción y demostrarlo.** Se planifica el despliegue por fases con bandera, monitoreo de rechazos y reversa, y se ensaya sobre una copia restaurada. Producto: plan de salida con ensayo cronometrado y expediente final.

*Parte asincrónica:* Correr las consultas de inventario de la sesión 1 sobre una base propia (o la de laboratorio ampliada) y traer el conteo de tablas, procedimientos e integraciones afectadas (2 h, antes de la sesión 2).

## V-007 · Conciliación fiscal con T-SQL: del XML 4.4 al formulario 150 sin hojas de cálculo

**88/100** · curso 20 h · etapa explorada

- **Qué es:** Taller de T-SQL para construir una base de datos de conciliación fiscal que reemplaza la hoja de cálculo mensual. El participante carga los XML 4.4 emitidos y recibidos, los cruza contra el ERP y los cobros por SINPE, clasifica cada diferencia por su causa y produce un borrador de casillas del formulario 150 con rastro hasta el comprobante.
- **Problema que resuelve:** TRIBU-CR compara cada XML 4.4 contra lo declarado en el formulario 150 y conserva las diferencias cuatro años; muchos sistemas contables no separan por tarifa y la conciliación se hace a mano. Ejemplo ficticio: una ferretería con tres sucursales y unos 9.000 comprobantes al mes que concilia el IVA en un libro de hojas de cálculo que solo una persona entiende, y recibe un requerimiento por notas de crédito huérfanas y aceptaciones fuera de plazo.
- **Para quién:** Analistas de sistemas, desarrolladores y administradores de bases de datos que dan soporte a contabilidad y finanzas en pymes, comercios, cooperativas y despachos contables; contadores con SQL intermedio. Requiere escribir consultas con JOIN y agrupaciones.
- **Con qué sale el participante:** Una base «Conciliacion» funcionando: carga repetible de XML, reglas de cruce, vistas de diferencias clasificadas por causa, borrador de casillas por tarifa y un procedimiento de cierre mensual con bitácora y expediente de evidencias.
- **Por qué vale la pena:** El motor de comparación ya opera, los códigos de referencia nuevos rigen desde el 2026-11-01 y el registro de números de SINPE Móvil rige desde el 2027-01-18: la conciliación dejó de ser opcional y es un problema que se repite todos los meses en casi toda empresa.
- **En qué se diferencia:** El más parecido es «SQL Server y Power BI», que enseña bases de datos y analítica en general; no trata XML 4.4 ni conciliación fiscal. «IA para datos» usa IA para consultar; aquí no hay IA y el objetivo es el cruce exacto y explicable.
- **Riesgos:** Las reglas fiscales del caso deben validarse con un contador público: un error tributario en el material sería grave. Los proveedores de software contable pueden incorporar la conciliación en sus productos y reducir la necesidad, y es probable que los colegios de contadores ya capaciten sobre TRIBU-CR desde la norma. El público mezcla técnicos y contadores con niveles de SQL muy distintos.
- **Cómo validarlo antes de proponerlo:** Consultar a cinco despachos contables y a cinco encargados de sistemas de pymes cómo concilian hoy el IVA contra los XML y cuántas horas les toma al mes; si la mayoría usa hojas de cálculo, la demanda está confirmada.

**Temario**

1. **Del XML 4.4 a tablas.** Se estudia la anatomía del comprobante y se carga con el tipo xml y XQuery, de forma que recargar no duplique. Producto: procedimiento que carga una carpeta de XML sin duplicar comprobantes.
2. **Estados, plazos y periodos.** Se modelan la aceptación, el rechazo y la cadena de factura y nota de crédito con funciones de ventana. Producto: vista de estado con alertas de comprobante sin aceptar, nota huérfana y corrección de otro periodo.
3. **Cruce contra el ERP.** Se define la llave de cruce y las tolerancias, y se clasifican las diferencias de existencia, monto y fecha. Producto: reporte de diferencias contra los auxiliares del ERP, clasificado por causa.
4. **Tarifas, CABYS y casillas.** Se mapea CABYS, tarifa y casilla con tablas que guardan historial, y se trata el crédito fiscal y la proporcionalidad. Producto: borrador de casillas por tarifa con rastro hasta cada línea.
5. **Cobros SINPE y servicios del exterior.** Se cargan estados de cuenta en CSV y se cruzan con los comprobantes por monto, fecha y referencia. Producto: conciliación de cobros SINPE y lista de facturas electrónicas de compra faltantes.
6. **Cierre mensual repetible.** Se orquesta el proceso completo con bitácora y trabajos programados, y se prueba con datos sintéticos. Producto: cierre de un mes completo con bitácora y expediente de evidencias.

*Parte asincrónica:* Cargar un segundo mes de XML sintéticos con errores sembrados y clasificar por causa las diferencias encontradas (2 h, entre las sesiones 3 y 4).

## V-008 · SQL Server 2016 sin soporte: subir de versión sin regresiones y con evidencia

**84/100** · curso 20 h · etapa explorada · viene de V-002

- **Qué es:** Taller para llevar una base de SQL Server 2016 o anterior a una versión con soporte sin que el rendimiento empeore. Sobre el caso de una municipalidad ficticia, el participante inventaría el entorno, captura una línea base con Query Store, ensaya la subida del nivel de compatibilidad, corrige regresiones, decide el destino de los reportes y ensaya el corte con reversa.
- **Problema que resuelve:** SQL Server 2016 quedó sin soporte y Windows Server 2016 lo pierde en enero de 2027, pero el temor a que «después de migrar todo se ponga lento» mantiene a muchos equipos en versiones vencidas. Ejemplo ficticio: una municipalidad con su sistema de cobro de tributos en SQL Server 2016, 60 reportes en SSRS, una sola persona a cargo de las bases y cuatro horas de ventana al mes.
- **Para quién:** Administradores de bases de datos, desarrolladores de base de datos y jefaturas técnicas de instituciones, municipalidades, cooperativas y pymes con SQL Server 2016 o anterior en producción. Requiere experiencia administrando una instancia y T-SQL intermedio.
- **Con qué sale el participante:** Un expediente de migración que una auditoría puede revisar: inventario y matriz de decisión, línea base de rendimiento, resultados del ensayo con regresiones corregidas, hallazgos del entorno, reportes migrados y plan de corte ensayado con informe de antes y después.
- **Por qué vale la pena:** El soporte extendido terminó el 2026-07-14 y las actualizaciones de seguridad extendidas solo llegan hasta 2029 y se pagan. Hay anuncios locales que todavía piden experiencia desde SQL Server 2008 y la Contraloría halló infraestructura en fin de vida útil en servicios críticos: la base instalada vencida existe y tiene que moverse.
- **En qué se diferencia:** El más parecido es «Arquitectura de Software 2: modernizar y evolucionar», que decide la migración con datos vivos sin código; aquí se ejecuta y se mide. «SQL Server y Power BI» podría tocar el tema de reportes de la sesión 5, pero no la subida de versión.
- **Riesgos:** La diferenciación es la más baja de su grupo (14/20): hay abundante documentación y cursos del fabricante sobre actualización de versiones, y lo único propio es el método con evidencia. Varias fuentes de respaldo solo se leyeron como fragmento de buscador. Comparte público con V-011 y V-012, así que no conviene ofrecerlas en el mismo bimestre.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas a los administradores de bases de datos del CPIC: qué versión tienen en producción, si tienen fecha de migración y qué los detiene. También revisar diez carteles de SICOP de 2026 que mencionen actualización de SQL Server.

**Temario**

1. **Qué vence y a dónde ir.** Se repasa el ciclo de vida y se inventarían instancias, bases y dependencias con vistas de administración dinámica. Producto: inventario del entorno del caso y matriz de decisión de versión y edición de destino.
2. **Línea base con Query Store.** Se configura Query Store, se captura una carga representativa y se fijan las métricas de comparación. Producto: línea base con las 20 consultas más costosas del sistema del caso.
3. **Nivel de compatibilidad y regresiones.** Se sube el nivel de compatibilidad, se detectan las regresiones de plan y se corrigen sin tocar la aplicación. Producto: ensayo documentado con regresiones detectadas y corregidas.
4. **Lo que se rompe alrededor.** Se revisan funciones retiradas, trabajos, servidores vinculados, inicios de sesión y cifrado de conexiones con Eventos Extendidos. Producto: lista de hallazgos con responsable y corrección propuesta.
5. **Reportes después de SSRS 2022.** Se decide qué reportes se migran tal cual, cuáles se rediseñan y cuáles se retiran según su uso real. Producto: cinco reportes del caso migrados y verificados contra el original.
6. **Corte, reversa y evidencia.** Se diseña el corte lado a lado con trasvase de registros, su ventana y su punto de no retorno. Producto: plan de corte ensayado y cronometrado, con informe de antes y después.

*Parte asincrónica:* Activar Query Store en una base propia de pruebas (o en la de laboratorio) durante una semana y traer sus diez consultas más costosas (2 h, entre las sesiones 2 y 3).

## V-009 · Datos personales dentro de SQL Server: cifrado, enmascaramiento, auditoría y expediente de brecha

**83/100** · curso 20 h · etapa explorada

- **Qué es:** Taller para configurar en SQL Server las medidas de seguridad que la ley de datos personales pide en papel. Sobre la base de una cooperativa ficticia, el participante clasifica columnas con datos personales, cifra en reposo y en tránsito, cifra columnas sensibles, enmascara y filtra por fila, audita accesos y arma el expediente técnico de una brecha simulada dentro de 72 horas.
- **Problema que resuelve:** La Ley 8968 ya obliga a adoptar medidas de seguridad (artículo 10), pero pocas bases tienen cifrado, enmascaramiento o bitácora de accesos configurados. Ejemplo ilustrativo (no es un caso documentado): una clínica privada cuya base guarda diagnósticos en texto plano, donde todo el personal de soporte consulta con el mismo usuario y, ante una filtración, no hay registro que permita saber quién vio qué.
- **Para quién:** Administradores de bases de datos, desarrolladores y oficiales de seguridad o cumplimiento con base técnica en cooperativas, financieras, clínicas, colegios profesionales, comercios e instituciones. Requiere administrar o desarrollar sobre SQL Server a nivel intermedio.
- **Con qué sale el participante:** Una base de laboratorio con columnas clasificadas, cifrado en reposo y en tránsito, columnas sensibles cifradas, enmascaramiento y filtro por fila, auditoría de accesos activa y el expediente técnico de una brecha simulada, reutilizable como plantilla.
- **Por qué vale la pena:** Los incidentes atendidos por el MICITT en instituciones pasaron de 15 a 35 en un año, y el proyecto de ley 25.826 (publicado el 2026-10-16) propone cifrado obligatorio, notificación en 72 horas y multas. Aun si el proyecto no avanza, la obligación del artículo 10 ya existe y PRODHAB emitió directrices nuevas en 2026.
- **En qué se diferencia:** El más parecido es «Derecho Informático Módulo II», que explica el marco jurídico de la seguridad de la información; este curso configura el motor. «Blindaje de aplicaciones web» protege la capa web en ASP.NET Core; aquí se protege la capa de datos. «Gobernanza de IA N1» toca la Ley 8968 solo desde la gobernanza de IA.
- **Riesgos:** La urgencia descansa en un proyecto que todavía no es ley y cuyo trámite está por verificar; si se archiva, el argumento de venta se debilita. Algunas funciones dependen de la edición y la versión de SQL Server, y organizaciones con ediciones viejas no podrán aplicar todo. El cifrado mal planificado puede dejar una base irrecuperable, así que el curso debe enseñar manejo de llaves con cuidado.
- **Cómo validarlo antes de proponerlo:** Preguntar a cinco oficiales de cumplimiento o seguridad de cooperativas y financieras si su base principal tiene cifrado y auditoría de accesos configurados, y revisar el estado del expediente 25.826 en la Asamblea Legislativa.

**Temario**

1. **Clasificar los datos personales.** Se identifican y etiquetan las columnas con datos personales y sensibles, y se revisa quién tiene acceso hoy. Producto: inventario de columnas clasificadas y matriz de accesos actuales.
2. **Cifrado en reposo y en tránsito.** Se cifran la base y sus respaldos y se fuerza el cifrado de las conexiones, con custodia de certificados. Producto: base cifrada y restaurada con éxito en otro servidor a partir de las llaves resguardadas.
3. **Cifrado de columnas sensibles.** Se cifran columnas de modo que ni el administrador vea el dato en claro y se mide el efecto en consultas y aplicación. Producto: columnas sensibles cifradas con la aplicación de ejemplo funcionando.
4. **Enmascarar y filtrar por fila.** Se limita lo que ve cada perfil: datos enmascarados para soporte y filas filtradas por sucursal. Producto: tres perfiles de acceso probados con consultas de verificación.
5. **Auditar accesos.** Se configura la auditoría de lecturas y cambios sobre datos sensibles y se aprende a consultarla. Producto: auditoría activa y consulta que responde quién vio qué y cuándo.
6. **Brecha simulada: expediente en 72 horas.** Se trabaja un incidente simulado: alcance, registros afectados, línea de tiempo y medidas. Producto: expediente técnico de la brecha y plantilla de notificación.

*Parte asincrónica:* Aplicar la clasificación de la sesión 1 a una base propia y traer el conteo de columnas con datos personales y sensibles sin protección (2 h, antes de la sesión 2).

## V-010 · De .NET Framework a .NET 10 por tajadas: WebForms, WCF y EF6 con el sistema en producción

**82/100** · curso 20 h · etapa explorada · viene de V-002

- **Qué es:** Taller de migración incremental de una aplicación .NET Framework hacia .NET 10 sin detener el sistema. El participante pone una aplicación ASP.NET Core delante de la aplicación vieja y mueve tajadas verticales (una pantalla WebForms, un servicio WCF, un módulo con EF6) hasta dejar un plan de retiro del sistema anterior.
- **Problema que resuelve:** Sistemas de muchos años en .NET Framework siguen en producción y reescribirlos de golpe es caro y arriesgado. Ejemplo: dos anuncios para un proyecto de cuatro años en Costa Rica piden a la vez .NET Framework y .NET 5 a 8, y uno añade WCF, Workflow Foundation y atención 7x24x365; la Contraloría halló aplicaciones heredadas de más de ocho años en servicios críticos.
- **Para quién:** Desarrolladores C# y líderes técnicos de instituciones, bancos, cooperativas y casas de software con aplicaciones WebForms, WCF o EF6 en producción. Requiere C# intermedio y experiencia manteniendo una aplicación .NET Framework.
- **Con qué sale el participante:** Una aplicación de laboratorio con ASP.NET Core al frente, una pantalla, un servicio y un módulo de datos ya migrados y conviviendo con el sistema viejo, más un plan de retiro por tajadas y una rutina para no volver a quedar sin soporte.
- **Por qué vale la pena:** .NET Framework 4.6.2 pierde soporte el 2027-01-12, y .NET 8 y 9 lo perdieron el 2026-11-10, así que quien migró a medias también debe moverse; el destino correcto hoy es .NET 10. Es la idea con mayor demanda registrada de su grupo (18/20), respaldada por anuncios de empleo locales.
- **En qué se diferencia:** El más parecido es «Aceleración del desarrollo con IA para equipos», que usa un asistente de código sobre un sistema heredado en C# y T-SQL; allí el tema es trabajar con el asistente, aquí la mecánica concreta de WebForms, WCF y EF6. «Microservicios III» aplica el estrangulador hacia microservicios; aquí el destino es un monolito moderno. «Arquitectura 2» decide sin código.
- **Riesgos:** La viabilidad es la más baja de sus notas (15/20): hay que construir una aplicación heredada de laboratorio creíble y no está comprobado que una tajada completa quepa en tres sesiones. El reemplazo de WebForms (Razor Pages o Blazor) está sin decidir. Que la ruta incremental sea poco conocida es una suposición, y el fabricante publica guías gratuitas sobre lo mismo.
- **Cómo validarlo antes de proponerlo:** Revisar veinte anuncios de empleo .NET en Costa Rica y contar cuántos piden .NET Framework, WebForms o WCF; y preguntar a cinco líderes técnicos con sistemas heredados si conocen la ruta de migración incremental y si la han intentado.

**Temario**

1. **Evaluar la aplicación y fijar el destino.** Se inventarían proyectos, dependencias y tecnologías sin equivalente, y se ordena por dónde empezar. Producto: informe de evaluación de la aplicación del caso con el orden de las tajadas.
2. **ASP.NET Core delante del sistema viejo.** Se instala una aplicación nueva que recibe todo el tráfico y reenvía a la vieja lo que aún no se ha migrado. Producto: aplicación al frente en funcionamiento, con el sistema viejo atendiendo todo detrás.
3. **Primera tajada: una pantalla WebForms.** Se migra una pantalla completa, con sesión y autenticación compartidas entre ambas aplicaciones. Producto: pantalla atendida por la aplicación nueva, verificada contra la original.
4. **Servicios WCF.** Se decide, servicio por servicio, si se conserva el contrato sobre .NET actual o se reemplaza, y se migra uno. Producto: un servicio WCF migrado con sus clientes funcionando sin cambios.
5. **De EF6 a EF Core.** Se migra el modelo y el acceso a datos de un módulo y se comparan las consultas generadas. Producto: módulo sobre EF Core con pruebas que confirman los mismos resultados.
6. **Retirar lo viejo y no volver.** Se planifica el retiro por tajadas y la rutina de actualización para seguir dentro del soporte. Producto: plan de retiro con fechas y calendario de actualizaciones de la plataforma.

*Parte asincrónica:* Correr la evaluación de la sesión 1 sobre una aplicación propia y traer la lista de tecnologías sin equivalente directo (2 h, antes de la sesión 2).

## V-011 · Recuperación comprobada: respaldos, restauraciones y simulacros en SQL Server con RPO y RTO medidos

**81/100** · curso 20 h · etapa explorada

- **Qué es:** Taller donde cada participante restaura de verdad bases de SQL Server. Define la estrategia de respaldos a partir del RPO y el RTO, restaura a un punto en el tiempo, automatiza la verificación de respaldos, guarda copias inmutables fuera del servidor y cierra con un simulacro cronometrado y su informe.
- **Problema que resuelve:** Tener respaldos no equivale a poder restaurar a tiempo, y eso solo se sabe ensayando. Ejemplo: la Contraloría halló en una empresa pública planes de continuidad sin revisión formal desde 2019 y sin ejercicios de recuperación de sistemas críticos. El informe no habla de respaldos de bases de datos; el vínculo con ellos es una inferencia, pero la lección aplica.
- **Para quién:** Administradores de bases de datos, personal de infraestructura y auditores de TI de instituciones, municipalidades, cooperativas y pymes. Requiere administración básica de SQL Server; los auditores pueden seguirlo con apoyo en los laboratorios.
- **Con qué sale el participante:** Una estrategia de respaldos justificada con RPO y RTO, un trabajo que verifica respaldos restaurándolos, copias inmutables configuradas, y el informe de un simulacro con los tiempos reales medidos, listo para la jefatura y la auditoría.
- **Por qué vale la pena:** Los incidentes de ciberseguridad atendidos en instituciones pasaron de 15 en 2025 a 35 en 2026, y ante un secuestro de datos lo único que vale es una restauración que ya se probó. La viabilidad es alta (18/20): el laboratorio es barato y cada sesión deja algo aplicable al día siguiente.
- **En qué se diferencia:** El más parecido es «Gestión de Riesgos de TI», que trata la continuidad como riesgo y como plan; aquí se restaura y se mide. «Microservicios IV» trabaja resiliencia y observabilidad de servicios, no de bases de datos.
- **Riesgos:** Muchos administradores creen que ya lo saben y no se matricularán en algo que suena básico; el título debe vender la medición y el simulacro, no los respaldos. El hallazgo de auditoría que lo sustenta es de un solo caso y no menciona respaldos de bases. Los proveedores de nube y de respaldo ofrecen esta capacitación gratis con sus productos.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas a los administradores de bases de datos e infraestructura del CPIC: cuándo fue la última restauración completa de prueba, cuánto tardó y si el RTO está escrito. Buscar además otros dos informes de auditoría con el mismo hallazgo.

**Temario**

1. **RPO, RTO y estrategia de respaldos.** Se traducen las expectativas del negocio a objetivos medibles y a una combinación de tipos de respaldo. Producto: estrategia de respaldos del caso con su RPO y RTO justificados.
2. **Restaurar a un punto en el tiempo.** Se restaura una base al minuto anterior a un borrado accidental usando la cadena de respaldos. Producto: restauración exitosa con el tiempo real medido contra el RTO.
3. **Verificar los respaldos automáticamente.** Se programa un trabajo que restaura cada respaldo en otro servidor y revisa su integridad. Producto: trabajo de verificación con alerta cuando un respaldo no restaura.
4. **Copias inmutables fuera del servidor.** Se envían respaldos cifrados a un almacenamiento que no permite borrarlos ni alterarlos. Producto: copia externa inmutable restaurada desde cero en un servidor limpio.
5. **Daños parciales y cadenas rotas.** Se practican escenarios difíciles: corrupción de páginas, respaldo faltante en la cadena y pérdida del servidor. Producto: guía de respuesta por escenario con los pasos probados.
6. **Simulacro cronometrado e informe.** Se recupera una base dañada a propósito, con el reloj corriendo y sin ayuda del instructor. Producto: informe del simulacro con tiempos, brechas contra el RTO y acciones.

*Parte asincrónica:* Restaurar en un servidor de pruebas el último respaldo completo de una base propia, cronometrarlo y traer el resultado (2 h, entre las sesiones 2 y 3).

## V-012 · Bases que solo crecen: archivar, purgar y particionar sin tiempo fuera (y por qué el shrink casi nunca es la respuesta)

**80/100** · curso 20 h · etapa semilla

- **Qué es:** Taller para bases de SQL Server que solo crecen. El participante mide qué ocupa el espacio, define la retención, purga por lotes sin bloquear la operación, particiona con ventana deslizante y archiva los datos viejos en un formato comprimido y consultable; también aprende por qué la reducción de archivos (shrink) no sirve como mantenimiento.
- **Problema que resuelve:** Hay bases con diez o más años de transacciones donde nadie se atreve a borrar: los respaldos no caben en la ventana, las consultas se degradan y la salida habitual es reducir archivos, que fragmenta los índices y no resuelve la causa. Ejemplo ilustrativo (no es un caso documentado): una cooperativa con quince años de movimientos en una sola tabla, cuyo respaldo nocturno ya termina después de abrir las sucursales. No hay evidencia pública local del tamaño del problema.
- **Para quién:** Administradores de bases de datos y desarrolladores de sistemas transaccionales con muchos años de historia en banca, cooperativas, seguros, comercio e instituciones. Requiere T-SQL intermedio y nociones de índices.
- **Con qué sale el participante:** Sobre una base de laboratorio: informe de qué ocupa el espacio, política de retención por tabla, procedimiento de purga por lotes, una tabla particionada con ventana deslizante y un archivo histórico comprimido que sigue siendo consultable, con el antes y el después medidos.
- **Por qué vale la pena:** Es el curso de mayor ajuste con el instructor (20/20) y viabilidad (19/20), y complementa la salida de SQL Server 2016: quien migra quiere llegar con menos datos. La Ley 8968 limita además la conservación de datos personales, lo que convierte la purga en obligación y no solo en higiene.
- **En qué se diferencia:** Ningún curso del catálogo lo cubre. El más cercano es «SQL Server y Power BI», que enseña a crear y consultar bases, no a mantenerlas pequeñas. Frente a V-009, que usa la Ley 8968 para proteger datos, aquí se usa para decidir cuánto tiempo conservarlos.
- **Riesgos:** No hay fecha externa ni evidencia local de demanda: la urgencia es la más baja de su grupo (12/20) y sigue en etapa de semilla. Es un problema que duele pero rara vez tiene presupuesto ni dueño. Además, borrar datos exige decisiones legales y de negocio que el personal técnico no puede tomar solo, y el curso puede frustrar a quien no tenga ese respaldo.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas a los administradores de bases de datos del CPIC: tamaño de su base principal, si tienen política de retención escrita y si usan shrink de forma periódica. Buscar además carteles o informes que mencionen depuración o archivado de bases.

**Temario**

1. **Medir qué ocupa el espacio.** Se mide el tamaño por tabla, índice y antigüedad de los datos, y se proyecta el crecimiento. Producto: informe de las diez tablas que más ocupan, con su curva de crecimiento.
2. **Definir la retención.** Se decide cuánto tiempo conservar cada tipo de dato según la operación, la norma y la Ley 8968. Producto: política de retención por tabla, con responsable de la decisión.
3. **Purgar por lotes.** Se borra en lotes pequeños controlando bloqueos y el registro de transacciones. Producto: procedimiento de purga reanudable, probado con la aplicación en uso.
4. **Particionar con ventana deslizante.** Se particiona una tabla grande por fecha y se retira un periodo completo en segundos. Producto: tabla particionada con el guion mensual de entrada y salida de particiones.
5. **Archivar comprimido y consultable.** Se mueven los datos históricos a un almacenamiento comprimido que los reportes aún pueden leer. Producto: archivo histórico con la medición de espacio ahorrado y una vista que une lo actual y lo archivado.
6. **El shrink y el plan de mantenimiento.** Se demuestra el efecto de la reducción de archivos sobre los índices y cuándo sí se justifica. Producto: plan de mantenimiento anual con purga, archivado y medición de antes y después.

*Parte asincrónica:* Correr el informe de espacio de la sesión 1 sobre una base propia y traer las tres tablas candidatas a purga o archivado (2 h, antes de la sesión 2).

## V-013 · Migración de datos que cuadra: del sistema viejo al nuevo con conciliación y evidencia

**79/100** · curso 20 h · etapa explorada

- **Qué es:** Taller de T-SQL sobre la parte que más falla al reemplazar un sistema: trasladar los datos de modo que cuadren. Entre un origen y un destino ficticios con planes de cuentas distintos, el participante perfila el origen, mapea catálogos y cuentas, carga con cuarentena, concilia saldos con totales de control, ensaya el corte y arma un expediente que auditoría pueda firmar.
- **Problema que resuelve:** Comprobar que los datos pasaron no prueba que cuadren. Ejemplo: un año después de estrenar su ERP, la CCSS seguía sin estados financieros y su auditoría alertó de ₡4,2 billones en inversiones sin conciliar, con inconsistencias al relacionar las cuentas del sistema anterior con las del nuevo; una cooperativa pidió seis prórrogas a su supervisor tras cambiar el core.
- **Para quién:** Desarrolladores, administradores de bases de datos y analistas que participan en el reemplazo de un core, un ERP o un sistema institucional; auditores internos de TI. Requiere T-SQL intermedio; nociones contables básicas ayudan.
- **Con qué sale el participante:** Un juego de migración completo sobre el caso: perfil del origen, tablas de mapeo, carga con cuarentena, reportes de conciliación con totales de control, cronograma de corte ensayado y expediente de evidencias.
- **Por qué vale la pena:** Los casos locales son recientes, públicos y costosos, y los reemplazos de sistemas van a aumentar por el fin de soporte de las plataformas viejas. La conciliación es lo que el proveedor del sistema nuevo suele dejar en manos del cliente.
- **En qué se diferencia:** El más parecido es «Arquitectura de Software 2: modernizar y evolucionar», que decide la estrategia de migración con datos vivos sin código; este curso sería su complemento práctico. Frente a V-007, que usa las mismas técnicas de cruce cada mes, aquí se aplican a una migración que ocurre una sola vez.
- **Riesgos:** Una migración ocurre pocas veces en la vida de una organización, así que el público es angosto y esporádico; la demanda registrada es moderada (14/20) y quizá funcione mejor in house, justo antes de un proyecto. Los ejemplos locales son de un ERP comercial y de un core bancario, cuyas herramientas propias no se verán en el curso.
- **Cómo validarlo antes de proponerlo:** Consultar a cinco jefaturas de TI de cooperativas e instituciones si tienen un reemplazo de sistema planeado para los próximos dos años y quién se encargará de conciliar los datos; revisar en SICOP cuántas contrataciones de ERP o core hay en curso.

**Temario**

1. **Perfilar el origen.** Se mide la calidad real de los datos de origen: nulos, duplicados, huérfanos y valores fuera de catálogo. Producto: perfil del origen con los problemas priorizados por impacto.
2. **Mapear catálogos y cuentas.** Se construyen las tablas de equivalencia entre catálogos y planes de cuentas, incluidos los casos de uno a muchos. Producto: tablas de mapeo versionadas con la lista de casos sin equivalencia.
3. **Cargar con cuarentena.** Se carga el destino de forma repetible y se aparta, con su motivo, lo que no cumple las reglas. Producto: carga repetible con tabla de cuarentena y reporte de rechazos.
4. **Conciliar con totales de control.** Se comparan conteos, sumas y saldos entre origen y destino, por cuenta y por periodo. Producto: reporte de conciliación con cada diferencia explicada o pendiente.
5. **Ensayar el corte.** Se ejecuta la migración completa contra reloj, con congelamiento del origen y criterio de reversa. Producto: cronograma de corte con tiempos medidos y puntos de decisión.
6. **El expediente que auditoría firma.** Se reúne la evidencia: reglas, corridas, diferencias aceptadas y quién las aprobó. Producto: expediente de migración y presentación ante un auditor simulado.

*Parte asincrónica:* Perfilar una tabla maestra de un sistema propio (clientes, cuentas o artículos) con las consultas de la sesión 1 y traer los hallazgos (2 h, antes de la sesión 2).

## V-019 · El informe de TI que la junta directiva sí lee

**79/100** · taller 8 h · etapa explorada

- **Qué es:** Un taller práctico y sin programación para construir el informe periódico de TI que una junta directiva, un concejo o un jerarca puede leer en cinco minutos y sobre el que puede decidir.
- **Problema que resuelve:** Los informes de TI suelen ser listas de actividades o tableros técnicos que el órgano de dirección no entiende; como resultado, TI no recibe decisiones ni presupuesto y la junta no sabe qué riesgo está aceptando.
- **Para quién:** Para quien debe rendir cuentas de TI ante un órgano de dirección o ante la auditoría interna: jefaturas de TI, oficiales de seguridad y auditores que quieren pedir ese informe con criterio.
- **Con qué sale el participante:** Cada participante sale con su informe de una página (8 a 10 indicadores con fuente, fórmula, dueño y umbral), la ficha técnica de cada indicador y un guion de presentación de cinco minutos con tres decisiones solicitadas.
- **Por qué vale la pena:** Es barato de producir y se usa el lunes siguiente. Ataca brechas que la Contraloría ya midió y ofrece a la comisión un producto visible y reutilizable (la plantilla).
- **En qué se diferencia:** No enseña una herramienta de visualización ni un marco completo: enseña a elegir pocos indicadores, a escribir el criterio del semáforo y a redactar la decisión que se pide. Usa el caso ficticio de Coopecerros R.L. (cooperativa de ahorro y crédito ficticia) para quien no pueda traer datos reales.
- **Riesgos:** El argumento más fuerte en contra: quien no tiene datos confiables (el 56,1 % no evalúa sus servicios) no puede llenar el informe en 8 horas y saldría con una plantilla vacía; además, que la junta lo lea depende de la cultura del órgano, no del formato.
- **Cómo validarlo antes de proponerlo:** Publicar la plantilla de una página en un boletín del CPIC con un formulario de tres preguntas y contar cuántas jefaturas la descargan y piden el taller; meta mínima: 25 interesados en dos semanas.

**Temario**

1. **Qué decide una junta sobre TI.** Las tres preguntas del órgano de dirección (¿funciona?, ¿está protegido?, ¿rinde lo invertido?) y el ciclo evaluar, dirigir y monitorear de ISO/IEC 38500. Producto: lista de las decisiones de TI que su órgano tomó o debió tomar en los últimos doce meses.
2. **Ocho indicadores con dato y dueño.** Cómo elegir pocos indicadores con fuente, fórmula, frecuencia y responsable, y cuáles descartar. Producto: ficha técnica de sus indicadores.
3. **Semáforos con criterio escrito y tendencia.** Umbrales definidos antes de ver el dato, tendencia de cuatro periodos y cómo evitar el verde por defecto; herramienta nueva: la plantilla en hoja de cálculo. Producto: el tablero de una página.
4. **La página final y la petición.** Redacción de las tres decisiones que se le piden al órgano y ensayo de la presentación de cinco minutos con retroalimentación del grupo. Producto: informe final listo para presentar.

*Parte asincrónica:* 2 horas entre las dos sesiones: reunir los datos reales (o los del caso ficticio Coopecerros R.L.) y completar la ficha de indicadores; después, revisión cruzada del informe de otra persona con una lista de cotejo. Trabajo adicional estimado fuera de clase: de 2 a 3 horas. Cada sesión reserva 10 minutos de panorama sin evaluación (qué trae COBIT 7 para juntas; qué miden los índices de la Contraloría). Nota mínima de 80 sobre el informe entregado.

## V-014 · Del PDF al asiento: canal de extracción de documentos con IA, validación y revisión humana en C#

**78/100** · curso 20 h · etapa explorada

- **Qué es:** Taller en C# para construir un canal que convierte documentos que no llegan como XML en datos confiables. El participante hace que un modelo de lenguaje extraiga los campos de facturas del exterior en PDF y de comprobantes de transferencia, los valida con reglas, manda a revisión humana lo dudoso y registra todo en SQL Server, midiendo exactitud y costo.
- **Problema que resuelve:** Las facturas de proveedores del exterior llegan en PDF y obligan a emitir una factura electrónica de compra que suele olvidarse; los cobros por transferencia se respaldan con capturas de pantalla. Ejemplo ficticio: un centro de servicios compartidos que digita a mano unas 600 facturas del exterior al mes; y en julio de 2026 se desarticuló un fraude con comprobantes de SINPE falsos que varios proveedores aceptaron sin verificar.
- **Para quién:** Desarrolladores C# y analistas de automatización de cuentas por pagar, tesorería y contabilidad en pymes, centros de servicios compartidos y despachos. Requiere C# intermedio y SQL básico; no requiere experiencia previa con IA.
- **Con qué sale el participante:** Un servicio en segundo plano funcionando, con extractor, validador, cola de revisión humana y tablas con historial en SQL Server, más un informe de exactitud y costo por documento sobre un conjunto etiquetado.
- **Por qué vale la pena:** Según la encuesta de la Cámara de Industrias de 2026, 32,8 % de las manufactureras que usan IA la aplican a gestión contable o financiera y 62,5 % de las que no la usan lo atribuyen a falta de conocimiento interno. Es un uso de IA con retorno fácil de medir y con control humano explícito.
- **En qué se diferencia:** El más parecido es «APIs de IA N1», que enseña salidas con esquema, function calling y RAG como técnicas; este curso las aplica a un solo producto completo, con validación, medición y operación, y puede servirle de taller de aplicación. «Curso 1: IA generativa aplicada al trabajo en TI» toca salidas con esquema sin construir un canal.
- **Riesgos:** La diferenciación es moderada (14/20): existen productos comerciales de extracción de documentos que resuelven esto sin programar, y el traslape con «APIs de IA N1» es real. Todavía no hay cifras de exactitud propias; prometer resultados sin el piloto sería irresponsable. Enviar documentos financieros a un servicio externo plantea objeciones de confidencialidad que algunas organizaciones no aceptarán.
- **Cómo validarlo antes de proponerlo:** Preparar 60 documentos sintéticos etiquetados y medir la exactitud en un piloto interno; en paralelo, preguntar a cinco encargados de cuentas por pagar o de servicios compartidos cuántos documentos digitan al mes y si ya usan una herramienta de extracción.

**Temario**

1. **El documento como dato.** Se define el esquema de salida como contrato y se extraen los primeros campos con un modelo de lenguaje desde C#. Producto: primer extractor de facturas y 20 documentos etiquetados a mano.
2. **Validar antes de creer.** Se escriben reglas de formato, de aritmética y de coherencia, y se asigna confianza por campo. Producto: validador con reporte por campo y motivo de rechazo.
3. **Medir exactitud y costo.** Se construye un arnés que mide exactitud por campo y por documento, y el costo de cada uno. Producto: tabla de exactitud y costo sobre el conjunto etiquetado, con umbrales de aceptación automática.
4. **Revisión humana y trazabilidad.** Se decide cuándo interviene una persona y se guardan sus correcciones como datos de mejora. Producto: cola de revisión con historial de cambios por documento.
5. **Documentos difíciles y datos sensibles.** Se tratan capturas y fotografías, duplicados y documentos alterados, y se decide qué no se envía a un servicio externo. Producto: extractor de comprobantes de transferencia con detección de duplicados y cruce contra el estado de cuenta.
6. **Ponerlo a trabajar.** Se monta el proceso por lotes con reintentos, monitoreo de exactitud y responsables de operación. Producto: canal completo en funcionamiento, informe final y demostración.

*Parte asincrónica:* Etiquetar a mano 20 documentos adicionales del conjunto de laboratorio para ampliar el conjunto de referencia que se usa en la sesión 3 (2 h, entre las sesiones 1 y 3).

## V-027 · Evaluar cuando la IA ya resuelve la tarea: rediseño para docentes de computación

**78/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas en el que el docente de informática rediseña la evaluación de un curso propio para que vuelva a medir aprendizaje aunque el estudiante tenga un asistente de IA.
- **Problema que resuelve:** Las tareas y proyectos tradicionales de programación se resuelven en minutos con IA; prohibirla no funciona y permitirla sin rediseño vacía la nota de significado.
- **Para quién:** Para quien da clases de computación y decide, al menos en parte, cómo evalúa: profesores de universidades privadas y públicas, colegios técnicos e institutos.
- **Con qué sale el participante:** Un mapa de vulnerabilidad de sus evaluaciones actuales, dos tareas rediseñadas, un protocolo de defensa oral con rúbrica, la sección de reglas de uso de IA para el programa del curso y un plan de evaluación completo probado con una tarea real.
- **Por qué vale la pena:** El instructor es profesor universitario y vive el problema; el producto se usa el siguiente ciclo lectivo. Atiende a un segmento de colegiados, los docentes, que casi no aparece en la oferta actual.
- **En qué se diferencia:** Es disciplinar: trabaja con código, depuración, diseño de bases de datos y proyectos de software, no con consejos generales. Caso ficticio: el curso Programación II de la Universidad Técnica del Pacífico Central (universidad ficticia), con 35 estudiantes por grupo.
- **Riesgos:** El argumento más fuerte en contra: el personal de universidades públicas ya recibe formación gratuita y el de universidades privadas suele estar contratado por horas, con poco margen para cambiar el programa y poca disposición a pagar. La defensa oral, además, no escala bien en grupos grandes.
- **Cómo validarlo antes de proponerlo:** Publicar en el boletín del CPIC un reto: «Envíe el enunciado de una tarea y le devolvemos qué resuelve la IA»; si responden al menos 20 docentes, se abre el primer grupo con esos mismos enunciados como material.

**Temario**

1. **Qué resuelve hoy la IA en su curso.** Cada docente prueba sus propias evaluaciones con un asistente de IA y clasifica el resultado; herramienta nueva: el asistente disponible para el docente. Producto: mapa de vulnerabilidad de sus evaluaciones.
2. **Qué quiere evaluar de verdad.** Resultados de aprendizaje, evidencia observable y diferencia entre proceso y producto. Producto: tabla de resultado y evidencia de su curso.
3. **Tareas que exigen razonamiento visible.** Lectura y modificación de código ajeno, depuración en vivo y bitácora de decisiones. Producto: dos tareas rediseñadas.
4. **Defensa oral y preguntas de comprensión.** Protocolo de siete minutos, banco de preguntas y equidad entre estudiantes. Producto: protocolo y rúbrica de defensa.
5. **Reglas de uso de IA en el programa.** Niveles de uso permitido por actividad, declaración de uso y cuidado de los datos de estudiantes. Producto: sección del programa del curso.
6. **IA para retroalimentar sin delegar la nota.** Retroalimentación asistida con verificación del docente y límites claros. Producto: plan de evaluación completo y resultado de la prueba con una tarea real.

*Parte asincrónica:* 2 horas: aplicar una de las tareas rediseñadas a un grupo pequeño o a colegas y registrar qué ocurrió. Trabajo fuera de clase: de 8 a 9 horas en entregas semanales. Cada sesión reserva 10 minutos de panorama sin evaluación (lineamientos universitarios, experiencias de otros países). Nota mínima de 80. El caso de la Universidad Técnica del Pacífico Central es ficticio y así se indica.

## V-026 · Del entusiasmo al caso medido: portafolio de usos de IA para su organización

**78/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas para pasar de «usamos IA» a «esto mejoró tanto, con este costo y este riesgo», trabajando sobre un proceso real del participante.
- **Problema que resuelve:** Las organizaciones compran licencias y lanzan pilotos sin línea base; meses después nadie puede decir si sirvieron, y las decisiones se toman por anécdota.
- **Para quién:** Para quien no programa pero debe decidir o recomendar dónde usar IA: jefaturas, analistas de procesos y responsables de transformación digital.
- **Con qué sale el participante:** La línea base de un proceso con 10 casos reales, un piloto funcionando sobre esos casos, la tabla de errores con la regla de revisión humana, la ficha de costo y riesgo, un informe de dos páginas con la decisión (escalar, ajustar o detener) y un portafolio priorizado de cinco casos de uso.
- **Por qué vale la pena:** Cumple el lema de los cursos de IA del CPIC: el participante arranca resolviendo un problema común con lo que ya tiene. Es replicable in house.
- **En qué se diferencia:** La herramienta es la que cada organización ya autoriza; lo que se enseña es el método de medición y de decisión. Caso ficticio: Distribuidora Agroindustrial Tres Volcanes S.A. (PYME ficticia de Cartago), que quiere acelerar la respuesta a reclamos de clientes.
- **Riesgos:** El argumento más fuerte en contra: medir un piloto con 10 casos da una falsa precisión, y el catálogo del CPIC ya tiene cerca de diez cursos de IA, de modo que este puede perderse entre ellos. Además, algunas organizaciones no autorizarán usar datos reales en clase.
- **Cómo validarlo antes de proponerlo:** Ofrecer una sesión abierta de 90 minutos, «Mida su proceso antes de ponerle IA», con la hoja de línea base; si al menos 20 personas la llenan con un proceso propio y la devuelven, hay grupo.

**Temario**

1. **Elegir el proceso, no la herramienta.** Criterios de volumen, repetición y riesgo para escoger candidatos, y por qué primero se ordena el proceso. Producto: lista de ocho candidatos con volumen y riesgo.
2. **Medir antes: la línea base.** Tiempo, errores y retrabajo; herramienta nueva: la hoja de medición. Producto: línea base de un proceso con 10 casos reales.
3. **Construir el piloto con lo disponible.** Instrucciones, ejemplos y datos permitidos, con el asistente de IA que su organización autoriza. Producto: piloto funcionando sobre los 10 casos.
4. **Verificar: muestra, errores y revisión humana.** Tipos de error, muestreo y dónde poner la revisión de una persona. Producto: tabla de errores y regla de revisión.
5. **Costos, riesgos y datos.** Costo por caso, datos personales y dependencia del proveedor. Producto: ficha de costo y riesgo del piloto.
6. **Decidir: escalar, ajustar o detener.** Comparación antes y después y priorización del resto de candidatos. Producto: informe de dos páginas y portafolio de cinco casos.

*Parte asincrónica:* 2 horas: tomar las mediciones de línea base en el puesto de trabajo con la hoja del curso y subirlas para revisión. Trabajo fuera de clase: de 8 a 9,5 horas, sobre todo midiendo y ejecutando el piloto. Cada sesión reserva 10 minutos de panorama sin evaluación (agentes, novedades de herramientas, casos del país). Nota mínima de 80. El caso Tres Volcanes es ficticio y así se indica.

## V-023 · Gobierno de datos mínimo viable: dueños, glosario y catálogo

**78/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas para poner en marcha un gobierno de datos pequeño y sostenible, centrado en acuerdos y documentos que la organización realmente usa.
- **Problema que resuelve:** El mismo dato tiene dos cifras según quién lo consulte, nadie sabe cuál es la fuente oficial y cada proyecto de integración o de IA redescubre el problema desde cero.
- **Para quién:** Para quien recibe la pregunta «¿cuál es el número correcto?» y no puede contestarla: responsables de datos, de inteligencia de negocios y de TI, y quienes deben compartir datos con otra institución.
- **Con qué sale el participante:** Matriz de dueños y custodios de cinco conjuntos de datos, glosario de 15 términos, catálogo de 10 conjuntos, ficha de un dato maestro con una regla de calidad medida, ficha de un intercambio de datos y una política de dos páginas con plan de 90 días.
- **Por qué vale la pena:** Es el punto donde el instructor es más fuerte y donde la evidencia externa (OCDE, interoperabilidad, IA) coincide. Sirve por igual al sector público y al privado.
- **En qué se diferencia:** No vende una plataforma ni un marco completo: fija un mínimo que cabe en hojas de cálculo y que una sola persona puede mantener. Caso ficticio: el Servicio Regional de Aguas del Valle Central, SERAVA (institución ficticia), que reporta tres cifras distintas de abonados.
- **Riesgos:** El argumento más fuerte en contra: el gobierno de datos fracasa por falta de patrocinio y no de conocimiento; un participante sin autoridad sale con documentos que nadie aprueba. También existe oferta universitaria y de proveedores sobre el tema.
- **Cómo validarlo antes de proponerlo:** Pedir en la inscripción de la próxima actividad de la comisión un ejemplo de «dato con dos cifras»; si llegan al menos 15 ejemplos reales, hay material y demanda para el primer grupo.

**Temario**

1. **Para qué gobernar los datos.** Síntomas, costo de no hacerlo y alcance mínimo. Producto: tres problemas de datos de su organización con una estimación de su costo.
2. **Dueños, custodios y decisiones.** Diferencia entre dueño y custodio, comité mínimo y quién decide qué. Producto: matriz de roles para cinco conjuntos de datos.
3. **Glosario y catálogo que alguien mantiene.** Término, definición, fuente oficial y responsable; herramienta nueva: la plantilla de catálogo en hoja de cálculo. Producto: glosario de 15 términos y catálogo de 10 conjuntos.
4. **Datos maestros y fuente única.** Identificadores, duplicados y regla de calidad medible. Producto: ficha de un dato maestro con su regla y una primera medición.
5. **Compartir datos: interoperar y abrir.** Acuerdo de intercambio, significado compartido y límites de la Ley 8968, en forma breve. Producto: ficha de un intercambio de datos con otra entidad.
6. **Política de datos de dos páginas.** Política, tres indicadores y plan de 90 días. Producto: política final y presentación de 7 minutos.

*Parte asincrónica:* 2 horas: levantar con una guía el inventario de conjuntos de datos de un área real y entrevistar a un posible dueño de datos. Trabajo fuera de clase: de 8 a 9 horas en entregas semanales. Cada sesión reserva 10 minutos de panorama sin evaluación (interoperabilidad del Estado, datos abiertos, datos para IA). Nota mínima de 80. El caso SERAVA es ficticio y así se indica.

## V-015 · Texto a SQL con controles: consultas en lenguaje natural sobre SQL Server que no filtran datos ni tumban el servidor

**77/100** · curso 20 h · etapa semilla

- **Qué es:** Taller en C# y T-SQL para construir un servicio que responde preguntas en lenguaje natural sobre una base de SQL Server sin poner en riesgo los datos ni el servidor. El participante prepara una capa de vistas, genera la consulta con un modelo de lenguaje, la valida antes de ejecutarla, la corre con un usuario de solo lectura y recursos limitados, registra todo y mide los aciertos.
- **Problema que resuelve:** Los reportes a pedido saturan a los equipos de datos y empujan a hojas de cálculo paralelas; al mismo tiempo, a esos equipos ya les piden «que la IA consulte la base». Ejemplo ilustrativo (no es un caso documentado): un analista que pega en producción una consulta escrita por un asistente, sin filtro de fechas, y bloquea el sistema en pleno cierre. Es un escenario razonable, pero no hay evidencia local directa de que ocurra ni de la demanda.
- **Para quién:** Administradores de bases de datos, desarrolladores y analistas de inteligencia de negocios de empresas e instituciones con SQL Server. Requiere T-SQL intermedio y C# básico.
- **Con qué sale el participante:** Un servicio funcionando que recibe una pregunta, genera y valida la consulta, la ejecuta con privilegios y recursos limitados y deja bitácora; más un conjunto de evaluación con respuestas conocidas y su tasa de aciertos.
- **Por qué vale la pena:** La petición de consultar la base con IA llegará de todos modos, y es mejor que el equipo de datos la atienda con controles a que cada usuario lo haga por su cuenta. La edición Standard de SQL Server 2025 ya incluye el regulador de recursos, lo que pone el control de consumo al alcance de organizaciones pequeñas.
- **En qué se diferencia:** El más parecido es «IA para datos», que enseña a usar IA para escribir SQL, generar datos sintéticos y trabajar en notebooks; este curso construye el servicio con sus controles. «APIs de IA N2» aporta mínimo privilegio y evaluaciones en general; aquí se aplican a un caso concreto.
- **Riesgos:** Es la idea con menor diferenciación registrada (12/20) y sigue en semilla: el traslape con «IA para datos» está sin medir y podría superar la mitad. Las herramientas de analítica comerciales ya incluyen preguntas en lenguaje natural, lo que puede volver innecesario construirlo. No hay evidencia local de demanda, y el problema descrito es una suposición.
- **Cómo validarlo antes de proponerlo:** Comparar el temario real de «IA para datos» sesión por sesión; si el traslape supera la mitad, convertirla en mejora de ese curso. Además, preguntar a cinco jefaturas de datos si ya recibieron la petición de consultar la base con IA y cómo la atendieron.

**Temario**

1. **Una capa semántica de vistas.** Se diseñan vistas con nombres claros y descripciones para exponer solo lo que se puede preguntar. Producto: esquema de vistas documentado sobre la base del caso.
2. **De la pregunta a la consulta.** Se genera T-SQL desde C# con un modelo de lenguaje, dándole el esquema de vistas y ejemplos. Producto: primer generador de consultas y 20 preguntas con su respuesta correcta conocida.
3. **Validar antes de ejecutar.** Se analiza la consulta generada y se rechaza lo que no sea una lectura sobre las vistas permitidas. Producto: validador que bloquea escrituras, objetos no autorizados y consultas sin límite.
4. **Mínimo privilegio y recursos limitados.** Se ejecuta con un usuario de solo lectura y con tope de tiempo, memoria y procesador. Producto: usuario y grupo de carga configurados, con una consulta abusiva detenida por el límite.
5. **Bitácora y evaluación.** Se registra cada pregunta, consulta y resultado, y se mide la tasa de aciertos contra el conjunto conocido. Producto: bitácora consultable e informe de aciertos por tipo de pregunta.
6. **Pruebas adversas y puesta en operación.** Se intenta sacar datos no permitidos o tumbar el servicio, y se corrige lo que falle. Producto: servicio completo con informe de pruebas adversas y plan de operación.

*Parte asincrónica:* Escribir diez preguntas reales de negocio de la propia organización con su consulta correcta, para ampliar el conjunto de evaluación (2 h, antes de la sesión 5).

## V-020 · Salir en vivo o esperar: gobernanza de proyectos de TI con casos públicos

**77/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas sobre cómo se decide, se documenta y se supervisa la puesta en producción de un sistema grande, trabajado sobre un caso público costarricense y sobre un proyecto del propio participante.
- **Problema que resuelve:** Las salidas en vivo se deciden por fecha política o contractual y no por criterios medibles; quienes ven el riesgo no tienen un instrumento para dejarlo por escrito, y quienes firman no saben qué están aceptando.
- **Para quién:** Para quien está cerca de una decisión de salida en vivo y no la controla del todo: líderes de proyecto, jefaturas de TI, arquitectos y auditores que deben opinar antes y no después.
- **Con qué sale el participante:** Un expediente de decisión completo para un proyecto propio: matriz de quién decide qué, lista de criterios de salida con evidencia y dueño, plan de ensayo y de reversa, memorando de advertencia técnica de una página y acta modelo de la reunión de decisión.
- **Por qué vale la pena:** Da instrumentos concretos a quien normalmente solo puede decir «yo avisé». Convierte un caso doloroso y público en aprendizaje profesional, que es justo el papel de un colegio.
- **En qué se diferencia:** No es un curso de gestión de proyectos ni de una metodología: se concentra en un solo momento, la decisión de salir, y en la gobernanza que la rodea. Trabaja con documentos oficiales y con el caso ficticio del Instituto Nacional de Fomento Lechero, INFOLE (institución ficticia), que migra su sistema financiero.
- **Riesgos:** El argumento más fuerte en contra: quienes ordenan las salidas en vivo son jerarcas que no se matriculan en cursos del CPIC, de modo que el curso forma a quienes no tienen el poder de decidir. Además, el caso tiene investigaciones abiertas y carga política: un error de tono lo convierte en un juicio a personas y expone al colegio.
- **Cómo validarlo antes de proponerlo:** Ofrecer un conversatorio gratuito de 90 minutos con la línea de tiempo del caso y, al final, preguntar por formulario quién tiene una salida en vivo en los próximos 12 meses; con 20 respuestas afirmativas se abre el primer grupo.

**Temario**

1. **Anatomía de un proyecto que salió mal.** Línea de tiempo del caso público y sus tres fallas de gobernanza: decisión sin validación, comité eliminado y control concentrado. Producto: línea de tiempo anotada con quién decidió qué.
2. **Quién decide: comité, patrocinador y roles.** Estructura de decisión, segregación de funciones y custodia de datos maestros. Producto: matriz de decisiones de su propio proyecto.
3. **Criterios de salida que se pueden medir.** Criterios de aceptación con evidencia, umbral y dueño, y qué no es negociable; herramienta nueva: la lista de criterios en hoja de cálculo. Producto: lista de criterios de salida de su proyecto.
4. **Ensayos, interfaces y operación paralela.** Qué debe probar un ensayo general, cómo se verifica una interfaz y cuándo conviene operar en paralelo. Producto: plan de ensayo y plan de reversa de una página cada uno.
5. **Advertir por escrito sin quemar puentes.** Cómo redactar una advertencia técnica verificable, a quién se dirige y cómo se escala, a la luz del Código de Ética del CPIC. Producto: memorando de advertencia técnica de una página.
6. **La reunión de decisión y el después.** Las tres salidas posibles (salir, salir con condiciones, posponer), el acta y la revisión a los 30 días. Producto: expediente de decisión completo y su presentación en 7 minutos.

*Parte asincrónica:* 2 horas: lectura guiada de los resúmenes públicos de los informes de la Defensoría y de los órganos de control, con un cuestionario de 12 preguntas y un foro breve. Trabajo fuera de clase: de 8 a 9 horas para completar el expediente de decisión por entregas semanales. Cada sesión reserva 10 minutos de panorama sin evaluación (otras salidas en vivo grandes, qué dicen los marcos de referencia). Nota mínima de 80; el expediente final pesa la mitad.

## V-016 · Radar regulatorio para TI: un agente que vigila las fuentes oficiales y cruza cada cambio con su inventario de sistemas

**76/100** · curso 20 h · etapa explorada

- **Qué es:** Taller para construir un agente programado que vigila fuentes oficiales costarricenses y avisa cuando un cambio normativo afecta sistemas. El participante hace que el agente lea las fuentes, decida si el cambio toca sistemas, lo cruce con el inventario de sistemas y datos de su organización y emita una alerta con cita textual, enlace y fecha de vigencia, que una persona confirma.
- **Problema que resuelve:** Los cambios regulatorios que obligan a modificar sistemas se publican en sitios distintos y los equipos de TI suelen enterarse tarde. Ejemplo: solo en 2026 hubo ocho cambios con efecto directo en sistemas, entre ellos la cédula jurídica alfanumérica, los anexos 4.4, el registro de SINPE Móvil y el proyecto de reforma a la Ley 8968. Que los equipos se enteren tarde es una inferencia, no una medición.
- **Para quién:** Jefaturas de TI, arquitectos, analistas de cumplimiento y líderes técnicos de empresas reguladas, cooperativas, instituciones y casas de software. Requiere programar a nivel intermedio y haber usado una API; los perfiles de cumplimiento pueden participar en pareja con un técnico.
- **Con qué sale el participante:** Un agente funcionando que lee un conjunto de fuentes oficiales con horario, clasifica los cambios, los cruza con un inventario de sistemas y envía alertas con cita y fecha; más una evaluación contra los cambios conocidos de 2026 que dice cuántos detecta y cuántas falsas alarmas da.
- **Por qué vale la pena:** Los cambios se concentran entre noviembre de 2026 y enero de 2027, y el aviso de la cédula jurídica llegará con apenas dos meses de antelación: enterarse a tiempo vale dinero. Es la idea de IA con mayor diferenciación registrada (18/20), porque usa fuentes y casos que solo existen en Costa Rica.
- **En qué se diferencia:** El más parecido es «APIs de IA N2», que enseña a construir agentes con mínimo privilegio, evaluaciones y trazas; este curso construye un producto concreto encima de esas técnicas. «Gobernanza de IA N1» comparte el inventario de sistemas, pero para gobernar IA, no para vigilar normas.
- **Riesgos:** Los boletines de firmas legales y contables ya resumen las normas gratis, y la demanda registrada es la más baja de sus notas (13/20). Las fuentes oficiales cambian de formato y algunas no se dejan leer de forma automática; el agente puede romperse semanas después del curso. Una alerta falsa o una omisión en materia regulatoria tiene costo, y el curso no puede prometer cobertura completa.
- **Cómo validarlo antes de proponerlo:** Probar durante dos semanas la lectura automática de las siete fuentes previstas y contar cuántas funcionan sin intervención; y preguntar a cinco jefaturas de TI de entidades reguladas cómo se enteraron de los anexos 4.4 y con cuánta antelación.

**Temario**

1. **Fuentes oficiales e inventario de sistemas.** Se eligen las fuentes que importan a cada organización y se arma el inventario de sistemas y datos contra el que se cruzará. Producto: lista de fuentes con su forma de acceso e inventario mínimo de sistemas.
2. **Leer y detectar lo nuevo.** Se programa la lectura periódica de las fuentes y la detección de publicaciones nuevas sin repetir. Producto: lector programado que guarda cada publicación nueva con su enlace y fecha.
3. **Decidir si toca sistemas.** Se clasifica cada publicación con un modelo de lenguaje y salida estructurada: tema, fecha de vigencia y si afecta sistemas. Producto: clasificador con sus criterios escritos y ejemplos.
4. **Cruzar con el inventario.** Se relaciona cada cambio con los sistemas y datos afectados y se le asigna dueño. Producto: cruce automático que lista los sistemas afectados por cada cambio.
5. **Alertas con cita y confirmación humana.** Se redacta la alerta con cita textual verificada contra la fuente, enlace y fecha, y se añade el paso de confirmación. Producto: alerta completa con verificación de cita y bandeja de confirmación.
6. **Evaluar con los cambios de 2026.** Se mide el agente contra los cambios conocidos del año: cuántos detecta y cuántas falsas alarmas genera. Producto: informe de evaluación y plan de operación con responsables.

*Parte asincrónica:* Completar el inventario de sistemas y datos de la propia organización en la plantilla del curso, para usarlo en el cruce de la sesión 4 (2 h, entre las sesiones 1 y 4).

## V-024 · Inventario criptográfico y criptoagilidad: prepararse para lo poscuántico

**76/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas, con laboratorio, sobre cómo saber qué criptografía usa una organización y cómo dejarla lista para cambiarla sin trauma.
- **Problema que resuelve:** Nadie sabe cuántos certificados, llaves y algoritmos tiene, quién los renueva ni qué datos seguirán siendo sensibles dentro de diez años; cuando cambie el estándar o venza un certificado, el servicio se cae.
- **Para quién:** Para quien administra certificados, canales cifrados, firma digital o respaldos, y para quien debe responderle a una junta o a un regulador qué se está haciendo frente al riesgo cuántico.
- **Con qué sale el participante:** Inventario criptográfico de 20 activos con dueño y vencimiento, lista de datos de larga vida, plan de automatización de certificados para tres servicios, bitácora de una prueba de laboratorio con algoritmos poscuánticos, y hoja de ruta de una página con cuestionario para proveedores.
- **Por qué vale la pena:** Une un tema nuevo para el CPIC, con comisión propia, con un problema operativo que ya está ocurriendo (certificados que vencen más rápido). Es difícil encontrar algo equivalente en el país.
- **En qué se diferencia:** Deja de lado la física y las predicciones de fecha: todo el curso es inventario, automatización y contratos. Caso ficticio: Financiera Río Celeste S.A. (entidad ficticia), con 140 certificados y una firma digital que debe valer hasta 2040.
- **Riesgos:** El argumento más fuerte en contra: para la mayoría de las organizaciones costarricenses la migración la harán sus proveedores (nube, navegadores, Banco Central), de modo que un inventario propio puede ser trabajo sin consecuencia práctica. Además, el instructor no es criptógrafo y el Banco Central aún no publica las especificaciones técnicas de su migración.
- **Cómo validarlo antes de proponerlo:** Usar la charla V-025 como embudo: al final, pedir a los asistentes que digan cuántos certificados administra su organización y si alguno venció sin aviso en 2026; con 15 respuestas afirmativas se abre el primer grupo coimpartido.

**Temario**

1. **Qué rompe un computador cuántico.** Qué algoritmos caen y cuáles resisten, el riesgo de «recolectar ahora y descifrar después» y los plazos de la guía del NIST. Producto: lista de datos de su organización que deben seguir protegidos más de diez años.
2. **Encontrar la criptografía que ya usa.** Dónde vive la criptografía: canales, firma, bases, respaldos y código; herramienta nueva: un escáner libre de certificados y protocolos. Producto: inventario inicial de 20 activos.
3. **Certificados de 200, 100 y 47 días.** El calendario de vigencias, la renovación automática y el monitoreo de vencimientos; herramienta nueva: un cliente de renovación automática. Producto: plan de automatización para tres servicios.
4. **Estándares nuevos y modo híbrido.** Los estándares FIPS 203, 204 y 205, el modo híbrido y su costo en tamaño y rendimiento; laboratorio con una versión reciente de OpenSSL. Producto: bitácora de la prueba y lista de compatibilidad.
5. **Firma digital y documentos de larga vida.** Qué implica la migración de la jerarquía nacional de certificados y cómo proteger documentos firmados que deben valer en 2040. Producto: lista de procesos que dependen de firma digital con su nivel de riesgo.
6. **Hoja de ruta y preguntas al proveedor.** Prioridades, presupuesto y cláusulas de criptoagilidad en contratos. Producto: hoja de ruta de una página y cuestionario para proveedores.

*Parte asincrónica:* 2 horas: ejecutar el escaneo de certificados sobre dominios propios o sobre el laboratorio del curso y cargar los resultados en el inventario. Trabajo fuera de clase: de 8 a 9,5 horas en entregas semanales. Cada sesión reserva 10 minutos de panorama sin evaluación (avance del hardware cuántico, novedades regulatorias). Nota mínima de 80. El caso Financiera Río Celeste S.A. es ficticio y así se indica. Se recomienda coimpartir con un integrante de la Comisión de Computación Cuántica.

## V-017 · IA dentro de SQL Server 2025: búsqueda semántica y clasificador CABYS en T-SQL

**75/100** · curso 20 h · etapa semilla

- **Qué es:** Taller de T-SQL para usar las funciones de IA de SQL Server 2025 sin salir de la base de datos. El participante genera embeddings, construye un buscador semántico sobre un catálogo de artículos y un clasificador que propone el código CABYS de cada artículo, con búsqueda híbrida, revisión humana de las propuestas y aciertos medidos.
- **Problema que resuelve:** El código CABYS de cada línea decide la tarifa del IVA y la casilla del formulario 150; clasificar miles de artículos a mano es lento y los errores generan diferencias ante Hacienda. Ejemplo ilustrativo (no es un caso documentado): un implementador de ERP que debe asignar CABYS a un catálogo de varios miles de artículos de ferretería con descripciones abreviadas. No hay una medición pública de cuántos catálogos están mal clasificados.
- **Para quién:** Administradores y desarrolladores de bases de datos que quieren usar IA sin montar otra plataforma; implementadores de ERP con catálogos de miles de artículos. Requiere T-SQL intermedio; no requiere experiencia previa con IA.
- **Con qué sale el participante:** Una base con el catálogo CABYS vectorizado, un procedimiento de búsqueda híbrida, un clasificador que propone códigos con su puntaje, una pantalla o tabla de revisión humana y un informe de aciertos sobre un conjunto etiquetado.
- **Por qué vale la pena:** SQL Server 2025 trae tipo vector, funciones de distancia y generación de embeddings desde T-SQL, y un anuncio de la bolsa de empleo del CPIC ya pide experiencia en esa versión. Permite a los equipos de datos, que son muchos en el país, entrar a la IA con la herramienta que ya dominan.
- **En qué se diferencia:** El más parecido es «APIs de IA N1», que enseña embeddings y RAG desde código de aplicación; aquí todo ocurre dentro del motor y en T-SQL. «SQL Server y Power BI» usa el mismo producto para otro fin.
- **Riesgos:** La demanda registrada es la más baja de todo el vivero (12/20): pocas organizaciones locales tienen ya SQL Server 2025 en producción. El índice vectorial seguía como vista previa en la documentación consultada, lo que hace frágil el laboratorio. La frecuencia real del error de CABYS no está confirmada, y el laboratorio depende de un servicio de embeddings cuya instalación local está sin probar.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas a los administradores de bases de datos del CPIC: versión en producción, planes de pasar a 2025 e interés en IA dentro del motor; y confirmar con un contador público qué tan frecuente es el error de clasificación CABYS.

**Temario**

1. **Vectores y embeddings en T-SQL.** Se entiende qué representa un vector, cómo se mide la distancia y cómo se genera un embedding desde la base. Producto: tabla de artículos con su columna de vectores poblada.
2. **Buscador semántico del catálogo CABYS.** Se carga el catálogo CABYS, se vectoriza y se busca por significado y no por palabra exacta. Producto: procedimiento que devuelve los códigos más cercanos a una descripción.
3. **Búsqueda híbrida.** Se combina la búsqueda semántica con texto y coincidencia aproximada para descripciones abreviadas o mal escritas. Producto: búsqueda híbrida con un puntaje combinado y comparación contra la versión anterior.
4. **Clasificador que propone el código.** Se convierte el buscador en un clasificador que propone código, alternativas y nivel de confianza por artículo. Producto: procedimiento que clasifica el catálogo del caso por lotes.
5. **Revisión humana y medición de aciertos.** Se separa lo que se acepta solo de lo que revisa una persona y se mide contra un conjunto etiquetado. Producto: cola de revisión e informe de aciertos con el umbral de aceptación elegido.
6. **Rendimiento, costo y operación.** Se evalúa el índice vectorial, el costo de generar embeddings y cómo mantener el catálogo al día. Producto: plan de operación con mediciones de tiempo y costo, y demostración final.

*Parte asincrónica:* Etiquetar a mano 50 artículos de un catálogo propio o del de laboratorio con su código CABYS correcto, para el conjunto de evaluación de la sesión 5 (2 h, entre las sesiones 2 y 5).

## V-018 · Identidad de verdad en ASP.NET Core: OAuth 2.0, OpenID Connect, Entra ID y permisos multiinquilino

**75/100** · curso 20 h · etapa semilla

- **Qué es:** Taller práctico en ASP.NET Core para diseñar y probar la identidad de una aplicación, más allá de configurar un inicio de sesión. El participante implementa los flujos de OAuth 2.0 y OpenID Connect, valida tokens de varios emisores, maneja la rotación de llaves, modela roles y permisos por inquilino y sincroniza altas y bajas de usuarios con un proveedor de identidad.
- **Problema que resuelve:** Las multinacionales en Costa Rica piden experiencia real con OAuth 2.0, OIDC, Entra ID u Okta y permisos multiinquilino, y en el mercado local la mayoría solo ha configurado un inicio de sesión. Ejemplo: una plaza de noviembre de 2026 pide C#/.NET 10, OAuth 2.0, OIDC, Entra ID, Okta, permisos multiinquilino y SQL Server; además, la API de Hacienda se protege con OIDC.
- **Para quién:** Desarrolladores C# de nivel medio y senior en zona franca, casas de software y bancos; líderes técnicos que deben integrar Entra ID u otro proveedor de identidad. Requiere haber construido una API en ASP.NET Core.
- **Con qué sale el participante:** Una aplicación web y una API protegidas con OIDC: inicio de sesión con código y PKCE, llamadas entre servicios con credenciales de cliente, validación de tokens de dos emisores, permisos por inquilino en SQL Server, alta y baja automática de usuarios y un juego de pruebas de identidad.
- **Por qué vale la pena:** Hay plazas recientes que piden exactamente esta mezcla y es una habilidad que distingue a un desarrollador senior. Tiene la mejor combinación de ajuste con el instructor (18/20) y viabilidad (16/20) entre las ideas poco desarrolladas.
- **En qué se diferencia:** El más parecido es «Blindaje de aplicaciones web», que cubre OWASP y arquitectura segura en ASP.NET Core y solo menciona la identidad. Este curso profundiza en protocolos, federación, multiinquilino y ciclo de vida de usuarios. Frente a V-003, donde el token es un paso del cliente, aquí se diseña la identidad propia.
- **Riesgos:** La evidencia de demanda son dos plazas de multinacionales (una ya cerrada); falta una de un banco o institución local. La frontera con «Blindaje» no está fijada porque no se ha revisado su temario. El laboratorio depende de un proveedor de identidad aún sin decidir (uno gratuito en la nube o un servidor local), y seis sesiones pueden quedar cortas para incluir aprovisionamiento.
- **Cómo validarlo antes de proponerlo:** Revisar treinta anuncios de empleo .NET en Costa Rica y contar cuántos piden OAuth, OIDC, Entra ID u Okta, separando multinacionales de empleadores locales; y comparar el temario de «Blindaje» sesión por sesión para fijar la frontera.

**Temario**

1. **OAuth 2.0 y OIDC sin magia.** Se recorren a mano los actores, los tokens y el flujo de código con PKCE antes de usar ninguna biblioteca. Producto: aplicación web con inicio de sesión contra el proveedor de identidad de laboratorio y el flujo anotado paso a paso.
2. **Proteger una API y validar tokens.** Se valida firma, emisor, audiencia y vigencia en la API, y se llama entre servicios con credenciales de cliente. Producto: API protegida con pruebas que rechazan tokens vencidos, ajenos o alterados.
3. **Varios emisores y rotación de llaves.** Se aceptan tokens de dos proveedores de identidad y se sobrevive a un cambio de llaves de firma sin caída. Producto: API con dos emisores y una rotación de llaves ensayada.
4. **Roles y permisos por inquilino.** Se modela en SQL Server quién puede hacer qué en cada inquilino y se aplica con políticas de autorización. Producto: modelo de permisos con pruebas de aislamiento entre inquilinos.
5. **Altas y bajas de usuarios.** Se sincroniza el ciclo de vida de los usuarios con el proveedor de identidad para que una baja corte el acceso. Producto: aprovisionamiento automático con una baja que revoca el acceso de inmediato.
6. **Probar y defender el diseño.** Se arma el juego de pruebas de identidad y se revisa el diseño contra los errores más comunes. Producto: juego de pruebas automatizadas y documento de diseño de identidad defendido ante el grupo.

*Parte asincrónica:* Dibujar el flujo de identidad actual de una aplicación propia, con sus emisores, tokens y permisos, y marcar los puntos débiles (2 h, antes de la sesión 3).

## V-028 · IA en la municipalidad: lineamientos de uso y primer caso en ocho horas

**75/100** · taller 8 h · etapa explorada

- **Qué es:** Un taller de un día (o dos medias jornadas) que deja a una municipalidad con reglas mínimas de uso de IA y un primer caso útil y verificado.
- **Problema que resuelve:** El personal municipal ya usa asistentes de IA por su cuenta, con datos de contribuyentes, sin reglas, sin responsable y sin capacitación.
- **Para quién:** Para el informático municipal, que suele ser una o dos personas, y para quienes atienden público o redactan oficios y actas en el gobierno local.
- **Con qué sale el participante:** Inventario de usos de IA de una dependencia, borrador de lineamiento de una página (usos permitidos, prohibidos, revisión humana y responsable), diez respuestas a consultas de trámites verificadas contra el reglamento con cita, y nota de una página para la alcaldía y el concejo.
- **Por qué vale la pena:** Lleva la oferta del CPIC fuera del Valle Central con un problema medido y actual, y da trabajo concreto a las comisiones regionales.
- **En qué se diferencia:** Está hecho para organizaciones con uno o dos informáticos: nada de marcos extensos, todo cabe en una página y se prueba con trámites reales. Caso ficticio: la Municipalidad de San Ramiro (municipalidad ficticia), con 9.000 contribuyentes y una sola persona en TI.
- **Riesgos:** El argumento más fuerte en contra: un lineamiento escrito en un taller no lo aprueba el concejo sin patrocinio político y puede quedar en papel; además, las municipalidades pequeñas tienen poco presupuesto para capacitación y es posible que otras entidades del régimen municipal ofrezcan algo parecido sin costo (por verificar).
- **Cómo validarlo antes de proponerlo:** Consultar, por los canales internos del CPIC, a las seis comisiones regionales cuántos colegiados de su zona trabajan en gobiernos locales; con un cantón dispuesto a prestar su sala y 12 inscritos se hace el piloto.

**Temario**

1. **Qué se usa ya y con qué datos.** Inventario rápido de los usos reales de IA en una dependencia y de los datos de contribuyentes que tocan. Producto: inventario de usos.
2. **Lineamientos de una página.** Usos permitidos y prohibidos, revisión humana y persona responsable. Producto: borrador de lineamiento institucional.
3. **Primer caso: consultas sobre trámites.** Con el asistente de IA autorizado y los reglamentos publicados, redactar respuestas con cita y verificarlas una por una; es la única herramienta nueva del taller. Producto: diez respuestas verificadas.
4. **Presentarlo al concejo y a la alcaldía.** Riesgos, costo, responsable y plan de capacitación en lenguaje no técnico. Producto: nota de presentación de una página.

*Parte asincrónica:* 2 horas: antes de la segunda sesión, cada participante entrevista a dos compañeros de otras dependencias sobre cómo usan IA y trae tres consultas reales de trámites (sin datos personales). Trabajo adicional estimado: de 2 a 3 horas. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80 sobre el lineamiento y las respuestas verificadas. El caso de San Ramiro es ficticio y así se indica.

## V-031 · Simulacro de crisis de mesa: la mañana en que cae el proveedor

**74/100** · taller 8 h · etapa explorada

- **Qué es:** Un taller de simulación en el que el grupo actúa como comité de crisis de una organización durante dos incidentes y luego analiza sus propias decisiones.
- **Problema que resuelve:** Los planes de continuidad existen en papel o no existen, y nadie ha ensayado quién decide, quién comunica y qué se reporta en las primeras horas.
- **Para quién:** Para quienes estarían en la sala el día del incidente: TI, operaciones, riesgo, comunicación y auditoría.
- **Con qué sale el participante:** Mapa de servicios críticos y dependencias de terceros en una hoja, bitácora de decisiones de dos simulacros, borrador de reporte de incidente y de comunicado, informe posterior de dos páginas con diez mejoras y el guion completo para repetir el ejercicio en su organización.
- **Por qué vale la pena:** Convierte un pronunciamiento reciente del CPIC en una actividad, se puede vender in house y deja un material reutilizable.
- **En qué se diferencia:** Es vivencial y no técnico: nadie restaura un respaldo; se decide con información incompleta y contra el reloj. Caso ficticio: Clínica y Laboratorios Brisas del Pacífico S.A. (empresa ficticia), con sedes en Puntarenas y Liberia.
- **Riesgos:** El argumento más fuerte en contra: un simulacro con personas de organizaciones distintas es un juego de roles y no prueba el plan de nadie; el valor real aparece solo cuando se hace in house con el equipo verdadero. También roza el curso de continuidad de otro instructor.
- **Cómo validarlo antes de proponerlo:** Hacer una edición gratuita de 90 minutos con un solo escenario en una actividad de la comisión y preguntar al final cuántos lo contratarían in house; con tres organizaciones interesadas se justifica el desarrollo completo.

**Temario**

1. **Servicios críticos y dependencias en una hoja.** Qué es crítico, de qué terceros depende y cuánto tiempo se tolera sin servicio. Producto: mapa de dependencias de su organización.
2. **Simulacro uno: caen el correo y la nube.** Escenario con inyecciones cada quince minutos y roles asignados; el tablero de inyecciones es la única herramienta nueva. Producto: bitácora de decisiones del comité.
3. **Simulacro dos: secuestro de datos y aviso.** Contención, reporte al centro de respuesta a incidentes dentro de 24 horas y comunicación a clientes y prensa. Producto: borrador de reporte y de comunicado.
4. **Informe posterior y diez mejoras.** Análisis sin culpables de lo decidido y plan de mejoras con responsable. Producto: informe posterior de dos páginas y guion para repetir el simulacro.

*Parte asincrónica:* 2 horas: antes del taller, completar el mapa de servicios críticos y terceros de la propia organización con una plantilla; después, adaptar el guion del simulacro a su contexto. Trabajo adicional estimado: de 2 a 3 horas. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80 sobre el informe posterior. El caso Brisas del Pacífico es ficticio y así se indica.

## V-003 · Consumir las APIs del Estado sin sustos: token OIDC, respuestas asíncronas, reintentos y conciliación (Hacienda y firma digital)

**70/100** · curso 20 h · etapa explorada

- **Qué es:** Taller en C# para integrar un sistema con servicios del Estado que responden de forma asíncrona, usando como caso la API de comprobantes electrónicos de Hacienda. El participante construye un cliente que obtiene y renueva el token, firma y envía, recibe la respuesta por callback o consulta activa, reintenta sin duplicar y concilia lo enviado contra lo aceptado.
- **Problema que resuelve:** La API de recepción de Hacienda pide token OIDC, responde 201 y deja la aceptación para después, aplica límites de solicitudes y rechaza claves repetidas. Un proveedor de facturación advierte que ese flujo «sorprende a la mayoría de developers». Ejemplo ilustrativo (no es un caso documentado): una casa de software cuyo sistema da por aceptada cada factura al recibir el 201 y se entera semanas después, por el cliente, de que varias fueron rechazadas.
- **Para quién:** Desarrolladores C# y líderes técnicos de casas de software, pymes, cooperativas e instituciones que integran sus sistemas con Hacienda u otras instituciones; arquitectos del sector público que publican APIs. Requiere C# intermedio y haber consumido una API REST.
- **Con qué sale el participante:** Un cliente de integración funcionando contra un simulador: manejo de token, envío firmado con clave única, receptor de callbacks, consulta activa, reintentos idempotentes y un reporte de conciliación entre enviados, aceptados y rechazados.
- **Por qué vale la pena:** La versión 4.4 de los comprobantes rige desde noviembre de 2026 y obliga a muchos equipos a tocar su integración; es el momento natural para dejarla robusta. El patrón (aceptación diferida, límites, reintentos) sirve para cualquier API del Estado, no solo para Hacienda.
- **En qué se diferencia:** El más parecido es «Microservicios I a IV», en particular el módulo II, que enseña pasarela de API, mensajería y resiliencia entre servicios propios. Aquí el servicio es ajeno y sus reglas no se negocian: se enseña a ser buen cliente de una API pública asíncrona y a conciliar. V-018 diseña la identidad propia; aquí el token es solo un paso.
- **Riesgos:** Muchas organizaciones no integran por su cuenta sino que pagan a un proveedor de facturación que ya resolvió todo esto, así que el público real puede reducirse a casas de software. El traslape con la resiliencia de Microservicios II está sin medir, y el flujo de token vigente debe confirmarse en la guía oficial, porque la del proveedor y la oficial pueden diferir.
- **Cómo validarlo antes de proponerlo:** Revisar veinte anuncios de empleo costarricenses para desarrolladores .NET y contar cuántos mencionan facturación electrónica o integración con Hacienda; además, preguntar a cinco casas de software si mantienen integración propia o usan un proveedor.

**Temario**

1. **El contrato de una API asíncrona.** Se lee la documentación oficial de la API de comprobantes y se dibuja el flujo completo, con sus estados y sus errores. Producto: diagrama de estados del comprobante y cliente HTTP mínimo contra un simulador local.
2. **Token OIDC: obtener y renovar.** Se implementa la obtención, el almacenamiento y la renovación del token sin pedir uno por solicitud. Producto: componente de token con pruebas de vencimiento y renovación.
3. **Firmar y enviar con clave única.** Se firma el XML, se envía y se interpreta correctamente el 201: recibido no es aceptado. Producto: envío firmado que registra cada comprobante con su clave y su estado «pendiente».
4. **Callback y consulta activa.** Se construye el receptor de callbacks y, como respaldo, la consulta activa de los pendientes. Producto: servicio que cierra el estado de cada comprobante por cualquiera de las dos vías.
5. **Límites, reintentos e idempotencia.** Se manejan los límites de solicitudes y las fallas con reintentos espaciados que no duplican envíos. Producto: política de reintentos probada con fallas inyectadas.
6. **Conciliar lo enviado contra lo aceptado.** Se cruza lo que el sistema cree haber enviado con lo que la contraparte aceptó y se tratan los rechazos. Producto: reporte de conciliación diario y demostración del cliente completo.

*Parte asincrónica:* Lectura de la documentación oficial de la API y registro de los estados y errores que el sistema propio hoy no maneja (2 h, antes de la sesión 2).

## V-022 · Su marco de gestión de TI ante COBIT 7 e ITIL (Versión 5)

**69/100** · taller 8 h · etapa explorada

- **Qué es:** Un taller corto de análisis de brechas: no enseña COBIT ni ITIL desde cero, sino qué significa el cambio de versión para un marco de gestión de TI ya declarado.
- **Problema que resuelve:** Las instituciones construyeron su marco sobre versiones que ya tienen fecha de retiro; nadie les ha dicho todavía qué deben cambiar, qué pueden dejar igual y cuánto cuesta.
- **Para quién:** Para quien mantiene el marco de gestión de TI de una institución o lo audita, y para consultores que ayudan a declararlo.
- **Con qué sale el participante:** Una tabla de los cambios que sí le afectan, una matriz de brechas de su marco frente a los 14 procesos del MICITT y las novedades, el alcance de su autoevaluación de 2027 y un memorando de dos páginas con plan de transición para el jerarca.
- **Por qué vale la pena:** La noticia tiene dos semanas y el retiro tiene fecha. Quien llegue primero con una lectura sobria y local se convierte en la referencia; es un servicio natural de la comisión.
- **En qué se diferencia:** Se limita al impacto institucional y a decisiones con fecha; no prepara para una certificación ni reproduce material con licencia. Caso ficticio: la Autoridad Reguladora de Mercados Mayoristas, ARMM (institución ficticia), que aprobó su marco en 2023.
- **Riesgos:** El argumento más fuerte en contra: las instituciones no están obligadas a migrar, porque su obligación es con el marco del MICITT, que no ha cambiado; el taller puede crear una urgencia que la norma no impone. Además, parte del contenido de COBIT 7 es de pago y con licencia, el instructor debe estudiar la versión nueva y ya existe otro instructor del CPIC en este tema.
- **Cómo validarlo antes de proponerlo:** Dar la charla gratuita «COBIT 7 en 60 minutos» y preguntar al cierre cuántos deben actualizar su marco en 2027; si hay al menos 30 asistentes y la mitad responde que sí, se programa el taller junto con el instructor del curso existente.

**Temario**

1. **Qué cambió y qué sigue igual.** Novedades de COBIT 7 (evaluación en tres niveles, guía de diseño de tres pasos, factores de diseño nuevos, escenarios de riesgo de IA) y de ITIL (Versión 5). Producto: tabla de los cambios que afectan a su organización.
2. **Su marco frente a los catorce procesos.** Cruce del marco institucional con los 14 procesos del MICITT y con las novedades; herramienta nueva: la matriz de brechas. Producto: matriz de brechas priorizada.
3. **Qué evaluar primero y con qué.** Niveles de evaluación, evidencia mínima y relación con los índices de la Contraloría. Producto: alcance de la autoevaluación de 2027.
4. **El memorando para el jerarca.** Fechas, costo de acceso y de formación, y decisiones que se piden. Producto: memorando de dos páginas con plan de transición.

*Parte asincrónica:* 2 horas entre sesiones: completar la matriz de brechas con el marco real de la organización (o con el del caso ficticio de la ARMM) y comentar la de otra persona. Trabajo adicional estimado: de 2 a 3 horas. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80 sobre el memorando. Todo el material cita las fuentes oficiales y no reproduce contenido con licencia.

## V-021 · El caso de negocio de una inversión digital y sus beneficios

**69/100** · curso 20 h · etapa semilla

- **Qué es:** Un curso práctico de formulación y seguimiento de inversiones en tecnología, pensado para informáticos y no para economistas.
- **Problema que resuelve:** Los proyectos de TI se aprueban por urgencia o por entusiasmo, sin línea base ni beneficios medibles, y nadie vuelve a revisar si lo prometido se cumplió.
- **Para quién:** Para quien tiene que convencer a una gerencia, a un comité o a una autoridad presupuestaria de financiar una iniciativa, y para quien después debe demostrar que valió la pena.
- **Con qué sale el participante:** Un caso de negocio de dos páginas de una iniciativa propia, con tabla de costo total a cinco años, registro de beneficios con dueño y fecha, supuestos críticos y plan de revisión a los 6 y 12 meses; además, un portafolio priorizado de seis iniciativas.
- **Por qué vale la pena:** Responde a un vacío señalado por un organismo internacional y da a la comisión un tema propio que no es otro marco de referencia.
- **En qué se diferencia:** No enseña evaluación financiera avanzada: usa aritmética simple y exige que cada beneficio tenga dueño, indicador y fecha. Caso ficticio: la Junta Administradora del Puerto de Bahía Azul, JAPBA (institución ficticia), que debe elegir entre renovar su sistema de facturación o contratarlo como servicio.
- **Riesgos:** El argumento más fuerte en contra: es un tema de administración y finanzas en el que el instructor no es el especialista, y los colegiados lo perciben como trámite y no como desarrollo profesional; la demanda no está demostrada. Puede requerir coimpartirse con alguien de planificación o de finanzas.
- **Cómo validarlo antes de proponerlo:** Incluir una pregunta en la próxima encuesta o actividad de la comisión: «¿Le pidieron un caso de negocio en el último año y con qué formato?»; si menos de un tercio responde que sí, se reduce a un taller de 8 horas dentro de V-019.

**Temario**

1. **El problema antes que la solución.** Planteamiento del problema, línea base y alternativas, incluida la de no hacer nada. Producto: planteamiento de una página.
2. **Costo total a cinco años.** Licencias, nube, personal, operación y costo de salida; herramienta nueva: la hoja de costo total. Producto: tabla de costo total de su iniciativa.
3. **Beneficios con dueño y fecha.** Cómo escribir un beneficio medible, quién responde por él y cuándo se verifica. Producto: registro de beneficios.
4. **Riesgos, supuestos y opciones.** Supuestos críticos, sensibilidad simple y escenarios optimista y pesimista. Producto: tabla de supuestos con dos escenarios.
5. **Priorizar un portafolio con poco presupuesto.** Criterios, puntaje y capacidad del equipo para ordenar iniciativas que compiten. Producto: portafolio priorizado de seis iniciativas.
6. **Revisión posterior: ¿se cumplió lo prometido?.** Cómo y cuándo revisar los beneficios y qué hacer si no aparecen. Producto: caso de negocio final de dos páginas con su plan de revisión.

*Parte asincrónica:* 2 horas: recolectar los datos de costo y la línea base de la iniciativa propia con una guía, y comentar el caso de negocio de otra persona. Trabajo fuera de clase: de 8 a 9 horas en entregas semanales. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80; el caso final pesa la mitad. El caso de la JAPBA es ficticio y así se indica en todos los materiales.

## V-030 · Consultor independiente de TI: alcance, precio y contrato

**67/100** · taller 8 h · etapa semilla

- **Qué es:** Un taller de 8 horas sobre el lado no técnico de vender servicios de TI por cuenta propia: qué se ofrece, cuánto se cobra, qué se firma y qué se debe cumplir.
- **Problema que resuelve:** Muchos informáticos independientes cobran por debajo de su costo real, trabajan sin contrato o con uno copiado, y descubren sus obligaciones cuando llega un cobro.
- **Para quién:** Para quien ya factura servicios o está decidiendo independizarse, incluidos quienes trabajan para clientes del exterior.
- **Con qué sale el participante:** Declaración de alcance de una página, tarifa por hora calculada con sus costos reales y tres opciones de propuesta, contrato base revisado contra una lista de cotejo, y calendario anual de obligaciones.
- **Por qué vale la pena:** Es un servicio directo al colegiado, del tipo que justifica la colegiatura aunque llegara a ser voluntaria, y no existe en el catálogo.
- **En qué se diferencia:** Es específico para servicios de TI: entregables de software, cambios de alcance, propiedad del código, acceso a datos del cliente. Caso ficticio: Laura Méndez Solís (persona ficticia), desarrolladora que deja la planilla para atender a dos clientes, uno de ellos en el exterior.
- **Riesgos:** El argumento más fuerte en contra: es asesoría legal y contable con formato de taller, y una respuesta equivocada le cuesta dinero al participante; el instructor no es abogado ni contador. Las reglas además están cambiando (reformas en discusión), así que el material envejece rápido. Solo es viable con especialistas invitados y advertencias claras.
- **Cómo validarlo antes de proponerlo:** Encuesta de tres preguntas en la bolsa de empleo o el boletín del CPIC: «¿Factura servicios por cuenta propia?, ¿tiene contrato escrito?, ¿sabe cuál es su costo por hora?»; con 40 respuestas de independientes se programa.

**Temario**

1. **Qué vende y a quién.** Oferta, entregables y exclusiones explícitas. Producto: declaración de alcance de una página.
2. **Poner precio sin tarifa de referencia.** Costo real por hora (cargas, impuestos, tiempo no facturable) y precio por valor; herramienta nueva: la hoja de cálculo de tarifa. Producto: tarifa calculada y tres opciones de propuesta.
3. **El contrato mínimo.** Aceptación de entregables, cambios de alcance, propiedad del código, confidencialidad y límite de responsabilidad, con una persona abogada invitada. Producto: contrato base revisado contra la lista de cotejo.
4. **Obligaciones y calendario del año.** Inscripción, facturación, seguridad social como independiente y cobro al exterior, con una persona contadora invitada. Producto: calendario anual de obligaciones.

*Parte asincrónica:* 2 horas entre sesiones: calcular la tarifa propia con la hoja del taller y marcar en un contrato real (propio o del caso ficticio) las cláusulas que faltan. Trabajo adicional estimado: de 2 a 3 horas. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80 sobre los cuatro productos. Laura Méndez Solís es un personaje ficticio y así se indica. El taller no sustituye asesoría legal ni contable.

## V-025 · Computación cuántica sin humo: qué hay, qué falta y qué decidir

**64/100** · charla 2 h · etapa explorada

- **Qué es:** Una charla de dos horas, con fuentes primarias a la vista, que separa lo demostrado de lo prometido en computación cuántica y termina en decisiones prácticas.
- **Problema que resuelve:** El profesional de TI recibe titulares contradictorios y ofertas «cuánticas» sin tener criterios para evaluarlas, y no sabe si debe hacer algo ya.
- **Para quién:** Para cualquier colegiado curioso y, en particular, para jefaturas que deben contestar la pregunta de su gerencia: «¿esto nos afecta?».
- **Con qué sale el participante:** Una hoja de una página con diez preguntas de verificación para cualquier anuncio u oferta cuántica, una lista de lecturas primarias y tres decisiones recomendadas para el año (inventario criptográfico, cláusulas en contratos y formación).
- **Por qué vale la pena:** Cuesta poco, se puede repetir en sedes regionales y posiciona a las comisiones del CPIC como voz sobria. Sirve de embudo para V-024.
- **En qué se diferencia:** No predice fechas ni vende urgencia: muestra cifras de las propias hojas de ruta de los fabricantes y de la literatura, y enseña a leerlas. Para ilustrar usa una oferta comercial inventada de una empresa ficticia, CuantiTica Labs (empresa ficticia).
- **Riesgos:** El argumento más fuerte en contra: el instructor no es físico y una charla divulgativa dada por un no especialista puede caer justo en la superficialidad que critica; además, el tema ya tuvo webinar del MICITT y foro de AmCham en 2026. Debe revisarla o coimpartirla un especialista.
- **Cómo validarlo antes de proponerlo:** Ofrecerla una vez, gratis y en línea, con la Comisión de Computación Cuántica; medir asistencia (meta: 60 personas) y cuántos piden después el curso V-024.

**Temario**

1. **Qué es un qubit lógico.** Diferencia entre qubits físicos y lógicos, tasa de error y por qué el número de qubits de un titular dice poco.
2. **Dónde está el hardware en 2026.** Lo que publican las hojas de ruta de los fabricantes y lo que estiman los artículos científicos sobre el recurso necesario para romper RSA de 2048 bits; qué falta y por qué.
3. **Cinco afirmaciones para desconfiar.** Ejemplos de exageración comercial y las preguntas que la desarman, aplicadas a la oferta de la empresa ficticia CuantiTica Labs.
4. **Tres decisiones para este año.** Inventario criptográfico, cláusulas de criptoagilidad en contratos y formación del equipo; cierre con preguntas del público.

*Parte asincrónica:* No aplica: es una charla de 2 horas sin evaluación. Se entrega la hoja de preguntas de verificación y la lista de lecturas primarias; quien quiera continuar pasa al curso V-024.

## V-001 · Nube bajo las reglas del Estado y del regulador

**62/100** · curso 20 h · etapa semilla

- **Qué es:** Curso sin código para decidir y justificar por escrito una arquitectura en la nube bajo las dos normas que más pesan en Costa Rica: el capítulo 4 del CNTD para el Estado y los artículos 22 a 24 del acuerdo CONASSIF 5-24 para el sistema financiero. El participante trabaja un caso de principio a fin: clasifica los datos, estima costos, diseña la salida de proveedor y defiende la decisión ante un comité.
- **Problema que resuelve:** Las decisiones de nube se toman por preferencia de proveedor o por precio de entrada, y luego no resisten la pregunta del regulador o de la auditoría: dónde residen los datos, cuánto costará en tres años y cómo se sale del proveedor. Ejemplo ilustrativo (no es un caso documentado): una cooperativa supervisada que lleva su sistema de crédito a un proveedor de nube y, cuando el supervisor pide el plan de salida que exige la norma de TI, descubre que nunca lo escribió ni lo costeó.
- **Para quién:** Arquitectos, líderes técnicos y jefaturas de infraestructura de instituciones públicas, bancos, cooperativas supervisadas y empresas de zona franca que atienden clientes regulados. Requiere haber participado en al menos un despliegue en la nube o en su contratación; no requiere programar ni certificación previa.
- **Con qué sale el participante:** Un expediente de decisión de nube para un caso realista: matriz de obligaciones por norma, clasificación de datos con su residencia, modelo de costos a tres años, plan de salida de proveedor y registro de decisión listo para presentar a un comité o a un supervisor.
- **Por qué vale la pena:** Los cursos de certificación enseñan los servicios de un proveedor, pero ninguno enseña a cumplir con las reglas costarricenses; quien firma la decisión responde ante la CGR o ante el supervisor, no ante el proveedor. Además, el estudio de CINDE de mayo de 2026 ubica Azure y AWS entre las certificaciones más valoradas por las multinacionales, de modo que el tema ya tiene público.
- **En qué se diferencia:** El más parecido es «Arquitectura de Software 1: decidir, documentar y defender», que enseña atributos de calidad y registros de decisión para cualquier decisión. Este curso toma una sola decisión, la de nube, y la lleva hasta el detalle normativo (salida de proveedor, residencia y costos) que Arquitectura 1 solo roza como «restricciones costarricenses». «Gobernanza de IA N2» cita el CONASSIF 5-24, pero para sistemas de IA.
- **Riesgos:** La diferenciación es baja: la pertinencia registrada es 62/100 y la demanda comprobada es de certificaciones comerciales, no de un curso normativo. La única evidencia es del lado de las multinacionales; no hay todavía una fuente pública que muestre el dolor en el Estado o en el regulador. Puede terminar siendo un curso de lectura de normas, que se resuelve mejor como conversatorio para jefaturas.
- **Cómo validarlo antes de proponerlo:** Buscar en SICOP cinco contrataciones recientes de servicios de nube y revisar si el cartel pide plan de salida, residencia de datos y control de costos; en paralelo, preguntar a cinco jefaturas de TI de entidades supervisadas si ya tuvieron que presentar un plan de salida de proveedor. Si menos de dos lo confirman, convertirla en conversatorio.

**Temario**

1. **Qué exigen el CNTD y el CONASSIF.** Se leen el capítulo 4 del CNTD y los artículos 22 a 24 del CONASSIF 5-24 y se traducen a obligaciones verificables. Producto: matriz de obligaciones del caso, con responsable y evidencia esperada.
2. **Clasificación y residencia de los datos.** Se clasifican los datos del caso por sensibilidad y se decide dónde puede residir cada clase. Producto: tabla de clasificación con región permitida y justificación.
3. **Modelos de servicio y responsabilidad compartida.** Se comparan los modelos de servicio y de despliegue contra las obligaciones ya identificadas. Producto: comparación de dos opciones de arquitectura con lo que queda a cargo de la organización en cada una.
4. **Costos a tres años.** Se estima el costo total de cada opción, incluidos tráfico de salida, licencias y operación, con la calculadora de precios de un proveedor. Producto: modelo de costos a tres años con sus supuestos escritos.
5. **Plan de salida de proveedor.** Se identifican las dependencias que amarran al proveedor y se diseña cómo salir: datos, formatos, plazos y costo. Producto: plan de salida con prueba mínima de portabilidad.
6. **Expediente y defensa de la decisión.** Se arma el registro de decisión con las piezas anteriores y se defiende ante un comité simulado. Producto: expediente completo, corregido tras la defensa.

*Parte asincrónica:* Lectura guiada de las dos normas con un cuestionario corto y borrador individual de la matriz de obligaciones aplicada a un sistema de la propia organización (2 h, entre las sesiones 1 y 2).

## V-029 · El dictamen pericial informático: de la designación a la audiencia

**58/100** · curso 20 h · etapa explorada

- **Qué es:** Un curso de 20 horas sobre el trabajo del perito informático: el encargo, la evidencia, el documento y la audiencia.
- **Problema que resuelve:** Hay colegiados con gran capacidad técnica que nunca han escrito un dictamen ni declarado ante un tribunal; sus informes mezclan hallazgos con opiniones y se caen en el interrogatorio.
- **Para quién:** Para quien quiere ejercer como perito o ya recibe encargos de informes técnicos para procesos judiciales, laborales o disciplinarios.
- **Con qué sale el participante:** Lista de cotejo de inscripción y estimación de honorarios, acta de recepción y cadena de custodia, análisis de un juego de bitácoras, un dictamen de seis páginas y una defensa oral grabada de diez minutos con retroalimentación.
- **Por qué vale la pena:** Refuerza una función en la que el colegio es puerta de entrada y responde a un caso nacional reciente. Tiene poca competencia directa.
- **En qué se diferencia:** No enseña herramientas forenses: enseña a contestar exactamente lo que se pregunta, a separar hecho de opinión y a sostenerlo en audiencia. Caso ficticio: el Ministerio de Fomento Productivo (institución ficticia) despide a tres funcionarios y el juzgado pide una pericia sobre los registros de sus equipos.
- **Riesgos:** El argumento más fuerte en contra: el instructor no es perito ni abogado, de modo que el curso depende por completo de dos coinstructores; el mercado es pequeño y los honorarios periciales pueden ser bajos y de pago lento (por verificar), por lo que pocos colegiados lo ejercerían. Además se traslapa con Derecho Informático VI.
- **Cómo validarlo antes de proponerlo:** Preguntar al área del CPIC que recibe las solicitudes del Poder Judicial cuántas llegaron en 2026 y cuántas quedaron sin perito; si hubo solicitudes desiertas, hay necesidad demostrada y se arma el grupo con los interesados.

**Temario**

1. **Qué pide un juez a un perito.** Tipos de proceso, puntos de pericia y límites del encargo. Producto: reformulación de cinco preguntas periciales mal planteadas.
2. **Inscribirse y aceptar un cargo.** Requisitos de inscripción, incompatibilidades, plazos y honorarios. Producto: lista de cotejo del expediente de inscripción y estimación de honorarios de un encargo.
3. **Recibir y preservar la evidencia.** Cadena de custodia, copia íntegra y verificación; herramienta nueva: un utilitario libre de copia y verificación de integridad. Producto: acta de recepción y registro de custodia.
4. **Analizar registros de actividad.** Qué prueban y qué no prueban las bitácoras: capacidad técnica frente a autorización, y actividad frente a productividad. Producto: análisis de un juego de bitácoras ficticias.
5. **Escribir el dictamen.** Estructura, separación entre hallazgo y opinión, y lenguaje para no técnicos. Producto: dictamen de seis páginas.
6. **Defenderlo en audiencia.** Interrogatorio, contrainterrogatorio y errores frecuentes, con simulacro. Producto: defensa oral grabada de diez minutos.

*Parte asincrónica:* 2 horas: lectura del reglamento de peritos y de un dictamen modelo anotado, con cuestionario. Trabajo fuera de clase: de 8 a 9,5 horas, sobre todo en el análisis y la redacción del dictamen. Cada sesión reserva 10 minutos de panorama sin evaluación. Nota mínima de 80; el dictamen y su defensa pesan la mitad. El caso del Ministerio de Fomento Productivo es ficticio y así se indica; no se usan datos del caso real.

## V-004 · Arquitectura para jefaturas y proveeduría

**—/100** · curso 20 h · etapa semilla

- **Qué es:** Curso sin código para quienes contratan software en el sector público: enseña a pedir, evaluar y recibir arquitectura dentro de una contratación regida por la Ley 9986 y el Decreto 45763. El participante reescribe requisitos de un cartel en forma de atributos de calidad verificables, arma la matriz de evaluación y prepara la recepción.
- **Problema que resuelve:** Los carteles de TI suelen pedir tecnologías («debe usar tal base de datos») en vez de resultados verificables («debe atender tantas transacciones con tal tiempo de respuesta»), y al recibir el sistema no hay contra qué medirlo. Ejemplo ilustrativo (no es un caso documentado): una municipalidad que recibe a satisfacción un sistema de cobro porque cumple la lista de tecnologías y descubre en el primer cierre de trimestre que no soporta la carga.
- **Para quién:** Jefaturas de TI, personal de proveeduría y fiscalizadores de contratos de instituciones públicas y municipalidades. No requiere programar; sí haber participado en al menos una contratación de software.
- **Con qué sale el participante:** Un juego de documentos reutilizable: requisitos de calidad redactados como escenarios medibles, matriz de evaluación de ofertas, cláusulas de entregables de arquitectura por etapa y lista de verificación de recepción, todo aplicado a un cartel de ejemplo.
- **Por qué vale la pena:** El Estado es el mayor comprador de software del país y quien redacta el cartel casi nunca es arquitecto; mejorar el cartel es la intervención más barata para mejorar los sistemas públicos. Ningún curso del catálogo se dirige a proveeduría.
- **En qué se diferencia:** El más parecido es «Arquitectura de Software 2: modernizar y evolucionar», que trata la contratación por etapas desde el lado del arquitecto. Este curso se sienta del lado de quien compra y fiscaliza, y no presupone formación técnica. «Gobernanza de IA N2» trabaja carteles en SICOP, pero solo para sistemas de IA.
- **Riesgos:** El público no paga cursos de su bolsillo ni suele matricularse en Educación Continua del CPIC: la propia idea la plantea como formato in house de 12 a 16 h, que no calza con el curso estándar de 20 h. No tiene evidencias ni pertinencia calculada, y el traslape con Arquitectura 2 y Gobernanza N2 está sin medir. Exige criterio jurídico que conviene validar con un abogado de contratación.
- **Cómo validarlo antes de proponerlo:** Consultar a cinco jefaturas de TI o de proveeduría del sector público si enviarían personal y con cuál formato (abierto o in house), y revisar diez carteles recientes de desarrollo de software en SICOP para contar cuántos piden atributos de calidad medibles.

**Temario**

1. **De tecnologías a atributos de calidad.** Se distingue entre pedir una tecnología y pedir un resultado, y se redactan escenarios de calidad medibles. Producto: cinco requisitos de un cartel real reescritos como escenarios verificables.
2. **El marco: Ley 9986 y Decreto 45763.** Se ubica qué permite y qué exige la normativa al definir requisitos técnicos y criterios de evaluación. Producto: lista de lo que el cartel puede y no puede pedir, con su fundamento.
3. **Pedir arquitectura en el cartel.** Se definen los entregables de arquitectura que el proveedor debe aportar y cuándo. Producto: sección técnica de un cartel con entregables y criterios de aceptación.
4. **Evaluar ofertas con evidencia.** Se construyen criterios que distinguen ofertas por su solución y no por su lista de tecnologías. Producto: matriz de evaluación aplicada a dos ofertas ficticias.
5. **Contrato por etapas y fiscalización.** Se parte el contrato en etapas con puntos de control y se asigna qué revisa el fiscalizador en cada uno. Producto: plan de etapas con entregables, pagos y verificaciones.
6. **Recibir y verificar lo contratado.** Se prepara la recepción: qué pruebas se piden y qué evidencia se archiva. Producto: lista de verificación de recepción y defensa del cartel completo ante el grupo.

*Parte asincrónica:* Cada participante trae un cartel de TI de su institución (o uno público de SICOP) y marca los requisitos que piden tecnologías en vez de resultados (2 h, antes de la sesión 2).

## V-002 · Modernización de sistemas heredados .NET Framework y SQL Server

**—/100** · curso 20 h · etapa semilla

- **Qué es:** Taller con código que recorre de punta a punta la modernización de un sistema pequeño en .NET Framework con SQL Server hacia versiones con soporte. El participante inventaría el sistema, lo protege con pruebas, sube la base de datos de versión, mueve una primera parte de la aplicación a .NET actual y deja escrito el plan del resto.
- **Problema que resuelve:** Instituciones públicas y cooperativas operan sistemas en .NET Framework y SQL Server con soporte vencido o por vencer, y nadie se atreve a tocarlos porque no hay pruebas ni documentación. Ejemplo ilustrativo (no es un caso documentado): una cooperativa cuyo sistema de ahorro corre en WebForms sobre SQL Server 2016, sin soporte desde julio de 2026, mantenido por dos personas que temen que cualquier cambio detenga la operación.
- **Para quién:** Desarrolladores C# y administradores de bases de datos de instituciones, municipalidades y cooperativas con sistemas heredados en producción. Requiere C# y T-SQL de nivel intermedio y haber dado mantenimiento a un sistema real.
- **Con qué sale el participante:** Un sistema de laboratorio con la base de datos en una versión con soporte, una funcionalidad completa corriendo en .NET actual junto al sistema viejo, un juego de pruebas de caracterización y un plan priorizado para migrar lo que falta.
- **Por qué vale la pena:** Las fechas de fin de soporte ya pasaron o están encima (SQL Server 2016 en julio de 2026; .NET Framework 4.6.2 en enero de 2027) y la Contraloría halló infraestructura y aplicaciones en fin de vida útil en servicios críticos. Un solo curso da la vista completa a equipos pequeños donde la misma persona atiende la aplicación y la base.
- **En qué se diferencia:** El más parecido es «Arquitectura de Software 2: modernizar y evolucionar», que decide la estrategia de migración sin código. Aquí se ejecuta en C# y T-SQL. Frente a «Microservicios III», el destino no son microservicios sino el mismo sistema sobre una plataforma con soporte.
- **Riesgos:** La idea ya fue dividida en el vivero: V-008 cubre la mitad de datos y V-010 la mitad de aplicación, cada una con más profundidad. En 20 h no caben bien las dos mitades, así que este curso queda como panorama superficial y compite con sus propias hijas. No tiene evidencias propias ni pertinencia calculada.
- **Cómo validarlo antes de proponerlo:** Preguntar a diez miembros del CPIC que mantienen sistemas heredados si en su organización la base y la aplicación las atiende la misma persona. Si la mayoría dice que sí, hay espacio para un curso panorámico; si no, descartarla a favor de V-008 y V-010.

**Temario**

1. **Inventario y fechas de soporte.** Se levanta qué versiones corre el sistema del caso, qué vence y cuándo, y se elige el destino. Producto: inventario de componentes con fecha de fin de soporte y destino propuesto.
2. **Pruebas de caracterización.** Se fija el comportamiento actual del sistema antes de tocarlo, con pruebas sobre sus salidas reales. Producto: juego de pruebas que pasa contra el sistema heredado.
3. **Subir la base de datos.** Se restaura la base en una versión con soporte, se sube el nivel de compatibilidad y se comparan las consultas críticas antes y después. Producto: base migrada con informe de comparación.
4. **Primera tajada en .NET actual.** Se pone una aplicación ASP.NET Core delante del sistema viejo y se mueve una funcionalidad completa. Producto: una pantalla atendida por la aplicación nueva, con el resto intacto.
5. **Acceso a datos de EF6 a EF Core.** Se migra el acceso a datos de un módulo y se verifica con las pruebas de caracterización. Producto: módulo sobre EF Core con sus pruebas en verde.
6. **Corte, reversa y plan del resto.** Se ensaya el paso a producción con reversa y se ordena lo que falta por riesgo y valor. Producto: plan de corte ensayado y hoja de ruta priorizada.

*Parte asincrónica:* Aplicar el inventario de la sesión 1 a un sistema propio y traer una lista de sus tres mayores riesgos de migración (2 h, antes de la sesión 3).

## V-005 · Ingeniería de plataforma y caminos dorados

**—/100** · curso 20 h · etapa semilla

- **Qué es:** Taller práctico para armar una plataforma interna mínima: plantillas de servicio, canalización de entrega reutilizable y un catálogo donde los equipos encuentran el camino recomendado. El participante construye un «camino dorado» completo para un tipo de servicio y mide cuánto reduce el tiempo desde la idea hasta el primer despliegue.
- **Problema que resuelve:** Cada proyecto nuevo repite la misma configuración de repositorio, canalización, ambientes y permisos, con variaciones que luego nadie mantiene. Ejemplo ilustrativo (no es un caso documentado): una empresa mediana de zona franca con ocho equipos donde arrancar un servicio nuevo toma dos semanas de copiar y adaptar archivos de otro proyecto, y cada equipo despliega distinto.
- **Para quién:** Líderes técnicos, ingenieros DevOps y equipos de plataforma de empresas medianas y de zona franca con varios equipos de desarrollo. Requiere manejar control de versiones, una herramienta de integración continua y contenedores a nivel básico.
- **Con qué sale el participante:** Un camino dorado funcionando para un tipo de servicio: plantilla que genera el repositorio listo, canalización reutilizable, infraestructura declarada, entrada en un catálogo interno y una medición del tiempo hasta el primer despliegue antes y después.
- **Por qué vale la pena:** El argumento más fuerte es de costo: en organizaciones con varios equipos, el tiempo perdido en configuración repetida se multiplica por cada proyecto. Sin embargo, este argumento es general y no tiene todavía respaldo local; ver riesgos.
- **En qué se diferencia:** El más parecido es «Introducción a DevOps», que enseña las prácticas y herramientas de base a un equipo. Este curso parte de que el equipo ya las usa y enseña a empaquetarlas como producto interno para muchos equipos. «Microservicios IV» y «Desarrollo con agentes N2» tocan CI/CD dentro de un proyecto, no como plataforma.
- **Riesgos:** No hay ninguna evidencia de demanda local ni pertinencia calculada. El tema es propio de organizaciones grandes; en una empresa de dos equipos una plataforma interna es sobreingeniería, y las multinacionales suelen recibir su plataforma de la casa matriz. Además, es difícil escoger herramientas de laboratorio sin que el curso se convierta en un tutorial de un producto.
- **Cómo validarlo antes de proponerlo:** Revisar treinta anuncios de empleo en Costa Rica para puestos de DevOps, SRE o plataforma y contar cuántos mencionan ingeniería de plataforma, portal interno o experiencia del desarrollador; y hacer una encuesta de tres preguntas en una comunidad local de DevOps sobre cuánto tardan en arrancar un servicio nuevo.

**Temario**

1. **Medir la fricción de entrega.** Se mapea el recorrido desde la idea hasta el primer despliegue y se mide dónde se pierde el tiempo. Producto: mapa del recorrido actual con tiempos y los tres puntos de mayor fricción.
2. **La plataforma como producto interno.** Se define a quién sirve la plataforma, qué ofrece primero y qué deja fuera. Producto: definición del primer camino dorado, con sus usuarios y su criterio de éxito.
3. **Plantilla de servicio.** Se construye una plantilla que genera un servicio con estructura, pruebas y configuración listas. Producto: plantilla que crea un repositorio compilable con un solo comando.
4. **Canalización reutilizable.** Se extrae la canalización de entrega a una definición compartida que todos los servicios invocan. Producto: canalización reutilizable que compila, prueba y despliega el servicio generado.
5. **Infraestructura declarada y catálogo.** Se declara la infraestructura del servicio dentro de la plantilla y se registra en un catálogo interno. Producto: servicio desplegado desde cero y visible en el catálogo con dueño y documentación.
6. **Adopción y medición.** Se planifica cómo lograr que los equipos adopten el camino sin imponerlo y cómo medir el efecto. Producto: medición de antes y después y plan de adopción para la propia organización.

*Parte asincrónica:* Medir en la propia organización cuánto tardó el último servicio nuevo en llegar a su primer despliegue y documentar los pasos manuales (2 h, antes de la sesión 2).
