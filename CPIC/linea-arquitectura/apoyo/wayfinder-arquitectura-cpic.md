# Wayfinder: línea de arquitectura y de aceleración del desarrollo con IA para el CPIC

- **Para:** Jairo Alberto Zúñiga Gómez, instructor de Educación Continua del CPIC
- **Fecha de la investigación y de todas las consultas en línea:** 02-12-2026
- **Alcance:** Parte A (qué hace atractivo un curso para el gremio, incluida la línea de aceleración con IA) y Parte B (ficha completa del curso de arquitectura). Incluye la ampliación pedida para el punto 6: el curso de aceleración como salida alterna de la ruta de IA, con su ficha abreviada.

## Cómo leer este informe

Cada dato lleva una etiqueta y una clave de fuente (F1, F2…) que remite a la lista del final, con enlace y fecha de consulta.

| Etiqueta | Significado |
|---|---|
| **[V]** | Verificado en una fuente primaria u oficial que se abrió y leyó en esta consulta. |
| **[S]** | Fuente secundaria (prensa, despacho, blog) o extracto del buscador sin abrir el documento completo. |
| **[E]** | Estimación propia. Los supuestos van escritos al lado. |
| **[NV]** | No verificado. Se indica qué habría que confirmar. |

Límites de la consulta: el sitio del CPIC solo se pudo leer por medio del servicio de búsqueda y extracción; los informes de Asamblea, actas y estados financieros están publicados, pero su descarga falló, y una ficha de curso («Desarrollo de Software con IA: De la Especificación al Código») bloqueó la consulta automática. No se usó, citó ni anticipó nada del estudio «Juicio profesional con IA»; ese documento se leyó únicamente para entender la restricción ética (anexo 2).

---

## Resumen ejecutivo

1. **El curso de arquitectura sí tiene espacio, pero no por el tema, sino por el enfoque.** Cenfotec ya vende arquitectura (32 h por US$400 y 16 h por US$250, con mínimo de 10 personas y, en la edición vigente, en horario diurno) y el TEC tiene una versión para usuarios de negocio (27 h por US$380) [V: F57, F58, F61]. Nadie declara en su temario las restricciones costarricenses (CNTD, CONASSIF 5-24, Ley 9986, Ley 8968), ni la modernización de heredados con casos públicos, ni un expediente que el participante pueda usar en su puesto.
2. **La coyuntura favorece el lanzamiento en 2027.** La Contraloría documentó una crisis en la CCSS tras arrancar el ERP con estrategia de «big bang»; Hacienda cambió ATENA de piloto a cuatro salidas a producción; el MICITT oficializó el CNTD 2026 como de acatamiento obligatorio; el CONASSIF 5-24 manda «diseñar e implementar» la arquitectura; hay un proyecto de ley (25.826) que exigiría cifrado y aviso de brechas en 72 horas; y .NET 8 quedó sin soporte el 10-11-2026 [V/S: F35 a F37, F40, F45, F46, F50].
3. **No prometa puntos de carrera profesional.** Para el Servicio Civil, «aprovechamiento» exige 30 horas o más; un curso de 20 horas se reconoce como «participación» (un punto por cada 80 horas). Si paga la institución, no da puntos, y el salario global no los paga [V: F28, F29, F32]. La salida es ofrecer un **programa de 40 horas en dos módulos con certificado global**, que la norma permite reconocer [V: F28, art. 23]; falta confirmar que el CPIC lo emita, y la decisión final es de cada oficina de Recursos Humanos.
4. **El gremio colegiado no es el mercado laboral.** La colegiatura en informática no es obligatoria por ley [V: F21] y el 80,3 % de las personas graduadas de computación trabaja en el sector privado [S: F51], pero quienes se colegian tienden a ser del sector público, del financiero regulado y consultores. Estimación propia: entre 45 % y 55 % de las personas colegiadas trabaja para el Estado [E].
5. **Diseño recomendado:** un solo curso mixto con un caso de **dos carriles** (una institución pública y una cooperativa supervisada, ficticias, que deben interoperar); decisiones neutrales y ejemplos en una sola plataforma (.NET y SQL Server en la primera edición); nivel 1 ahora y nivel 2 solo si la primera cohorte deja al menos 25 personas aprobadas; IA solo como uso opcional declarado y 10 minutos de panorama.
6. **Entregable:** un «expediente de arquitectura» de 8 a 10 páginas (contexto, restricciones, escenarios de calidad, dos ADR, ficha de integración, plan de modernización por etapas, riesgos y resumen ejecutivo). Cada sesión produce una pieza; el proyecto final es ensamblar, no empezar de cero. Eso ataca el 29 % sin proyecto final de Microservicios 1.
7. **Carga:** 17 conceptos centrales (2,8 por sesión), 2 herramientas nuevas, 1.080 minutos presupuestados (150 planificados y 30 de margen por sesión) y entre 8,25 y 9 horas fuera de clase.
8. **Llegar a 20 matrículas es realista, pero no está garantizado.** El escenario base da 18 matrículas por el canal frío y 29 con exalumnos y cupos institucionales; el conservador da 10 [E]. Microservicios 1 logró 32, es decir, el 0,40 % de 8.000. Por eso se propone un conversatorio gratuito como experimento y una regla de «abrir / no abrir» con dos puntos de control (día −21 y día −7).
9. **Precio:** use la tarifa que el CPIC ya publica para 20 horas: ₡13.260 (colegiados), ₡50.000 (ISACA y estudiantes) y ₡67.000 (público general) [V: F3, F4, F20]. Es entre 8 y 10 veces menos por hora que la competencia para el colegiado. La palanca no es el precio, sino la pertinencia y los cupos pagados por el empleador.
10. **Curso de aceleración con IA (punto 6, ampliado):** con el propósito aclarado (curso único para quien no llevará la ruta), **sí conviene, con tres candados**: a) diferenciarlo de los dos cursos de desarrollo con IA que el CPIC ya tiene en catálogo con otros instructores [V: F6]; b) definir un puente hacia Desarrollo con agentes N2 para que alimente la ruta en lugar de vaciar el nivel 1; c) mantenerlo sobre fuentes públicas y lejos del objeto del estudio propuesto a la Junta. Se incluye su ficha abreviada (sección A.6).
11. **Orden de lanzamiento:** primero Arquitectura 1 (menos volátil, sin choque en el catálogo); un ciclo después, Aceleración. Comparten universo de caso («Caso Puente»), pero no artefactos: arquitectura trabaja con documentos y aceleración con un módulo de código del mismo caso. Juntos suman 40 horas y podrían ser el primer programa con certificado global.

### Decisiones que le tocan a usted (detalle en A.5 y A.6)

| N.º | Decisión | Recomendación |
|---|---|---|
| 1 | ¿Un curso general o dos (público y privado)? | Uno, mixto, con caso de dos carriles; variante in house por institución. |
| 2 | ¿Una plataforma o neutral? | Decisiones neutrales; ejemplos y demostraciones en .NET y SQL Server en la primera edición. |
| 3 | ¿Nivel 1 y nivel 2? | Nivel 1 ahora; nivel 2 condicionado a la cohorte; vender el par como programa de 40 horas si el CPIC emite certificado global. |
| 4 | ¿Cuánta IA dentro de arquitectura? | Uso opcional y declarado, más 10 minutos de panorama. Ninguna práctica de IA. |
| 5 | ¿Referencia a certificaciones? | Declarar afinidad temática con iSAQB CPSA-F sin usar su currículo (requiere licencia). |
| 6 | ¿Aceleración con IA como curso aparte? | Sí, como salida alterna, con los tres candados y un ciclo después de Arquitectura 1. |
| 7 | ¿Caso compartido entre líneas? | Mismo universo, artefactos distintos. Decidir además si Desarrollo N1 usará el mismo repositorio. |
| 8 | ¿Nota mínima? | 80, para alinearla con lo que pide la DGSC, con entrega final hasta siete días después de la sesión 6. |

### Siete hallazgos que cambian el diseño

1. **Veinte horas no son «aprovechamiento» para el Servicio Civil.** El mínimo es 30 horas con evaluación, nota de 80 y 90 % de asistencia; entre 12 y 29 horas es «participación» [V: F28].
2. **El CPIC publica «cupo máximo de 20 espacios»** en sus términos y condiciones [V: F2], pero usted indica un mínimo de 20 y tuvo 32 personas en Microservicios 1. Hay que aclararlo antes de cualquier embudo.
3. **La tarifa real de 2026 ya no es la que sugiere la ruta de IA.** La ruta propone ₡90.000 a ₡110.000 para público general [F76]; el CPIC cobra ₡67.000 [V: F3].
4. **El catálogo del CPIC ya tiene «Aplicaciones con IA codex» (20 h, noviembre y diciembre de 2026) y «Desarrollo de Software con IA: De la Especificación al Código» (mayo y junio de 2026)**, además de «Claude Módulo I: Productividad Inteligente» (enero y febrero de 2027) [V: F1, F6, F7]. En las 48 fichas visibles no aparece ningún módulo de la ruta de IA.
5. **El currículo iSAQB CPSA-F 2025.1 recomienda exactamente 1.080 minutos en seis partes**, pero solo puede usarlo un proveedor con licencia [V: F66]. El curso puede ser afín, no una copia.
6. **La ficha de Microservicios III (enero y febrero de 2027) menciona .NET 8**, que quedó sin soporte el 10-11-2026 [V: F4, F50]. Conviene actualizarla a .NET 10 y sirve como ejemplo de clase: lo heredado se crea solo.
7. **Tres cursos del CPIC comparten el mismo horario de jueves entre el 14 de enero y el 18 de febrero de 2027** (Microservicios III, Gestión de Riesgos de TI y Claude Módulo I) [V: F4, F7, F20]. El calendario interno también compite por las mismas noches.

---

# PARTE A. Wayfinder: qué hace atractivo un curso para el gremio

## A.1 Perfil de las personas colegiadas

### Lo que sí está publicado

| Dato | Valor | Etiqueta y fuente |
|---|---|---|
| Naturaleza | Ente público no estatal creado por la Ley 7537 (1995). | [V] F11 |
| Quién puede ser miembro activo | Profesionales con bachillerato universitario o superior en informática y computación. No entran técnicos ni diplomados. | [V] F11, art. 4 |
| Obligatoriedad | La Ley 7537 **no** establece colegiatura obligatoria. El Colegio no puede imponer a los organismos públicos contratar solo colegiados. | [V] F21 (Procuraduría, C-193-2010) |
| Dónde sí se pide en la práctica | En manuales de puestos, concursos y reglamentos de dedicación exclusiva de algunas instituciones. Ejemplo: concurso de la JPS para Profesional 2 en Informática pide estar incorporado al CPIC; el TSE discutió en 2018 que su manual no podía exigirlo, pero su reglamento de dedicación exclusiva sí. | [S] F23; [V] F22 |
| Proyecto que puede cambiarlo | Expediente 25.747 (27-08-2026): haría voluntaria la colegiatura para la mayoría de profesiones y la eliminaría como requisito para personas funcionarias públicas. Requiere 38 votos; la Corte Plena dictaminó que afecta al Poder Judicial y la Contraloría advirtió riesgos. El CPIC lo analiza sin posición definitiva. | [V] F17; [S] F24 a F27 |
| Costo de pertenecer | Incorporación ₡72.400. Cuota mensual ₡6.900 (₡82.800 al año). | [V] F10; [S] F19 |
| Cifra de personas colegiadas | «Durante 25 años el CPIC ha colegiado más de 8.000 profesionales». Es una cifra acumulada, de alrededor de 2020, y no dice «activos». | [S] F18 |
| Activos y suspendidos | El sitio publica ambas listas, pero no el conteo. | [V] F16 |
| Memorias e informes | Publicados bajo la Ley 10554; no se pudieron descargar. | [V] F15 |
| Oferta de Educación Continua | 48 fichas visibles con fechas entre enero de 2026 y febrero de 2027 (el filtro indica 188 registros). Anuncio oficial del paso a 20 horas. Horario típico de 6:30 a 9:30 p. m., virtual, con Moodle. | [V] F1, F8 |
| Temas del catálogo | Derecho informático (7 módulos), auditoría, ciberseguridad, microservicios (4 módulos), DevOps, Power BI, ITIL, agilidad, redes, Oracle APEX, IA. **No hay un curso llamado «arquitectura de software».** | [V] F1 |
| Comisiones | Software; Inteligencia Artificial; Gobierno y Gestión de TI; Ciberseguridad; Relaciones Gubernamentales; seis regionales, entre otras. | [V] F9 |
| Bolsa de empleo del Colegio | Publica plazas de instituciones (por ejemplo, IMAS-SINIRUBE). | [S] F78 |

### Por qué se colegian (síntesis)

| Motivo | Qué se sabe | Etiqueta y fuente |
|---|---|---|
| Requisito de puesto o de concurso | Algunas instituciones lo piden en sus manuales y concursos, aunque la ley del Colegio no lo imponga. La fórmula general del Servicio Civil es «incorporación al colegio profesional respectivo, cuando su ley así lo establezca». | [S] F23, F79; [V] F21 |
| Dedicación exclusiva | Hay reglamentos que piden estar incorporado al colegio respectivo «cuando exista», con un complemento salarial de por medio. | [V] F22 |
| Peritajes y firma de informes | Es un motivo plausible para consultores e independientes; no se verificó ninguna norma que lo exija. | [NV] |
| Beneficios | Cursos a ₡13.260, plan asincrónico de ₡20.400 al año, 38 convenios académicos, asesoría legal y bolsa de empleo. | [V] F3, F12, F13; [S] F78 |
| Respaldo ético y representación | Fines del Colegio según su ley. | [V] F11, art. 2 |

### Lo que dice el mercado laboral, que no es lo mismo que el gremio colegiado

| Dato | Valor | Etiqueta y fuente |
|---|---|---|
| Dónde trabajan las personas graduadas de computación | 80,3 % en organizaciones privadas y 19,7 % en instituciones estatales. | [S] F51 (Radiografía Laboral 2025, OLaP-Conare) |
| Desempleo e ingreso del área | 3,4 % de desempleo; ingreso promedio de ₡1.360.514; con licenciatura, ₡1.560.774. | [S] F51 |
| Grado | 77 % con bachillerato; se gradúan alrededor de los 27 años. | [S] F51 |
| Sector TIC local | Más de 450 empresas y cerca de 42.000 empleos directos. | [S] F55 |
| Multinacionales de tecnologías digitales | Más de 30.000 empleos; servicios compartidos, más de 48.000. | [S] F53 |
| Tendencia | El empleo en transnacionales de servicios bajó de 116.612 a 114.420 entre 2024 y 2025 (−1,9 %). | [S] F54 |
| Lo que piden las multinacionales | Certificaciones más valoradas: gestión de proyectos, Six Sigma, Microsoft Azure, AWS, Salesforce, Linux y Python; «especialistas con dominio de arquitecturas concretas»; foco en escalabilidad e infraestructura en la nube. | [V] F52 |

### Estimación del reparto del gremio (no está publicado)

Supuestos explícitos: a) la base es de 8.000 personas colegiadas activas (por confirmar); b) como la colegiatura es voluntaria por ley, se colegia más quien tiene un incentivo fuerte: requisito de puesto o de dedicación exclusiva en el Estado, concursos, peritajes y firma de informes; c) las multinacionales no la piden y emplean muchos técnicos y diplomados, que no pueden incorporarse; d) el Colegio vende cursos a ₡13.260 frente a ₡67.000 para el público general, de modo que dos cursos al año ahorran ₡107.480 y pagan la cuota anual de ₡82.800 [cálculo propio sobre F3 y F19]. Ese último punto atrae a profesionales del sector privado que se capacitan con frecuencia.

| Segmento | Porcentaje estimado [E] | Personas sobre 8.000 [E] | Qué lo sostiene |
|---|---|---|---|
| Sector público (Gobierno Central, autónomas, bancos estatales, municipalidades, Poder Judicial, universidades públicas) | 45 % a 55 % | 3.600 a 4.400 | Incentivos de puesto y dedicación exclusiva [F21 a F23]; el sector público emplea solo el 19,7 % de las personas graduadas [F51], así que estaría sobrerrepresentado entre dos y tres veces. |
| Financiero privado regulado (bancos privados, cooperativas, aseguradoras, operadoras) | 8 % a 12 % | 640 a 960 | Auditorías externas de TI y regulación [F37]. |
| Zona franca y multinacionales | 10 % a 15 % | 800 a 1.200 | No exigen colegiatura; entran por beneficios y cursos. |
| Empresas TIC locales y PyME de software | 10 % a 15 % | 800 a 1.200 | Venden al Estado; les sirve para carteles y peritajes. |
| Independientes, consultores y peritos | 5 % a 8 % | 400 a 640 | Respaldo profesional y firma. |
| Academia (muchos con segundo empleo) | 5 % a 8 % | 400 a 640 | Requisitos de las universidades. |
| Otros (jubilados activos, sin empleo, fuera del país) | 3 % a 5 % | 240 a 400 | Residual. |

