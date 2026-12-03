# Exploración 2: ángulos nuevos para la oferta académica del CPIC (2026-12-03, segunda exploración)

> Los ids de idea ya son los del Vivero (V-019 a V-031). Vivero: https://claude.ai/artifact/4sY5ii9kcrMB8Kvsr3erGB

Fecha de corte de la investigación: 3 de diciembre de 2026. Archivos hermanos: `ideas.json` (13 ideas) y `angulos.json` (40 ángulos).

## Resumen en una página

- **Qué cambió respecto de la primera exploración.** Esta vez no se partió de la pila técnica del instructor sino de quiénes son los colegiados y de qué está pasando en la profesión. Ninguna de las 13 ideas requiere programar en una tecnología específica; siete son cursos de 20 h, cinco son talleres de 8 h y una es una charla de 2 h.
- **Hallazgos que reordenan la oferta.** (1) COBIT 7 se publicó el 19 de noviembre de 2026 y COBIT 2019 se retira el 31 de diciembre de 2027; el marco del MICITT y dos cursos del catálogo se apoyan en las versiones viejas. (2) El CPIC tiene una Comisión de Computación Cuántica nueva, con énfasis poscuántico. (3) Los órganos de control describen el caso del ERP de la CCSS como una falla de gobernanza, no técnica. (4) La OCDE dice que al país le falta el caso de negocio y la evaluación posterior de sus inversiones digitales. (5) La IA ya se usa en el 88,4 % de las municipalidades consultadas y solo 1 de 43 tiene lineamientos. (6) Los certificados TLS ya duran 200 días como máximo y bajan a 100 en marzo de 2027.
- **Las cinco ideas con mayor pertinencia.** V-019 «El informe de TI que la junta directiva sí lee» (79), V-023 «Gobierno de datos mínimo viable» (78), V-026 «Del entusiasmo al caso medido» (78), V-027 «Evaluar cuando la IA ya resuelve la tarea» (78) y V-020 «Salir en vivo o esperar» (77).
- **Advertencia principal.** No hay evidencia directa de disposición a matricularse: toda la demanda es inferida de mediciones externas. Cada idea trae una validación barata; conviene hacerlas antes de desarrollar materiales.

---

## (a) Método y fuentes

### Método

1. **Lectura de lo existente, solo como datos.** Se leyeron los 23 cursos del catálogo, las 18 ideas del Vivero (V-001 a V-018) con sus huellas y los 41 ángulos de la exploración anterior, para no repetirlos. No se abrió ningún archivo de la carpeta `fuentes/` ni de carpetas de notas o textos.
2. **Investigación de fuera hacia dentro.** Primero el propio CPIC (comisiones, oferta sincrónica, eventos, pronunciamientos, normativa, representaciones); después reguladores y órganos de control (Contraloría, MICITT, Banco Central, Poder Judicial, CCSS), organismos de normas (ISACA, PeopleCert, ISO, NIST, IIA, CA/Browser Forum), universidades y prensa nacional.
3. **Verificación.** Cada dato que sostiene una idea se leyó en la fuente, no en el resumen del buscador. Lo que solo se vio en un fragmento va marcado «fragmento» en la lista de fuentes y «por verificar» en el texto.
4. **Regla de no repetición.** Cada idea lleva una huella de 7 u 8 palabras clave. Se comprobó con un programa que ninguna comparte palabras clave exactas con V-001 a V-018 ni con otra idea nueva (traslape máximo: 0 %). Como el traslape exacto puede esconder cercanías, también se midieron palabras sueltas compartidas: el vecino más cercano es V-023 con V-003 (18 %, por «interoperabilidad» y «gobierno»). Los cursos del catálogo no tienen identificador V, así que sus choques se explican en el campo `choques` de cada idea y no como `padre`.
5. **Pertinencia.** Cinco criterios de 0 a 20 (demanda, diferenciación, viabilidad, urgencia y ajuste del instructor). El ajuste se castigó cuando el tema pide otro especialista; por eso varias ideas valiosas para los colegiados quedan por debajo de 70.
6. **Diseño.** Se aplicaron las reglas del CPIC: curso de 20 h en 6 sesiones de 3 h más 2 h asincrónicas; por sesión, máximo tres conceptos, una herramienta nueva, un producto concreto y 10 minutos de panorama sin evaluación; de 8 a 9,5 h de trabajo fuera de clase; nota mínima de 80; un caso costarricense ficticio y marcado como tal. Los talleres de 8 h usan dos sesiones de 3 h más 2 h asincrónicas.

No se escribió en bases de datos, no se enviaron correos, no se usó git y no se contactó a nadie. Las consultas a servicios externos no incluyeron datos del instructor.

### Fuentes (todas públicas; fecha de publicación o, si no la tienen, de consulta)