| Por función | Porcentaje estimado [E] |
|---|---|
| Desarrollo e ingeniería de software | 30 % a 35 % |
| Jefaturas, gestión de TI y proyectos | 15 % a 20 % |
| Infraestructura, soporte y redes | 15 % a 20 % |
| Bases de datos, BI y datos | 8 % a 12 % |
| Seguridad, auditoría y riesgo | 8 % a 10 % |
| Docencia y otros | 10 % a 13 % |

| Por experiencia | Porcentaje estimado [E] | Supuesto |
|---|---|---|
| Menos de 5 años | 15 % | La incorporación exige bachillerato, que se obtiene cerca de los 27 años [F51]. |
| De 5 a 15 años | 40 % | |
| Más de 15 años | 45 % | Carreras largas en el sector público. |

**Público alcanzable para un curso de arquitectura:** quienes deciden o influyen en decisiones de diseño y tienen tres años o más de experiencia (desarrollo sénior, líderes técnicos, diseñadores de bases de datos, jefaturas de desarrollo y arquitectos en funciones). Estimación: entre 20 % y 32 % de la base, es decir, de 1.600 a 2.560 personas [E].

### Personas tipo (FICTICIAS)

Las cinco personas siguientes son ficticias. Las creó el autor de este informe solo para ilustrar los segmentos. No provienen de ningún estudio, encuesta ni dato del Colegio.

| Persona ficticia | Situación | Qué busca | Qué la frena |
|---|---|---|---|
| «Marcela», 41 años, Profesional en Informática 3 en un ministerio | Mantiene un sistema en .NET Framework y SQL Server 2014; tiene salario compuesto. | Argumentos para defender una modernización por etapas; méritos para un concurso de jefatura. | Poco tiempo; duda de si el certificado le sirve en Recursos Humanos. |
| «Andrés», 33 años, desarrollador sénior en una cooperativa de ahorro y crédito | Le toca responder a la auditoría externa de TI. | Pasar a arquitecto; documentar decisiones que el auditor acepte. | La empresa paga solo si ve un entregable aplicable. |
| «Karla», 29 años, ingeniera en una multinacional de zona franca | Trabaja en la nube; quiere ser líder técnica. | Criterio para decidir y para negociar costos; algo que mostrar en su evaluación. | Compara con cursos en línea y certificaciones de proveedor. |
| «Luis», 52 años, jefe de desarrollo en una municipalidad | Debe definir el objeto de una contratación en SICOP. | Pedir arquitectura en términos de funcionalidad y desempeño, sin favorecer una marca. | No programa desde hace años; teme un curso de código. |
| «Sofía», 37 años, consultora independiente y perita | Factura a PyME e instituciones. | Un método y plantillas para sus informes; red de contactos. | El horario nocturno compite con sus clientes. |

## A.2 Qué los motivaría a matricular un curso de arquitectura

### Respuesta directa: ¿por qué llevarían este curso?

| Segmento | Por qué lo llevaría | Qué se lleva el lunes siguiente |
|---|---|---|
| Sector público | Porque le piden decidir entre modernizar, reemplazar o contratar, y tiene que justificarlo ante jefatura, auditoría y Contraloría, con el CNTD 2026 ya obligatorio. | Un expediente con restricciones normativas, escenarios medibles y un plan por etapas con criterios de reversa. |
| Financiero regulado | Porque el CONASSIF 5-24 pone la arquitectura y la nube dentro de lo que revisa la auditoría externa de TI. | ADR y ficha de integración que sirven de evidencia de diseño. |
| Zona franca y empresa TIC | Porque el salto a líder técnico o arquitecto se gana defendiendo decisiones y costos, no escribiendo más código. | Escenarios de calidad, el costo de cada «nueve» de disponibilidad y un resumen ejecutivo de una página. |
| Independientes | Porque necesitan un método repetible y plantillas para informes y peritajes. | El juego completo de plantillas. |

### Respuesta directa: ¿qué los motivaría?

1. **Utilidad inmediata en el puesto:** un producto por sesión y un expediente final que se puede adaptar a un sistema propio.
2. **Riesgo profesional visible:** los casos de la CCSS y de Hacienda muestran que las decisiones de despliegue, integración y migración llegan a la Contraloría, a la Defensoría y a la prensa [S: F45, F46].
3. **Carrera:** paso de desarrollador a arquitecto o líder técnico; mérito para concursos. En el sector privado, el mercado pide «dominio de arquitecturas concretas» [V: F52].
4. **Precio y horario:** ₡13.260 por 20 horas, de noche. La competencia cuesta entre 8 y 10 veces más por hora y parte de ella se dicta en horario laboral [V: F3, F57, F58].
5. **Certificado que sirve:** con modalidad, horas, nota y fechas, que es lo que revisa una oficina de Recursos Humanos [V: F28, art. 27].
6. **Afinidad con certificaciones**, sin promesa de acreditación.
7. **Red:** trabajar una negociación de integración con colegas del otro sector (sesión 4).

### Puntos de carrera profesional y capacitación en el sector público

Reglas verificadas:

| Regla | Texto resumido | Fuente |
|---|---|---|
| Modalidades | **Aprovechamiento:** actividades de 30 o más horas efectivas, con evaluación; para aprobar, nota no inferior a 80 % y 90 % de las horas. **Participación:** 12 o más horas, con 90 % de las horas. **Asistencia:** menos de 12 horas. | [V] F28, art. 16 |
| Capacitación externa | Se reconoce a petición de la persona interesada. La oficina de Recursos Humanos determina la modalidad «independientemente de la nomenclatura y designación que le haya conferido el organismo proveedor». | [V] F28, art. 26 |
| Módulos | Las actividades estructuradas en módulos pueden reconocerse con el certificado global o por cada módulo, pero no de las dos formas. | [V] F28, art. 23 |
| Puntos | Aprovechamiento: 1 punto por cada 40 horas. Participación: 1 punto por cada 80 horas. Máximo de 5 puntos por actividad. Los excedentes de horas se acumulan. | [V] F29, art. 4.2.2; F30 |
| Afinidad | La actividad debe ser afín al puesto y a la disciplina de la persona. | [V] F29, art. 6.2 |
| Quién paga | No se reconoce si fue financiada total o parcialmente por una institución pública. El permiso en horario laboral no cuenta como financiamiento. | [V] F29, art. 6.8; Ley 9635, art. 53 de la Ley de Salarios |
| Vigencia | Cada punto vale por cinco años. | [V] F29, art. 9 |
| Valor del punto | ₡2.273 al mes, fijo desde enero de 2018. | [S] F31 |
| Salario global | Los complementos no aplican a quien tiene salario global. Quien conserva salario compuesto mayor al global queda excluido del «reconocimiento de incentivos» hasta que el global lo alcance (Transitorio XI, inciso b, de la Ley 10159). | [S] F31; [V] F32 |

Lo que debe decir el certificado para que una oficina de Recursos Humanos pueda tramitarlo [V: F28, art. 27]:

1. Nombre de la institución u organismo que impartió la capacitación.
2. Nombre específico del tema y duración en horas.
3. Nombre completo de la persona participante.
4. Calificación final, si es de aprovechamiento.
5. Fechas de inicio y de conclusión.
6. Lugar y fecha de emisión.
7. Nombre y firma de la persona responsable.
8. Sello del organismo.
9. El programa del curso, si lo solicitan.
10. Para actividades virtuales fuera de la jornada, una declaración jurada de que no se usó tiempo ni recursos de la institución.

Consecuencias para el diseño:

- **Un curso de 20 horas del CPIC, aunque diga «aprovechamiento», se clasifica como participación** en el Régimen de Servicio Civil: 20 de 80 horas, un cuarto de punto. Cuatro cursos de 20 horas suman un punto.
- **Valor económico para quien todavía cobra carrera profesional:** un punto equivale a ₡2.273 por 60 meses, ₡136.380 brutos en cinco años [cálculo propio sobre F31]. Un programa de 40 horas de aprovechamiento pagado por la persona (2 × ₡13.260 = ₡26.520) lo recupera unas cinco veces.
- **Dos propuestas de valor que no se pueden mezclar:** si paga la persona, puede tramitar puntos; si paga la institución, no hay puntos, pero el curso entra en el plan de capacitación y no le cuesta al funcionario.
- **El motivador se está agotando:** las personas contratadas con salario global no reciben el incentivo, y quienes tienen salario compuesto mayor al global quedarían excluidos de nuevos incentivos. La lectura de que los nuevos puntos de carrera profesional caen en esa exclusión es una inferencia propia a partir de que el reglamento define la carrera profesional como «incentivo salarial» [E sobre F29 y F32]. Cada persona debe consultarlo con su oficina de Recursos Humanos.
- **Alcance:** estas reglas son del Régimen de Servicio Civil y de las entidades bajo la Autoridad Presupuestaria. La CCSS, el ICE, los bancos, las municipalidades, las universidades y el Poder Judicial tienen reglamentos propios; varios repiten la regla de 40 y 80 horas [S: F30], pero hay que revisarlos uno por uno [NV].
- **Asistencia:** el CPIC pide 80 % [V: F2]; la DGSC pide 90 % dentro de su subsistema [V: F28]. Recomendación: avisar a los funcionarios que, si piensan tramitar el reconocimiento, no falten más de dos horas.
- **Competidores que ya lo declaran:** el CICAP de la UCR y la UNED alinean sus certificados a 30 y 12 horas [S: F33]. El CPIC puede ganar terreno si su certificado trae todos los datos de la lista.

### Ascenso de desarrollador a arquitecto o líder técnico

- En el sector privado, el estudio de CINDE dice que la demanda migró de perfiles genéricos a «especialistas con dominio de arquitecturas concretas», con foco en escalabilidad, nube y proyectos ágiles [V: F52].
- El ingreso promedio del área es de ₡1.360.514 y sube con el grado [S: F51]. No se halló una cifra pública y confiable del salario de arquitectos de software en Costa Rica [NV].
- En el sector público, el ascenso depende de concursos con requisitos de grado, experiencia y, en algunos manuales, capacitación atinente. El peso de la capacitación varía por institución [NV].
- El empleo en transnacionales de servicios cayó 1,9 % en 2025 [S: F54]. Subir de nivel (decidir, no solo ejecutar) es una defensa razonable ante la automatización de tareas rutinarias; esta última frase es interpretación propia [E].

### Certificaciones afines (sin prometer acreditación)

| Certificación | Qué evalúa | Dato verificado | Cómo se relaciona con el curso |
|---|---|---|---|
| iSAQB CPSA-F | Fundamentos de arquitectura de software, neutral a proveedor. | Currículo 2025.1 con seis partes y 1.080 minutos recomendados; examen de unas 40 preguntas en 75 minutos (90 para no nativos), se aprueba con 60 %; disponible en español; vigencia de por vida; sin obligación de llevar curso [V: F66 a F68]. Precio del examen cercano a €270 más impuestos, varía por país [S: F72]. | Afinidad temática parcial (conceptos, requisitos y restricciones, comunicación, evaluación). **El currículo solo puede usarlo un proveedor con licencia** [V: F66]; el curso no lo reproduce, no está acreditado y no prepara para el examen. |
| TOGAF (10.ª edición) | Arquitectura empresarial. | Examen de Fundamentos a US$405 por Pearson VUE o US$435 con bono, desde el 01-02-2026 [S: F71]. | Afinidad baja: el curso es de arquitectura de software y de soluciones. Se menciona en el panorama. |
| AWS Solutions Architect – Associate | Diseño de soluciones en AWS. | US$150, 65 preguntas en 130 minutos, disponible en español [V: F69]; sigue la versión SAA-C03 [S]. | Afinidad parcial en atributos de calidad y costo. No hay práctica de consola. |
| Microsoft AZ-305 | Diseño de soluciones en Azure. | US$165 en Estados Unidos; el título de experto exige además AZ-104 [S: F70]. | Igual que la anterior. Azure y AWS están entre las certificaciones más valoradas por las multinacionales [V: F52]. |

Texto sugerido para la ficha: «Afín a iSAQB CPSA-F en sus temas de fundamentos. Este curso no es una capacitación acreditada por iSAQB ni prepara para un examen de certificación».

### Problemas reales de Costa Rica que enfrenta un arquitecto, con el estado de cada norma

| Tema | Qué se verificó | Estado al 02-12-2026 | Etiqueta y fuente | Uso en el curso |
|---|---|---|---|---|
| Hacienda Digital: TRIBU-CR | Primeros módulos en producción el 06-10-2025; fallas en los primeros días; Hacienda atribuyó a la transición parte de la caída de la recaudación de 2026. | En operación, con correcciones. | [S] F45 | Caso público de 10 minutos: carga pico y transición. |
| Hacienda Digital: ATENA | Se descartó el piloto; habrá cuatro salidas a producción, dos por año; la primera en el primer trimestre de 2027. Avance físico de 52,2 % y financiero de 23,8 % a junio de 2026; crédito de US$127 millones. | En desarrollo. | [S] F45 | Caso público: de un arranque único a etapas. |
| Sistemas de Hacienda evaluados por la Contraloría | ATV, INTEGRA 1 y 2, TICA, SIGAF, SIGADE y otros. | Informe de 2023. | [S] F48 (extracto de un informe oficial) | Inventario de heredados. |
| Ciberataques de 2022 | Conti contra Hacienda desde el 17 y 18-04-2022 (ATV y TICA); Hive contra la CCSS el 31-05-2022; emergencia nacional; US$25 millones en recuperación parcial. | Hechos históricos. | [S] F47 | Restricción de diseño: segmentación, respaldos y recuperación. |
| CCSS: ERP-SAP | Arranque el 02-06-2025 con estrategia «big bang»; la Contraloría constató una crisis institucional y que se arrancó sin las condiciones mínimas pese a advertencias; se reactivaron sistemas obsoletos (SIGES y SIFA); en noviembre de 2025 funcionaban 13 de 15 interfaces; la Defensoría señaló interfaces incompletas y migraciones parciales. | En estabilización. | [S] F46 | Caso público: preparación para el arranque, interfaces y migración de datos. |
| CCSS: SICERE | La Contraloría advirtió riesgos de operación en 2019. | [NV] estado actual. | [S] F48 | Ejemplo de heredado crítico. |
| ICE | No se verificó un caso específico en esta consulta. | [NV] | — | No se usa hasta verificar. |
| CONASSIF 5-24 | «Reglamento General de Gobierno y Gestión de la Tecnología de Información». Publicado en el Alcance 130 a La Gaceta 134 del 22-07-2024; rige desde entonces; versión 3 del 15-07-2025. Manda «diseñar e implementar la arquitectura tecnológica, la arquitectura de información y de aplicaciones, alineadas a la arquitectura de negocio»; sección de computación en la nube (arts. 22 a 24); tercerización (art. 25 y siguientes); perfil tecnológico (arts. 42 y 45); auditoría externa de TI (arts. 46 a 50). | **Vigente.** | [V] F37 | Carril privado: restricciones y evidencia de diseño. |
| Normas técnicas de TI de la Contraloría | La resolución R-DC-17-2020 derogó las normas N-2-2007-CO-DFOE desde el 01-01-2022; cada institución debe tener su propio marco de gestión de TI; la referencia usual son las Normas Técnicas del MICITT. | **Derogadas** las de 2007; rige el marco propio de cada institución. | [S] F38, F39 | Restricción organizacional en el carril público. |
| Ley 9986 y SICOP | Ley General de Contratación Pública; reformada en marzo de 2026 (Ley 10862) y su reglamento en abril de 2026 (Decreto 45782). La ley llama a la plataforma «sistema digital unificado». | **Vigente**, con reformas de 2026. | [S] F43 | Solo como restricción: neutralidad y objeto definido por desempeño. |
| Compra pública innovadora | Decreto 45763-H-MIDEPLAN-MICITT, publicado el 21-05-2026; el objeto se define con «criterios de funcionalidad y desempeño»; exige personal técnico capacitado para valorar la propuesta. | **Vigente.** | [S] F42 | Los escenarios de calidad medibles son ese lenguaje. |
| CNTD del MICITT | Versión 2026 (30-04-2026), «de acatamiento obligatorio» según el MICITT. Ocho capítulos: accesibilidad; identificación y autenticación; seguridad; **infraestructura y nube**; **interoperabilidad**; **neutralidad tecnológica**; inteligencia artificial; IPv6. | **Vigente.** | [V] F35, F36 | Capítulos 2 a 6 como restricciones de diseño. El capítulo 7 queda para Gobernanza N1. |
| Política de nube del Estado | El capítulo 4 del CNTD pide escalabilidad «sin depender de ningún proveedor o tecnología en particular», continuidad «24/7/365 con una disponibilidad de los servicios de 99,99 %», aprovechar infraestructura existente y valorar las condiciones de la nube; remite a las directrices 031-MICITT-H y 053-H-MICITT. | Vigente como parte del CNTD. Las directrices no se revisaron una por una [NV]. | [V] F35 | Ejercicio «el costo de cada nueve». |
| Neutralidad tecnológica | Capítulo 6 del CNTD: independencia de un único proveedor; el principio se vulnera si el Estado exige especificaciones que favorezcan a una tecnología. | Vigente. | [V] F35 | Justifica decisiones neutrales y una plataforma solo para los ejemplos. |
| Interoperabilidad | Capítulo 5 del CNTD, con el Marco de Interoperabilidad Nacional elaborado con CEPAL. | Vigente como lineamiento. No se verificó una ley de gobierno digital [NV]. | [V] F35 | Sesión 4. |
| Firma digital del BCCR | Ley 8454 de certificados, firmas digitales y documentos electrónicos. | **Vigente.** | [S] F49 (extracto de la copia oficial) | Sesión 4: identidad y confianza. |
| Identidad digital | La Identidad Digital Costarricense del TSE y una «billetera digital país» del MICITT aparecen en documentos de 2026. | En evolución. [NV] en detalle. | [S] F49 | Solo panorama. |
| SINPE | No se verificó normativa específica en esta consulta. | [NV] | — | Aparece como sistema externo ficticio en el caso. |
| Ley 8968 de datos personales | Sigue vigente. El expediente 23.097 (ley nueva) está en trámite desde 2022. El **proyecto 25.826** (16-10-2026) propone cifrado obligatorio en reposo y en tránsito, catálogo criptográfico anual del MICITT, aviso de brechas a la PRODHAB en 72 horas y multas de hasta 80 salarios base. | **Vigente**; reformas en trámite. | [S] F40, F41 | Sesión 4: mínimo dato y diseño preparado para el cifrado y el aviso. |
| Ciberseguridad | Decreto 45061-MICITT sobre gobernanza en ciberseguridad de las instituciones gubernamentales. La ley de ciberseguridad no está aprobada. | Decreto vigente [fecha NV]; ley en trámite [NV]. | [S] F44 | Solo panorama. |
| Heredados: .NET Framework | .NET Framework 4.8.1 es la última versión y se mantiene con Windows. | Con soporte. | [S] F50 | Sesión 5: no todo lo viejo está sin soporte. |
| Heredados: .NET moderno | .NET 8 y .NET 9 quedaron sin soporte el 10-11-2026; .NET 10 es la versión de soporte largo. | Verificado. | [V] F50 | Sesión 5: el reloj de las versiones. |
| Heredados: SQL Server, COBOL y Oracle Forms | No se verificaron fechas de soporte ni un inventario público por institución. | [NV] | — | Se verifican antes de cada edición. |
| Zona franca: nube, migraciones y costos | La demanda apunta a escalabilidad e infraestructura en la nube; Azure y AWS entre las certificaciones más valoradas. | Verificado. | [V] F52 | Sesión 2: disponibilidad y costo; sesión 5: migración. |