| N.º | Fuente | Fecha | URL |
|---|---|---|---|
| F1 | CPIC, comisiones de trabajo | consulta 2026-12-03 | https://cpic.or.cr/institucion/comisiones/ |
| F2 | CPIC, Comisión de Gobierno y Gestión de T.I. | consulta 2026-12-03 | https://cpic.or.cr/actividad/comision-de-gobierno-y-gestion-t-i/ |
| F3 | CPIC, nombramiento de 53 profesionales en comisiones 2026-2028 | 2026-09-08 | https://cpic.or.cr/cpic-nombra-a-53-profesionales-en-sus-comisiones-de-trabajo-2026-2028/ |
| F4 | CPIC, cursos sincrónicos (8 páginas) | consulta 2026-12-03 | https://cpic.or.cr/cursos-sincronicos/ |
| F5 | CPIC, curso «Gobierno y Gestión de TI conforme a las Normas Técnicas del MICITT» (16 h) | 2025 | https://cpic.or.cr/cursos/gobierno-y-gestion-de-ti-conforme-a-las-normas-tecnicas-del-micitt-con-base-en-buenas-practicas-internacionales/ |
| F6 | CPIC, Módulo I: Auditoría de TI (16 h) | 2026-04-14 | https://cpic.or.cr/cursos/modulo-i-auditoria-de-ti/ |
| F7 | CPIC, balance de Educación Continua | 2026-07-21 | https://cpic.or.cr/educacion-continua-se-posiciono-como-motor-del-desarrollo-profesional/ |
| F8 | CPIC, taller in house en el INA | 2026-09-24 | https://cpic.or.cr/del-papel-al-proceso-inteligente-automatizacion-e-ia-en-el-ina/ |
| F9 | CPIC, llamado a fortalecer la resiliencia digital | 2026-11-16 | https://cpic.or.cr/cpic-llama-a-fortalecer-la-resiliencia-digital-de-las-organizaciones-tras-la-interrupcion-global-de-microsoft-365/ |
| F10 | CPIC, recomendaciones técnicas sobre herramientas que simulan actividad | 2026-10-26 | https://cpic.or.cr/cpic-brinda-recomendaciones-tecnicas-sobre-el-uso-de-herramientas/ |
| F11 | CPIC, comunicado sobre el expediente 25.747 | 2026-08-29 | https://cpic.or.cr/comunicado-oficial-sobre-el-expediente-legislativo-n-25-747/ |
| F12 | CPIC, lista de representantes | consulta 2026-12-03 | https://cpic.or.cr/lista-de-representantes/ |
| F13 | CPIC y TSE, preparación para la cédula digital | 2026-12-02 | https://cpic.or.cr/cpic-y-tse-llaman-a-instituciones-y-empresas-a-prepararse-para-recibir-la-cedula-digital/ |
| F14 | CPIC, disposición ante el nuevo gabinete | 2026-05-11 | https://cpic.or.cr/cpic-reconoce-nuevo-gabinete-y-se-pone-a-disposicion-para-fortalecer-la-gestion-publica-digital/ |
| F15 | Contraloría, R-DC-17-2020 (derogatoria de las normas técnicas de TI) | 2020-03-17 | https://mggti.ucr.ac.cr/sites/default/files/2023-04/2020-03-17%20R-DC-17-2020%20Derogatoria%20Normas%20TI.pdf |
| F16 | MICITT, Marco Normativo de Gobierno y Gestión de las TI v2.0 | 2022-11-08 | https://micitt.go.cr/sites/default/files/GobernanzaDigital/MICITT-Marco-Normativo-Gobierno-y-Gestion-TI-v2-2022-firmado-y-sellado.pdf |
| F17 | Contraloría, Índice de Capacidad de Gestión de TI (DFOE-CAP-SGP-00001-2025) | 2025 | https://cgrfiles.cgr.go.cr/publico/docs_cgr/2025/SIGYD_D/SIGYD_D_2025001587.pdf |
| F18 | El Observador, hallazgos de la OCDE sobre gobierno digital | 2026-06-26 | https://observador.cr/ocde-halla-rezagos-digitales-en-costa-rica-pese-a-avances-en-estrategia-e-inteligencia-artificial/ |
| F19 | ISACA, lanzamiento de COBIT 7 | 2026-11-19 | https://www.isaca.org/about-us/newsroom/press-releases/2026/isaca-launches-updated-cobit-7-with-enhanced-assessment-model-and-modern-digital-platform |
| F20 | ISACA Now, preguntas frecuentes de COBIT 7 | 2026-11-19 | https://www.isaca.org/resources/news-and-trends/isaca-now-blog/2026/how-the-refreshed-framework-continues-to-evolve |
| F21 | PeopleCert, ITIL (Versión 5) | 2026-02-27 | https://www.itil.com/Itil-News-and-Announcements/itil-version-5-ai-cloud-era |
| F22 | ISO, ISO/IEC 38500:2024 | 2024-02 | https://www.iso.org/standard/81684.html |
| F23 | CRHoy, CCSS y Contraloría sobre el ERP-SAP | 2026-04-17 | https://crhoy.com/nacionales/ccss-y-contraloria-coinciden-en-que-implementacion-de-sistema-erp-sap-provoco-concentracion-de-poder/ |
| F24 | Delfino, informe de la Defensoría sobre el ERP-SAP | 2026-06-12 | https://delfino.cr/2026/06/defensoria-ccss-puso-en-marcha-erp-sap-pese-a-advertencias-sobre-riesgos-operativos |
| F25 | CRHoy, proyecto de interoperabilidad Conecta | 2026-03-11 | https://crhoy.com/tecnologia/lanzan-proyecto-de-interoperabilidad-ante-problematica-por-desconexion-entre-sistemas-estatales/ |
| F26 | The IIA, requisitos temáticos de auditoría interna | consulta 2026-12-03 | https://www.theiia.org/en/standards/2024-standards/topical-requirements/ |
| F27 | Velero, informe LabCIBE-UNA sobre ciberseguridad 2025 | 2026-04-09 | https://velero.cr/2026/04/ciberseguridad-avanza-en-costa-rica-pero-persisten-brechas/ |
| F28 | Teletica, incidentes reportados por el MICITT | 2026-11-28 | https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975 |
| F29 | Delfino, expediente 25.826 (cifrado y aviso de brechas) | 2026-10-06 | https://delfino.cr/2026/10/tras-filtracion-de-datos-crediticios-en-la-dark-web-fa-propone-que-bases-de-datos-publicas-y-privadas-esten-cifradas |
| F30 | NIST, guía final de transición poscuántica (IR 8547) | 2026-10-27 | https://www.nist.gov/news-events/news/2026/10/nist-report-provides-guidelines-transition-post-quantum-cryptography |
| F31 | El Financiero, riesgos emergentes y proyecto poscuántico del Banco Central | 2026-09-10 | https://www.elfinancierocr.com/tecnologia/banco-central-identifica-nuevos-riesgos/2THWLUGNTZFNHC7CQL2UDBOTMI/story/ |
| F32 | CA/Browser Forum, votación SC-081v3 | 2025-04-11 | https://cabforum.org/2025/04/11/ballot-sc081v3-introduce-schedule-of-reducing-validity-and-data-reuse-periods/ |
| F33 | DigiCert, calendario de 200, 100 y 47 días (fragmento) | 2025-05-16 | https://digicert.com/blog/tls-certificate-lifetimes-will-officially-reduce-to-47-days |
| F34 | AmCham, foro sobre la era poscuántica | 2026-07-20 | https://amcham.cr/empresas-deben-prepararse-desde-ahora-para-la-era-post-cuantica/ |
| F35 | MICITT, webinar «Criptografía: ¿Estamos listos para lo Cuántico?» | 2026-09-24 | https://micitt.go.cr/eventos/webinar-virtual-criptografia-estamos-listos-para-lo-cuantico |
| F36 | IBM, avance hacia el sistema Starling | 2026-11-11 | https://www.ibm.com/quantum/blog/path-to-ibm-quantum-starling |
| F37 | arXiv 2505.15917, factorización de RSA de 2048 bits con menos de un millón de qubits | 2025-05-21 | https://arxiv.org/abs/2505.15917 |
| F38 | La Nación, Quantathon CR 2026 | 2026-05-27 | https://www.nacion.com/tecnologia/costa-rica-reunira-a-expertos-del-cern-y-jovenes/WGEDWVL5KBDI7A4QIHE3TSQXXU/story/ |
| F39 | Cámara de Industrias, encuesta 2026 con módulo de IA | 2026-09-07 | https://cicr.com/cicr-uso-de-la-inteligencia-artificial-gana-terreno-en-la-industria-manufacturera-pero-persisten-brechas-en-su-adopcion/ |
| F40 | El Mundo CR, estudio de un proveedor sobre automatización (21 respuestas) | 2026-09-19 | https://elmundo.cr/economia-y-negocios/43-de-las-empresas-en-costa-rica-pone-la-automatizacion-de-procesos-por-delante-de-otras-soluciones-de-ia/ |
| F41 | El Mundo CR, encuesta global sobre inversión y retorno de la IA | 2026-09-01 | https://elmundo.cr/cienciaytecnologia/60-de-las-empresas-espera-aumentar-inversiones-en-ia-durante-el-proximo-ano/ |
| F42 | UCR, IA en ministerios y órganos adjuntos | 2026-07-30 | https://www.ucr.ac.cr/noticias/2026/7/30/el-5-de-los-ministerios-y-organos-adjuntos-al-gobierno-central-ya-implementan-soluciones-informaticas-con-inteligencia-artificial.html |
| F43 | UCR, Censo TIC 2026 en municipalidades | 2026-10-15 | https://www.ucr.ac.cr/noticias/2026/10/15/voz-experta-las-municipalidades-en-la-era-de-la-inteligencia-artificial-ia.html |
| F44 | UCR, docentes capacitados en el curso interuniversitario de IA | 2026-09-14 | https://www.ucr.ac.cr/noticias/2026/9/14/como-integrar-la-inteligencia-artificial-en-las-aulas-universitarias-mas-de-100-docentes-de-la-ucr-ya-se-capacitaron.html |
| F45 | UNED, estudio con 483 personas académicas | 2026-05-14 | https://acontecer.uned.ac.cr/academia-senala-avances-y-desafios-eticos-en-el-uso-de-inteligencia-artificial-en-educacion/ |
| F46 | Delfino, oficialización de INTE/ISO/IEC 42001:2026 | 2026-03-16 | https://delfino.cr/2026/03/costa-rica-oficializa-norma-tecnica-para-la-gestion-y-gobernanza-de-la-inteligencia-artificial |
| F47 | Delfino, gestión de despido de 36 funcionarios de Hacienda | 2026-09-10 | https://delfino.cr/2026/09/hacienda-inicia-gestion-de-despido-contra-36-funcionarios-por-simular-actividad-en-teletrabajo |
| F48 | Poder Judicial, Circular 219-2024 (inscripción de peritos) | 2024-10-22 | https://nexuspj.poder-judicial.go.cr/document/avi-1-0003-13550 |
| F49 | El Observador, colegios profesionales ante el expediente 25.747 | 2026-08-29 | https://observador.cr/colegios-profesionales-cuestionan-proyecto-de-marta-esquivel-que-reformaria-la-colegiatura-obligatoria-en-costa-rica/ |
| F50 | Delfino, Coprocom sobre tarifas mínimas y colegiatura | 2026-09-11 | https://delfino.cr/2026/09/coprocom-pide-eliminar-tarifas-minimas-y-revisar-colegiatura-obligatoria |
| F51 | La República, fallo sobre cobros retroactivos a independientes | 2026-06-17 | https://www.larepublica.net/noticia/tribunal-le-pone-freno-a-la-ccss-con-el-cobro-retroactivo-a-trabajadores-independientes |
| F52 | Delfino, Colegio de Contadores Públicos sobre los fallos | 2026-07-03 | https://delfino.cr/2026/07/colegio-de-contadores-publicos-fallos-judiciales-facilitaran-defensa-ante-cobros-indebidos-de-la-ccss |
| F53 | Teletica, IA y empleo | 2026-09-03 | https://www.teletica.com/amp/noticias/la-ia-pone-bajo-presion-hasta-180-mil-empleos-en-costa-rica_416590 |
| F54 | UNED, análisis del centro de datos anunciado en Limón | 2026-09-17 | https://acontecer.uned.ac.cr/data-center-en-costa-rica-abre-oportunidad-tecnologica-pero-exige-certezas-sobre-energia-agua-y-viabilidad |
| F55 | El Observador, Contraloría sobre la demanda eléctrica | 2026-09-26 | https://observador.cr/costa-rica-podria-necesitar-mas-electricidad-de-la-prevista-por-el-ice-advierte-la-contraloria |
| F56 | UCR, nueva carrera en Computadoras y Semiconductores | 2026-10-29 | https://www.ucr.ac.cr/noticias/2026/10/29/por-que-costa-rica-necesita-una-nueva-carrera-en-computadoras-y-semiconductores-aqui-le-explicamos.html |
| F57 | Revista Summa, Junta Directiva 2026-2028 del CPIC | 2026-08-19 | https://revistasumma.com/costa-rica-cpic-apuesta-por-fortalecer-el-criterio-tecnico-ante-los-retos-tecnologicos-del-pais/ |
| F58 | White & Case, cambios a la ley europea de IA (fragmento) | 2026-08-04 | https://whitecase.com/insight-alert/eu-ai-omnibus-enters-force-amending-ai-act |
| F59 | Observatorio IA, tres proyectos de ley de IA (fragmento) | 2026-05-22 | https://observatorioia.org/es/analisis/02-tres-leyes-ia-cr |
| F60 | CRHoy, propuesta de Ley Marco de Soberanía Digital (fragmento) | 2026-09-26 | https://crhoy.com/tecnologia/camara-tecnologica-propone-ley-para-regular-ia-y-criptoactivos-en-costa-rica |
| F61 | MICITT, instrumentos de gobernanza digital | consulta 2026-12-03 | https://micitt.go.cr/gobierno-digital/gobernanza-digital |
| F62 | Contraloría, Índice de Transformación Digital 2026 | consulta 2026-12-03 | https://sites.google.com/cgr.go.cr/itd/inicio |
| F63 | CPIC, hoja de ruta de TI del colegio | consulta 2026-12-03 | https://sedevirtual.cpic.or.cr/roadmap |
| F64 | Costa Rica Noticias, CINDE y MTSS sobre IA y empleo en servicios | 2026-07-17 | https://costaricanoticias.cr/ia-empleo-servicios-globales-costa-rica/ |
| F65 | CPIC, webinars y transmisiones; congresos; jornadas | consulta 2026-12-03 | https://cpic.or.cr/webinars-y-transmisiones/ |
| F66 | CPIC, normativa (Ley 7537, Código de Ética, reglamentos) | consulta 2026-12-03 | https://cpic.or.cr/normativa-cpic/ |

### Lo que queda por verificar

1. **Retiro de ITIL 4 el 31-12-2027** y fecha exacta de lanzamiento de ITIL (Versión 5): solo aparece en terceros coincidentes como «plan actual» de PeopleCert; el retiro de COBIT 2019 sí está en fuente primaria (F20).
2. **Fechas exactas de 200, 100 y 47 días** de vigencia de certificados TLS: la votación (F32) confirma el inicio en marzo de 2026, el fin en marzo de 2029 y el destino de 47 días; el detalle intermedio viene de F33 y de otros fragmentos.
3. **Peritos:** la circular de honorarios 04-2026, el número de peritos informáticos inscritos y la publicación del CPIC que traslada solicitudes del Poder Judicial se vieron solo en fragmentos.
4. **Derecho Informático VI:** la página del curso bloqueó la lectura automática; su temario es el principal choque de V-029 y no se pudo revisar.
5. **CONASSIF 5-24:** se sabe que existe y que incluye perfil tecnológico y auditoría externa de TI; los artículos sobre reportes al órgano de dirección no se leyeron.
6. **Resultados numéricos del ITD 2026** de la Contraloría (están en un tablero no legible).
7. **Guía de MIDEPLAN específica para proyectos de TI:** no se halló; puede existir.
8. **Texto de los expedientes 25.826 y 25.747:** se conocen por notas de prensa y por el comunicado del CPIC.
9. **Proyecto de ley de ciberseguridad del MICITT:** anunciado el 2026-11-28, sin número de expediente.
10. **Licencias para enseñar COBIT 7:** parte del contenido es de pago; hay que leer la política de propiedad intelectual de ISACA antes de diseñar V-022.
11. **Datos descartados por fuente débil:** una nota que atribuye a una cámara que «el 70 % de los proyectos de IA no supera el piloto» no tiene enlace a la fuente original y no se usó; tampoco el dato de caída del empleo en zonas francas.
12. **Tamaño del colegio** («más de 8.000 colegiados») y fecha de creación de la Comisión de Computación Cuántica: vistos en fragmentos.

---

## (b) Quiénes son los colegiados y qué hace el CPIC

### Lo que dice la evidencia