## A.3 Competencia local y precio

Tipo de cambio usado para comparar: ₡445 por dólar (referencia del BCCR del 02-12-2026: compra ₡439,39 y venta ₡445,39) [S: F65]. Precios sin IVA.

| Institución | Curso | Horas | Horario | Precio | Por hora | Enfoque | Etiqueta y fuente |
|---|---|---|---|---|---|---|---|
| Cenfotec | Arquitectura de Software Moderno | 32 (8 sesiones de 4 h) | Miércoles de 8:00 a. m. a 12:00 m. d. (edición de octubre a diciembre de 2026); hubo edición nocturna | US$400 (₡178.000); mínimo 10 personas. Una edición de junio a agosto de 2026 figuró a US$624 [S] | ₡5.563 | Estilos: N capas, SOA, microservicios y móviles. Perfil de ingreso: «conocimiento básico de uso de computadora». | [V] F57 |
| Cenfotec | Patrones y Decisiones de Arquitectura | 16 (4 sesiones de 4 h) | Jueves de 8:00 a. m. a 12:00 m. d. | US$250 (₡111.250); mínimo 10 | ₡6.953 | Pensamiento arquitectónico, patrones y decisiones de escalabilidad. | [V] F58 |
| Cenfotec | Ambos en combo | 48 | — | US$650 regular; US$520 en promoción | ₡6.026 a ₡4.821 | — | [V] F59 |
| Cenfotec | Microservicios y DevSecOps 360 (tres fases) | 24 + 32 + 24 | Martes y viernes de 8:00 a. m. a 12:00 m. d. | US$810 + US$977 + US$810; mínimo 6 | ₡15.019 (fase 1) | Implementación: Docker, Kubernetes, CI/CD, observabilidad. | [V] F60 |
| Cenfotec | Maestría en Ingeniería del Software con énfasis en Arquitectura y Diseño | Posgrado | — | [NV] | — | Académico. | [S] F57 |
| TEC | Arquitectura de software para usuario de negocio | 27 | Lunes de 5:30 a 8:30 p. m. | US$380 (₡169.100) | ₡6.263 | Para usuarios de negocio y gerentes de proyecto, no para quien diseña. Fechas por definir. | [V] F61 |
| U Latina (en línea) | Máster Ejecutivo en Arquitectura Cloud; Máster Ejecutivo en Ingeniería de Software e IA | Posgrado | — | [NV] | — | Nube y arquitectura empresarial. | [S] F62 |
| UCR | Solo se halló un curso de carrera con modelado arquitectónico; ningún curso libre | — | — | — | — | — | [S]; ausencia [NV] |
| UNA, Fidélitas, ULACIT | No se halló curso libre de arquitectura en esta consulta | — | — | — | — | — | [NV] |
| ISACA Costa Rica | Cursos de gobierno, auditoría y nube (por ejemplo, 16 h de auditoría de servicios en la nube); jornada de un día a ₡40.000, ₡55.000 y ₡70.000 | 16 a 20 | Mañanas, por Zoom | Varía | — | Auditoría y gobierno, no diseño. Las instituciones compran cupos por SICOP. | [S] F63 |
| En línea | Coursera (U. de Alberta, «Software Design and Architecture»), Platzi, Udemy | 10 a 24 | A ritmo propio | [NV] | — | Genérico, sin contexto local. | [S] F64 |
| CPIC (plan asincrónico) | Más de 522 cursos de G-Talent | — | A ritmo propio | ₡20.400 al año | — | Catálogo general; no se halló arquitectura. | [V] F13 |
| **CPIC (hoy, sincrónico)** | Microservicios I a IV; Blindaje de aplicaciones web; .NET MAUI Architect; Introducción a DevOps | 16 a 20 cada uno | 6:30 a 9:30 p. m. | ₡13.260 (colegiados); ₡50.000 (ISACA y estudiantes); ₡67.000 (público) | ₡663; ₡2.500; ₡3.350 | Implementación de un estilo o de una práctica. | [V] F1, F3, F4, F5 |

Lectura:

- **El tema «arquitectura» ya está ocupado** en el segmento corporativo por Cenfotec, con cursos de estilos y patrones, grupos mínimos pequeños y horario de oficina.
- **El precio no es la barrera.** Para la persona colegiada, el CPIC cuesta entre 8 y 10 veces menos por hora. Para el público general, entre 40 % y 52 % menos.
- **El hueco que nadie cubre:**
  1. Decisiones de arquitectura **bajo restricciones costarricenses** (CNTD capítulos 2 a 6, CONASSIF 5-24, Ley 9986 y Decreto 45763, Ley 8968 y su reforma en trámite, firma digital).
  2. **Modernización de heredados como decisión**, con los casos públicos de 2025 y 2026.
  3. **Un entregable aplicable** (el expediente) y no solo conocimiento.
  4. **Horario nocturno y precio de colegiado.**
  5. **Certificado completo**, con ruta a 40 horas de aprovechamiento.
- **Lo que el propio CPIC ya cubre y no hay que repetir:** cómo se construye un estilo (microservicios en .NET y AWS), resiliencia, seguridad de aplicaciones y DevOps. El curso nuevo enseña a decidir; los existentes enseñan a construir.
- Advertencia: «no se halló» significa que no apareció en páginas públicas el 02-12-2026. No prueba que no exista.

## A.4 Cómo llegar a 20 matrículas

### Antes del embudo: dos datos por aclarar

1. Los términos y condiciones publicados dicen «El cupo máximo para cada curso es de 20 espacios» [V: F2]. Usted indica un mínimo de 20 y Microservicios 1 tuvo 32 personas. Si el máximo fuera real, el mínimo y el máximo coincidirían.
2. La base de 8.000 es acumulada y de 2020 según la única cifra pública [S: F18]. El CPIC tiene el conteo de activos [V: F16].

### Punto de referencia real

Microservicios 1 tuvo 32 matrículas: el 0,40 % de 8.000. Para abrir con 20 hace falta el 0,25 %. El curso nuevo necesita rendir el 62 % de lo que rindió un curso suyo de tema más estrecho.

Referencia de volumen: si las 48 fichas visibles abrieron con 20 a 32 personas, el CPIC tuvo entre 960 y 1.536 matrículas en unos 13 meses [E; cota superior, porque hay cursos que no abren y personas que repiten].

### Embudo con supuestos explícitos

| Paso | Supuesto | Conservador | Base | Optimista |
|---|---|---|---|---|
| Personas colegiadas activas | Por confirmar | 8.000 | 8.000 | 8.000 |
| Perfil afín (decide o influye en diseño, tres años o más) | 20 %, 27 %, 32 % | 1.600 | 2.160 | 2.560 |
| Ve el anuncio al menos una vez (boletín semanal, redes, WhatsApp) | 25 %, 35 %, 45 % | 400 | 756 | 1.152 |
| Abre la ficha del curso | 12 %, 15 %, 20 % | 48 | 113 | 230 |
| Se anota en la lista de interés o pide información | 30 %, 35 %, 40 % | 14 | 40 | 92 |
| Matricula y paga | 40 %, 45 %, 50 % | **6** | **18** | **46** |
| Más: exalumnos de sus cursos (150 contactables; 5 %, 8 %, 12 %; se descuenta la mitad por traslape) | Lista caliente | +4 | +6 | +9 |
| Más: cupos pagados por instituciones o empresas | Gestión directa | 0 | +4 | +10 |
| Más: no colegiados (ISACA, estudiantes, público) | Convenios | 0 | +1 | +3 |
| **Total** | | **10** | **29** | **68** |

Todos los porcentajes son estimaciones propias [E]; ninguno proviene de datos del Colegio. Sensibilidad: con 6.000 activos en lugar de 8.000, el escenario base baja de 29 a 24. Con el canal frío solo (18), el curso no abre. **La diferencia entre abrir y no abrir la hacen los exalumnos y los cupos institucionales.**

### Tácticas concretas

| Táctica | Cómo se hace | Qué aporta |
|---|---|---|
| Lista de interés antes de abrir | Formulario del CPIC con tres campos: sector, quién pagaría y día preferido. Se abre tres semanas antes de la matrícula. | Mide la demanda sin compromiso y da el dato para la regla de apertura. |
| Exalumnos | El CPIC envía el aviso a quienes llevaron Microservicios I a IV, Blindaje, SQL Server y Power BI. Debe enviarlo el Colegio, porque los datos se dieron para «fines internos del CPIC» [V: F2]. | Lista caliente; son quienes ya confían en el instructor. |
| Aviso dentro de Microservicios III (enero y febrero de 2027) | Cinco minutos al cierre de una sesión y enlace a la lista. | Público exacto: quien construye microservicios y quiere decidir. |
| Conversatorio gratuito previo | Ver el experimento más abajo. | Demuestra el valor y llena la lista. |
| Que el empleador pague | Una «carta para la jefatura» de una página con el entregable, las horas y el costo; factura electrónica del CPIC (hay que pedirla el mismo mes del pago) [V: F3]. | Quita la barrera del bolsillo en el sector privado. |
| Aviso claro al funcionario | Si paga usted, puede tramitar el reconocimiento como participación; si paga la institución, no da puntos [V: F29]. | Evita reclamos y da confianza. |
| Cohortes in house | Oferta por el canal de «solicitudes institucionales» del CPIC a instituciones y entidades con modernización en curso o reguladas: bancos, cooperativas, aseguradoras, municipalidades grandes, áreas de TI de ministerios. Horario diurno, dos sesiones por semana durante tres semanas. Las instituciones ya compran capacitación así [S: F63]. | Un solo cliente llena media cohorte. |
| Caso real de una institución | Una voz invitada de 10 minutos en la sesión 6 (arquitecto de una institución o de un banco). | Credibilidad y difusión por la red del invitado. |
| Preventa con cupo asegurado | Quien esté en la lista recibe 72 horas de matrícula anticipada. | Convierte interés en pago. |
| Horario | De 6:30 a 9:30 p. m., martes o miércoles. Evitar el jueves, donde ya coinciden tres cursos del CPIC a inicios de 2027 [V: F4, F7, F20]. Evitar Semana Santa (del 22 al 26 de marzo de 2027, según cálculo de calendario), las dos primeras semanas de julio y diciembre. | Menos choques internos. |
| Alianza con ISACA Costa Rica | El convenio ya da una tarifa propia (₡50.000) [V: F3]. Difusión cruzada con su público de auditoría y gobierno. | Público regulado. |
| Comisiones del CPIC | Copatrocinio del conversatorio con la Comisión de Software; difusión por las seis comisiones regionales (el curso es virtual) [V: F9]. | Alcance fuera del Valle Central. |
| Cámaras | CAMTIC para empresas TIC locales [S: F55]. | Segmento privado. |
| Muestra pública | Publicar un expediente de arquitectura de ejemplo, ficticio, como descarga. | La gente ve lo que va a producir. |
| Venga con un colega | Invitar a matricular en pareja del mismo equipo. | Mejora la práctica y duplica la matrícula por contacto. |
| Programa de 40 horas | Anunciar desde el inicio que habrá un segundo módulo y certificado global, si el CPIC lo aprueba. | Motivador fuerte en el sector público [V: F28]. |

### Experimento de validación barato

**Conversatorio gratuito de 60 minutos por los canales del CPIC**, que ya tiene ese formato [V: F8].

- Título de trabajo: «¿Arranque único o por etapas? Lo que dos megaproyectos públicos enseñan sobre decisiones de arquitectura».
- Contenido: 25 minutos con los casos documentados por la Contraloría y la prensa, 15 minutos con una decisión que los asistentes votan, 10 minutos de preguntas y 10 minutos para presentar el curso y la lista.
- Costo: una hora del instructor y la difusión del Colegio.
- Qué se mide: inscripciones, asistencia en vivo y tres preguntas al cierre (¿matricularía el curso en la fecha propuesta a ₡13.260?, ¿sector?, ¿quién paga?).

| Resultado | Lectura | Acción |
|---|---|---|
| 150 o más inscripciones, 60 o más asistentes, 45 o más «sí» y 50 o más en la lista | Demanda suficiente | Abrir matrícula. |
| Entre 25 y 44 «sí» | Demanda dudosa | Abrir solo con un compromiso institucional escrito de ocho cupos o más. |
| Menos de 25 «sí» | Demanda insuficiente | No abrir en abierto; ofrecer solo in house y revisar el nombre y el enfoque. |

Los umbrales salen del embudo: con una conversión de 40 % a 45 % de la lista al pago, hacen falta unas 50 personas en la lista para esperar 20 matrículas [E].

### Regla de «abrir / no abrir»

| Momento | Condición | Decisión |
|---|---|---|
| Día −21 | Lista de interés con 50 o más personas, o con 35 o más y un compromiso institucional de ocho cupos | Se abre la matrícula. |
| Día −21 | Menos de 35 en la lista | No se abre. Se hace un segundo conversatorio o se pasa a in house. |
| Día −7 | 20 o más matrículas pagadas | El curso abre. |
| Día −7 | Entre 15 y 19 pagadas, con cupos institucionales en trámite que completen 20 | Decide Educación Continua. |
| Día −7 | Menos de 15 pagadas | Se pospone un ciclo. |
| Después de dos intentos fallidos | — | El curso queda solo como oferta in house. |

## A.5 Bifurcaciones de diseño

### Bifurcación 1: un curso general o dos (sector público y sector privado)

| Opción | Pros | Contras |
|---|---|---|
| A. Un curso mixto con un caso de dos carriles | Junta toda la base para alcanzar 20; convierte la mezcla en una práctica (la negociación de la sesión 4); cada sector aprende las restricciones del otro, que es lo que pasa al integrar. | Más cuidado en el diseño del caso; el carril privado puede sentir que hay «mucha norma del Estado». |
| B. Dos ediciones separadas | Mensaje más directo a cada público. | Parte la base en dos; con el estimado de 45 % a 55 % de sector público, la edición privada difícilmente llega a 20. |
| C. Un curso abierto mixto y variantes in house | Mantiene el quórum en abierto y da profundidad sectorial donde hay un cliente que paga. | Dos productos que mantener. |

**Recomendación: A para la oferta abierta y C como segundo paso.** Mismas plantillas en los dos carriles; solo cambia la hoja de restricciones.