- **Comisiones.** Diez temáticas (Acreditaciones, Ciberseguridad, Computación Cuántica con énfasis en criptografía poscuántica, CPIC Mujeres, Emprendimiento e Innovación, Gobierno y Gestión de T.I., Inteligencia Artificial, Relaciones Gubernamentales, Software y Telecomunicaciones) y seis regionales (Alajuela, Cartago, Guanacaste, Limón, Pérez Zeledón y Puntarenas) [F1]. La de Gobierno y Gestión de T.I. apoya a la Junta Directiva en la promoción de buenas prácticas y tiene cinco integrantes [F2].
- **Quiénes se postulan.** En el periodo 2026-2028 hubo 88 postulaciones de 73 personas y se nombró a 53. Las comisiones más buscadas fueron Acreditaciones (14), Ciberseguridad (12), Inteligencia Artificial (10) y Gobierno y Gestión de TI (9). Edad promedio de 44 años, 11 años de colegiatura en promedio, 56 hombres y 17 mujeres [F3]. Es una muestra pequeña y sesgada (los más activos), pero sugiere un núcleo de profesionales de media carrera, con experiencia de jefatura o especialización, más que recién graduados.
- **Educación continua.** El balance de julio de 2026 reporta 12 actividades, 812 participantes y 134 de zonas rurales, con actividades CicloTEC en sedes regionales [F7]. Un webinar de gobierno de datos e IA reunió a 41 personas y uno de salud mental a 36 [F65]: son audiencias modestas, útiles para calibrar expectativas.
- **Oferta sincrónica actual.** Las capacitaciones nuevas son de 20 h. Además de los cursos del catálogo que ya se conocían, existen la especialización de Derecho Informático (siete módulos, incluidos propiedad intelectual, evidencia forense y ética de la IA), tres módulos de Auditoría (auditoría de TI, continuidad y seguridad), Gestión de Riesgos de TI, NIST CSF 2.0, Introducción a ITIL v.4, Fundamentos de ISO/IEC 42001, dos cursos de Product Owner, varios de infraestructura y ciberseguridad, certificaciones internacionales y más de 450 cursos asincrónicos gratuitos [F4]. Un curso de 16 h cuesta al colegiado alrededor de 10.100 colones [F6]: el precio es bajo y el público es sensible a él.
- **Formato in house.** En setiembre de 2026 el CPIC impartió en el INA un taller de automatización e IA para 19 personas [F8]: existe un canal institucional además de la matrícula abierta.
- **Pronunciamientos de 2026.** Cédula digital de aceptación obligatoria desde enero de 2027 [F13]; resiliencia tras la interrupción global de un servicio en la nube [F9]; evidencia digital y herramientas que simulan actividad [F10]; expediente 25.747 sobre colegiatura [F11]; oferta de acompañamiento al nuevo gabinete en gobernanza, ciberseguridad, interoperabilidad y datos [F14]. La Junta Directiva 2026-2028 declaró como eje fortalecer el criterio técnico del colegio ante los retos del país [F57].
- **Representaciones.** El colegio tiene sillas en comités de normalización de INTECO (incluido el de inteligencia artificial), en la comisión nacional de seguridad en línea, en órganos universitarios y en mesas de la CCSS con colegios profesionales sobre trabajadores independientes [F12].
- **Servicios y normativa.** Bolsa de empleo, servicio legal, tribunal de ética, Código de Ética y un reglamento de comisiones aprobado en agosto de 2026 [F66].

### Lectura: nueve perfiles y lo que hoy no encuentran en la oferta

| Perfil | Qué necesita y no encuentra | Ideas o ángulos |
|---|---|---|
| Gerentes y jefaturas de TI | Hablar con la junta, decidir salidas en vivo, justificar inversión, ensayar una crisis | V-019, V-020, V-021, V-031, V-022 |
| Auditores de TI | Marcos nuevos, requisitos temáticos del IIA, simulacros que auditar | V-022, V-031, ángulo B1 |
| Arquitectos y analistas | Gobierno de datos, criptoagilidad, criterios de salida | V-023, V-024, V-020 |
| Docentes | Evaluar cuando la IA resuelve la tarea | V-027 |
| Peritos informáticos | El dictamen y la audiencia, no solo la herramienta forense | V-029 |
| Consultores independientes y emprendedores | Alcance, precio, contrato y obligaciones | V-030 |
| Personal de TI del sector público y municipal | Lineamientos de IA, marco de gestión de TI, medición | V-028, V-022, V-026 |
| Personal de zonas francas y exportadores de servicios | Medir el uso de IA, certificaciones de confianza | V-026, ángulo G4 |
| Profesionales jóvenes | Primer empleo en la era de la IA, paso a jefatura | ángulos F1 y F2 |

La oferta actual está cargada hacia herramientas (desarrollo, ciberseguridad ofensiva, nube, IA para programar) y hacia lo jurídico. Lo que casi no existe es **gestión**: cómo decide, informa, mide y responde una jefatura. Ese es el espacio natural de la comisión que coordina el instructor.

---

## (c) Mapa de ángulos nuevos