### Bifurcación 2: una sola plataforma tecnológica o neutral

| Opción | Pros | Contras |
|---|---|---|
| A. Neutral del todo, sin plataforma | Coherente con la neutralidad tecnológica del CNTD [V: F35]; sirve a cualquier equipo. | Los ejemplos quedan abstractos; incumple la regla de «una plataforma por edición» si cada quien usa la suya. |
| B. Decisiones neutrales y ejemplos en una sola plataforma por edición (.NET y SQL Server en la primera) | Concreta sin amarrar; es su especialidad; el catálogo del CPIC muestra un público con esa base (cuatro módulos de microservicios en .NET, Blindaje en ASP.NET, .NET MAUI, SQL Server y Power BI) [V: F1]. | Quien trabaja en Java u Oracle puede sentirse fuera; hay que decir con claridad que no se programa. |
| C. Curso atado a una nube (Azure o AWS) | Se alinea con AZ-305 o AWS SAA, que el mercado pide [V: F52]. | Choca con la neutralidad en el sector público; compite con la preparación de certificaciones; deja fuera a quien no está en la nube. |

**Recomendación: B.** La nube de un proveedor queda para un curso posterior de la línea. Una edición con Java y PostgreSQL u Oracle se abre si la lista de interés lo pide.

### Bifurcación 3: nivel 1 y nivel 2, como «Microservicios 1 a 4»

| Opción | Pros | Contras |
|---|---|---|
| A. Un solo curso de 20 horas | Menos riesgo y menos preparación. | No alcanza las 30 horas de aprovechamiento [V: F28]; deja temas fuera. |
| B. Nivel 1 ahora y nivel 2 condicionado a la cohorte; el par como programa de 40 horas | Permite el certificado global de 40 horas; el nivel 1 cabe porque lo difícil pasa al nivel 2; se decide con datos. | El nivel 2 depende de la cohorte; hay que confirmar que el CPIC emita el certificado global. |
| C. Diseñar y anunciar ya dos o más niveles | Imagen de línea completa. | Preparación sin demanda probada; mismo error de carga que la ruta ya corrigió. |

**Recomendación: B.** Regla: el nivel 2 se abre si el nivel 1 deja 25 o más personas aprobadas entre una o dos cohortes.

### Bifurcación 4: cuánta IA sin pisar la ruta

| Opción | Pros | Contras |
|---|---|---|
| A. Ninguna | Cero traslape. | Irreal: la gente ya la usa; se pierde un gancho. |
| B. Uso opcional y declarado, más 10 minutos de panorama en la sesión 6 | Realista; remite a la ruta; no se enseña ni se evalúa IA. | Hay que escribir la regla con claridad. |
| C. Una sesión completa de arquitecturas con IA | Atractiva. | Pisa APIs de IA N2 (agentes, MCP, mínimo privilegio) y Gobernanza. |
| D. Arquitectura asistida por IA (generar ADR con un asistente) | Atractiva y rápida. | Pisa la sesión 5 del Curso 1 (README y ADR desde fuentes verificables). |

**Recomendación: B.** Regla para la ficha: «Se evalúa la decisión, no la redacción. Quien use un asistente lo declara en una línea, con la misma nota de uso que enseña el Curso 1».

### Bifurcación 5: referencia a certificaciones

| Opción | Pros | Contras |
|---|---|---|
| A. Sin referencia | Sin riesgo de marca. | Pierde un motivador. |
| B. Afinidad temática declarada, sin usar el currículo | Da orientación; honesto. | Menos atractivo que «prepara para…». |
| C. Buscar licencia o acreditación de iSAQB para el CPIC | Sería único en el país. | Costo y plazo desconocidos [NV]; ata el temario a un currículo de 1.080 minutos que no deja espacio para el contexto costarricense. |

**Recomendación: B ahora; explorar C después de dos cohortes.**

## A.6 Línea «aceleración del desarrollo usando IA»

### A.6.1 Opinión franca, con el propósito ya aclarado

El propósito aclarado es: un **curso único de 20 horas** para profesionales que **no** van a llevar la ruta de IA completa, con lo mejor de esos módulos destilado y aplicado a acelerar desarrollos reales. Con ese propósito, **sí conviene como curso aparte**. Deja de ser un noveno módulo y pasa a ser una salida alterna. Pero conviene solo con tres candados:

1. **El choque más fuerte no es con la ruta, es con el catálogo.** El CPIC ya ofrece «Aplicaciones con IA codex» (20 horas, jueves del 12 de noviembre al 17 de diciembre de 2026), cuyo objetivo declara «acelerando los ciclos de desarrollo», y ofreció «Desarrollo de Software con IA: De la Especificación al Código» en mayo y junio de 2026 [V: F1, F6]. Un tercer curso con la misma promesa en doce meses confunde al gremio y reparte la matrícula. La diferenciación tiene que verse en el nombre y en la primera línea de la ficha.
2. **Tiene que alimentar la ruta, no vaciarla.** El sustituto natural de este curso es «Curso 1 más Desarrollo con agentes N1» (40 horas). Sin un puente, parte de ese público elegirá las 20 horas. Con un puente bien definido, el curso puede llenar Desarrollo N2, que hoy depende de «la cohorte que deje el nivel 1» [F76].
3. **Independencia respecto del estudio propuesto a la Junta.** El curso trata de prácticas de ingeniería y de medición con fuentes públicas. No debe usar el vocabulario, las escalas ni, más adelante, los resultados del estudio (anexo 2).

Hay además un riesgo de capacidad: usted ya sostiene Microservicios I a IV y Blindaje, y tiene en propuesta ocho módulos de IA y la línea de arquitectura. Cada curso nuevo exige construir un caso. Por eso este curso va **después** de Arquitectura 1 y comparte universo de caso con él.

### A.6.2 En qué se diferencia de lo que el CPIC ya tiene

| Aspecto | «Aplicaciones con IA codex» (existente) [V: F6] | Ruta de IA: Curso 1 + Desarrollo N1 (propuesta) [F76] | **Aceleración con IA para equipos (este curso)** |
|---|---|---|---|
| Horas | 20 | 40 | 20 |
| Punto de partida | Una aplicación nueva: interfaz, lógica, base de datos, despliegue | Caso «Mesa de Servicio» y un repositorio base | Un sistema existente con código heredado |
| Herramienta | Un producto | La de referencia de la ruta | Una de referencia por edición; prácticas portables |
| Unidad de cambio | La persona | La persona (N1) y el equipo (N2) | El equipo: acuerdo, PR y plan de 30 días |
| Evidencia de resultado | Prueba didáctica por clase y examen de conocimientos | Productos por sesión y proyecto | Medición antes y después con dos indicadores |
| Público | Profesionales que quieren desarrollar con IA | Todo profesional de TI y luego desarrolladores | Desarrolladores con experiencia y líderes técnicos |

El temario de «Desarrollo de Software con IA: De la Especificación al Código» no se pudo consultar [NV]. Antes de proponer el curso hay que leerlo y hablar con Educación Continua.

### A.6.3 Tabla de destilado: módulo de la ruta → qué se toma → qué se deja fuera a propósito

| Módulo de la ruta | Qué se destila | Dónde queda | Qué se deja fuera a propósito |
|---|---|---|---|
| Curso 1 | La regla «qué dato puede ir a qué herramienta» con la configuración de privacidad; el ciclo planificar, implementar, verificar. | Sesión 1 | Anatomía del prompt, JSON con esquema, prompts para datos y logs, documentación con trazabilidad, prueba de inyección, política de cinco cláusulas. |
| Desarrollo N1 | El núcleo del curso: archivo de contexto del proyecto (AGENTS.md mínimo), pruebas primero sobre heredado, refactorización protegida y revisión con criterios. | Sesiones 2, 3 y 4 | Agente en la terminal, reglas y permisos por carpeta, y la profundidad de cada práctica. |
| Desarrollo N2 | Dos piezas: la lista de verificación del PR y una línea base reducida a dos indicadores (tiempo de ciclo y retrabajo). | Sesiones 5 y 6 | Pipeline de CI, análisis estático, detección de secretos, skills, hooks y las cuatro métricas DORA completas. |
| APIs de IA N1 | Nada práctico. Diez minutos de panorama: cuándo conviene una API en lugar del asistente. | Panorama de la sesión 4 | Todo: llamadas a la API, esquemas, uso de herramientas, embeddings, RAG y evaluación. |
| APIs de IA N2 | Nada práctico. Diez minutos de panorama: qué es MCP y por qué exige mínimo privilegio. | Panorama de la sesión 6 | Todo: bucle de agente, servidor MCP, sandbox, OWASP agéntico, trazas. |
| Gobernanza N1 | Una página: acuerdo de trabajo del equipo con cinco reglas (datos, revisión humana, registro, etiqueta de uso y licencias). | Sesión 5 | CNTD capítulo 7, inventario y clasificación de sistemas, SEVRI, política institucional, informe de transparencia. |
| Gobernanza N2 | Nada. | — | Todo. |
| IA para datos | Una práctica acotada: revisar SQL heredado con el esquema como contexto y corregir un procedimiento con SQL dinámico. | Sesión 4 | Datos sintéticos, seudonimización, notebooks, validación estadística, Power BI y DAX. |

### A.6.4 A quién va dirigido y a quién no

**Sí va dirigido a:**

- Desarrolladores con dos años o más y líderes técnicos que ya usan un asistente de código, o cuyo equipo lo usa, y necesitan resultados medibles este trimestre.
- Quien debe responder a su jefatura si la IA está sirviendo en su equipo, con datos propios.
- Equipos pequeños (dos o tres personas del mismo equipo matriculadas juntas) y cohortes in house.

**No va dirigido a:**

| Si la persona… | Le conviene |
|---|---|
| Piensa llevar la ruta completa | Empezar por el Curso 1. Este curso no la sustituye. |
| Nunca ha usado un asistente o no programa | Curso 0 o Curso 1. |
| Quiere dominar agentes en terminal, permisos, CI, skills y hooks | Desarrollo N1 y N2. |
| Quiere construir productos con APIs, RAG o agentes | APIs de IA N1 y N2. |
| Es jefatura, auditoría o seguridad y no programa | Gobernanza N1. |
| Trabaja en analítica y BI | IA para datos. |
| Ya aprobó Desarrollo N1 | No lo necesita: repetiría cerca del 60 % de las prácticas [E]. |

### A.6.5 Cómo evitar que le quite matrícula a la ruta y cómo hacer que la alimente

| Medida | Detalle | Qué hay que confirmar |
|---|---|---|
| Mensaje en la ficha | «Salida alterna de la ruta de IA. Si piensa llevar la ruta, empiece por el Curso 1». | — |
| Prerrequisito que separa públicos | Git, un lenguaje de la plataforma de la edición y uso previo de un asistente. El Curso 1 no pide Git. | — |
| **Puente a Desarrollo N2** | Quien apruebe con 80 o más puede matricular Desarrollo N2 sin Desarrollo N1, si completa un módulo puente asincrónico de dos horas (agente en la terminal y permisos). | Aprobación del CPIC y ajuste del prerrequisito de Desarrollo N2. |
| Sin convalidación del Curso 1 | Este curso cubre una sola sesión del Curso 1. No da acceso a Gobernanza N1, APIs N1 ni IA para datos. | — |
| Continuidad | Cupo prioritario en el siguiente Desarrollo N2. Para colegiados el descuento pesa poco (₡13.260); para público general, un 10 % a 20 % de continuidad sí pesa. | Política de descuentos del CPIC [NV]. |
| Calendario | No abrir en el mismo trimestre que Desarrollo N1 ni que los cursos de desarrollo con IA de otros instructores. | Calendario de Educación Continua. |
| Medir la sustitución | Pregunta en la matrícula: «¿Pensaba llevar la ruta de IA?». Si más del 40 % de la primera cohorte responde que sí, se revisa el posicionamiento [E]. | — |
| Decisión de fondo | Con este curso en el catálogo, el camino de desarrollo queda en dos vías: ruta completa (Curso 1 → N1 → N2) o salida alterna (Aceleración → puente → N2). Hay que aceptar que Desarrollo N1 perderá parte de su público y que este curso será el producto de volumen. | Decisión suya. |

### A.6.6 Ficha abreviada del curso de aceleración

**Datos generales**

| Campo | Contenido |
|---|---|
| Nombre (provisional) | «Aceleración del desarrollo con IA para equipos: del pendiente al cambio revisado, sobre un sistema existente» |
| Horas | 20 h: 6 sesiones sincrónicas de 3 h (6:30 a 9:30 p. m.), virtual, más 2 h asincrónicas (30 minutos de entorno y 90 minutos de borrador del informe final) |
| Para quién | Desarrolladores con dos años o más y líderes técnicos que ya usan un asistente de código y quieren resultados en su equipo sin llevar una ruta |
| Prerrequisito | C# (plataforma de la primera edición), Git básico (clonar, rama, commit, push) y haber usado un asistente de código. Prueba de verificación de 10 minutos, 72 horas antes de la sesión 1 |
| Requisitos técnicos | VS Code; SDK de .NET 10 instalado por usuario, sin permisos de administrador; cuenta personal de GitHub; asistente de referencia según el kit gratuito de la ruta (verificado el 28-09-2026; se repite la prueba una semana antes de cada edición) [F76]; carril de respaldo institucional con copiar y pegar; solo datos sintéticos; entrenamiento desactivado. No exige servidor de bases de datos, claves de API ni suscripciones |
| Objetivos (5) | 1) Aplicar la regla de datos y dejar evidencia de la configuración de privacidad. 2) Escribir el archivo de contexto del proyecto y especificar una tarea verificable. 3) Proteger un cambio en código heredado con pruebas de caracterización y refactorizar sin romperlas. 4) Revisar un cambio asistido con una lista de verificación y abrir un PR pequeño y trazable. 5) Medir el antes y el después con dos indicadores y proponer un plan de adopción de 30 días |
| Entregable final | «Expediente de aceleración»: archivo de contexto, pruebas, registro de revisión, PR, acuerdo de equipo, informe de una página con el antes y el después, y plan de 30 días |
| Credencial afín | GH-300 (parcial), la misma que hereda Desarrollo N1 en la ruta [F76]. Sin promesa de preparación |
| Lanzamiento | Un ciclo después de Arquitectura 1 |

**Temario de seis sesiones** (máximo tres conceptos, una herramienta nueva por sesión, plantilla o código base en cada práctica, 10 minutos de panorama, un producto)

| Sesión | Tema grande | Conceptos centrales | Herramienta nueva | Producto de la sesión | Panorama no evaluado y dónde se practica |
|---|---|---|---|---|---|
| S0 (asincrónica, 30 min) | Entorno | — | — | Cuatro capturas: repositorio abierto, pruebas en verde, asistente activo y entrenamiento desactivado | — |
| S1 | Reglas del juego y línea base | Qué dato puede ir a qué herramienta; planificar, implementar, verificar; línea base de una tarea | Asistente de código en el IDE, en modo de pregunta o edición | Evidencia de configuración y línea base: una tarea pequeña sin asistente y otra con asistente, cronometradas | Planes empresariales y modelos locales → Curso 1 |
| S2 | Contexto del proyecto | Por qué falla un asistente sin contexto; archivo de instrucciones mínimo (comandos, convenciones, límites y decisiones); tarea con criterios de aceptación | Ninguna | Archivo AGENTS.md del repositorio y una tarea especificada | Reglas por carpeta, permisos y agente en la terminal → Desarrollo N1 |
| S3 | Pruebas primero sobre código heredado | Prueba de caracterización; generar pruebas y comprobar que fallan cuando deben; refactorización protegida | Modo agente del IDE, con tope de solicitudes | Cinco pruebas en verde y una refactorización con registro | Análisis estático y detección de secretos → Desarrollo N2 |
| S4 | Revisar antes de aceptar: código y SQL | Lista de revisión de tres puntos; fallas típicas del código generado (SQL dinámico concatenado, paquetes inexistentes, secretos); pedir crítica, no aprobación | Ninguna | Registro de revisión con un procedimiento almacenado corregido | Datos sintéticos y BI → IA para datos; cuándo usar una API → APIs N1 |
| S5 | Del cambio individual al equipo | PR pequeño con descripción verificada; lista de verificación del PR; acuerdo de trabajo de cinco reglas | Plantilla de PR en GitHub | PR abierto con la plantilla completa y acuerdo de equipo de una página | CI, hooks y skills → Desarrollo N2; CNTD capítulo 7 e inventario → Gobernanza N1 |
| S6 | ¿Aceleró o no? Medir y decidir | Comparar contra la línea base; plan de adopción de 30 días | Ninguna | Informe de una página con el antes y el después y plan de 30 días, revisados por pares en salas de 4 o 5 | Las cuatro métricas DORA → Desarrollo N2; MCP y mínimo privilegio → APIs N2 |

Carga: 17 conceptos centrales (2,8 por sesión), 3 herramientas nuevas, una plataforma (.NET), un solo repositorio. La medición del antes y el después es indicativa (una persona, pocas tareas): enseña el hábito y el método, no prueba un porcentaje de mejora.

**Presupuesto de minutos (150 planificados y 30 de margen por sesión)**

| Sesión | Arranque | Conceptos | Demostración | Práctica | Puesta en común o pares | Panorama | Cierre | Planificado | Margen | Total |
|---|---|---|---|---|---|---|---|---|---|---|
| S1 | 15 | 40 | 15 | 50 | 10 | 10 | 10 | 150 | 30 | 180 |
| S2 | 5 | 40 | 15 | 55 | 15 | 10 | 10 | 150 | 30 | 180 |
| S3 | 5 | 35 | 20 | 60 | 10 | 10 | 10 | 150 | 30 | 180 |
| S4 | 5 | 40 | 15 | 55 | 15 | 10 | 10 | 150 | 30 | 180 |
| S5 | 5 | 40 | 15 | 55 | 15 | 10 | 10 | 150 | 30 | 180 |
| S6 | 5 | 25 | 10 | 40 | 45 | 10 | 15 | 150 | 30 | 180 |
| **Total** | 40 | 220 | 90 | 315 | 110 | 60 | 65 | **900** | **180** | **1.080** |

**Caso integrador costarricense (ficticio).** «Caso Puente: módulo de solicitudes de Crédito Semilla». Es un módulo en C# de la cooperativa ficticia CoopeSendero R. L., que valida y registra solicitudes de un crédito de fomento. Trae reglas de elegibilidad con condicionales anidados, acceso a datos con SQL concatenado, un procedimiento almacenado en T-SQL con SQL dinámico (se revisa de forma estática), pocas pruebas y una base en archivo para ejecutarlas sin servidor. Los datos son sintéticos. La carpeta de documentación incluye dos ADR del mismo caso de Arquitectura 1, que sirven de contexto al asistente. El encargo del curso es un cambio regulatorio pequeño, de principio a fin: un nuevo tope de monto por cantón y una validación adicional de la identificación (cédula física y DIMEX).

**Evaluación**

| Instrumento | Peso | Tiempo fuera de clase |
|---|---|---|
| Productos de las sesiones 1 a 5 (6 % cada uno, hechos en clase) | 30 % | — |
| Tarea 1: archivo de contexto y tarea especificada para un repositorio propio o para la segunda parte del caso | 15 % | 1,5 h |
| Tarea 2: PR completo con registro de revisión | 15 % | 1,5 h |
| Proyecto final: informe antes y después, plan de 30 días y acuerdo de equipo | 40 % | 1,5 h de borrador asincrónico y 2 a 2,5 h de cierre |
| Preparación (S0) y lecturas breves | — | 1,5 h |

Total fuera de clase: de 8 a 9,5 horas, según el margen que consuman los límites de la herramienta. Aprobación por aprovechamiento con nota de 80 o más (propuesta) y lo que ya exige el CPIC: 80 % de asistencia, tareas completas y encuesta [V: F2].

**Valoraciones (1 a 5)**

| Criterio | Valor | Justificación |
|---|---|---|
| Dificultad | 3 | Pide C#, Git y práctica con herramientas que cambian; a cambio, trae repositorio, plantillas y un solo caso. |
| Urgencia | 3 | La necesidad del mercado es alta: el 66 % de los desarrolladores usa asistentes o agentes en el trabajo, el 73 % de ellos a diario, y solo cerca del 7 % confía en la salida para decisiones importantes [S: F75]; la IA amplifica lo bueno y lo malo del equipo [S: F73]. Se rebaja de 4 a 3 porque el CPIC ya atiende parte de esa necesidad con dos cursos [V: F6]. |

**Precio sugerido.** La tarifa estándar del CPIC para 20 horas: ₡13.260, ₡50.000 y ₡67.000 [V: F3]. Sin costo de herramientas mientras el carril gratuito siga vigente [NV; se verifica antes de cada edición].

**Pros y contras**

| Etiqueta | Pro |
|---|---|
| Participante | Resultado en 20 horas en lugar de 40 a 80; se lleva artefactos que su equipo reutiliza. |
| Participante | Mide con datos propios; la evidencia pública muestra que la percepción engaña: en un ensayo controlado, desarrolladores con experiencia tardaron 19 % más con IA y creían ir más rápido [S: F74]. |
| CPIC | Atiende a quien nunca llevaría ocho módulos y puede llenar Desarrollo N2 por el puente. |
| CPIC | Reutiliza el universo de caso de Arquitectura 1; menos preparación. |
| Sector privado | Trabaja sobre un sistema existente, que es la situación real de la mayoría de los equipos. |
| Sector público | Incluye el carril de respaldo institucional y solo datos sintéticos. |

| Etiqueta | Contra |
|---|---|
| CPIC | Sería el tercer curso de desarrollo con IA en el catálogo; exige coordinación con Educación Continua y con los otros instructores. |
| CPIC | Puede restar matrícula a Curso 1 y Desarrollo N1 si el puente y el mensaje no quedan claros. |
| Participante | Destila; no profundiza. Quien quiera dominio técnico tendrá que seguir en la ruta. |
| Participante | Depende de límites de herramientas gratuitas que cambian en meses; el modo agente consume la cuota más rápido [F76]. |
| Sector público | Los proxys y las políticas institucionales pueden bloquear la herramienta; pasa al carril de respaldo, más lento. |
| CPIC | Es el curso más expuesto a la apariencia de relación con el estudio propuesto a la Junta; hay que documentar su independencia. |

**Motivadores para matricular**

1. Resultados en el equipo este trimestre: un cambio real, medido antes y después.
2. Una respuesta con datos a la pregunta de la jefatura: ¿nos está sirviendo la IA?
3. Un solo curso de 20 horas.
4. Artefactos listos para usar el lunes: archivo de contexto, lista de verificación, acuerdo de equipo y plan de 30 días.
5. Precio de colegiado.
6. Puerta abierta a Desarrollo N2 para quien quiera más.

### A.6.7 Lo que no entra, aunque sea «lo mejor»

El riesgo de este curso es el mismo que hundió la versión 2 del Curso 1: querer meterlo todo. Queda fuera, por diseño: agentes en la terminal, MCP, RAG, llamadas a APIs, CI, análisis estático, skills y hooks, modelos locales, comparación de herramientas, política institucional y CNTD capítulo 7. Todo eso aparece solo como panorama de 10 minutos con el nombre del módulo donde se practica. Regla de control: si un tema nuevo entra, otro sale.

### A.6.8 Coherencia entre las dos líneas

| Pregunta | Respuesta |
|---|---|
| ¿Se recomiendan juntas? | Sí, como «decidir bien» (Arquitectura 1) y «entregar rápido con controles» (Aceleración). Ninguna es prerrequisito de la otra. Para una misma persona, el orden natural es Arquitectura 1 y luego Aceleración, porque los ADR sirven de contexto al asistente. |
| ¿Forman un programa? | Suman 40 horas. Si el CPIC emite un certificado global, sería el primer programa con modalidad de aprovechamiento para el sector público sin esperar a Arquitectura 2 [V: F28, art. 23; confirmación del CPIC pendiente]. |
| ¿Cuál se lanza primero? | Arquitectura 1. No tiene choque en el catálogo, depende menos de herramientas volátiles y valida al público. Aceleración va un ciclo después. |
| ¿Comparten caso integrador? | Comparten universo («Caso Puente») y no artefactos. Arquitectura 1 trabaja con documentos; Aceleración, con un módulo de código del mismo caso que incluye dos ADR. Quien lleve los dos reconoce el caso; quien lleve uno no necesita el otro. |
| ¿Y Desarrollo N1 de la ruta? | Puede usar el mismo repositorio con ramas y encargos distintos. Ahorra preparación; a cambio, quien lleve Aceleración y luego N1 verá el mismo código. Es decisión suya. |

Calendario sugerido [E], sujeto al de Educación Continua:

| Momento | Actividad |
|---|---|
| Enero y febrero de 2027 | Conversatorio de validación de Arquitectura 1 y lista de interés; aviso dentro de Microservicios III. |
| Abril y mayo de 2027 | Arquitectura 1, primera cohorte, si pasa la regla de apertura. |
| Tercer trimestre de 2027 | Aceleración con IA, primera cohorte, si no coincide con Desarrollo N1 ni con los cursos de otros instructores. |
| Cuarto trimestre de 2027 | Segunda cohorte de Arquitectura 1 o primera in house; decisión sobre Arquitectura 2. |

### A.6.9 Complementos que no chocan

Estas ideas eran las alternativas antes de la aclaración. Siguen sirviendo como piezas futuras:

| Idea | Dónde encaja |
|---|---|
| Arquitectura para equipos que usan IA (ADR como contexto, límites de módulos, pruebas de arquitectura) | Arquitectura 2 |
| Ingeniería de plataforma y plantillas («caminos dorados») | Curso de especialización de la línea de arquitectura, o parte de Arquitectura 2 |
| Medición de productividad | Conversatorio gratuito de entrada y sesión 6 de Aceleración |
| Adopción de IA para líderes técnicos | Variante in house de Aceleración |

---

# PARTE B. Alcance final del curso de arquitectura

Mismo formato y mismas reglas de diseño que la ruta de IA: un tema grande por sesión, máximo tres conceptos centrales, máximo una herramienta nueva por sesión, una plataforma por edición, plantilla o código base en cada práctica, 10 minutos de panorama no evaluado y un producto por sesión [F76].

## B.1 Datos generales

| Campo | Contenido |
|---|---|
| Nombre propuesto | **«Arquitectura de Software 1: decidir, documentar y defender»**. Subtítulo: «Casos y restricciones de instituciones públicas y empresas privadas de Costa Rica». El nombre provisional completo queda como subtítulo porque es largo para el catálogo. |
| Horas | 20 h: 6 sesiones sincrónicas de 3 h (6:30 a 9:30 p. m.), virtual, más 2 h asincrónicas (30 minutos de preparación y 90 minutos de borrador del expediente). |
| Para quién | Desarrolladores con experiencia, líderes técnicos, analistas sénior, diseñadores de bases de datos, jefaturas de desarrollo y arquitectos en funciones. En general, quien toma, propone o defiende decisiones técnicas ante una jefatura, una auditoría o un proceso de contratación. |
| Para quién no | Quien busca aprender a programar microservicios (Microservicios I a IV del CPIC), quien se prepara para una certificación de nube, y quien empieza su carrera. |
| Prerrequisito | Tres años o más construyendo o manteniendo software en equipo, en cualquier lenguaje. Leer diagramas de cajas y flechas y SQL básico. No se programa durante el curso y no se exige Git. |
| Requisitos técnicos | Equipo con navegador actual, micrófono y conexión estable. Herramienta de diagramas diagrams.net, en línea o de escritorio, con la plantilla del curso (disponibilidad y condiciones por verificar una semana antes [NV]). Un editor de texto para Markdown y una hoja de cálculo. Correo personal: el CPIC advierte que el institucional puede limitar el acceso [V: F2]. No requiere permisos de administrador, Docker, nube ni cuentas de pago. Prueba de verificación de 10 minutos, con dos capturas, 72 horas antes de la sesión 1. |
| Plataforma de la edición | .NET 10 y SQL Server 2019 o superior, solo en ejemplos y demostraciones. Las decisiones se escriben sin marcas. |
| Objetivos (5) | 1) Representar el contexto de un sistema e identificar sus interesados y sus restricciones técnicas, organizacionales y normativas. 2) Redactar y priorizar escenarios medibles de atributos de calidad, con un presupuesto de disponibilidad y costo. 3) Elegir un estilo arquitectónico y justificarlo en un ADR con opciones y consecuencias. 4) Diseñar la integración con sistemas de otra organización cuidando identidad, datos personales y acoplamiento. 5) Plantear un plan de modernización por etapas con criterios de avance y de reversa, y defender la arquitectura ante pares con un registro de riesgos. |
| Entregable final | **Expediente de arquitectura** de 8 a 10 páginas: contexto, restricciones, escenarios, ADR 001 y 002, ficha de integración, plan de modernización, registro de riesgos y resumen ejecutivo de una página. |
| Credencial afín | iSAQB CPSA-F, con afinidad temática parcial. El curso no está acreditado, no usa el currículo de iSAQB y no prepara para el examen [V: F66]. Complementos externos: AZ-305 o AWS Solutions Architect para nube. |
| Lanzamiento | Abril y mayo de 2027, si pasa la regla de apertura. Repetición según la lista de interés. |

## B.2 Temario de seis sesiones

**Estructura y carga**

| Sesión | Tema grande | Conceptos centrales (máximo 3) | Herramienta nueva (máximo 1) | Plantilla o base | Producto de la sesión |
|---|---|---|---|---|---|
| S0 (asincrónica, 30 min) | Preparación | — | — | Expediente del caso (6 páginas) y formulario de cinco preguntas | Dos capturas (plantilla de diagrama y hoja de escenarios abiertas) y el carril elegido |
| S1 | Qué decide un arquitecto: contexto, interesados y restricciones | Arquitectura como decisiones caras de revertir; interesados y preocupaciones; restricciones frente a requisitos | diagrams.net con plantilla C4 | Diagrama de contexto a medio llenar y hoja de restricciones del carril | Diagrama de contexto y ocho restricciones clasificadas, con la norma de origen |
| S2 | Atributos de calidad medibles y lo que cuestan | Escenario de calidad (estímulo, respuesta y medida); priorización por valor y riesgo; disponibilidad y costo: lo que cuesta cada «nueve» | Ninguna | Hoja de escenarios con dos ejemplos y calculadora de minutos de caída | Seis escenarios priorizados y presupuesto de disponibilidad y costo |
| S3 | Estilos y decisiones: del monolito modular a los servicios, y el ADR | Estilos como respuesta a escenarios; límites, acoplamiento y cohesión; el ADR | Plantilla de ADR en Markdown | ADR con contexto precargado y diagrama de contenedores a medio llenar | ADR 001 (estilo base) con su diagrama de contenedores |
| S4 | Integración e interoperabilidad: el sistema no vive solo | Estilos de integración y su efecto en disponibilidad y acoplamiento; contrato de integración y versionado; identidad, confianza y mínimo dato entre organizaciones | Ninguna | Ficha de integración | Ficha de integración acordada entre un equipo del carril público y uno del privado |
| S5 | Modernizar sin apagar: heredados y transición por etapas | Evaluar el heredado por valor, riesgo y soporte; encapsular, estrangular por etapas o reemplazar; plan de transición con convivencia de datos y criterios de avance y de reversa | Ninguna | Inventario de dependencias ya extraído y plantilla del plan | Plan de modernización en tres etapas |
| S6 | Evaluar y defender la arquitectura | Evaluación ligera por escenarios (riesgos, puntos sensibles y compromisos); comunicar la decisión a quien no es técnico | Ninguna | Registro de riesgos, plantilla de resumen y lista de cotejo para pares | Registro de cinco riesgos, resumen ejecutivo y borrador del expediente revisado por pares |

Carga total: **17 conceptos centrales (2,8 por sesión)**, igual que el Curso 1 en su versión 4 y por debajo de Microservicios 1 (4,2); **2 herramientas nuevas**; una plataforma; un caso.

**Demostración, panorama y gancho costarricense**

| Sesión | Se demuestra (instructor) | Panorama de 10 minutos, no evaluado, y dónde se practica | Gancho para el sector público | Gancho para el sector privado |
|---|---|---|---|---|
| S1 | De un caso público a su lista de decisiones: qué se decidió, quién y con qué restricción | Certificaciones y marcos (iSAQB, TOGAF, nube): fuera de la línea; arquitectura empresarial: posible curso futuro | CNTD 2026, capítulos 2 a 6, como fuente de restricciones; marco de gestión de TI de cada institución [V: F35; S: F38] | CONASSIF 5-24: arquitectura alineada al negocio y perfil tecnológico [V: F37] |
| S2 | De «debe ser rápido y seguro» a tres escenarios; 99,99 % equivale a unos 53 minutos de caída al año, 99,9 % a casi 9 horas y 99 % a 3,7 días | SLO y presupuestos de error: Microservicios III del CPIC; ISO/IEC 25010: lectura | El principio de 99,99 % del capítulo 4 del CNTD; los «criterios de funcionalidad y desempeño» del Decreto 45763 [V: F35; S: F42] | Costo de la nube y acuerdos de nivel de servicio con clientes |
| S3 | El mismo caso con dos estilos: qué escenario gana y cuál pierde | Construir microservicios: Microservicios I a IV; diseño guiado por el dominio: Arquitectura 2 | Neutralidad tecnológica: la decisión se escribe sin marcas [V: F35] | Tamaño del equipo y velocidad de entrega |
| S4 | Un caso público de interfaces incompletas en un arranque [S: F46] | Pasarela de API, BFF y sagas: Microservicios II; MCP y agentes: APIs de IA N2 | CNTD, capítulos 2 y 5; firma digital (Ley 8454) [V: F35; S: F49] | Ley 8968 y el proyecto 25.826 (cifrado y aviso en 72 horas); tercerización en el CONASSIF 5-24 [S: F40; V: F37] |
| S5 | Extracción de dependencias de una base SQL Server con T-SQL; arranque único frente a cuatro etapas en dos casos públicos [S: F45, F46] | Refactorizar código heredado con agentes: Desarrollo N1 de la ruta de IA; patrón estrangulador en microservicios: Microservicios III | El plan por etapas condiciona cómo se contrata (Ley 9986) [S: F43] | Ventanas de cambio, doble operación y fechas de soporte (.NET 8 terminó el 10-11-2026) [V: F50] |
| S6 | Recorrido por un expediente de ejemplo con la rúbrica; voz invitada de 10 minutos | Sistemas con componentes de IA: APIs de IA N2 y Gobernanza N1; pruebas de arquitectura y observabilidad: Arquitectura 2 | Defender ante jefatura, auditoría interna y Contraloría | Comité de arquitectura y auditoría externa de TI [V: F37] |