Cuarenta ángulos agrupados por necesidad profesional. Estado: **I** = convertido en idea, **P** = pendiente de profundizar, **D** = descartado. Las referencias [F#] remiten a la lista de fuentes.

### A. Gobernar y dirigir la TI

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| A1 Marcos que cambian de versión | COBIT 7 publicado el 2026-11-19; COBIT 2019 se retira el 2027-12-31 [F19, F20]; ITIL (Versión 5) [F21]; el marco del MICITT se basa en COBIT 2019 [F16] | Jefaturas de TI públicas, auditores, consultores | Taller de 8 h y, antes, charla de 60 a 90 min | Curso de 16 h del marco MICITT [F5]; Introducción a ITIL v.4; capítulo local de ISACA | I (V-022) |
| A2 Informe de TI para la junta | 56,1 % no evalúa servicios; 65,9 % no evalúa acuerdos [F17]; 39 % desconoce su inversión en ciberseguridad [F27]; evaluación a nivel de junta en COBIT 7 [F19] | Jefaturas, oficiales de seguridad, auditores | Taller de 8 h con plantilla publicable | Power BI (herramienta); curso MICITT (KPI como tema) | I (V-019) |
| A3 Decisión de salida en vivo | Salida ordenada sin validación; gerencias firmaron «por acatamiento» [F24]; control concentrado y comité eliminado [F23]; 45,2 % cumple lo planificado [F17] | Líderes de proyecto, jefaturas, arquitectos, auditores | Curso de 20 h; conversatorio previo | V-013 (mismo caso, otro objeto); Arquitectura 2; Auditoría I | I (V-020) |
| A4 Caso de negocio y beneficios | Sin modelo de propuesta de valor ni evaluación posterior; índice de 0,45 frente a 0,70 [F18] | Jefaturas, planificación, consultores | Curso de 20 h (semilla) | Product Owner; V-001; guía de MIDEPLAN por verificar | I (V-021) |
| A5 Gobierno de datos | OURdata de 0,14 frente a 0,53 [F18]; Conecta con 30 instituciones [F25]; factor de datos en COBIT 7 [F19]; interés de ministerios [F42] | Jefaturas de datos y TI, inteligencia de negocios | Curso de 20 h | V-009, V-012, V-013; IA para datos; webinar del CPIC | I (V-023) |
| A6 Plan de mejora del ICGTI | 36,2 % sin marco aprobado; 26 % sin roles definidos [F17]; el CPIC planea medirse con ICGTI e ITD [F63] | Instituciones públicas pequeñas | Herramienta de autodiagnóstico de la comisión | Curso de 16 h del marco MICITT [F5] | P |
| A7 Acuerdos de servicio y proveedores | 65,9 % no evalúa acuerdos [F17]; requisito temático de terceros del IIA desde 2026-09-15 [F26]; llamado del CPIC sobre terceros [F9] | Jefaturas, proveeduría, auditores | Taller de 8 h | V-001, V-004 | P |
| A8 ISO/IEC 38500:2024 | Tercera edición de 2024 [F22] | Órganos de dirección | Solo referencia dentro de V-019 | Ninguno | D |

### B. Asegurar, auditar y resistir

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| B1 Requisitos temáticos del IIA | Ciberseguridad vigente desde 2026-02-05, terceros desde 2026-09-15, resiliencia desde 2027-04-30 [F26] | Auditores internos y de TI | Curso o taller coimpartido | Módulos I a III de Auditoría (otro instructor) | P |
| B2 Auditar sistemas de IA | Credencial de auditoría de IA de ISACA (fragmentos) | Auditores | No | Gobernanza de IA N2; Derecho Informático V | D |
| B3 Simulacro de crisis de mesa | Llamado del CPIC [F9]; 68,9 % nunca evaluó su continuidad [F17]; incidentes de 15 a 35 [F28] | Jefaturas de TI y de negocio | Taller de 8 h, ideal in house | V-011; Auditoría II | I (V-031) |
| B4 Reporte en 24 horas y ley de ciberseguridad | Decreto 45061-MICITT [F27]; proyecto de ley anunciado [F28] | Seguridad, cumplimiento | Charla cuando haya texto | V-031; Derecho Informático IV | P |
| B5 Cifrado obligatorio (expediente 25.826) | Catálogo anual de estándares criptográficos; 18 meses para el Estado; multas [F29] | Seguridad, bases de datos | Insumo de V-024 | V-009 | I (V-024) |
| B6 Ciberseguros | Sin evidencia local | Gerencias, riesgo | Por definir | Gestión de Riesgos de TI | P |

### C. Prepararse para lo cuántico

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| C1 Inventario criptográfico y criptoagilidad | Guía final del NIST [F30]; certificados de 200, 100 y 47 días [F32, F33]; 62,5 % no sabía que necesita estrategia [F34] | Seguridad, infraestructura, arquitectos | Curso de 20 h coimpartido | V-018, V-009, V-003 | I (V-024) |
| C2 Estado real del hardware | 200 qubits lógicos previstos para 2029 [F36]; menos de un millón de qubits ruidosos para RSA-2048 [F37]; comisión nueva [F1] | Todos los colegiados, jefaturas | Charla de 2 h conjunta | Webinar del MICITT [F35]; foro de AmCham [F34] | I (V-025) |
| C3 Firma digital nacional poscuántica | Proyecto de 36 meses del Banco Central [F31] | Entidades que firman y validan documentos | Sesión 5 de V-024 | V-003 | I (V-024) |
| C4 Programar algoritmos cuánticos | Quantathon con la UCR y el CERN [F38] | Desarrolladores curiosos | No | Universidades | D |

### D. Usar IA sin programar

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| D1 Portafolio de usos de IA con medición | 53 % de la manufactura usa IA; 62,5 % de quienes no, por falta de conocimiento [F39]; solo 37 % ve impacto en el beneficio [F41] | Jefaturas no técnicas, PYME, transformación digital | Curso de 20 h; versión in house | Curso 0, Curso 1, productividad con asistente, automatización | I (V-026) |
| D2 IA en municipalidades | 88,4 % con uso; 1 de 43 con lineamientos; 4 con capacitación [F43]; sector más expuesto [F28] | Informáticos municipales, sedes regionales | Taller de 8 h regional | Gobernanza de IA N1 | I (V-028) |
| D3 Docentes de computación | 600 inscritos y 130 graduados del curso general; módulos por disciplina pendientes [F44]; estudio con 483 académicos [F45] | Docentes universitarios y técnicos | Curso de 20 h | Curso de Conare; simposio del CPIC | I (V-027) |
| D4 Agentes de oficina sin programar | Interés medido por un proveedor con 21 respuestas [F40] | Oficinistas | No | Automatización; APIs de IA N2 | D |
| D5 Formación del funcionariado | 50 % no se capacita formalmente; 5 % con soluciones implementadas [F42] | Ministerios y órganos adjuntos | Canal in house para V-026 y V-028 | Taller del INA [F8] | P |
| D6 Ley europea de IA para exportadores | Nuevos plazos (fragmento) [F58] | Exportadores de servicios | No | Gobernanza de IA N1 y N2; Derecho Informático V | D |
| D7 Proyectos de ley de IA | Tres expedientes y una ley marco propuesta (fragmentos) [F59, F60]; norma nacional 42001 [F46] | Relaciones Gubernamentales | Charla, no curso | Gobernanza de IA N1 | D |

### E. Ejercer la profesión

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| E1 Peritaje y evidencia digital laboral | 36 funcionarios en gestión de despido [F47]; recomendaciones del CPIC [F10]; el perito debe presentar certificación de su colegio [F48] | Peritos, auditores, consultores | Curso de 20 h coimpartido | Derecho Informático VI | I (V-029) |
| E2 Consultoría independiente | Fallos sobre cobros retroactivos [F51, F52]; Coprocom contra tarifas mínimas [F50]; mesas con la CCSS [F12] | Independientes, emprendedores | Taller de 8 h (semilla) | Derecho Informático III; Semana de Emprendimiento | I (V-030) |
| E3 Colegiatura voluntaria | Expediente 25.747; informática no figura entre las profesiones exceptuadas que citó la prensa [F49]; comunicado del CPIC [F11] | Junta Directiva, todos los colegiados | Charla o documento de posición | Ninguno | P |
| E4 Advertencia técnica por escrito | Gerencias que firmaron «por acatamiento» [F24]; Código de Ética [F66] | Quien recibe órdenes riesgosas | Sesión 5 de V-020 | Derecho Informático I | I (V-020) |
| E5 Monitoreo del teletrabajo | Capacidad técnica frente a autorización [F10]; caso de Hacienda [F47] | Jefaturas, recursos humanos | Taller con laboralista | Derecho Informático | P |
| E6 Cotizar cuando la IA abarata el código | Sin evidencia local | Independientes, empresas de software | Parte de V-030 | Ninguno | P |

### F. Liderar personas y carrera

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| F1 De técnico a jefatura | 73,2 % de instituciones sin plan de capacitación de TI [F17]; foro de habilidades blandas del CPIC [F65] | Jefaturas nuevas | Curso de 20 h, si se confirma la demanda | Product Owner; Scrum | P |
| F2 Primer empleo en la era de la IA | Empleo 19 % menor en personas de 22 a 25 años en puestos expuestos; no se mide en el país [F53]; menos plazas transaccionales [F64] | Jóvenes, estudiantes, sedes regionales | Charla | Bolsa de empleo | P |
| F3 Retención en el sector público | Evidencia general, no de TI | Jefaturas públicas | No | Ninguno | D |
| F4 Bienestar en equipos de TI | Webinar previo con 36 personas [F65] | Todos | No | Ya atendido | D |

### G. Entender la industria y el entorno

| Ángulo | Evidencia | A quién le sirve | Qué saldría | Choque con lo existente | Estado |
|---|---|---|---|---|---|
| G1 Semiconductores | Carrera nueva en disputa en Conare; hoja de ruta de COMEX [F56] | Docentes, jóvenes, zonas francas | Charla con invitado de la industria | Ninguno | P |
| G2 Centros de datos de IA, energía y agua | 200 MW anunciados, cerca del 14,6 % de la demanda de 2025 bajo supuestos [F54]; advertencia de la Contraloría sobre la planificación eléctrica [F55] | Colegiados en general, comisiones | Panel de la comisión | Ninguno | P |
| G3 TI sostenible | Sin evidencia | — | No | Ninguno | D |
| G4 Certificaciones de confianza para exportadores | Sin evidencia local | Zonas francas, exportadores | Por definir | Certificación ISO/IEC 27001 | P |
| G5 Licenciamiento de virtualización | Búsqueda sin resultados locales | Infraestructura | No | Ángulo previo de licencias de bases de datos | D |

---

## (d) Las sorpresas y por qué importan en Costa Rica ahora

1. **Los dos marcos de cabecera cambiaron casi a la vez y el país está montado sobre las versiones viejas.** ISACA publicó COBIT 7 el 19 de noviembre de 2026 y fijó el retiro de COBIT 2019 para el 31 de diciembre de 2027 [F19, F20]; PeopleCert publicó ITIL (Versión 5) en 2026 [F21]. Desde que la Contraloría derogó sus normas en 2020 [F15], cada institución declara su marco de gestión de TI, y la referencia del MICITT se construyó con COBIT 2019 [F16]. El catálogo del CPIC ofrece un curso sobre ese marco y una introducción a ITIL v.4. Nadie ha explicado todavía qué significa el cambio para una institución costarricense: es la oportunidad más inmediata de la comisión (V-022, empezando por una charla).

2. **La urgencia «cuántica» no es el computador cuántico: son los certificados.** Desde marzo de 2026 un certificado TLS público dura 200 días como máximo, en marzo de 2027 bajará a 100 y en 2029 a 47 [F32, F33]. El Banco Central aprobó un proyecto de 36 meses para llevar la jerarquía nacional de certificados a criptoagilidad y criptografía poscuántica [F31]. El NIST cerró en octubre de 2026 su guía de transición [F30] y un proyecto de ley local obligaría al MICITT a publicar cada año los estándares criptográficos mínimos [F29]. El primer paso —saber qué criptografía se usa y quién la renueva— casi nadie lo ha dado (V-024).

3. **El caso de gobernanza más instructivo del país ya está escrito por los órganos de control.** Sobre el ERP de la CCSS, la Defensoría documentó una salida en vivo ordenada sin validación técnica y gerencias que firmaron «por acatamiento» [F24]; la Auditoría Interna y la Contraloría coincidieron en la concentración del control sin segregación de funciones y la Contraloría habló de un mecanismo de captura de la gobernanza [F23]. Para un colegio profesional es material de enseñanza de primer orden, y nadie lo está usando para formar (V-020).

4. **Lo que la OCDE echa en falta no es tecnología.** El informe de 2026 no pide más sistemas: señala que no hay modelo de propuesta de valor, ni evaluación de impacto, ni análisis costo-beneficio posterior, ni estándares de diseño de servicios [F18]. Son competencias de gestión que ningún curso del catálogo enseña (V-021, V-019, V-026).

5. **La IA entró a las municipalidades por la puerta de atrás.** En el 88,4 % de los gobiernos locales consultados hay funcionarios usándola; solo uno de 43 tiene lineamientos y solo cuatro han capacitado [F43]. El MICITT dice que son el sector más expuesto y que a veces no tienen informáticos [F28]. El CPIC tiene seis comisiones regionales y un formato regional probado [F1, F7]: el problema y el canal coinciden (V-028).

6. **Un simulador de movimiento del ratón convirtió la evidencia digital laboral en tema nacional.** Hacienda inició la gestión de despido de 36 funcionarios [F47] y el CPIC respondió con un pronunciamiento técnico sobre cadena de custodia y sobre la diferencia entre actividad y productividad [F10]. Para ser perito judicial hay que presentar certificación del colegio [F48], justo cuando un proyecto de ley propone la colegiatura voluntaria [F11, F49]. El peritaje es una de las pocas funciones donde el valor del colegio se puede demostrar con hechos (V-029).

7. **Para los auditores hay obligaciones nuevas con fecha.** El IIA volvió obligatorios requisitos temáticos de ciberseguridad (5 de febrero de 2026) y de terceros (15 de setiembre de 2026), y el de resiliencia organizacional rige desde el 30 de abril de 2027 [F26]. No hay nada en la oferta del CPIC que lo mencione (ángulo B1; aprovechado en V-031).

8. **Un solo centro de datos anunciado podría equivaler a un séptimo de la demanda eléctrica del país.** El análisis de la UNED sobre el campus de 200 MW anunciado para Limón estima, con supuestos explícitos, cerca del 14,6 % de la demanda eléctrica nacional de 2025, y recuerda que la empresa vinculada perdió su régimen de zona franca en mayo de 2026 [F54]; la Contraloría advirtió que la planificación eléctrica usó un escenario de demanda baja [F55]. Es un tema donde el colegio puede aportar criterio técnico y que no estaba en ninguna pista (ángulo G2).

9. **Los docentes ya hicieron fila.** La UCR abrió 600 cupos para el curso interuniversitario de IA y anunció que los módulos por disciplina vendrán después [F44]; la UNED midió a 483 académicos y confirma que la IA ya se usa para evaluar [F45]. Falta la versión para quien enseña computación, que es justo la disciplina del colegio (V-027).

---

## (e) Sección especial: Comisión de Gobierno y Gestión de TI

La comisión tiene cinco integrantes, un mandato de promover buenas prácticas [F2] y una Junta Directiva que quiere fortalecer el criterio técnico del colegio [F57]. Lo que sigue está ordenado de menor a mayor esfuerzo.

### Charlas y conversatorios (un mes de preparación o menos)

| Producto | Contenido | Para qué sirve |
|---|---|---|
| «COBIT 7 en 60 minutos» | Qué cambió, qué no, fechas de retiro y qué significa para el marco declarado ante el MICITT | Ser los primeros en explicarlo; valida V-022 |
| «Salir en vivo o esperar: lecciones de un caso público» | Línea de tiempo del ERP de la CCSS solo con documentos oficiales y sin nombres | Valida V-020; posiciona a la comisión |
| «Computación cuántica sin humo» (con la Comisión de Computación Cuántica) | Estado real y tres decisiones para jefaturas | Es V-025; embudo de V-024 |
| «Cómo evaluar el anuncio de un centro de datos» (panel) | Energía, agua, conectividad y gobernanza del proyecto | Ángulo G2; requiere invitados |

### Productos de la comisión (no son cursos)

1. **Plantilla del informe de TI de una página para juntas directivas**, con ficha de indicadores. Sale del taller V-019 y puede publicarse con el sello de la comisión.
2. **Lista de verificación «Criterios mínimos para autorizar una salida en vivo»**, de dos páginas. Sale de V-020.
3. **Autodiagnóstico rápido frente al ICGTI** (ángulo A6): una hoja de cálculo con las prácticas donde más instituciones fallan —marco aprobado, servicios críticos definidos, evaluación de acuerdos de servicio, continuidad probada— y una comparación anónima entre las organizaciones de los colegiados que la llenen. Da a la comisión datos propios, que hoy no tiene.
4. **Nota técnica «Qué debe decidir hoy una jefatura de TI sobre criptografía poscuántica»**, de dos páginas, firmada por las dos comisiones.
5. **Guion de simulacro de mesa** reutilizable (de V-031), para que cualquier organización lo ejecute sola.
6. **Modelo de advertencia técnica por escrito** (de la sesión 5 de V-020), revisado con el servicio legal del colegio.

### Cursos y talleres

- **Programa «Gobernanza de TI aplicada» (tres piezas, 48 horas):** V-019 «El informe de TI que la junta directiva sí lee» (taller, 8 h) → V-020 «Salir en vivo o esperar» (curso, 20 h) → V-023 «Gobierno de datos mínimo viable» (curso, 20 h). Las tres tienen ajuste alto con el instructor y ninguna depende de un marco con licencia.
- **Segunda línea:** V-031 (simulacro de crisis), V-022 (marcos nuevos, coordinado con el instructor del curso existente) y V-021 (caso de negocio, cuando se valide la demanda).
- **Puente con otras comisiones:** V-024 con Computación Cuántica; V-026 y V-028 con Inteligencia Artificial y con las regionales; V-030 con Emprendimiento e Innovación.

### Agenda sugerida para el primer semestre de 2027

| Mes | Actividad |
|---|---|
| Enero | Charla «COBIT 7 en 60 minutos»; publicar la plantilla del informe de una página |
| Febrero | Taller V-019; conversatorio del caso público |
| Marzo | Charla V-025 conjunta; lanzar el autodiagnóstico del ICGTI |
| Abril a junio | Curso V-020 o V-023 según la validación; simulacro V-031 in house con una institución |

---

## (f) Ideas ordenadas por pertinencia

Criterios de 0 a 20: D = demanda, Df = diferenciación, V = viabilidad, U = urgencia, A = ajuste del instructor.

| Puesto | Id | Título | Formato | Etapa | Total | D | Df | V | U | A |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | V-019 | El informe de TI que la junta directiva sí lee | taller 8 h | explorada | 79 | 15 | 16 | 17 | 14 | 17 |
| 2 | V-023 | Gobierno de datos mínimo viable: dueños, glosario y catálogo | curso 20 h | explorada | 78 | 15 | 15 | 16 | 14 | 18 |
| 3 | V-026 | Del entusiasmo al caso medido: portafolio de usos de IA para su organización | curso 20 h | explorada | 78 | 16 | 14 | 16 | 15 | 17 |
| 4 | V-027 | Evaluar cuando la IA ya resuelve la tarea: rediseño para docentes de computación | curso 20 h | explorada | 78 | 14 | 15 | 16 | 15 | 18 |
| 5 | V-020 | Salir en vivo o esperar: gobernanza de proyectos de TI con casos públicos | curso 20 h | explorada | 77 | 15 | 17 | 14 | 16 | 15 |
| 6 | V-024 | Inventario criptográfico y criptoagilidad: prepararse para lo poscuántico | curso 20 h | explorada | 76 | 14 | 18 | 14 | 17 | 13 |
| 7 | V-028 | IA en la municipalidad: lineamientos de uso y primer caso en ocho horas | taller 8 h | explorada | 75 | 14 | 15 | 15 | 16 | 15 |
| 8 | V-031 | Simulacro de crisis de mesa: la mañana en que cae el proveedor | taller 8 h | explorada | 74 | 15 | 14 | 15 | 16 | 14 |
| 9 | V-021 | El caso de negocio de una inversión digital y sus beneficios | curso 20 h | semilla | 69 | 13 | 16 | 14 | 13 | 13 |
| 10 | V-022 | Su marco de gestión de TI ante COBIT 7 e ITIL (Versión 5) | taller 8 h | explorada | 69 | 16 | 13 | 11 | 17 | 12 |
| 11 | V-030 | Consultor independiente de TI: alcance, precio y contrato | taller 8 h | semilla | 67 | 15 | 16 | 12 | 13 | 11 |
| 12 | V-025 | Computación cuántica sin humo: qué hay, qué falta y qué decidir | charla 2 h | explorada | 64 | 13 | 14 | 15 | 12 | 10 |
| 13 | V-029 | El dictamen pericial informático: de la designación a la audiencia | curso 20 h | explorada | 58 | 12 | 14 | 10 | 13 | 9 |

**Cómo leer la tabla.**

- Los puntajes van de 58 a 79, por debajo de los de la primera exploración (62 a 89 entre las que tienen puntaje). Es esperable: aquellas ideas salían de la pila del instructor y tenían ajuste muy alto; estas salen de la necesidad del colegiado y varias piden otro especialista.
- **Cumplimiento de los mínimos:** cinco ideas de gobernanza o gestión de TI (V-019 a V-023), dos de cuántica o poscuántica (V-024, V-025), tres de IA práctica no técnica (V-026, V-027, V-028), dos del ejercicio profesional (V-029, V-030) y una de resiliencia (V-031).
- **V-022 es la más urgente y de las menos viables:** la noticia es de hace dos semanas, pero el contenido completo tiene licencia, el MICITT no ha actualizado su marco y ya hay otro instructor del CPIC en el tema. Por eso se propone empezar por la charla.
- **V-029 queda última no por falta de interés para el colegio**, sino porque el instructor no es perito ni abogado. Si el CPIC consigue a los coinstructores, su valor institucional es mayor que su puntaje.
- **Ninguna idea es mutación de una V existente:** el traslape exacto de huellas es 0 %. Los vecinos reales son V-013 (para V-020), V-011 (para V-031), V-009 y V-018 (para V-024) y V-003 (para V-023); cada idea explica la frontera en su campo `choques`.

---

## (g) Descartes

### Ángulos descartados del mapa

| Ángulo | Motivo |
|---|---|
| A8 ISO/IEC 38500:2024 | Norma breve y de pago; no da para un curso con producto. Se usa como referencia en V-019. |
| B2 Auditar sistemas de IA | Choca con Gobernanza de IA N2 y Derecho Informático V; evidencia en fragmentos. |
| C4 Programar algoritmos cuánticos | Pide un físico; sin demanda laboral local; lo cubren las universidades. |
| D4 Agentes de oficina sin programar | Repite la certificación de automatización, el módulo de productividad con asistente y APIs de IA N2. |
| D6 Ley europea de IA para exportadores | Choca con dos cursos de gobernanza de IA y uno de derecho; pide abogado. |
| D7 Proyectos de ley de IA | Sin texto aprobado; material de charla para Relaciones Gubernamentales. |
| F3 Retención de TI en el sector público | No lo resuelve un curso; evidencia no específica de TI. |
| F4 Bienestar en equipos de TI | Ya atendido con un webinar; fuera del ajuste. |
| G3 TI sostenible | Sin evidencia de exigencia ni de demanda. |
| G5 Licenciamiento de virtualización | La búsqueda local no devolvió nada. |

### Pistas que no se volvieron a explorar porque caen en ángulos o ideas previas

- **Soberanía de datos y nube del Estado:** ya es V-001.
- **FinOps o costos de nube:** ángulo previo descartado por falta de evidencia; sigue sin ella.
- **Identidad digital:** es el ángulo previo de la cédula digital. Solo se anota que hay evidencia nueva —aceptación obligatoria desde el 1 de enero de 2027 [F13]— que justifica retomarlo dentro del Vivero existente.
- **Contratación pública de TI y carteles:** ya es V-004.
- **Continuidad técnica y resiliencia tras 2022:** ya es V-011; aquí solo se propone el simulacro de decisión (V-031).
- **Políticas de uso de IA, ISO/IEC 42001 y riesgo de modelos:** cubiertos por Gobernanza de IA N1 y N2 y por el curso de fundamentos de la norma.
- **Propiedad intelectual y ética profesional como cursos propios:** cubiertos por Derecho Informático III y V; aquí aparecen como una cláusula (V-030) y una sesión (V-020).

### Ideas que se pensaron y no llegaron a `ideas.json`

- **«De técnico a jefatura de TI» (F1):** es una pista razonable, pero la evidencia es indirecta y no se logró definir un producto concreto por sesión. Queda pendiente.
- **Curso de 20 h de COBIT 7:** prematuro; se redujo a taller de 8 h (V-022).
- **Curso sobre los requisitos temáticos del IIA (B1):** valioso, pero pertenece al instructor de Auditoría.
- **Charla sobre colegiatura voluntaria (E3):** es un asunto de la Junta Directiva y no de Educación Continua.

---

## (h) Revisión adversaria

Se releyó el trabajo buscando razones para no creerle.

1. **La demanda es inferida, no medida.** Ninguna cifra dice cuántos colegiados pagarían por estos cursos. Las mediciones de la Contraloría, la OCDE o la UCR prueban que el problema existe, no que la gente se matricule. Las audiencias reales del CPIC son modestas: 41 personas en un webinar de gobierno de datos, 812 participantes en 12 actividades [F7, F65]. Los puntajes de demanda (12 a 16) son estimaciones.
2. **Sesgo hacia el sector público.** La mejor evidencia disponible es pública porque el Estado se mide y publica. El sector privado, las zonas francas y los exportadores de servicios quedan subrepresentados; solo V-026, V-024 y V-030 les hablan directamente, y el ángulo de certificaciones para exportadores quedó sin investigar.
3. **Riesgo de pisar a otros instructores.** V-022 toca el curso del marco MICITT, V-031 roza Auditoría II, V-029 roza Derecho Informático VI y V-028 es una versión corta de Gobernanza de IA N1. Sin una conversación previa con esos instructores, algunas ideas generarían conflicto interno en lugar de oferta nueva.
4. **Dependencia de coinstructores.** V-024 necesita un criptógrafo o integrante de la Comisión de Computación Cuántica; V-025, un físico que revise; V-029, un perito y una persona abogada; V-030, una abogada y una contadora. Si no aparecen, esas cuatro ideas no son viables tal como están.
5. **Tres ideas de IA más en un catálogo que ya tiene cerca de diez.** V-026, V-027 y V-028 son distintas entre sí y de lo existente, pero desde fuera pueden verse como más de lo mismo. Conviene lanzar una a la vez.
6. **El caso de la CCSS es delicado.** Tiene investigaciones abiertas y carga política. Usarlo exige trabajar solo con informes oficiales, sin nombres y con tono de aprendizaje; aun así, el colegio puede preferir no usarlo. V-020 sobrevive con el caso ficticio, pero pierde fuerza.
7. **Proyectos de ley que pueden morir.** Los expedientes 25.826 y 25.747 y el proyecto de ciberseguridad anunciado sostienen parte de la urgencia de V-024, V-029, V-030 y V-031. Si no avanzan, la urgencia baja; ninguna idea depende solo de ellos.
8. **Fuentes de prensa.** Varios datos (OCDE, Banco Central, Defensoría, expedientes) se leyeron en notas periodísticas y no en el documento original. Los números citados coinciden con lo que la prensa atribuye a esas instituciones, pero conviene bajar los originales antes de ponerlos en una diapositiva.
9. **Encuestas débiles.** El estudio de un proveedor con 21 respuestas [F40] no se usó como evidencia de ninguna idea. La encuesta de la Cámara de Industrias es sólida pero solo de manufactura (115 empresas). El censo municipal lo respondieron 43 gobiernos locales, no todos los del país.
10. **Marcos recién publicados.** COBIT 7 tiene dos semanas. Lo que se sabe viene del comunicado y de las preguntas frecuentes de ISACA; no se ha leído el marco. V-022 puede cambiar bastante cuando se lea.
11. **Los puntajes son juicio, no medición.** Otra persona razonable podría mover cualquier criterio dos o tres puntos. El orden entre V-019, V-023, V-026 y V-027 (79, 78, 78, 78) no es significativo.
12. **Lo que el instructor pidió y no se entregó del todo.** Pidió «liderazgo y gestión» (de técnico a jefatura, equipos híbridos, negociación con proveedores, deuda técnica ante la gerencia): solo quedaron como ángulos pendientes (F1, A7) y como sesiones dentro de otras ideas. Es la parte más floja del mapa.
13. **Casos ficticios.** Todos los nombres de organizaciones y la persona de los casos fueron inventados y están marcados; no se verificó uno por uno que no coincidan con una entidad real de nombre parecido. Conviene revisarlos antes de publicar.

---

## (i) Ángulos para las próximas semanas

**Semana 1: validar lo barato.**
- Leer el contenido de acceso básico de COBIT 7 y cruzarlo con los 14 procesos del marco del MICITT (para V-022 y para la charla).
- Pedir a Educación Continua las cifras de matrícula por curso de 2026, sobre todo de los de gestión (marco MICITT, riesgos, auditoría, ITIL): es la única forma de medir demanda real.
- Revisar el temario de Derecho Informático VI y hablar con los instructores de Auditoría y del curso del marco MICITT.

**Semana 2: cerrar los «por verificar» que afectan decisiones.**
- Artículos de CONASSIF 5-24 sobre reportes al órgano de dirección (V-019).
- Resultados del ITD 2026 de la Contraloría (A6).
- Guía de MIDEPLAN para proyectos de TI (V-021).
- Lista oficial de peritos informáticos y circular de honorarios (V-029).
- Texto de los expedientes 25.826 y 25.747.

**Semana 3: ángulos que quedaron sin evidencia.**
- **Liderazgo (F1):** buscar anuncios de empleo de jefaturas de TI y qué competencias piden; revisar el foro de habilidades blandas del CPIC.
- **Proveedores y acuerdos de servicio (A7):** buscar informes de auditoría interna sobre contratos de TI.
- **Certificaciones para exportadores (G4)** y **ciberseguros (B6):** buscar exigencias de clientes y aseguradoras en el país.
- **Primer empleo e IA (F2):** buscar datos de la bolsa de empleo del CPIC, cámaras y universidades.

**Semana 4: ángulos nuevos que asomaron y no se exploraron.**
- **Requisitos temáticos del IIA (B1)** como oferta conjunta con el instructor de Auditoría.
- **Centros de datos, energía y agua (G2)** como panel con especialistas en electricidad.
- **Semiconductores (G1)** con la academia y la industria.
- **Monitoreo del teletrabajo (E5)** como política modelo, con una persona laboralista.
- **Sector educación preuniversitaria:** quedó pendiente en la exploración anterior y aquí solo se abordó la docencia superior y técnica.
- **Ley de ciberseguridad (B4):** vigilar la presentación del proyecto del MICITT.