## B.3 Caso integrador: «Caso Puente: Crédito Semilla» (ficticio)

Es un caso **mixto con dos carriles**. Todo es ficticio; los problemas se inspiran en informes públicos. Antes de publicar hay que verificar que los nombres no coincidan con entidades reales.

| Elemento | Descripción |
|---|---|
| Situación | El Instituto de Fomento Cantonal (IFOCAN), institución pública ficticia, administra «Crédito Semilla», un crédito de fomento para pequeños productores que se coloca por medio de cooperativas. CoopeSendero R. L., cooperativa de ahorro y crédito ficticia y supervisada, recibe las solicitudes, valida identidad e ingresos, consulta la elegibilidad en el IFOCAN, formaliza con firma digital y desembolsa por transferencia. |
| Disparador | Una nueva convocatoria espera 40.000 solicitudes en las primeras 72 horas. El año anterior, el sistema se cayó el primer día. |
| Heredado del carril público | «Semillero»: aplicación web de 2011 en ASP.NET Web Forms sobre .NET Framework, con SQL Server 2014, reglas de negocio en procedimientos almacenados y una carga nocturna por lotes. |
| Heredado del carril privado | Núcleo de crédito de 2014 en .NET Framework con SQL Server 2016, y un portal reciente en la nube. |
| Sistemas externos (ficticios) | Registro de identidad, verificación de firma digital, pasarela de pagos interbancarios y comprobantes tributarios. |
| Restricciones del carril público | CNTD 2026 (capítulos 2 a 6), marco de gestión de TI propio, contratación por SICOP con neutralidad y objeto definido por desempeño, Ley 8968, presupuesto anual y poco personal de planta. |
| Restricciones del carril privado | CONASSIF 5-24 (arquitectura, nube, tercerización, perfil tecnológico y auditoría externa), Ley 8968, costo de la nube, ventanas de cambio y contrato con el IFOCAN. |
| Cómo se trabaja | Cada persona elige un carril en la S0. Las plantillas son las mismas; cambia la hoja de restricciones. En la S4, un equipo de cada carril negocia la integración entre las dos organizaciones. |
| Variante in house | El caso se sustituye por un sistema de la institución, sin datos reales. |

## B.4 Evaluación

| Instrumento | Peso | Cuándo | Tiempo fuera de clase |
|---|---|---|---|
| Productos de las sesiones 1 a 5 (6 % cada uno) | 30 % | En clase; entrega al cierre o en 48 horas | — |
| Tarea 1: completar y priorizar los escenarios del carril y el presupuesto de disponibilidad y costo | 15 % | Después de la S2 | 1,5 h |
| Tarea 2: ADR 002 (integración o datos) | 15 % | Después de la S4 | 1,5 h |
| Expediente de arquitectura: integra y corrige los cinco productos y agrega riesgos y resumen | 40 % | Borrador antes de la S6; entrega hasta siete días después (por confirmar con el CPIC) | 1,5 h de borrador asincrónico y de 2 a 2,75 h de cierre |
| Preparación (S0) y cinco lecturas de 15 minutos | — | Antes de cada sesión | 1,75 h |

- **Tope fuera de clase: de 8,25 a 9 horas**, dentro del rango de 8 a 9,5 horas. Las dos horas asincrónicas certificadas están incluidas.
- **Aprobación por aprovechamiento:** nota de 80 o más (propuesta de este informe) y lo que ya exige el CPIC: 80 % de asistencia, todas las tareas y la encuesta del curso [V: F2]. Quien asista y no alcance la nota recibiría el certificado de participación; el CPIC emite los dos tipos [V: F2], pero la regla exacta está por confirmar.
- **Rúbrica del expediente:** trazabilidad (cada decisión remite a un escenario o a una restricción), 30 %; medibilidad de los escenarios, 25 %; respeto de las restricciones del carril, 25 %; claridad del resumen para quien no es técnico, 20 %.
- **Sin presentaciones orales en plenaria.** La revisión entre pares en salas de 4 o 5 personas ocupa 45 minutos; veinte presentaciones de 5 minutos ocuparían 100.
- **Uso de IA:** opcional y declarado en una línea. Se evalúa la decisión, no la redacción.
- **Aviso al funcionario público**, en la ficha: «Para el Régimen de Servicio Civil, una actividad de 20 horas se reconoce como participación. Consulte a su oficina de Recursos Humanos» [V: F28].

## B.5 Presupuesto de minutos

**Sesión de ejemplo: S3, «Estilos y decisiones» (180 minutos, tres bloques de 60 con 10 de margen cada uno)**

| Bloque | Minutos | Actividad | Tipo |
|---|---|---|---|
| 1 | 0 a 5 | Arranque y repaso del producto anterior | Arranque |
| 1 | 5 a 25 | Concepto 1: estilos como respuesta a escenarios | Concepto |
| 1 | 25 a 40 | El mismo caso con dos estilos: qué escenario gana y cuál pierde | Demostración |
| 1 | 40 a 50 | Elegir el estilo del carril con la matriz de la plantilla | Práctica guiada |
| 1 | 50 a 60 | **Margen** | — |
| 2 | 60 a 75 | Concepto 2: límites, acoplamiento y cohesión | Concepto |
| 2 | 75 a 85 | Concepto 3: anatomía del ADR, con un ejemplo bueno y uno malo | Concepto |
| 2 | 85 a 110 | Salas de 4 o 5: redactar el ADR 001 sobre la plantilla | Práctica |
| 2 | 110 a 120 | **Margen** | — |
| 3 | 120 a 135 | Salas: diagrama de contenedores que refleja el ADR | Práctica |
| 3 | 135 a 150 | Puesta en común: muestran dos salas, no todas | Puesta en común |
| 3 | 150 a 160 | Panorama no evaluado | Panorama |
| 3 | 160 a 170 | Cierre: producto entregado e instrucciones | Cierre |
| 3 | 170 a 180 | **Margen** | — |

Planificado: 150 minutos. Margen: 30 minutos.

**Las seis sesiones**

| Sesión | Arranque | Conceptos | Demostración | Práctica | Puesta en común o pares | Panorama | Voz invitada | Cierre | Planificado | Margen | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|
| S1 | 15 | 45 | 15 | 45 | 10 | 10 | — | 10 | 150 | 30 | 180 |
| S2 | 5 | 40 | 15 | 55 | 15 | 10 | — | 10 | 150 | 30 | 180 |
| S3 | 5 | 45 | 15 | 50 | 15 | 10 | — | 10 | 150 | 30 | 180 |
| S4 | 5 | 40 | 10 | 60 | 15 | 10 | — | 10 | 150 | 30 | 180 |
| S5 | 5 | 40 | 20 | 50 | 15 | 10 | — | 10 | 150 | 30 | 180 |
| S6 | 5 | 30 | 10 | 25 | 45 | 10 | 10 | 15 | 150 | 30 | 180 |
| **Total** | 40 | 240 | 85 | 285 | 115 | 60 | 10 | 65 | **900** | **180** | **1.080** |

Cabe: 900 minutos planificados más 180 de margen suman los 1.080 disponibles. La práctica y la revisión entre pares ocupan 400 minutos (44 % de lo planificado); los conceptos, 240 (27 %).

## B.6 Diferencia con la ruta de IA, módulo por módulo

| Módulo de la ruta | Qué enseña la ruta [F76] | Qué hace Arquitectura 1 en ese terreno | Traslape y cómo se evita |
|---|---|---|---|
| Curso 0 | Alfabetización en IA | Nada | Ninguno. |
| Curso 1 | Clasificación de datos, prompts, JSON con esquema, pruebas y SQL con IA; en su S5, README y ADR desde fuentes verificables; política mínima | El ADR registra una decisión que toma la persona, con opciones y consecuencias. La clasificación de datos solo aparece como restricción de diseño en la ficha de integración | **Bajo:** comparten el formato ADR (10 minutos de anatomía). El Curso 1 enseña a documentar con IA y con trazabilidad; Arquitectura 1 enseña qué decidir. No se enseñan prompts. |
| Desarrollo N1 | Agentes de código, AGENTS.md, pruebas primero, refactorización de heredados, revisión de código | La S5 decide la estrategia de modernización del sistema: qué, en qué orden y con qué reversa. No se toca código | **Ninguno en la práctica.** Misma palabra («heredados»), distinto nivel. El panorama de la S5 remite a Desarrollo N1. |
| Desarrollo N2 | Revisión de PR, CI, análisis estático, skills y hooks, DORA | Nada | Ninguno. |
| APIs de IA N1 | API, salidas con esquema, uso de herramientas, embeddings, RAG | La S4 integra sistemas entre organizaciones; no hay APIs de modelos | Ninguno. |
| APIs de IA N2 | Bucle de agente, MCP, mínimo privilegio, OWASP agéntico, evaluaciones y trazas | Nada; solo se menciona en el panorama de las S4 y S6 | **Ninguno en contenido.** Coincide el público (sénior y arquitectos): no programarlos en el mismo trimestre. |
| Gobernanza N1 | CNTD capítulo 7, inventario, riesgos, Ley 8968, transparencia | Usa los capítulos 2 a 6 del CNTD como restricciones de diseño. No toca el capítulo 7 | **Ninguno:** reparto por capítulos. La Ley 8968 aparece en ambos con fines distintos: política de IA allá, mínimo dato en una integración acá. |
| Gobernanza N2 | OWASP LLM, MITRE ATLAS, carteles en SICOP, CONASSIF 5-24, incidentes, auditoría | La Ley 9986 y el Decreto 45763 entran solo como restricción (neutralidad, objeto por desempeño). Del CONASSIF 5-24 se usan los artículos de arquitectura y nube | **Bajo:** misma norma, artículos distintos. No se redacta un cartel ni se audita. |
| IA para datos | SQL, datos sintéticos, notebooks, Power BI | Una demostración de T-SQL en la S5, no evaluada | Ninguno. |

Resumen: el curso no enseña ninguna herramienta ni práctica de IA. Los dos puntos de contacto (formato ADR y normas compartidas) están acotados.

**Diferencia con sus propios cursos del CPIC** (no se pidió, pero el riesgo de traslape interno es mayor que con la ruta)

| Curso existente [V: F3, F4] | Qué enseña | Qué hace Arquitectura 1 |
|---|---|---|
| Microservicios I a IV | Construir un estilo: gRPC, pasarela de API, mensajería, resiliencia, CI/CD, observabilidad, seguridad, migración | Decidir si ese estilo conviene y cuándo no. No se construye nada. |
| Microservicios III, sesión 6 | Implementar el patrón estrangulador, banderas de función y despliegue canario | Decidir qué se moderniza, en qué orden y con qué criterios de reversa, incluido lo contractual. |
| Blindaje de aplicaciones web | OWASP y arquitectura segura en ASP.NET Core | La seguridad entra como atributo de calidad y como restricción, sin código. |

## B.7 Pros y contras

| Etiqueta | Pro |
|---|---|
| CPIC | Ocupa un hueco verificado: arquitectura con restricciones costarricenses, de noche y a precio de colegiado. |
| CPIC | No depende de herramientas volátiles ni de licencias; la preparación se reutiliza entre ediciones. |
| CPIC | Abre una línea con niveles y un posible programa de 40 horas. Refuerza el valor de colegiarse mientras se discute el expediente 25.747. |
| Participante | Sale con un expediente aplicable y con plantillas; cada sesión deja una pieza. |
| Participante | Sin código ni instalaciones: lo puede llevar quien ya no programa a diario. |
| Sector público | Traduce el CNTD 2026, la Ley 9986 y el Decreto 45763 a decisiones y a escenarios medibles. |
| Sector público | Usa casos públicos recientes como material de análisis. |
| Sector privado | Produce evidencia de diseño útil ante la auditoría externa de TI y trabaja el costo de la disponibilidad. |
| Sector privado | La negociación entre carriles enseña a integrarse con el Estado. |

| Etiqueta | Contra |
|---|---|
| CPIC | Cenfotec y el TEC ya usan la palabra «arquitectura»; el mensaje debe dejar claro el enfoque. |
| CPIC | Exige construir el caso de dos carriles, las plantillas y un expediente de ejemplo antes de la primera edición. |
| CPIC | Es sensible a cambios normativos (CNTD, Ley 9986, proyecto 25.826): hay que revisarlo antes de cada edición. |
| CPIC | Los casos públicos son delicados: se citan con fuente oficial y sin atribuir culpas. |
| Participante | No hay código: parte del público técnico puede percibirlo como teórico. |
| Participante | Escribir y argumentar cuesta más que seguir un laboratorio; la nota de 80 es exigente. |
| Participante | Comparte el formato ADR con el Curso 1: quien lleve los dos verá 10 minutos repetidos. |
| Sector público | El certificado de 20 horas no cuenta como aprovechamiento para el Servicio Civil. |
| Sector privado | Cerca de la mitad de los ejemplos normativos es del Estado; zona franca puede sentir poco contenido de nube. |

## B.8 Valoraciones (1 a 5)

| Criterio | Valor | Justificación |
|---|---|---|
| Dificultad | 3 | No se programa ni se instala nada, pero pide experiencia previa, abstracción y escritura argumentada. Trae caso, plantillas y un producto por sesión. |
| Urgencia | 4 | Dos megaproyectos públicos mostraron en 2025 y 2026 el costo de decisiones de despliegue, integración y migración; el CNTD 2026 es de acatamiento obligatorio; el CONASSIF 5-24 manda diseñar la arquitectura; hay una reforma de datos personales en trámite y .NET 8 ya no tiene soporte. No llega a 5 porque, a diferencia del capítulo 7 del CNTD para IA, ninguna norma obliga a capacitar en arquitectura. |

## B.9 Precio sugerido, pendientes y riesgos

### Precio

| Público | Precio sugerido | Razón |
|---|---|---|
| Colegiados | ₡13.260 | Tarifa vigente del CPIC para 20 horas [V: F3]. Equivale a ₡663 por hora. |
| ISACA y estudiantes | ₡50.000 | Tarifa vigente [V: F3]. |
| Público general | ₡67.000 | Tarifa vigente [V: F3]. Es entre 40 % y 52 % menos por hora que Cenfotec y el TEC. |
| In house (grupo de hasta 20) | ₡900.000 a ₡1.200.000 por grupo [E] | Entre ₡45.000 y ₡60.000 por cupo. Referencia: 10 cupos del curso de 32 horas de Cenfotec cuestan US$4.000, unos ₡1.780.000 [V: F57]. Hay que validarlo con la política de tarifas institucionales del CPIC [NV]. |

No se recomienda una tarifa mayor para este curso. A la tarifa de colegiado, 20 matrículas suman ₡265.200; el caso financiero del Colegio depende de los cupos de público general e institucionales.

### Riesgos

| Riesgo | Mitigación |
|---|---|
| No alcanzar 20 matrículas | Conversatorio de validación, regla de apertura en dos puntos y oferta in house. |
| Cupo máximo de 20 publicado | Aclararlo antes de anunciar; prever un segundo grupo. |
| Que se perciba como teórico | Producto por sesión, expediente de ejemplo publicado y casos públicos. |
| Traslape percibido con Microservicios y con el Curso 1 | Tablas de diferencias en la ficha. |
| Cambios normativos | Revisión una semana antes de cada edición; las novedades entran por el panorama. |
| Sensibilidad de los casos públicos | Fuentes oficiales, sin juicios de culpa; el caso integrador es ficticio. |
| Capacidad del instructor | Secuencia de lanzamientos y universo de caso compartido con Aceleración. |
| Grupo heterogéneo (jefaturas y desarrolladores) | Salas por carril, plantillas comunes y ninguna práctica de código. |
| Proyecto final sin entregar (29 % en Microservicios 1) | El expediente se arma con los productos de clase; plazo de siete días. |
| Expectativa de puntos de carrera profesional | Aviso en la ficha y en la primera sesión. |
| Uso de marcas de certificación | Solo afinidad temática, sin logotipos. |
| Herramienta de diagramas bloqueada en una institución | Versión de escritorio o la misma plantilla en una presentación. |

Los pendientes por confirmar con el CPIC están reunidos en la sección «Pendientes», después de la revisión adversaria.

## B.10 Mapa de la línea completa

```
LÍNEA DE ARQUITECTURA
  Arquitectura 1 (20 h) ──► Arquitectura 2 (20 h) ──► Especializaciones de 20 h, por demanda:
   decidir, documentar        de la decisión al           · nube bajo reglas del Estado y del regulador
   y defender                 código y a la operación     · modernización de heredados
        │                                                 · integración e interoperabilidad
        │
        └─ + Aceleración con IA (20 h) = programa de 40 h, mientras no exista Arquitectura 2

RUTA DE IA (8 módulos)
  Vía completa:    Curso 1 ──► Desarrollo N1 ──► Desarrollo N2
  Salida alterna:  Aceleración con IA (20 h) ──► puente de 2 h ──► Desarrollo N2
```

| Curso | Enfoque | Público y prerrequisito | Relación con lo existente | Cuándo |
|---|---|---|---|---|
| **Arquitectura 1** | Decidir, documentar y defender; restricciones costarricenses | Tres años de experiencia; sin código | No traslapa con la ruta de IA ni con Microservicios | Abril y mayo de 2027 |
| **Arquitectura 2** | De la decisión al código y a la operación: monolito modular, pruebas de arquitectura, observabilidad y costo como atributos, modelado de amenazas ligero | Arquitectura 1 y C# | Cuidar el traslape con Microservicios III y IV, Blindaje y Desarrollo N2; se diseña después de la primera cohorte | Si el nivel 1 deja 25 o más personas aprobadas |
| Nube bajo reglas del Estado y del regulador | CNTD capítulo 4, CONASSIF 5-24 (artículos 22 a 24), salida de proveedor y costos; una nube por edición | Arquitectura 1 | Afín a AZ-305 o AWS Solutions Architect; atiende a zona franca y al sector financiero | Por demanda |
| Modernización de heredados | De .NET Framework y SQL Server a una plataforma sostenible; práctica con T-SQL y C# | Arquitectura 1 y C# o T-SQL | Complementa la refactorización con agentes de Desarrollo N1 (nivel de código) | Por demanda; candidato fuerte para in house |
| Integración e interoperabilidad entre instituciones | CNTD capítulo 5, firma digital, contratos y gobierno de API | Arquitectura 1 | Complementa Microservicios II (implementación) | Por demanda |
| Arquitectura para jefaturas y proveeduría (in house, 12 a 16 h) | Cómo pedir y evaluar arquitectura en una contratación, con el Decreto 45763 | Jefaturas; sin requisitos técnicos | Cuidar el traslape con Gobernanza N2 (carteles para IA) | In house |
| **Aceleración con IA para equipos** | Salida alterna de la ruta de IA | Desarrolladores y líderes técnicos; C# y Git | Hermana de la línea: comparte el Caso Puente y, con Arquitectura 1, suma 40 horas | Tercer trimestre de 2027 |

---

# Revisión adversaria del diseño

Antes de entregar, se revisó el diseño como lo haría alguien que quiere tumbarlo. Esto es lo que se encontró y lo que se cambió.

| Pregunta | Qué se encontró | Qué se corrigió o cómo queda |
|---|---|---|
| ¿Cabe Arquitectura 1 en 1.080 minutos? | El primer borrador no cabía con 10 minutos de margen por bloque: la sesión 6 tenía tres conceptos (incluía costos) y la sesión 3 pedía dos ADR y un diagrama en clase. Las presentaciones orales de cierre habrían ocupado 100 minutos con 20 personas. | El costo pasó a la sesión 2, unido a la disponibilidad; en la sesión 3 se hace un solo ADR y el segundo es la Tarea 2; el cierre es revisión entre pares en salas (45 minutos). Resultado: 17 conceptos, 900 minutos planificados y 180 de margen. |
| ¿La sesión 1 aguanta herramienta nueva y encuadre del curso? | Es la sesión más cargada de arranque. | La herramienta se verifica en la S0; la plantilla llega a medio llenar; el encuadre tiene 15 minutos presupuestados. |
| ¿Qué pasa si el campus no tiene salas simultáneas? | Las sesiones 4 y 6 dependen de salas. El contrato de Microservicios 1 solo menciona Campus CPIC, Zoom y Teams [F76]. | Respaldo: negociación en plenaria por parejas en la S4 y revisión entre pares por foro en la S6, que suma unos 30 minutos fuera de clase y lleva el tope a 9,5 horas. Queda como pendiente. |
| ¿Y si la cohorte queda desbalanceada entre sectores? | Con el estimado de 45 % a 55 % de sector público, puede haber pocas personas del privado. | Los carriles se asignan como papeles, no por el sector real de cada persona. |
| ¿Hay traslape con la ruta de IA? | Cinco puntos de contacto: el formato ADR (Curso 1), la palabra «heredados» (Desarrollo N1), SICOP y CONASSIF 5-24 (Gobernanza N2), el CNTD (Gobernanza N1) y el público de APIs N2. | ADR: 10 minutos de anatomía y se evalúa la decisión. Heredados: decisión de sistema, sin código. Normas: artículos y capítulos distintos, sin redactar carteles. Público: separar calendarios. Ninguna práctica de IA. |
| ¿Hay traslape con sus propios cursos? | Sí, y es mayor que con la ruta: Microservicios III ya enseña el patrón estrangulador, SLO y resiliencia. También puede haber contacto con «Derecho Informático Módulo II: Seguridad de la Información y Gobierno Digital», cuyo temario no se revisó [NV]. | Arquitectura 1 se queda en el nivel de decisión y remite a esos cursos en el panorama. Se agregó la tabla de diferencias. |
| ¿Es realista llegar a 20 matrículas? | Con el canal frío solo, no: 18 en el escenario base y 6 en el conservador. Con exalumnos y cupos institucionales, 29. Los porcentajes son estimaciones sin datos del Colegio. | No abrir sin el conversatorio de validación y sin la regla de dos puntos de control. Pedir al CPIC la matrícula por curso de 2025 y 2026 para calibrar. |
| ¿Se sostiene el motivador de puntos de carrera profesional? | No como se suponía: 20 horas son participación; si paga la institución no hay puntos; el salario global no los paga. | Se eliminó toda promesa. Se agregó el aviso al funcionario y la propuesta del programa de 40 horas con certificado global. |
| ¿Se puede decir que prepara para iSAQB CPSA-F? | No. El currículo exige licencia para proveedores. | Solo afinidad temática, con texto explícito. |
| ¿El nombre funciona? | El provisional es largo y no dice qué se obtiene. | Nombre corto con verbo («decidir, documentar y defender») y el provisional como subtítulo. |
| ¿Usar .NET y SQL Server contradice la neutralidad? | Podría, si las decisiones se escribieran con marcas. | Las decisiones son neutrales; la plataforma solo aparece en el caso y en una demostración. |
| ¿Los casos públicos comprometen al instructor o al Colegio? | Son temas con investigaciones abiertas. | Se citan órganos de control y prensa, sin atribuir culpas; el caso integrador es ficticio. ICE y SINPE no se usan porque no se verificaron. |
| ¿La nota mínima de 80 baja la aprobación? | Es un riesgo real: Microservicios 1 aprobó al 69 %. | El 30 % de la nota sale de productos hechos en clase; el expediente se ensambla; plazo de siete días. Queda como decisión suya y pendiente con el CPIC. |
| ¿Cabe el curso de aceleración? | Riesgo alto de sobrecarga: tres herramientas nuevas, Git y SDK, y la tentación de meter «lo mejor de todo». | Se fijó una lista de lo que queda fuera; un solo repositorio; la S0 supone Git y el SDK ya instalados (se verifica en la prueba de 10 minutos); el modo agente tiene tope de solicitudes. 900 minutos planificados y 180 de margen. |
| ¿La medición del curso de aceleración prueba algo? | No: una persona y pocas tareas. | Se declara como indicativa. Enseña el método. |
| ¿El curso de aceleración choca con algo que no se había visto? | Sí: con dos cursos del catálogo del CPIC de otros instructores. | Tabla de diferenciación, cambio de nombre y coordinación previa con Educación Continua. |
| ¿Qué datos sin verificar podrían cambiar las conclusiones? | La cifra de activos, el cupo mínimo y máximo, el temario de «Desarrollo de Software con IA», las reglas de carrera profesional fuera del Servicio Civil, los límites de las herramientas gratuitas a diciembre de 2026 y las fechas de soporte de SQL Server, COBOL y Oracle Forms. | Están marcados [NV] y en la lista de pendientes. |
| ¿El precio sugerido en la ruta sigue vigente? | No. La ruta propone ₡90.000 a ₡110.000 para público general; el CPIC cobra ₡67.000. | Se usa la tarifa publicada. Conviene corregir la sección de precio de la ruta. |

---

# Pendientes por confirmar con el CPIC

1. **Cifra de personas colegiadas activas** y cuántas tienen correo vigente. La única cifra pública es acumulada y de 2020.
2. **Matrícula y aprobación por curso en 2025 y 2026**, para calibrar el embudo.
3. **Cupo mínimo y cupo máximo.** Los términos publicados dicen máximo 20; Microservicios 1 tuvo 32. ¿Se abre un segundo grupo?
4. **Tarifa de 2027** y si existe tarifa institucional o in house.
5. **Certificado:** qué datos trae hoy (modalidad, horas, nota, fechas, firma y sello) y si puede incluirlos todos.
6. **Certificado global de programa de 40 horas** para dos módulos, con modalidad de aprovechamiento.
7. **Nota mínima de aprobación** vigente y asistencia mínima (80 % del CPIC frente a 90 % de la DGSC).
8. **Entrega del proyecto final** hasta siete días después de la sesión 6.
9. **Campus:** salas simultáneas, foro, formulario de lista de interés y grabaciones.
10. **Conversatorio gratuito** de validación y uso del boletín para la lista de interés.
11. **Uso de la base de exalumnos:** que el envío lo haga el Colegio, conforme al consentimiento dado.
12. **Coordinación de temarios y calendario** con «Aplicaciones con IA codex», «Desarrollo de Software con IA: De la Especificación al Código», «Claude Módulo I», «Introducción a DevOps», «Derecho Informático Módulo II» y Microservicios I a IV.
13. **Oferta in house:** procedimiento, precio y si puede usarse un sistema de la propia institución como caso.
14. **Mención de certificaciones** (iSAQB, TOGAF, AWS, Microsoft) en la publicidad: solo como afinidad.
15. **Para el curso de aceleración:** herramienta de referencia y cuentas, puente hacia Desarrollo N2, cupo prioritario o descuento por continuidad.
16. **Canal de aprobación de la propuesta**, dado que usted coordina la Comisión de Gobierno y Gestión de TI, y nota de independencia respecto del estudio (anexo 2).
17. **Estado de la ruta de IA en el catálogo:** en las 48 fichas visibles no aparece ninguno de sus módulos.

---

# Fuentes

Todas las consultas se hicieron el **02-12-2026**. «Completo» significa que se abrió y leyó el documento o sus secciones pertinentes; «Extracto» significa que solo se leyó el fragmento que devolvió el buscador.

| Clave | Fuente | Enlace | Tipo | Consulta |
|---|---|---|---|---|
| F1 | CPIC, catálogo de cursos sincrónicos (8 páginas) | https://cpic.or.cr/cursos-sincronicos/ | Oficial | Completo, 02-12-2026 |
| F2 | CPIC, términos y condiciones para cursos sincrónicos | https://cpic.or.cr/reglamentos/terminos-y-condiciones-para-cursos-sincronicos/ | Oficial | Completo, 02-12-2026 |
| F3 | CPIC, ficha «Módulo II: Desarrollo de Microservicios con .NET Core y C#» | https://cpic.or.cr/cursos/modulo-ii-desarrollo-de-microservicios-con-net-core-y-c/ | Oficial | Completo, 02-12-2026 |
| F4 | CPIC, ficha «Módulo III: Microservicios Avanzados y de Alto Rendimiento con .NET Core y AWS» | https://cpic.or.cr/cursos/modulo-iii-microservicios-avanzados-y-de-alto-rendimiento-con-net-core-y-aws/ | Oficial | Completo, 02-12-2026 |
| F5 | CPIC, ficha «Introducción a DevOps» | https://cpic.or.cr/cursos/introduccion-a-devop/ | Oficial | Completo, 02-12-2026 |
| F6 | CPIC, ficha «Aplicaciones con IA codex» (la dirección conserva el nombre de otro curso) | https://cpic.or.cr/cursos/blindaje-de-aplicaciones-web-intermedio-owasp-y-arquitectura-segura-con-asp-net-core-y-c-4/ | Oficial | Completo, 02-12-2026 |
| F7 | CPIC, ficha «Claude Módulo I: Productividad Inteligente» | https://cpic.or.cr/cursos/claude-modulo-i-productividad-inteligente/ | Oficial | Completo, 02-12-2026 |
| F8 | CPIC, Educación Continua y Academia CPIC | https://cpic.or.cr/educacion-continua-cpic/ y https://cpic.or.cr/academia-cpic/ | Oficial | Completo, 02-12-2026 |
| F9 | CPIC, comisiones | https://cpic.or.cr/institucion/comisiones/ | Oficial | Completo, 02-12-2026 |
| F10 | CPIC, incorporación | https://cpic.or.cr/incorporacion/ | Oficial | Completo, 02-12-2026 |
| F11 | Ley 7537, texto publicado por el CPIC | https://cpic.or.cr/VER/447/documentos-normativa-para-incorporacion/82855/ley-organica-del-colegio-de-profesionales-en-informatica-y-computacion-2 | Oficial | Completo (artículos 1 a 13), 02-12-2026 |
| F12 | CPIC, convenios académicos | https://cpic.or.cr/beneficios-y-convenios/b-academicos/ | Oficial | Completo, 02-12-2026 |
| F13 | CPIC, cursos asincrónicos | https://cpic.or.cr/cursos-asincronicos/ | Oficial | Completo, 02-12-2026 |
| F14 | CPIC, certificaciones internacionales | https://cpic.or.cr/certificaciones-internacionales/ | Oficial | Completo, 02-12-2026 |
| F15 | CPIC, documentos institucionales (los informes no se pudieron descargar) | https://cpic.or.cr/documentos-institucionales/ | Oficial | Completo, 02-12-2026 |
| F16 | CPIC, lista de colegiados | https://cpic.or.cr/lista-de-colegiados/ | Oficial | Completo, 02-12-2026 |
| F17 | CPIC, comunicado sobre el expediente 25.747 (29-08-2026) | https://cpic.or.cr/comunicado-oficial-sobre-el-expediente-legislativo-n-25-747/ | Oficial | Completo, 02-12-2026 |
| F18 | CPIC en Facebook, texto «ha colegiado más de 8.000 profesionales» | https://www.facebook.com/cpiccostarica/ | Secundaria | Extracto, 02-12-2026 |
| F19 | aDiarioCR, cuotas de colegios profesionales (17-09-2025) | https://adiariocr.com/opinion/mas-que-una-cuota-el-verdadero-valor-de-pertenecer-a-un-colegio-profesional | Secundaria | Extracto, 02-12-2026 |
| F20 | CPIC, fichas de Gestión de Riesgos de TI, Product Owner y Ciberseguridad con IA | https://cpic.or.cr/cursos/gestion-de-riesgos-de-ti-de-la-evaluacion-al-plan-de-accion/ | Oficial | Completo, 02-12-2026 |
| F21 | Procuraduría, dictamen C-193-2010 | https://sinalevi.go.cr/ResultadosPronunciamiento/Informacion?param1=16428 | Oficial | Completo, 02-12-2026 |
| F22 | TSE, acta 115-2018 | https://tse.go.cr/actas/2018/115-2018-del-4-de-diciembre-de-2018.html | Oficial | Completo (artículo segundo, inciso A), 02-12-2026 |
| F23 | JPS, concurso CE-006-2022 | https://bolsaempleo.jps.go.cr/concurso/ce-006-2022-profesional-2-en-informatica-codigos-363-y-385-tecnologias-de-informacion | Oficial | Extracto, 02-12-2026 |
| F24 | La Nación (29-08-2026) | https://www.nacion.com/politica/colegio-de-profesionales-en-informatica-y/AJZCTJLJHBGPJBGMXVIE5OYLYE/story/ | Secundaria | Completo, 02-12-2026 |
| F25 | Delfino.cr (29-08-2026) | https://delfino.cr/2026/08/gremios-profesionales-cuestionan-proyecto-que-eliminaria-colegiatura-obligatoria-para-mayoria-de-profesiones | Secundaria | Completo, 02-12-2026 |
| F26 | Semanario Universidad (06-10-2026) y Teletica (05-10-2026) sobre el expediente 25.747 | https://semanariouniversidad.com/pais/proyecto-de-marta-esquivel-que-elimina-colegiaturas-obligatorias-requiere-38-votos-para-aprobacion | Secundaria | Extracto, 02-12-2026 |
| F27 | Teletica, informe DFOE-GOB-0446 de la Contraloría (23-10-2026) | https://teletica.com/politica/contraloria-colegiatura-voluntaria-es-insuficiente-para-fiscalizacion-de-fondos-publicos_419826 | Secundaria | Extracto, 02-12-2026 |
| F28 | DGSC, Resolución DG-165-2017 | https://archivonacional.go.cr/web/daf/normativa_capacitacion_R-DG-165-2017.pdf | Oficial | Completo (artículos 3, 16, 17 y 22 a 30), 02-12-2026 |
| F29 | DGSC, Resolución DG-139-2019 (modifica la DG-064-2008) | https://dgth.mep.go.cr/wp-content/uploads/2019/10/r-dg-139-2019_modifica_dg-333-2005_y_dg-064-2008_carrera_profesional.pdf | Oficial | Completo, 02-12-2026 |
| F30 | Decreto 42945-H, carrera profesional en entidades de la Autoridad Presupuestaria | https://cuc.ac.cr/userfiles/files/normativa/externa/decretos/Decreto%2042945-H%20Normas%20carrera%20profesional%20AP%20Gaceta%2093%20del%2017-5-2021.pdf | Oficial | Completo (artículos 4 y 6), 02-12-2026 |
| F31 | Valor del punto: Ministerio de Justicia (05-2026), RECOPE y cuantoganan.com | https://mjp.go.cr/Documento/DescargaDIR/15040 y https://recope.go.cr/complementos-salariales | Oficial y secundaria | Extracto, 02-12-2026 |
| F32 | Procuraduría, dictamen PGR-C-033-2025 | https://sinalevi.go.cr/ResultadosPronunciamiento/Informacion?param1=24829 | Oficial | Completo, 02-12-2026 |
| F33 | CICAP-UCR, condiciones de certificación; UNED, protocolo de certificados | https://cicap.ucr.ac.cr/wp-content/uploads/2025/10/Condiciones-de-certificacion-CICAP-UCR.pdf | Oficial | Extracto, 02-12-2026 |
| F34 | MEP, requisitos de apertura de carrera profesional | https://dgth.mep.go.cr/wp-content/uploads/2025/08/REQUISITOS-APERTURA-CARRERA-TITULO-II.pdf | Oficial | Extracto, 02-12-2026 |
| F35 | MICITT, CNTD versión 2026 | https://micitt.go.cr/sites/default/files/GobernanzaDigital/CNTD%20version%202026%20IPv6%20EMA.pdf | Oficial | Completo (índice, presentación e inicio de los capítulos 4, 5 y 6), 02-12-2026 |
| F36 | MICITT, noticia de la actualización del CNTD | https://micitt.go.cr/el-sector-informa/micitt-fortalece-la-modernizacion-del-estado-con-la-actualizacion-del-codigo | Oficial | Completo, 02-12-2026 |
| F37 | SUGEF, Acuerdo CONASSIF 5-24, versión 3 | https://www.sugef.fi.cr/normativa/normativa_transversal/documentos/CONASSIF%205-24%20%28v03%2015%20julio%202025%29.pdf | Oficial | Completo (portada, índice, artículos 1 y 2 y funciones de gestión), 02-12-2026 |
| F38 | Derogatoria de las normas de TI de la Contraloría: TEC, Municipalidad de Escazú y UCR | https://tec.ac.cr/sites/default/files/media/doc/Gaceta%20No%20976-2022.pdf | Oficial | Extracto, 02-12-2026 |
| F39 | ISACA Costa Rica, evento sobre las Normas Técnicas del MICITT | https://engage.isaca.org/costaricachapter/events/eventdescription?CalendarEventKey=9ba41135-63dc-451d-a49f-019c713294fc | Secundaria | Extracto, 02-12-2026 |
| F40 | BDO Costa Rica, proyecto 25.826 (04-11-2026) | https://www.bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor | Secundaria | Completo, 02-12-2026 |
| F41 | Navhera, Ley 8968 en la práctica (12-08-2026) | https://navhera.com/blog/ley-8968-en-la-practica | Secundaria | Extracto, 02-12-2026 |
| F42 | Corporación GC, Decreto 45763 (28-10-2026) | https://corporaciongc.com/articulos/compra-publica-innovadora-costa-rica | Secundaria | Completo (inicio), 02-12-2026 |
| F43 | Cimenta y Corporación GC, reformas de 2026 a la Ley 9986 y a su reglamento | https://cimenta.io/documentacion/ley-general-contratacion-publica-9986 | Secundaria | Extracto, 02-12-2026 |
| F44 | MICITT, Decreto 45061; Semanario Universidad (23-03-2026) sobre el proyecto de ciberseguridad | https://semanariouniversidad.com/pais/magistrados-divididos-sobre-si-proyecto-de-ley-sobre-ciberseguridad-afecta-al-poder-judicial | Oficial y secundaria | Extracto, 02-12-2026 |
| F45 | Hacienda Digital: NCR Noticias (01-10-2026), Digital506 (23-10-2026, nota hecha con asistencia de IA según el medio), La República (21-04-2026), Diario Extra (11-08-2025) y CRHoy (18-11-2025) | https://ncrnoticias.com/nacionales/hacienda-cambia-la-ruta-de-uno-de-sus-sistemas-clave-y-deja-atras-el-plan-original/ y https://digital506.com/hacienda-atribuye-a-fallas-de-tribu-cr-parte-de-la-caida-en-la-recaudacion-de-impuestos/ | Secundaria | Completo las dos primeras; extracto las demás, 02-12-2026 |
| F46 | ERP de la CCSS: Delfino.cr (11 y 12-11-2025 y 12-06-2026), Observador (01-07 y 11-11-2025), CRHoy (26-11-2025) y documento de la CCSS | https://delfino.cr/2025/11/contraloria-constata-crisis-institucional-en-la-ccss-por-fallas-en-sistema-erp | Secundaria | Extracto, 02-12-2026 |
| F47 | Ciberataques de 2022: La República (28-09-2023), WeLiveSecurity (22-07-2022), LA Times (31-05-2022) y DW (21-04-2022) | https://larepublica.net/noticia/costa-rica-no-pago-a-hackers-pero-si-invirtio-25-millones-para-recuperar-informacion-de-hacienda-y-la-ccss | Secundaria | Extracto, 02-12-2026 |
| F48 | Contraloría, informe DFOE-FIP-IAD-00002-2023; Diario Extra sobre SICERE (2019) | https://cgrfiles.cgr.go.cr/publico/docs_cgr/2023/SIGYD_D/SIGYD_D_2023006651.pdf | Oficial y secundaria | Extracto, 02-12-2026 |
| F49 | Ley 8454 (copia del MICITT); menciones de identidad digital en documentos de la Contraloría y de JAPDEVA (2026) | https://micitt.go.cr/sites/default/files/marco_juridico_legal/05.%20Ley%20n.%C2%B0%208454%20Ley%20de%20Certificados%2C%20Firmas%20Digitales%20y%20Documentos%20Electr%C3%B3nicos..pdf | Oficial | Extracto, 02-12-2026 |
| F50 | Microsoft, fin de soporte de .NET 8 y .NET 9; política de .NET Framework | https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/ y https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-framework | Oficial | Completo la primera; extracto la segunda, 02-12-2026 |
| F51 | La República, Radiografía Laboral 2025 de OLaP-Conare (19-06-2026) | https://www.larepublica.net/noticia/computacion-se-consolida-como-el-area-profesional-con-mayores-ingresos-y-menor-desempleo | Secundaria | Completo, 02-12-2026 |
| F52 | CINDE, Carreras de Mayor Demanda (14-05-2026) | https://cindejobs.com/es/blog/cinde-revela-las-carreras-certificaciones-y-habilidades-que-el-mercado-multinacional-busca-en-costa-rica | Oficial | Completo, 02-12-2026 |
| F53 | CINDE, Economía de Costa Rica 2026 | https://cinde.org/es/economia-de-costa-rica | Oficial | Extracto, 02-12-2026 |
| F54 | Observador, datos de PROCOMER sobre empleo en transnacionales (23-01-2026) | https://observador.cr/procomer-si-hay-evidencia-de-la-destruccion-de-puestos-de-trabajo-en-transnacionales-de-servicios-en-costa-rica | Secundaria | Extracto, 02-12-2026 |
| F55 | Sistec, cifras del Mapeo Digital de CAMTIC (03-11-2026) | https://sisteccr.com/empresas-de-tecnologia-en-costa-rica | Secundaria | Extracto, 02-12-2026 |
| F56 | PROCOMER, sector TIC y uso de IA (25-02-2026) | https://procomer.com/cr-consolida-sector-tic-exportador-con-adopcion-masiva-de-inteligencia-artificial-y-vocacion-global | Oficial | Extracto, 02-12-2026 |
| F57 | Cenfotec, «Arquitectura de Software Moderno» (ficha y tienda) y maestría | https://ucenfotec.ac.cr/arquitectura-de-software-moderno/ y https://ucenfotec.ac.cr/ecommerce/producto/arquitectura-de-software-moderno/ | Oficial | Completo, 02-12-2026 |
| F58 | Cenfotec, «Patrones y Decisiones de Arquitectura» | https://ucenfotec.ac.cr/patrones-y-decisiones-de-arquitectura/ | Oficial | Completo, 02-12-2026 |
| F59 | Cenfotec, políticas de descuentos | https://ucenfotec.ac.cr/politicas-de-descuentos/ | Oficial | Completo, 02-12-2026 |
| F60 | Cenfotec, «Microservicios y DevSecOps 360» | https://ucenfotec.ac.cr/microservicios-y-devsecops-360/ | Oficial | Completo, 02-12-2026 |
| F61 | TEC, «Arquitectura de software para usuario de negocio» | https://www.tec.ac.cr/arquitectura-software-usuario-negocio | Oficial | Completo, 02-12-2026 |
| F62 | Universidad Latina en línea, másteres ejecutivos | https://online.ulatina.cr/masters/arquitectura-cloud | Oficial | Extracto, 02-12-2026 |
| F63 | ISACA Costa Rica, precios de la jornada de 2026; curso comprado por SICOP (procedimiento 2026PX-000044-0012300001) | https://isacacr.org/newsletters/Informacion-ISACA-Full-Day-2026.pdf y https://licitayacr.com/licitaciones/2026PX-000044-0012300001 | Oficial y secundaria | Extracto, 02-12-2026 |
| F64 | Coursera, «Software Architecture» de la Universidad de Alberta | https://mx.coursera.org/learn/software-architecture | Oficial | Extracto, 02-12-2026 |
| F65 | Tipo de cambio de referencia del BCCR; Teletica (25-11-2026) | https://www.tipodecambio.info/ | Secundaria | Extracto, 02-12-2026 |
| F66 | iSAQB, currículo CPSA-F 2025.1 | https://public.isaqb.org/curriculum-foundation/curriculum-foundation-en.html | Oficial | Completo (condiciones de uso, requisitos y tabla de tiempos), 02-12-2026 |
| F67 | iSAQB, examen de nivel básico | https://www.isaqb.org/certifications/cpsa-exams/foundation-level-exam/ | Oficial | Completo, 02-12-2026 |
| F68 | iSAQB, noticia del currículo 2025.1 | https://www.isaqb.org/news/new-cpsa-f-curriculum-version-2025-1-published/ | Oficial | Completo, 02-12-2026 |
| F69 | AWS, Certified Solutions Architect – Associate | https://aws.amazon.com/certification/certified-solutions-architect-associate/ | Oficial | Completo, 02-12-2026 |
| F70 | Training Camp y Training Verdict, AZ-305 (10 y 11-2026) | https://trainingcamp.com/what-is-az-305 | Secundaria | Extracto, 02-12-2026 |
| F71 | The Open Group y guías de terceros, tarifas de TOGAF | https://www.opengroup.org/certifications/kb-services | Oficial y secundaria | Extracto, 02-12-2026 |
| F72 | Albion, precio del examen CPSA-F | https://albion.eu/en/isaqb/cpsa-foundation | Secundaria | Extracto, 02-12-2026 |
| F73 | DORA, State of AI-assisted Software Development 2025 | https://dora.dev/dora-report-2025/ | Oficial | Extracto, 02-12-2026 |
| F74 | METR, estudio de 2025 y actualización de 2026 | https://metr.org/blog/2025-07-10-early-2025-ai-experienced-os-dev-study y https://metr.org/blog/2026-02-24-uplift-update | Oficial | Extracto, 02-12-2026 |
| F75 | Stack Overflow, encuesta de desarrolladores de 2026 | https://stackoverflow.co/company/press/archive/stack-overflow-annual-developer-survey-ai-trust-conditional y https://survey.stackoverflow.co/2026/ai/data/ai-freq | Oficial | Extracto, 02-12-2026 |
| F76 | «Ruta de IA del CPIC, revisada» (28-09-2026), documento del propio Jairo Zúñiga | Archivo local: `fuentes/ruta-ia-cpic-revisada.html` | Interna | Completo, 02-12-2026 |
| F77 | Propuesta de estudio a la Junta (solo para la restricción ética) | Archivo local: `fuentes/juicio-profesional-ia.html` | Interna | Solo la sección de responsable y de riesgos, 02-12-2026 |
| F78 | CPIC, bolsa de empleo (plaza del IMAS-SINIRUBE) | https://sedevirtual.cpic.or.cr/empleos/profesional-en-informatica-del-sistema-nacional-de-informacion-y-registro-unico-de-beneficiarios-del-estado-sinirube-2 | Oficial | Extracto, 02-12-2026 |
| F79 | ICD, manual de clases de informática (cita la Resolución DG-331-2011) | https://icd.go.cr/portalicd/images/docs/rh/clases/INFORMATICA.pdf | Oficial | Extracto, 02-12-2026 |

---

# Anexo 1. Hallazgos colaterales

| Hallazgo | Por qué importa | Sugerencia |
|---|---|---|
| La ficha de Microservicios III (enero y febrero de 2027) dice «AWS Lambda con .NET 8» [V: F4]. .NET 8 quedó sin soporte el 10-11-2026 [V: F50]. | El curso arranca con una versión sin soporte. | Actualizar la ficha y el caso a .NET 10. |
| Los términos y condiciones publicados hablan de cinco sesiones y de un cupo máximo de 20 [V: F2]. | Ya no coinciden con el formato de 20 horas en seis sesiones. | Avisar a Educación Continua. |
| La ruta de IA sugiere ₡90.000 a ₡110.000 para público general [F76]; la tarifa publicada es ₡67.000 [V: F3]. | La sección de precio de la ruta quedó desactualizada. | Corregirla. |
| En las 48 fichas visibles no aparece ningún módulo de la ruta de IA, y sí tres cursos de IA de otros instructores [V: F1]. | El espacio de «primer curso de IA para TI» se está ocupando. | Revisar con Educación Continua el estado de la ruta. |
| Microservicios III, Gestión de Riesgos de TI y Claude Módulo I comparten los jueves del 14 de enero al 18 de febrero de 2027 [V: F4, F7, F20]. | Compiten por el mismo público en la misma noche. | Pedir el calendario antes de fijar el día de Arquitectura 1. |
| El expediente 25.747 eliminaría el requisito de colegiatura para funcionarios públicos [S: F25]. | El segmento que más pesa en el gremio podría dejar de necesitar la colegiatura. | La oferta de Educación Continua pasa a ser un argumento central para colegiarse; dos cursos al año ya pagan la cuota. |

# Anexo 2. Nota de independencia respecto del estudio propuesto a la Junta

Usted declaró por escrito que no propondrá cursos derivados del estudio «Juicio profesional con IA» y que sus cursos de Educación Continua son remunerados [F77]. Para que esta línea no dé lugar a dudas:

1. **Este informe usa solo fuentes públicas**, listadas arriba con fecha. No usa, cita ni anticipa resultados del estudio, que además no se ha aplicado, ni sus perfiles simulados. Las personas tipo de la sección A.1 son ficticias y propias de este informe.
2. **El curso de arquitectura no tiene relación temática con el estudio.**
3. **El curso de aceleración sí es vecino en el tema** (trabajo de desarrollo asistido por IA). Recomendaciones:
   - Fechar la propuesta y su lista de fuentes antes de que existan resultados del estudio.
   - Sustentar el temario en fuentes públicas (DORA, METR, Stack Overflow, documentación de proveedores).
   - No usar en el temario ni en la publicidad el vocabulario, las escalas ni los constructos del estudio.
   - Si más adelante hay resultados, no incorporarlos al curso, o que esa decisión la tome otra persona.
   - Dejar constancia de esta nota al presentar la propuesta.
4. **Canal de aprobación:** tramitar la línea por Educación Continua y abstenerse si el tema llega a la Comisión de Gobierno y Gestión de TI, igual que lo declaró para el estudio.

*Informe elaborado para Jairo Alberto Zúñiga Gómez el 02-12-2026. Las estimaciones y valoraciones son juicio del autor del informe a partir de las fuentes citadas.*
