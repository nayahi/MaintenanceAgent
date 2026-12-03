# Exploración de ángulos para cursos cortos del CPIC (2026-12-03)

> Ids de idea ya son los del Vivero (V-006 a V-017). Vivero: https://claude.ai/artifact/4sY5ii9kcrMB8Kvsr3erGB

**Corte:** 3 de diciembre de 2026 (2026-12-03). **Encargo:** ángulos nuevos para cursos de Educación Continua del CPIC bajo el lema «Cursos apropiados para la industria costarricense». **Alcance:** la web pública y los archivos del vivero de cursos que se me indicaron.

> Cada dato lleva su fecha. Lo que no pude confirmar dice «por verificar». Las organizaciones de los casos de estudio son ficticias y están marcadas como tales. No se nombran personas.

## Resumen

- **41 ángulos** en 10 grupos: 18 convertidos en idea, 13 pendientes de profundizar y 10 descartados.
- **12 ideas candidatas:** 8 técnicas de .NET y datos y 4 de IA práctica (cada una deja un producto funcionando). Cuatro traen ficha completa de seis sesiones: las tres primeras del orden y la mejor ubicada de IA.
- **Primeras cinco por pertinencia:**

| # | Id | Idea | Puntaje | Origen |
|---|---|---|---|---|
| 1 | V-006 | Cédula jurídica alfanumérica: cambiar un identificador sin romper producción (SQL Server y C#) | 89 | idea nueva |
| 2 | V-007 | Conciliación fiscal con T-SQL: del XML 4.4 al formulario 150 sin hojas de cálculo | 88 | idea nueva |
| 3 | V-008 | SQL Server 2016 sin soporte: subir de versión sin regresiones y con evidencia | 84 | mutación de V-002 (dividir) |
| 4 | V-009 | Datos personales dentro de SQL Server: cifrado, enmascaramiento, auditoría y expediente de brecha | 83 | idea nueva |
| 5 | V-010 | De .NET Framework a .NET 10 por tajadas: WebForms, WCF y EF6 con el sistema en producción | 82 | mutación de V-002 (dividir) |

- **Mutaciones de ideas existentes:** V-008 y V-010 dividen V-002 («Modernización de sistemas heredados .NET Framework y SQL Server») en su mitad de datos y su mitad de aplicación. Las otras diez son ideas nuevas.
- **Ángulos sorpresa:** el «Y2K tico» de la cédula jurídica alfanumérica (V-006); la conciliación fiscal que Hacienda ya hace del otro lado (V-007); un radar regulatorio construido con IA (V-016), y la migración de datos que «pasa, pero no cuadra» (V-013).
- **Lo más frágil de este informe:** la demanda se infiere, no se midió; 28 de las 79 fuentes citadas solo se conocen por el fragmento del buscador; la fecha de entrada de la cédula jurídica alfanumérica no está confirmada; el proyecto de ley 25.826 todavía no es ley. La sección f) lo detalla.

## a) Método y fuentes consultadas

### Qué se hizo

1. **Línea base.** Antes de buscar leí las cinco ideas del vivero (V-001 a V-005), las 23 entradas del catálogo y la página pública de cursos sincrónicos del CPIC ([CPIC, cursos sincrónicos, s. f., consultado 2026-12-03](https://cpic.or.cr/cursos-sincronicos/)), que confirma el formato de 20 horas en sesiones de tres horas y muestra publicada la oferta de enero y febrero de 2027.
2. **Búsqueda.** Hice 42 búsquedas en la web pública y pedí 57 páginas: 54 se leyeron completas y 3 fallaron (el PDF del Registro Nacional no abrió, la bolsa de empleo del CPIC bloqueó la lectura automática y un anuncio de empleo ya no existía).
3. **Fuentes citadas.** Este informe cita 79 fuentes: 50 leídas completas, 28 conocidas solo por el resultado del buscador (título, fecha y fragmento) y 1 que no se pudo abrir. Las segundas llevan la marca «solo fragmento» en cada cita; de ellas tomé únicamente datos puntuales (una fecha, un porcentaje, un titular). Cuatro páginas leídas no se citan: dos no aportaron datos propios, una es la portada de Educación Continua del CPIC y la cuarta, una nota del TEC sobre accesibilidad, resultó tener contenido anterior a la fecha de sus metadatos.
4. **Orden de preferencia.** Primero fuentes oficiales costarricenses (ministerios, Contraloría, superintendencias, hechos relevantes de entidades supervisadas); luego documentación oficial del fabricante para fechas de soporte y funciones; después prensa nacional; boletines de firmas legales y contables; blogs de proveedores (útiles para el detalle técnico, con interés comercial), y anuncios de empleo y fichas de contratación como señal de demanda.
5. **De ángulo a idea.** Un ángulo se convirtió en idea solo si tenía evidencia pública, un público identificable y una práctica que quepa en seis sesiones. Una idea se marca «explorada» cuando al menos dos de sus evidencias fueron leídas completas y son independientes; si no, queda como «semilla».

### Cómo se evitó repetir

A cada idea le puse una huella de 5 a 8 palabras clave en minúscula y sin tildes. Un programa la comparó con las huellas de V-001 a V-005, con palabras clave derivadas del campo «cubre» de las 23 entradas del catálogo y con las demás ideas de esta semana. La coincidencia es la cantidad de palabras clave compartidas dividida entre el tamaño de la huella nueva, medida de dos formas: igualdad exacta y una más laxa en la que una palabra clave contenida en otra también cuenta. Ninguna idea llega a 50 %; la más alta es V-008 con V-002 (3 de 7, 43 %). Aun así presento V-008 y V-010 como mutaciones de V-002 con el operador «dividir», porque lo son por contenido: juntas cubren lo que V-002 plantea como un solo curso. El anexo trae la tabla completa.

### Límites del método

- **No hay medición directa de demanda.** No hablé con nadie ni hay encuestas propias: la demanda se infiere de normas, informes de auditoría, prensa y anuncios.
- **Sesgo de las fuentes.** La prensa y las auditorías públicas hablan sobre todo del sector público y de lo que sale mal. La banca privada, las zonas francas y las pymes casi no publican sus problemas técnicos; lo que sé de ellas viene de cámaras y de proveedores.
- **El catálogo se conoce por una línea.** De cada curso existente solo tengo el nombre y una frase de cobertura; los temarios reales pueden cubrir más o menos de lo que supongo.
- **Sectores sin investigar esta semana:** salud y educación.
- **Fechas.** Varias páginas no declaran fecha de publicación (documentación del fabricante, anuncios de empleo, repositorios); en esos casos anoto «s. f.» y la fecha de consulta.

### Cómo leer las citas

Cada cita en línea es un enlace cuyo texto dice la fuente y la fecha del dato. «Solo fragmento» significa que no leí la página: solo el título, la fecha y el fragmento que devolvió el buscador. La tabla siguiente lista todas las fuentes por tipo.

### Fuentes citadas, por tipo

#### Fuentes oficiales e institucionales de Costa Rica (13)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [Registro Nacional: comunicado de la Dirección General sobre el cambio de formato de la cédula jurídica (PDF)](https://rnpdigital.com/personas_juridicas/documentos/Comunicado%20DG%20cambio%20formato%20de%20cedula%20juridica.pdf) | 2026-03 (metadatos del buscador: 2026-03-18) | no se pudo abrir | No se pudo abrir desde el entorno de trabajo; su contenido se toma de Delfino, KPMG y Officium Legal, que lo citan. |
| [Ministerio de Hacienda: actualización de los Anexos y Estructuras versión 4.4 y validación de comprobantes electrónicos](https://www.hacienda.go.cr/docs/ActualizacionAnexosyEstructurasVersion4.4CEv2.pdf) | 2026-04-22 (comunicado; cambios obligatorios desde 2026-11-01) | solo fragmento | — |
| [Ministerio de Hacienda, comunicado CP-08: Tributación amplía plazo para implementar cambios en comprobantes electrónicos](https://www.hacienda.go.cr/docs/CP08-TRIBUTACION_AMPLIA%20PLAZO_PARA_IMPLEMENTAR_CAMBIOS_EN_COMPROBANTES_ELECTRONICOS.pdf) | 2025-02-11 | solo fragmento | Versión 4.4 obligatoria desde 2025-09-01. |
| [Ley 8968, Protección de la Persona frente al Tratamiento de sus Datos Personales (texto completo en el Sistema Costarricense de Información Jurídica)](http://www.pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC) | ley de 2011; texto consultado 2026-12-03 | completa | Art. 6 (plazo de diez años y desasociación) y art. 10 (medidas de seguridad). |
| [Contraloría General de la República, informe DFOE-GOB-IAD-00003-2026: Seguridad de información y continuidad de los servicios digitales de Correos de Costa Rica](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf) | 2026-09-25 | completa | Leído completo. El enlace es una copia del PDF alojada por un medio; falta ubicar el enlace en cgr.go.cr. |
| [SUGEF: Manual de Información SICVECA (clases de datos en XML con XSD)](https://www.sugef.fi.cr/informacion_relevante/manuales/manual_de_informacion_sicveca.aspx) | s. f. (consultado 2026-12-03) | solo fragmento | — |
| [Acuerdo CONASSIF 5-24, reglamento de gobierno y gestión de la tecnología de información (versión 3)](https://www.sugef.fi.cr/normativa/normativa_transversal/documentos/CONASSIF%205-24%20%28v03%2015%20julio%202025%29.pdf) | 2025-07-15 | solo fragmento | Números de artículo citados por terceros: por verificar. |
| [SICOP: módulo de descarga de datos abiertos](https://www.sicop.go.cr/app/module/pcont/public/ce-open-data) | s. f. (consultado 2026-12-03) | completa | Réplica con hasta 24 horas de diferencia. |
| [CPIC: cursos sincrónicos (oferta de enero y febrero de 2027; cursos de 20 horas)](https://cpic.or.cr/cursos-sincronicos/) | s. f. (consultado 2026-12-03) | completa | — |
| [Coocique, hecho relevante: envío de clase de datos (prórrogas ante SUGEF por cambio de core transaccional)](https://coocique.fi.cr/blog/envio-de-clase-de-datos-2) | 2026-06-15 | completa | — |
| [Coopegrecia: solicitud de prórrogas de envíos XML SICVECA a SUGEF, mayo de 2026](https://www.coopegrecia.fi.cr/wp-content/uploads/2026/06/Informe-de-prorroga-para-web.pdf) | 2026-06 (oficio del 2026-06-05) | completa | — |
| [PROCOMER: exportaciones de bienes crecen 8 % en el primer trimestre de 2026](https://procomer.com/exportaciones-de-bienes-crecen-8-en-el-primer-trimestre-de-2026) | 2026-04-27 | solo fragmento | Dispositivos médicos: 44 % de las exportaciones de bienes del primer trimestre. |
| [Instituto Costarricense sobre Drogas: declaración de accesibilidad del sitio web](https://icd.go.cr/portalicd/declaracion-accesibilidad-icd) | 2026-03-18 | solo fragmento | — |

#### Cámaras y agencias de promoción (2)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [Cámara de Industrias de Costa Rica: uso de la inteligencia artificial gana terreno en la industria manufacturera, pero persisten brechas](https://cicr.com/cicr-uso-de-la-inteligencia-artificial-gana-terreno-en-la-industria-manufacturera-pero-persisten-brechas-en-su-adopcion) | 2026-09-07 | completa | Encuesta anual a manufactureras. |
| [CINDE: la IA redefine las habilidades que demandan las multinacionales con servicios globales en Costa Rica](https://cinde.org/es/noticias/la-ia-redefine-las-habilidades-que-demandan-las-multinacionales-con-servicios-globales-en-costa-rica) | 2026-06-29 | completa | — |

#### Documentación oficial de fabricantes y reguladores técnicos (15)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [Microsoft: .NET and .NET Core official support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) | actualizada 2026-11-10 | completa | — |
| [Microsoft: .NET Framework official support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-framework) | actualizada 2025-08-18 | completa | — |
| [Microsoft .NET Blog: .NET 8 and .NET 9 will reach End of Support on November 10, 2026](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support) | 2026-06-29 | solo fragmento | — |
| [Microsoft SQL Server Blog: SQL Server 2016 end of support is here: Plan your next steps](https://microsoft.com/en-us/sql-server/blog/2026/07/14/sql-server-2016-end-of-support-is-here-plan-your-next-steps) | 2026-07-14 | solo fragmento | — |
| [Microsoft Learn: Extended Security Updates FAQ - SQL Server](https://learn.microsoft.com/en-us/sql/sql-server/end-of-support/extended-security-updates-frequently-asked-questions?view=sql-server-ver17) | s. f. (consultado 2026-12-03) | solo fragmento | — |
| [Microsoft Support: Support for Windows Server 2016 will end in January 2027](https://support.microsoft.com/en-us/servicing/os/windows-10/2025/10/support-for-windows-server-2016-will-end-in-january-2027) | 2025-10 | solo fragmento | El día exacto (12 o 13 de enero de 2027) varía entre fuentes: por verificar. |
| [Microsoft Learn: Reporting Services consolidation FAQ](https://learn.microsoft.com/en-us/sql/reporting-services/reporting-services-consolidation-faq?view=sql-server-ver17) | s. f. (consultado 2026-12-03) | completa | — |
| [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) | s. f. (consultado 2026-12-03) | completa | — |
| [Azure SQL Devs' Corner: SQL Server 2025 Vector and AI features released in RTM](https://devblogs.microsoft.com/azure-sql/sql-server-2025-embraces-vectors-setting-the-foundation-for-empowering-your-data-with-ai) | 2025-11-18 | solo fragmento | — |
| [Microsoft Learn: Get started with incremental ASP.NET to ASP.NET Core migration](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/start) | s. f. (consultado 2026-12-03) | completa | — |
| [Microsoft Learn: Port from EF6 to EF Core](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/) | s. f. (consultado 2026-12-03) | completa | — |
| [Microsoft: CoreWCF support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/corewcf) | actualizada 2026-10-24 | completa | — |
| [Microsoft Learn: Shrink a database - SQL Server](https://learn.microsoft.com/en-us/sql/relational-databases/databases/shrink-a-database?view=sql-server-ver17) | s. f. (consultado 2026-12-03) | completa | — |
| [FDA: Quality Management System Regulation (QMSR)](https://www.fda.gov/medical-devices/postmarket-requirements-devices/quality-management-system-regulation-qmsr) | 2026-02-02 | solo fragmento | — |
| [FDA: Computer Software Assurance for Production and Quality Management System Software (guía)](https://www.fda.gov/regulatory-information/search-fda-guidance-documents/computer-software-assurance-production-and-quality-management-system-software) | 2026-02-03 | solo fragmento | El buscador la describe como borrador; la versión final previa es de septiembre de 2025. Estado vigente: por verificar. |

#### Prensa nacional (26)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [Delfino: Registro Nacional: nuevas cédulas jurídicas comenzarán a ser alfanuméricas a finales de 2026](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026) | 2026-03-24 | completa | — |
| [Delfino: Nuevos códigos de facturación electrónica entrarán en vigor este domingo](https://delfino.cr/2026/10/nuevos-codigos-de-facturacion-electronica-entraran-en-vigor-este-domingo) | 2026-10-30 | completa | — |
| [Delfino: Experto advierte que TRIBU-CR continúa presentando inconsistencias](https://delfino.cr/2026/02/experto-advierte-que-tribu-cr-continua-presentando-inconsistencias) | 2026-02-24 | completa | — |
| [La Nación: Hacienda achaca a Tribu-CR parte de la caída en recaudación tributaria](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story) | 2026-10-22 | completa | — |
| [La República (columna de un consultor de impuestos de Grant Thornton): TRIBU-CR: implicaciones en la determinación, control y conciliación del IVA](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva) | 2026-06-02 | completa | — |
| [La República: Contadores privados piden suspender multas e intereses por problemas con Tribu-CR](https://larepublica.net/noticia/contadores-privados-piden-suspender-multas-e-intereses-por-problemas-con-tribu-cr) | 2025-10-24 | solo fragmento | — |
| [Delfino: Hacienda da un año a contribuyentes para registrar números utilizados para cobrar por Sinpe Móvil](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil) | 2026-11-20 | completa | — |
| [Diario Extra: Hacienda pedirá información de transacciones Sinpe a Banco Central](https://diarioextra.com/noticia/hacienda-pedira-informacion-de-transacciones-sinpe-a-banco-central) | 2026-07-09 (según metadatos) | completa | El sitio muestra «2 de diciembre de 2026» en todas las notas consultadas; se usa la fecha de los metadatos. |
| [El Observador: Banco Central prepara Sinpe Móvil con QR y «alias» para reducir pagos en efectivo](https://observador.cr/banco-central-prepara-sinpe-movil-con-qr-y-alias-para-reducir-pagos-en-efectivo) | 2026-08-21 | completa | La nota da cifras «entre enero y agosto» de 2026 aunque está fechada el 21 de agosto: periodo por verificar. |
| [La República: SINPE Móvil de Caja de ANDE tendrá nuevos límites de transferencia](https://larepublica.net/noticia/sinpe-movil-de-caja-de-ande-tendra-nuevos-limites-de-transferencia-para-mayor-seguridad-de-sus-accionistas-2) | 2026-04-20 | solo fragmento | El tope de ₡100.000 diarios desde el 2026-06-01 proviene del fragmento del buscador de una réplica de la nota. |
| [Delfino: TSE insta a entidades públicas y privadas a solicitar verificador gratuito de cédula digital antes de enero](https://delfino.cr/2026/12/tse-insta-a-entidades-publicas-y-privadas-a-solicitar-verificador-gratuito-de-cedula-digital-antes-de-enero) | 2026-12-02 | completa | — |
| [Teletica: Más de un año después, cédula digital será de aceptación obligatoria en instituciones](https://teletica.com/politica/mas-de-un-ano-despues-cedula-digital-sera-de-aceptacion-obligatoria-en-instituciones_420897) | 2026-11-10 | completa | — |
| [Diario Extra: Nuevo sistema aduanero entrará en funcionamiento el próximo año](https://diarioextra.com/noticia/nuevo-sistema-aduanero-entrara-en-funcionamiento-el-proximo-ano) | 2026-10-01 (según metadatos) | completa | El sitio muestra «2 de diciembre de 2026» en todas las notas consultadas; se usa la fecha de los metadatos. |
| [Delfino: Modernización aduanera: el reto de avanzar sin generar inseguridad jurídica](https://delfino.cr/2026/12/modernizacion-aduanera-el-reto-de-avanzar-sin-generar-inseguridad-juridica) | 2026-12-03 | solo fragmento | — |
| [Teletica: Micitt: incidentes de ciberseguridad en instituciones públicas pasan de 15 a 35 en un año](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975) | 2026-11-28 | completa | — |
| [CRHoy: Fallas en gestión de tecnología exponen al INVU a ciberataques y pérdida de información](https://crhoy.com/nacionales/fallas-en-gestion-de-tecnologia-exponen-al-invu-a-ciberataques-y-perdida-de-informacion) | 2026-03-11 | solo fragmento | Solo se conocen el titular y un fragmento; no se usa para ningún dato concreto. |
| [Delfino: Poder Judicial exigirá doble autenticación para consultar expedientes en línea](https://delfino.cr/2026/08/poder-judicial-exigira-doble-autenticacion-para-consultar-expedientes-en-linea) | 2026-08-12 | solo fragmento | — |
| [Delfino: Contraloría advierte que 18 vulnerabilidades críticas en servicios digitales de Correos de Costa Rica siguen sin resolverse](https://delfino.cr/2026/10/contraloria-advierte-que-18-vulnerabilidades-criticas-en-servicios-digitales-de-correos-de-costa-rica-siguen-sin-resolverse) | 2026-10-07 | completa | — |
| [Semanario Universidad: CCSS cumple primer año con el sistema ERP-SAP entre problemas de inventarios y estados financieros pendientes](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes) | 2026-06-03 | completa | — |
| [CRHoy: Alertan fallas contables por ₡4,2 billones en inversiones de la CCSS](https://crhoy.com/nacionales/alertan-fallas-contables-en-inversiones-por-%E2%82%A142-billones-de-la-ccss) | 2026-11-05 | completa | — |
| [La República: Exportaciones de Costa Rica llegan a \$19.621 millones a finales de octubre](https://larepublica.net/exportaciones-de-costa-rica-llegan-a-19-621-millones-a-finales-de-noviembre-con-un-crecimiento-de-3) | 2026-11-23 | solo fragmento | — |
| [La República: Trabajadores de Costa Rica son los que más usan inteligencia artificial en América Latina y el Caribe](https://larepublica.net/trabajadores-de-costa-rica-son-los-que-mas-usan-inteligencia-artificial-en-america-latina-y-el-caribe) | 2026-09-22 | completa | La cifra proviene de un informe global de difusión de IA publicado por un fabricante de software. |
| [El Observador: Costa Rica en punto de inflexión: disminuye por primera vez la cantidad de empleados en sector servicios de trasnacionales](https://observador.cr/costa-rica-en-punto-de-inflexion-disminuye-por-primera-vez-la-cantidad-de-empleados-en-sector-servicios-de-trasnacionales) | 2026-01-19 | completa | — |
| [Infobae: Automatización supera a otras soluciones de IA entre prioridades empresariales en Costa Rica, según estudio](https://infobae.com/costa-rica/2026/09/19/automatizacion-supera-a-otras-soluciones-de-ia-entre-prioridades-empresariales-en-costa-rica-segun-estudio) | 2026-09-19 | completa | Estudio con muestra pequeña (n=21): evidencia débil. |
| [El Observador: Denuncias por estafa informática bajan 53,8 %, pero OIJ advierte presencia del crimen organizado](https://observador.cr/denuncias-por-estafa-informatica-bajan-538-pero-oij-advierte-presencia-del-crimen-organizado) | 2026-11-13 | completa | — |
| [Costa Rica Noticias: OIJ desarticula fraude con comprobantes falsos de Sinpe](https://costaricanoticias.cr/oij-banda-comprobantes-falsos-sinpe-movil) | 2026-07-17 | solo fragmento | — |

#### Boletines de firmas profesionales (6)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [KPMG Costa Rica: Cambios recientes en comprobantes electrónicos y plazos tributarios](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html) | 2026-05-08 | completa | — |
| [BDO Costa Rica: Reforma a Ley de Datos Personales propone cifrado obligatorio y notificación de brechas en 72 horas](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor) | 2026-11-04 | completa | — |
| [PwC Interaméricas: Proyecto de reforma a la Ley de Protección de la Persona frente al Tratamiento de sus Datos Personales (PDF)](https://pwc.com/ia/es/publicaciones/Noticias-Tax-Legal/Tax-and-legal-2026/Proyecto-de-Reforma-a-la-Ley-de-Proteccion-de-la-Persona.pdf) | 2026-10-26 | solo fragmento | — |
| [BDO Costa Rica: Cambios regulatorios de la PRODHAB en 2026](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026) | 2026-09-07 | completa | — |
| [BDO Costa Rica: De la tarjeta al celular: firma digital móvil en Costa Rica](https://bdo.cr/es-cr/publicaciones/2026/de-la-tarjeta-al-celular-firma-digital-movil-en-costa-rica) | 2026-03-03 | solo fragmento | — |
| [Officium Legal: 3-101-A00001: la letra que pondrá a prueba a su empresa](https://blog.officiumlegal.com/es/servicios-legales-empresariales/3-101-a00001-la-letra-que-pondra-a-prueba-a-su-empresa) | 2026-07-28 | completa | — |

#### Blogs y sitios de proveedores (tienen interés comercial) (8)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [pvf.app (proveedor de facturación): Cédula jurídica alfanumérica: qué cambia y cuándo](https://pvf.app/recursos/cedula-juridica-alfanumerica) | 2026-10-05 | completa | — |
| [Gosocket (proveedor de facturación): Transición a cédula jurídica alfanumérica](https://gosocket.net/centro-de-recursos/transicion-a-cedula-juridica-alfanumerica) | 2026-03-26 | completa | Indica que los detalles técnicos del formato no se habían publicado a esa fecha. |
| [Siempre al Día (blog de un proveedor de software contable): Conciliar la facturación electrónica 4.4 con IVA en TRIBU-CR](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr) | 2026-05-11 | completa | — |
| [HDC Billing (proveedor de facturación): TRIBU-CR: declaración de IVA, formulario 150](https://billingcr.com/recursos/tribu-cr-declaracion-iva-formulario-150) | 2026-08-22 | completa | El PIN de 14 caracteres aparece solo como titular enlazado en esta página: por verificar en la fuente oficial. |
| [bdvanguardia (proveedor de software financiero): La evolución de SINPE y los cambios que deben considerar las entidades](https://bdvanguardia.com/la-evolucion-de-sinpe-y-los-cambios-que-deben-considerar-las-entidades) | 2026-08-27 | completa | — |
| [Navhera (estudio web): Accesibilidad web en Costa Rica: qué obliga la ley y qué mide un auditor](https://navhera.com/blog/accesibilidad-web-costa-rica) | 2026-08-12 | completa | — |
| [Softland: curso Transact-SQL para consultas y reportes en Softland ERP](https://softland.com/ar/servicios/formacion/capacitaciones/transact-sql-para-consultas-y-reportes-en-softland) | 2026-04-14 | solo fragmento | Página del sitio del fabricante para Argentina; la empresa también opera en Costa Rica. |
| [IA Licitaciones: monitoreo comercial de carteles de SICOP](https://ialicitaciones.com/licitaciones-costa-rica/) | s. f. (consultado 2026-12-03) | solo fragmento | — |

#### Anuncios de empleo (4)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [CPIC Servicios, bolsa de empleo: Administrador de Base de Datos](https://cpic.or.cr/empleos/administrador-de-base-de-datos-2) | 2026-07-14 | solo fragmento | Pide SQL Server 2019, 2022 y 2025; la página bloqueó la lectura automática. |
| [Anuncio de empleo: Desarrollo web (.NET) para un proyecto de hasta cuatro años en Costa Rica (.NET Framework, WCF, SSRS)](https://easyapplyrekluti.recruitee.com/o/desarrollo-web-net) | s. f. (consultado 2026-12-03) | completa | — |
| [Anuncio de empleo: Desarrollador web sénior (.NET) para un «gran concurso» de cuatro años (SQL Server 2008 a 2022, WCF, Workflow Foundation)](https://careers-page.com/initiumsoft/job/4R698WYV) | s. f. (consultado 2026-12-03) | completa | — |
| [LinkedIn: listado de empleos de Validation Engineer en Costa Rica](https://cr.linkedin.com/jobs/validation-engineer-empleos) | s. f. (consultado 2026-12-03) | solo fragmento | Listado sin fecha; no mide demanda de validación de sistemas computarizados. |

#### Contrataciones públicas (fichas de terceros sobre datos de SICOP) (3)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [SICOP 2026LD-000038-0015800001 (INAMU): servicio de horas por demanda para mantenimiento, actualización, mejoras, modificación y migración de sistemas en producción (ficha en CR Inteligente)](https://crinteligente.com/contrataciones/sicop-2026ld-000038-0015800001) | 2026-09-28 | completa | — |
| [SICOP 2026LE-000023-0012800001 (Bomberos): servicios para la implementación, migración y operación de un modelo DevOps (ficha en Licitaya)](https://licitayacr.com/licitaciones/2026LE-000023-0012800001) | 2026-10-07 (publicación en SICOP; la ficha consultada está fechada 2026-10-08) | completa | — |
| [SICOP 2026XE-000107-0001000001 (Grupo INS): adquisición de servicios de nube según demanda (ficha en Licitaciones Costa Rica)](https://licitacionescostarica.com/licitaciones/2026XE-000107-0001000001) | 2026-07-06 (publicación en SICOP; la ficha consultada está fechada 2026-08-11) | solo fragmento | — |

#### Repositorios de código (2)

| Fuente | Fecha | Lectura | Nota |
|---|---|---|---|
| [Repositorio DojoCodingLabs/hacienda-cr: SDK, CLI y servidor MCP para comprobantes electrónicos 4.4](https://github.com/DojoCodingLabs/hacienda-cr) | s. f. (consultado 2026-12-03; su informe de conformidad está fechado 2026-10-14) | completa | — |
| [Repositorio sicop_mcp (GitHub): servidor abierto para consultar los datos de SICOP desde agentes](https://github.com/Ale241302/sicop_mcp) | s. f. (consultado 2026-12-03) | solo fragmento | — |

## b) Mapa de ángulos

Son 41 ángulos en 10 grupos por sector o por dolor. La tabla da la vista rápida; debajo, cada ángulo dice qué pasa (con su evidencia), a quién le duele, qué curso podría salir y si el catálogo ya lo cubre.

| Código | Ángulo | Estado | Ideas |
|---|---|---|---|
| H1 | El motor de comparación de TRIBU-CR: conciliar XML 4.4, ERP y formulario 150 | convertido en idea | V-007 |
| H2 | Los anexos 4.4 no dejan de moverse: emisor y receptor propios que aguanten cambios | pendiente de profundizar | — |
| H3 | Hacienda pide los números de SINPE Móvil: cobros que deben cuadrar con comprobantes | convertido en idea | V-007, V-014 |
| H4 | CABYS: el código que decide la tarifa | convertido en idea | V-017 |
| H5 | ATENA: el nuevo sistema aduanero sale por partes desde 2027 | pendiente de profundizar | — |
| H6 | Documentos que no llegan como XML | convertido en idea | V-014 |
| I1 | El «Y2K tico»: la cédula jurídica alfanumérica | convertido en idea | V-006 |
| I2 | La cédula digital (IDC) es de aceptación obligatoria desde el 1.º de enero de 2027 | pendiente de profundizar | — |
| S1 | SQL Server 2016 y Windows Server 2016 se quedan sin soporte | convertido en idea | V-008 |
| S2 | .NET Framework sigue en producción: WebForms, WCF y EF6 | convertido en idea | V-010 |
| S3 | El .NET «moderno» también vence: .NET 8 y 9 sin soporte desde el 2026-11-10 | convertido en idea | V-010 |
| S4 | Reportes heredados: SSRS llega a su última versión | pendiente de profundizar | — |
| S5 | Entender código heredado y generar pruebas con IA antes de migrar | descartado | — |
| D1 | Bases que solo crecen: archivado, purga y el mito del shrink | convertido en idea | V-012 |
| D2 | Respaldos que nadie ha restaurado | convertido en idea | V-011 |
| D3 | Datos personales: cifrado obligatorio y 72 horas para avisar | convertido en idea | V-009 |
| D4 | Los datos pasaron, pero no cuadran | convertido en idea | V-013 |
| D5 | XML para el regulador: SICVECA y sus XSD | pendiente de profundizar | — |
| D6 | Rendimiento en cierres de mes | descartado | — |
| D7 | Excel como sistema paralelo | convertido en idea | V-007, V-015 |
| P1 | SINPE cambia por dentro: DTR rediseñado, Padrón Único de Cuentas e IBAN de origen | pendiente de profundizar | — |
| P2 | Fraude y estafa informática | descartado | — |
| P3 | CONASSIF 5-24: auditoría externa de TI y pruebas periódicas | descartado | — |
| C1 | Aplicaciones heredadas sin inicio de sesión único ni autenticación robusta | pendiente de profundizar | — |
| C2 | Vulnerabilidades críticas sin atender y componentes en fin de vida | descartado | — |
| C3 | Municipalidades: las más expuestas y a veces sin informáticos | pendiente de profundizar | — |
| Z1 | Software para plantas reguladas de dispositivos médicos | pendiente de profundizar | — |
| Z2 | Datos de salud e interoperabilidad clínica | pendiente de profundizar | — |
| Z3 | Centros de servicios: menos trabajo transaccional, más analítico | convertido en idea | V-014, V-015 |
| IA1 | Texto a SQL con controles | convertido en idea | V-015 |
| IA2 | IA dentro de la base de datos: SQL Server 2025 | convertido en idea | V-017 |
| IA3 | Radar regulatorio para TI | convertido en idea | V-016 |
| IA4 | Mesa de ayuda con IA para equipos pequeños | pendiente de profundizar | — |
| IA5 | Vigía de carteles de SICOP para proveedores de TI | descartado | — |
| IA6 | Consultar documentación interna con IA | descartado | — |
| IA7 | Conceptos y alfabetización en IA | descartado | — |
| N1 | Costos de nube | descartado | — |
| N2 | Ediciones y licencias de SQL Server 2025 | convertido en idea | V-008 |
| N3 | Contratos por demanda de mantenimiento y migración | pendiente de profundizar | — |
| X1 | Accesibilidad web (Ley 7600 y WCAG) | descartado | — |
| X2 | Sector educación | pendiente de profundizar | — |

### H. Hacienda Digital y cumplimiento tributario

#### H1. El motor de comparación de TRIBU-CR: conciliar XML 4.4, ERP y formulario 150

- **Qué pasa:** Desde el 6 de octubre de 2025 el IVA se declara en el formulario 150 de TRIBU-CR, organizado por tarifa. Un motor de comparación cruza cada XML 4.4 emitido y recibido contra lo declarado y conserva las diferencias durante los cuatro años de prescripción; el prellenado de la proporcionalidad se anunció para diciembre de 2026 (dato de un blog de proveedor, 2026-05-11). Un consultor de impuestos describe que muchos sistemas contables no separan las líneas por tarifa y que los contribuyentes concilian con «fórmulas avanzadas en herramientas ofimáticas» (2026-06-02). En octubre de 2026 Hacienda admitió que la transición afectó la recaudación; su informe de cierre de 2025 reportó ¢35.672 millones que no pudo clasificar por impuesto (2026-10-22).
- **Evidencia:** [Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr); [La República, columna, 2026-06-02](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva); [La Nación, 2026-10-22](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story); [Delfino, 2026-02-24](https://delfino.cr/2026/02/experto-advierte-que-tribu-cr-continua-presentando-inconsistencias).
- **A quién le duele:** Analistas y desarrolladores que dan soporte al ERP y a contabilidad; DBA de pymes, comercios y cooperativas; personal técnico de despachos contables.
- **Curso que podría salir:** Conciliación fiscal con T-SQL (V-007).
- **¿Lo cubre el catálogo?** No lo cubre. «SQL Server y Power BI» es analítica general e «IA para datos» es consulta asistida.
- **Estado:** convertido en idea (V-007). Dolor mensual, documentado y con raíz en los datos; ajuste directo con T-SQL.

#### H2. Los anexos 4.4 no dejan de moverse: emisor y receptor propios que aguanten cambios

- **Qué pasa:** La versión 4.4 es obligatoria desde el 2025-09-01. El 2026-04-22 Hacienda comunicó una actualización de anexos que rige desde el 2026-11-01: códigos de referencia 13 a 17, 19 y 20, ajuste del código 12 e identificación alfanumérica; el Colegio de Contadores Públicos advirtió que las correcciones con códigos 13 a 15 se atribuyen al periodo del comprobante original. Según el sitio de un proveedor, desde julio de 2026 las llaves criptográficas nuevas exigen un PIN de 14 caracteres (por verificar). La comunidad mantiene herramientas abiertas para la firma XAdES-EPES y la API, todavía incompletas.
- **Evidencia:** [Ministerio de Hacienda, anexos 4.4, 2026-04-22, solo fragmento](https://www.hacienda.go.cr/docs/ActualizacionAnexosyEstructurasVersion4.4CEv2.pdf); [KPMG Costa Rica, 2026-05-08](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html); [Delfino, 2026-10-30](https://delfino.cr/2026/10/nuevos-codigos-de-facturacion-electronica-entraran-en-vigor-este-domingo); [HDC Billing, 2026-08-22](https://billingcr.com/recursos/tribu-cr-declaracion-iva-formulario-150); [repositorio hacienda-cr, s. f., consultado 2026-12-03](https://github.com/DojoCodingLabs/hacienda-cr).
- **A quién le duele:** Casas de software que venden ERP o puntos de venta; equipos internos con emisor propio.
- **Curso que podría salir:** Emisor y receptor 4.4 resiliente en .NET: firma, reintentos, idempotencia y pruebas de contrato ante cada cambio de anexo.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. Falta medir cuántas organizaciones mantienen emisor propio frente a las que usan un proveedor y confirmar cómo se accede hoy al ambiente de pruebas (por verificar).

#### H3. Hacienda pide los números de SINPE Móvil: cobros que deben cuadrar con comprobantes

- **Qué pasa:** El Decreto 45953-H (2026-10-16) y la resolución MH-DGT-RES-0037-2026 (publicada el 2026-11-20, rige el 2027-01-18) obligan a registrar ante Tributación los números con que se cobra por SINPE Móvil; quienes ya están inscritos tienen doce meses desde la publicación, según el transitorio (hay una posible discrepancia con el decreto: por verificar). Hacienda anunció además que pedirá información de transacciones al Banco Central (2026-07-09). Una nota de prensa atribuye a SINPE Móvil 446,1 millones de transacciones «entre enero y agosto» de 2026; la nota está fechada el 2026-08-21, así que el periodo exacto queda por verificar.
- **Evidencia:** [Delfino, 2026-11-20](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil); [Diario Extra, 2026-07-09](https://diarioextra.com/noticia/hacienda-pedira-informacion-de-transacciones-sinpe-a-banco-central); [El Observador, 2026-08-21](https://observador.cr/banco-central-prepara-sinpe-movil-con-qr-y-alias-para-reducir-pagos-en-efectivo).
- **A quién le duele:** Comercios, profesionales independientes y pymes que cobran con varios números; quien les mantiene los sistemas.
- **Curso que podría salir:** Una sesión completa de V-007 (cobros SINPE contra comprobantes) y un caso de V-014 (comprobantes de transferencia).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** convertido en idea (V-007, V-014). Tiene fecha cierta (2027-01-18) y se resuelve con las mismas técnicas de conciliación y extracción.

#### H4. CABYS: el código que decide la tarifa

- **Qué pasa:** El código CABYS de cada línea determina la tarifa del IVA y, con ella, el bloque del formulario 150 donde cae la venta; un catálogo mal clasificado produce diferencias que el motor de comparación registra. No encontré una medición pública de cuántos catálogos están mal clasificados (por verificar).
- **Evidencia:** [Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr); [repositorio hacienda-cr, s. f., consultado 2026-12-03](https://github.com/DojoCodingLabs/hacienda-cr).
- **A quién le duele:** Comercios y distribuidores con miles de artículos; implementadores de ERP.
- **Curso que podría salir:** Clasificador CABYS con búsqueda semántica dentro de SQL Server (V-017).
- **¿Lo cubre el catálogo?** «APIs de IA N1» enseña embeddings y RAG en general; no este producto ni la variante dentro del motor.
- **Estado:** convertido en idea (V-017). Da un caso costarricense concreto a la IA dentro de la base de datos.

#### H5. ATENA: el nuevo sistema aduanero sale por partes desde 2027

- **Qué pasa:** Hacienda descartó los planes piloto y hará cuatro salidas a producción, dos por año; la primera, de exportaciones, en el primer trimestre de 2027. Hacienda Digital está en estado «crítico»: 52,2 % de avance físico y 23,8 % de ejecución financiera a junio de 2026. Para el 2027-01-11 se prevén nuevos requerimientos de información en tránsitos y manifiestos (fragmento de buscador, por verificar en la fuente).
- **Evidencia:** [Diario Extra, 2026-10-01](https://diarioextra.com/noticia/nuevo-sistema-aduanero-entrara-en-funcionamiento-el-proximo-ano); [Delfino, 2026-12-03, solo fragmento](https://delfino.cr/2026/12/modernizacion-aduanera-el-reto-de-avanzar-sin-generar-inseguridad-juridica).
- **A quién le duele:** Agencias aduanales, exportadores de zona franca y proveedores de software de comercio exterior.
- **Curso que podría salir:** Integración con ATENA (mensajería y pruebas).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. No hay especificaciones técnicas públicas verificadas; retomarlo cuando Hacienda publique las de la primera salida.

#### H6. Documentos que no llegan como XML

- **Qué pasa:** Entre los cinco errores frecuentes del formulario 150 está olvidar la factura electrónica de compra por servicios pagados al exterior, que llegan como PDF o correo. Los cobros por SINPE suelen respaldarse con el comprobante que muestra quien paga; en julio de 2026 el OIJ desarticuló un fraude de cerca de ₡5,4 millones con comprobantes falsos que varios proveedores aceptaron sin verificarlos en su aplicación (fragmento de buscador). En la encuesta de la Cámara de Industrias, 32,8 % de las manufactureras que usan IA la aplican a gestión contable o financiera y 62,5 % de las que no la usan lo atribuyen a falta de conocimiento interno (2026-09-07).
- **Evidencia:** [Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr); [Costa Rica Noticias, 2026-07-17, solo fragmento](https://costaricanoticias.cr/oij-banda-comprobantes-falsos-sinpe-movil); [Cámara de Industrias, 2026-09-07](https://cicr.com/cicr-uso-de-la-inteligencia-artificial-gana-terreno-en-la-industria-manufacturera-pero-persisten-brechas-en-su-adopcion).
- **A quién le duele:** Cuentas por pagar, tesorería y contabilidad de pymes y centros de servicios; los desarrolladores de sus sistemas.
- **Curso que podría salir:** Canal de extracción de documentos con IA, validación y revisión humana (V-014).
- **¿Lo cubre el catálogo?** «APIs de IA N1» cubre los bloques (salidas con esquema); no un canal completo con validación, revisión humana y medición.
- **Estado:** convertido en idea (V-014). Es el uso de IA de oficina con más volumen y deja un producto medible.

### I. Identificadores y datos maestros

#### I1. El «Y2K tico»: la cédula jurídica alfanumérica

- **Qué pasa:** El Registro Nacional informó en marzo de 2026 que el consecutivo numérico de seis dígitos se agota en el cuarto trimestre de 2026 y que las personas jurídicas nuevas recibirán un consecutivo alfanumérico (3-101-A00001); avisará la fecha con al menos dos meses de antelación y las cédulas existentes no cambian. Hacienda ya ajustó los anexos 4.4 para admitirla. Abogados y proveedores advierten que ERP, validaciones y hojas de cálculo la tratan como número; un proveedor financiero la lista entre los cambios que afectan a SINPE. En marzo de 2026 otro proveedor indicaba que los detalles técnicos del formato no se habían publicado. La fuente más reciente que leí (2026-10-30) no registra fecha oficial y una búsqueda específica del 2026-12-03 no halló el anuncio (por verificar en el Registro Nacional).
- **Evidencia:** [Delfino, 2026-03-24](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026); [KPMG Costa Rica, 2026-05-08](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html); [Officium Legal, 2026-07-28](https://blog.officiumlegal.com/es/servicios-legales-empresariales/3-101-a00001-la-letra-que-pondra-a-prueba-a-su-empresa); [pvf.app, 2026-10-05](https://pvf.app/recursos/cedula-juridica-alfanumerica); [Gosocket, 2026-03-26](https://gosocket.net/centro-de-recursos/transicion-a-cedula-juridica-alfanumerica); [bdvanguardia, 2026-08-27](https://bdvanguardia.com/la-evolucion-de-sinpe-y-los-cambios-que-deben-considerar-las-entidades); [Registro Nacional, comunicado, 2026-03, no se pudo abrir](https://rnpdigital.com/personas_juridicas/documentos/Comunicado%20DG%20cambio%20formato%20de%20cedula%20juridica.pdf).
- **A quién le duele:** Desarrolladores y DBA de cualquier sistema que registre clientes o proveedores jurídicos: ERP, banca, cooperativas, comercio y sector público.
- **Curso que podría salir:** Cambiar un identificador sin romper producción (V-006).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** convertido en idea (V-006). Fecha externa inminente, alcance nacional y ajuste exacto con SQL Server y C#.

#### I2. La cédula digital (IDC) es de aceptación obligatoria desde el 1.º de enero de 2027

- **Qué pasa:** Toda entidad pública o privada deberá aceptarla. El TSE ofrece un verificador gratuito para Windows (Bluetooth, NFC, QR o cámara, sin conexión) y una aplicación móvil; al 2026-12-02 había dado licencias a 90 entidades y el propio CPIC se sumó al llamado. No encontré una API o SDK público para integrar la verificación en sistemas propios (por verificar).
- **Evidencia:** [Delfino, 2026-12-02](https://delfino.cr/2026/12/tse-insta-a-entidades-publicas-y-privadas-a-solicitar-verificador-gratuito-de-cedula-digital-antes-de-enero); [Teletica, 2026-11-10](https://teletica.com/politica/mas-de-un-ano-despues-cedula-digital-sera-de-aceptacion-obligatoria-en-instituciones_420897).
- **A quién le duele:** Plataformas de servicio, bancos, cooperativas y municipalidades; TI que debe ajustar los procesos de identificación.
- **Curso que podría salir:** Hoy alcanza para una charla o un microcurso de proceso, no para 20 horas técnicas.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. Sin interfaz de integración pública no hay materia para un curso técnico; revisar en enero qué problemas reales aparecen.

### S. Fin de soporte y sistemas heredados

#### S1. SQL Server 2016 y Windows Server 2016 se quedan sin soporte

- **Qué pasa:** SQL Server 2016 terminó su soporte extendido el 2026-07-14 (hay actualizaciones de seguridad extendidas, que se contratan aparte, hasta el 2029-07-17). Windows Server 2016 termina en enero de 2027 (día 12 o 13 según la fuente: por verificar). SSRS 2022 es la última versión de SSRS. Un anuncio de personal para un concurso de cuatro años en Costa Rica pide SQL Server 2008 a 2022, SSIS, SSRS y SSAS.
- **Evidencia:** [Blog de SQL Server, 2026-07-14, solo fragmento](https://microsoft.com/en-us/sql-server/blog/2026/07/14/sql-server-2016-end-of-support-is-here-plan-your-next-steps); [Microsoft Learn, actualizaciones de seguridad extendidas, s. f., consultado 2026-12-03, solo fragmento](https://learn.microsoft.com/en-us/sql/sql-server/end-of-support/extended-security-updates-frequently-asked-questions?view=sql-server-ver17); [Soporte de Microsoft, Windows Server 2016, 2025-10, solo fragmento](https://support.microsoft.com/en-us/servicing/os/windows-10/2025/10/support-for-windows-server-2016-will-end-in-january-2027); [Microsoft Learn, consolidación de Reporting Services, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/reporting-services/reporting-services-consolidation-faq?view=sql-server-ver17); [anuncio de empleo .NET sénior, s. f., consultado 2026-12-03](https://careers-page.com/initiumsoft/job/4R698WYV).
- **A quién le duele:** DBA y jefaturas de TI de instituciones, municipalidades, cooperativas y pymes con licencias antiguas.
- **Curso que podría salir:** Subir de versión sin regresiones y con evidencia (V-008).
- **¿Lo cubre el catálogo?** «Arquitectura de Software 2» trata la migración como decisión, sin código; V-002 la plantea junto con .NET.
- **Estado:** convertido en idea (V-008). Mitad de datos de V-002 (mutación: dividir).

#### S2. .NET Framework sigue en producción: WebForms, WCF y EF6

- **Qué pasa:** .NET Framework 4.8 conserva soporte atado a Windows, pero 4.6.2 termina el 2027-01-12. La guía oficial propone migrar por tajadas con un proxy inverso y adaptadores de System.Web; EF Core no corre sobre .NET Framework y CoreWCF tiene política de soporte propia (actualizada el 2026-10-24). Dos anuncios de personal para un proyecto de hasta cuatro años en Costa Rica (podrían ser del mismo concurso) piden a la vez .NET Framework y .NET 5 a 8; uno añade WCF, Workflow Foundation y atención 7x24x365. Ninguno nombra WebForms: su peso local queda por verificar.
- **Evidencia:** [Microsoft, política de soporte de .NET Framework, actualizada 2025-08-18](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-framework); [Microsoft Learn, migración incremental de ASP.NET, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/start); [Microsoft Learn, de EF6 a EF Core, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/); [Microsoft, política de soporte de CoreWCF, actualizada 2026-10-24](https://dotnet.microsoft.com/en-us/platform/support/policy/corewcf); [anuncio de empleo .NET, s. f., consultado 2026-12-03](https://easyapplyrekluti.recruitee.com/o/desarrollo-web-net); [anuncio de empleo .NET sénior, s. f., consultado 2026-12-03](https://careers-page.com/initiumsoft/job/4R698WYV).
- **A quién le duele:** Desarrolladores de instituciones, bancos, cooperativas y casas de software con sistemas de diez a veinte años.
- **Curso que podría salir:** De .NET Framework a .NET 10 por tajadas (V-010).
- **¿Lo cubre el catálogo?** Lo rozan «Arquitectura de Software 2» (sin código), «Microservicios III» (estrangulador), «Aceleración del desarrollo con IA para equipos» y «Desarrollo con agentes N1» (refactorización asistida). Ninguno enseña la mecánica de WebForms, WCF y EF6.
- **Estado:** convertido en idea (V-010). Mitad de aplicación de V-002 (mutación: dividir).

#### S3. El .NET «moderno» también vence: .NET 8 y 9 sin soporte desde el 2026-11-10

- **Qué pasa:** .NET 8 y .NET 9 terminaron soporte el mismo día, el 2026-11-10. .NET 10 (LTS) y .NET 11 (STS) llegan ambos al 2028-11-14. Los dos anuncios citados todavía piden «.NET 5 / 6 / 7 / 8»: quien migró a .NET 8 en 2024 ya debe moverse otra vez.
- **Evidencia:** [Microsoft, política de soporte de .NET, actualizada 2026-11-10](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core); [Blog de .NET, 2026-06-29, solo fragmento](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support); [anuncio de empleo .NET, s. f., consultado 2026-12-03](https://easyapplyrekluti.recruitee.com/o/desarrollo-web-net).
- **A quién le duele:** Equipos que creen haber terminado de modernizar.
- **Curso que podría salir:** La sesión final de V-010: subir de una versión con soporte a la siguiente como rutina.
- **¿Lo cubre el catálogo?** «Introducción a DevOps» y «Microservicios IV» tocan la entrega continua, no el ciclo de vida de la plataforma.
- **Estado:** convertido en idea (V-010). No da para 20 horas por sí solo; fortalece V-010.

#### S4. Reportes heredados: SSRS llega a su última versión

- **Qué pasa:** Desde SQL Server 2025 los servicios de reportes locales se consolidan en el servidor de informes de Power BI y no habrá más versiones de SSRS. El fabricante de un ERP con presencia en Costa Rica ofrece un curso de T-SQL para consultas y reportes dirigido a soporte interno (2026-04-14; la página es de su sitio para Argentina y falta verificar si se dicta localmente), indicio de que el reporte a la medida sigue siendo trabajo diario.
- **Evidencia:** [Microsoft Learn, consolidación de Reporting Services, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/reporting-services/reporting-services-consolidation-faq?view=sql-server-ver17); [Softland, 2026-04-14, solo fragmento](https://softland.com/ar/servicios/formacion/capacitaciones/transact-sql-para-consultas-y-reportes-en-softland).
- **A quién le duele:** Analistas de reportes y DBA.
- **Curso que podría salir:** Una sesión de V-008; como curso propio chocaría con «SQL Server y Power BI».
- **¿Lo cubre el catálogo?** «SQL Server y Power BI» (catálogo CPIC) cubre bases de datos y analítica; temario no consultado.
- **Estado:** pendiente de profundizar. Revisar el temario real de «SQL Server y Power BI» antes de proponer algo aparte.

#### S5. Entender código heredado y generar pruebas con IA antes de migrar

- **Qué pasa:** Es uno de los ejemplos del encargo y una técnica útil, pero el catálogo ya la contiene: «Aceleración del desarrollo con IA para equipos» trabaja con un asistente de código sobre un sistema heredado en C# y T-SQL con pruebas de caracterización, y «Desarrollo con agentes N1» incluye refactorización de heredados.
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** Desarrolladores con sistemas heredados.
- **Curso que podría salir:** Ninguno nuevo.
- **¿Lo cubre el catálogo?** Cubierto por «Aceleración del desarrollo con IA para equipos» y «Desarrollo con agentes N1».
- **Estado:** descartado. Choque casi total con dos cursos del catálogo; se usa como técnica dentro de V-010, no como curso.

### D. Operación de datos

#### D1. Bases que solo crecen: archivado, purga y el mito del shrink

- **Qué pasa:** La documentación oficial advierte que reducir archivos no debe ser mantenimiento rutinario, que fragmenta los índices y que la reducción repetida es trabajo perdido. La Ley 8968 (art. 6) impide conservar datos personales que puedan afectar a su titular más allá de diez años, salvo norma especial, u obliga a desasociarlos. No hallé evidencia pública costarricense sobre el tamaño del problema: la demanda se infiere (por verificar).
- **Evidencia:** [Microsoft Learn, reducir una base de datos, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/relational-databases/databases/shrink-a-database?view=sql-server-ver17); [Ley 8968, ley de 2011; texto consultado 2026-12-03](http://www.pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC); [Microsoft Learn, novedades de SQL Server 2025, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17).
- **A quién le duele:** DBA y desarrolladores de sistemas transaccionales con diez años o más de historia.
- **Curso que podría salir:** Archivar, purgar y particionar sin tiempo fuera (V-012).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** convertido en idea (V-012). Ejemplo de partida del usuario y máximo ajuste con el instructor; queda como semilla por falta de evidencia local.

#### D2. Respaldos que nadie ha restaurado

- **Qué pasa:** La Contraloría encontró en Correos de Costa Rica planes de continuidad sin revisión formal desde 2019, análisis de impacto sin revisar desde 2021 y ausencia de pruebas integrales de continuidad y de ejercicios de recuperación de sistemas críticos (solo revisiones físicas y pruebas de laboratorio); le ordenó ejecutar las pruebas e informar a más tardar el 2027-01-29. El MICITT reporta que los incidentes atendidos en instituciones pasaron de 15 en 2025 a 35 en 2026 y que los gobiernos locales son los más expuestos. El informe habla de continuidad y recuperación, no de respaldos de bases de datos: ese vínculo es una inferencia mía.
- **Evidencia:** [Contraloría, DFOE-GOB-IAD-00003-2026, 2026-09-25](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf); [Delfino, 2026-10-07](https://delfino.cr/2026/10/contraloria-advierte-que-18-vulnerabilidades-criticas-en-servicios-digitales-de-correos-de-costa-rica-siguen-sin-resolverse); [Teletica, 2026-11-28](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975); [CRHoy, 2026-03-11, solo fragmento](https://crhoy.com/nacionales/fallas-en-gestion-de-tecnologia-exponen-al-invu-a-ciberataques-y-perdida-de-informacion).
- **A quién le duele:** DBA, infraestructura y auditoría de TI de instituciones, municipalidades y cooperativas.
- **Curso que podría salir:** Recuperación comprobada con RPO y RTO medidos (V-011).
- **¿Lo cubre el catálogo?** «Gestión de Riesgos de TI» lo trata como riesgo y plan; no hay práctica de restauración.
- **Estado:** convertido en idea (V-011). Hallazgo de auditoría con plazos y práctica enseñable en laboratorio.

#### D3. Datos personales: cifrado obligatorio y 72 horas para avisar

- **Qué pasa:** El proyecto de ley 25.826 (publicado el 2026-10-16) reforma la Ley 8968: cifrado obligatorio en reposo y en tránsito, prohibición de repositorios de datos sensibles sin cifrar, notificación de brechas a PRODHAB en 72 horas y multas de hasta 80 salarios base con suspensión de la base de datos de uno a seis meses. Aún debe completar su trámite. PRODHAB emitió en 2026 directrices nuevas (cobranza, biometría).
- **Evidencia:** [BDO Costa Rica, 2026-11-04](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor); [PwC Interaméricas, 2026-10-26, solo fragmento](https://pwc.com/ia/es/publicaciones/Noticias-Tax-Legal/Tax-and-legal-2026/Proyecto-de-Reforma-a-la-Ley-de-Proteccion-de-la-Persona.pdf); [BDO Costa Rica, 2026-09-07](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026); [Ley 8968, ley de 2011; texto consultado 2026-12-03](http://www.pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC).
- **A quién le duele:** DBA, desarrolladores y responsables de cumplimiento de quienes custodian datos de clientes, pacientes, asociados o deudores.
- **Curso que podría salir:** Datos personales dentro de SQL Server (V-009).
- **¿Lo cubre el catálogo?** «Derecho Informático Módulo II» y «Gobernanza de IA N1» ven la ley; «Blindaje de aplicaciones web» ve la capa web. Nadie configura el motor de base de datos.
- **Estado:** convertido en idea (V-009). Obligación vigente (art. 10) más reforma en trámite; práctica directa en el motor.

#### D4. Los datos pasaron, pero no cuadran

- **Qué pasa:** Un año después de salir en vivo con su ERP, la CCSS seguía sin estados financieros desde junio de 2025 y con registros auxiliares en hojas de cálculo (2026-06-03). Su auditoría alertó de ₡4,2 billones en inversiones sin conciliar e inconsistencias al relacionar las cuentas del sistema anterior con las del nuevo; la administración reconoció que comprobar la transmisión entre sistemas no sustituye las conciliaciones (2026-11-05). Una cooperativa pidió seis prórrogas al supervisor tras cambiar su core transaccional (2026-06-15).
- **Evidencia:** [Semanario Universidad, 2026-06-03](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes); [CRHoy, 2026-11-05](https://crhoy.com/nacionales/alertan-fallas-contables-en-inversiones-por-%E2%82%A142-billones-de-la-ccss); [Coocique, hecho relevante, 2026-06-15](https://coocique.fi.cr/blog/envio-de-clase-de-datos-2); [La Nación, 2026-10-22](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story).
- **A quién le duele:** Equipos que reemplazan un core, un ERP o un sistema institucional; auditoría interna.
- **Curso que podría salir:** Migración de datos que cuadra (V-013).
- **¿Lo cubre el catálogo?** «Arquitectura de Software 2» decide la estrategia de migración con datos vivos, sin código.
- **Estado:** convertido en idea (V-013). Fallo caro y repetido; se enseña con T-SQL.

#### D5. XML para el regulador: SICVECA y sus XSD

- **Qué pasa:** Las entidades supervisadas envían a SUGEF clases de datos en XML validadas contra XSD. En 2026 dos cooperativas publicaron hechos relevantes por prórrogas en esos envíos: una por cambio de core y otra por la sustitución del responsable contable.
- **Evidencia:** [SUGEF, manual SICVECA, s. f., consultado 2026-12-03, solo fragmento](https://www.sugef.fi.cr/informacion_relevante/manuales/manual_de_informacion_sicveca.aspx); [Coocique, hecho relevante, 2026-06-15](https://coocique.fi.cr/blog/envio-de-clase-de-datos-2); [Coopegrecia, aviso de prórroga, 2026-06](https://www.coopegrecia.fi.cr/wp-content/uploads/2026/06/Informe-de-prorroga-para-web.pdf).
- **A quién le duele:** Analistas y DBA de cooperativas, financieras y bancos.
- **Curso que podría salir:** Generación y validación de XML regulatorio con T-SQL (FOR XML, XSD, pruebas).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. Público pequeño (entidades supervisadas); evaluar si se ofrece in house o como variante de V-007.

#### D6. Rendimiento en cierres de mes

- **Qué pasa:** Es un dolor clásico de los sistemas transaccionales, pero no encontré evidencia pública costarricense reciente que lo documente.
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** DBA y desarrolladores.
- **Curso que podría salir:** Ninguno aparte.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** descartado. Sin evidencia local; lo útil (Query Store, planes) queda dentro de V-008.

#### D7. Excel como sistema paralelo

- **Qué pasa:** La CCSS operó con auxiliares en hojas de cálculo tras su ERP; muchos contribuyentes concilian el IVA con fórmulas; un estudio con muestra pequeña (n=21) ubica los reportes manuales entre las prioridades de automatización.
- **Evidencia:** [Semanario Universidad, 2026-06-03](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes); [La República, columna, 2026-06-02](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva); [Infobae, 2026-09-19](https://infobae.com/costa-rica/2026/09/19/automatizacion-supera-a-otras-soluciones-de-ia-entre-prioridades-empresariales-en-costa-rica-segun-estudio).
- **A quién le duele:** Analistas financieros y quienes les atienden las solicitudes de datos.
- **Curso que podría salir:** Se atiende desde V-007 (conciliación) y V-015 (consultas en lenguaje natural con controles).
- **¿Lo cubre el catálogo?** «SQL Server y Power BI» e «IA para datos» lo rozan desde el reporte.
- **Estado:** convertido en idea (V-007, V-015). No es un curso sino el síntoma que dos ideas atacan.

### P. Pagos y banca

#### P1. SINPE cambia por dentro: DTR rediseñado, Padrón Único de Cuentas e IBAN de origen

- **Qué pasa:** Según un proveedor del sector (2026-08-27), en 2026 entraron el rediseño del Débito en Tiempo Real y el Padrón Único de Cuentas en línea, y desde enero de 2027 el IBAN de origen deberá acompañar cada cobro por DTR; se suman autenticación y firma con GAUDI y el sello electrónico. El Banco Central diseña pagos con QR y alias, con pilotos hacia 2028.
- **Evidencia:** [bdvanguardia, 2026-08-27](https://bdvanguardia.com/la-evolucion-de-sinpe-y-los-cambios-que-deben-considerar-las-entidades); [El Observador, 2026-08-21](https://observador.cr/banco-central-prepara-sinpe-movil-con-qr-y-alias-para-reducir-pagos-en-efectivo); [BDO Costa Rica, 2026-03-03, solo fragmento](https://bdo.cr/es-cr/publicaciones/2026/de-la-tarjeta-al-celular-firma-digital-movil-en-costa-rica).
- **A quién le duele:** Equipos de canales y pagos de bancos, cooperativas y financieras.
- **Curso que podría salir:** Integración con servicios de SINPE y firma digital; sería una mutación de V-003.
- **¿Lo cubre el catálogo?** V-003 lo roza desde la interoperabilidad del Estado.
- **Estado:** pendiente de profundizar. Falta la norma primaria del Banco Central (hoy solo hay una fuente de proveedor) y el público se limita a entidades afiliadas.

#### P2. Fraude y estafa informática

- **Qué pasa:** Las denuncias por estafa informática a clientes bancarios bajaron de 16.052 a 7.405 (53,8 % menos) entre el 1.º de enero y el 29 de octubre de 2026 frente al mismo periodo de 2025; el OIJ advierte presencia de crimen organizado. Una entidad anunció topes para SINPE Móvil por canales no autenticados (₡100.000 diarios desde el 2026-06-01, según un fragmento de buscador).
- **Evidencia:** [El Observador, 2026-11-13](https://observador.cr/denuncias-por-estafa-informatica-bajan-538-pero-oij-advierte-presencia-del-crimen-organizado); [La República, 2026-04-20, solo fragmento](https://larepublica.net/noticia/sinpe-movil-de-caja-de-ande-tendra-nuevos-limites-de-transferencia-para-mayor-seguridad-de-sus-accionistas-2).
- **A quién le duele:** Áreas de riesgo y canales de entidades financieras.
- **Curso que podría salir:** Detección de fraude transaccional.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** descartado. Tendencia a la baja, terreno de proveedores especializados y bajo ajuste con T-SQL y C#.

#### P3. CONASSIF 5-24: auditoría externa de TI y pruebas periódicas

- **Qué pasa:** El reglamento de TI del sistema financiero (versión 3 del 2025-07-15) exige gobierno y gestión de TI auditables; los artículos concretos quedan por verificar.
- **Evidencia:** [Acuerdo CONASSIF 5-24, 2025-07-15, solo fragmento](https://www.sugef.fi.cr/normativa/normativa_transversal/documentos/CONASSIF%205-24%20%28v03%2015%20julio%202025%29.pdf).
- **A quién le duele:** Entidades supervisadas.
- **Curso que podría salir:** Ninguno nuevo.
- **¿Lo cubre el catálogo?** Ya está en la huella de V-001 y en «Gobernanza de IA N2».
- **Estado:** descartado. Cubierto; se usa como argumento de V-009 y V-011.

### C. Ciberseguridad aplicada

#### C1. Aplicaciones heredadas sin inicio de sesión único ni autenticación robusta

- **Qué pasa:** La Contraloría halló en Correos de Costa Rica servicios críticos fuera de la gestión centralizada de accesos, sin inicio de sesión único, en aplicaciones con más de ocho años cuyas políticas de contraseñas solo se cambian tocando el código (2026-09-25). El Poder Judicial exigirá doble autenticación para consultar expedientes en línea (2026-08-12).
- **Evidencia:** [Contraloría, DFOE-GOB-IAD-00003-2026, 2026-09-25](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf); [Delfino, 2026-10-07](https://delfino.cr/2026/10/contraloria-advierte-que-18-vulnerabilidades-criticas-en-servicios-digitales-de-correos-de-costa-rica-siguen-sin-resolverse); [Delfino, 2026-08-12, solo fragmento](https://delfino.cr/2026/08/poder-judicial-exigira-doble-autenticacion-para-consultar-expedientes-en-linea).
- **A quién le duele:** Desarrolladores de sistemas ASP.NET heredados del sector público y de cooperativas.
- **Curso que podría salir:** Autenticación moderna (OIDC y segundo factor) añadida a aplicaciones .NET Framework sin reescribirlas.
- **¿Lo cubre el catálogo?** «Blindaje de aplicaciones web» cubre OWASP y arquitectura segura en ASP.NET Core para lo nuevo; no la adaptación de lo heredado.
- **Estado:** pendiente de profundizar. Evidencia fuerte pero de un solo informe y ajuste medio con el instructor; es la primera candidata para la próxima semana.

#### C2. Vulnerabilidades críticas sin atender y componentes en fin de vida

- **Qué pasa:** En la misma auditoría, 34 de las 70 vulnerabilidades halladas en una prueba de penetración seguían pendientes, 18 de ellas críticas, con infraestructura en fin de vida útil.
- **Evidencia:** [Contraloría, DFOE-GOB-IAD-00003-2026, 2026-09-25](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf); [Delfino, 2026-10-07](https://delfino.cr/2026/10/contraloria-advierte-que-18-vulnerabilidades-criticas-en-servicios-digitales-de-correos-de-costa-rica-siguen-sin-resolverse).
- **A quién le duele:** Seguridad e infraestructura.
- **Curso que podría salir:** Gestión de vulnerabilidades.
- **¿Lo cubre el catálogo?** «Blindaje de aplicaciones web» cubre la parte de código; la oferta publicada del CPIC para enero y febrero de 2027 incluye además un módulo de ciberseguridad avanzada y respuesta a incidentes ([CPIC, cursos sincrónicos, s. f., consultado 2026-12-03](https://cpic.or.cr/cursos-sincronicos/)).
- **Estado:** descartado. Es gestión de infraestructura y seguridad; bajo ajuste con el instructor.

#### C3. Municipalidades: las más expuestas y a veces sin informáticos

- **Qué pasa:** El director de Ciberseguridad del MICITT dijo que los gobiernos locales son el sector más expuesto, que «a veces no tienen informáticos» y que muy pocas de las 84 municipalidades están en el centro de monitoreo (2026-11-28).
- **Evidencia:** [Teletica, 2026-11-28](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975).
- **A quién le duele:** Encargados de TI municipales, a menudo una sola persona.
- **Curso que podría salir:** Más que un tema es un público: versiones in house de V-008 y V-011 para gobiernos locales.
- **¿Lo cubre el catálogo?** No hay oferta específica.
- **Estado:** pendiente de profundizar. Validar si el CPIC llega a ese público y con qué formato.

### Z. Zonas francas y salud

#### Z1. Software para plantas reguladas de dispositivos médicos

- **Qué pasa:** Los dispositivos médicos fueron 46 % de las exportaciones de bienes entre enero y octubre de 2026. La regulación de calidad de la FDA (QMSR) rige desde el 2026-02-02 y existe una guía de aseguramiento de software de producción y calidad. Toda aplicación que toque registros de calidad necesita pista de auditoría, firmas electrónicas e integridad de datos.
- **Evidencia:** [La República, 2026-11-23, solo fragmento](https://larepublica.net/exportaciones-de-costa-rica-llegan-a-19-621-millones-a-finales-de-noviembre-con-un-crecimiento-de-3); [PROCOMER, 2026-04-27, solo fragmento](https://procomer.com/exportaciones-de-bienes-crecen-8-en-el-primer-trimestre-de-2026); [FDA, QMSR, 2026-02-02, solo fragmento](https://www.fda.gov/medical-devices/postmarket-requirements-devices/quality-management-system-regulation-qmsr); [FDA, guía de aseguramiento de software, 2026-02-03, solo fragmento](https://www.fda.gov/regulatory-information/search-fda-guidance-documents/computer-software-assurance-production-and-quality-management-system-software); [LinkedIn, listado de empleos, s. f., consultado 2026-12-03, solo fragmento](https://cr.linkedin.com/jobs/validation-engineer-empleos).
- **A quién le duele:** Desarrolladores e ingenieros de validación en plantas de zona franca y en sus proveedores locales.
- **Curso que podría salir:** Pista de auditoría, firmas electrónicas e integridad de datos con SQL Server y C#.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. No hallé anuncios de empleo fechados que midan la demanda local (por verificar) y haría falta un coinstructor con experiencia regulatoria.

#### Z2. Datos de salud e interoperabilidad clínica

- **Qué pasa:** No se investigó esta semana; no tengo evidencia que citar (por verificar).
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** Clínicas, hospitales privados y proveedores de software de salud.
- **Curso que podría salir:** Por definir.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** pendiente de profundizar. Ángulo sin explorar; entra a la lista de próximas semanas.

#### Z3. Centros de servicios: menos trabajo transaccional, más analítico

- **Qué pasa:** El empleo en servicios de multinacionales cayó por primera vez: de 116.612 a 114.420 personas en 2025 (1,9 % menos). En el foro de servicios globales de CINDE las empresas hablaron de roles más analíticos y de formación corta y aplicable al puesto (2026-06-29). El 29,7 % de la población en edad de trabajar usa IA generativa, el nivel más alto de la región, según la estimación de un fabricante de software basada en su propia telemetría (2026-09-22).
- **Evidencia:** [El Observador, 2026-01-19](https://observador.cr/costa-rica-en-punto-de-inflexion-disminuye-por-primera-vez-la-cantidad-de-empleados-en-sector-servicios-de-trasnacionales); [CINDE, 2026-06-29](https://cinde.org/es/noticias/la-ia-redefine-las-habilidades-que-demandan-las-multinacionales-con-servicios-globales-en-costa-rica); [La República, 2026-09-22](https://larepublica.net/trabajadores-de-costa-rica-son-los-que-mas-usan-inteligencia-artificial-en-america-latina-y-el-caribe).
- **A quién le duele:** Analistas y desarrolladores de centros de servicios compartidos.
- **Curso que podría salir:** Los cursos de IA práctica con producto: V-014 y V-015.
- **¿Lo cubre el catálogo?** La ruta de IA cubre fundamentos; faltan productos verticales.
- **Estado:** convertido en idea (V-014, V-015). Da contexto de demanda a las ideas de IA práctica.

### IA. IA práctica (transversal)

#### IA1. Texto a SQL con controles

- **Qué pasa:** Los reportes a pedido saturan a los equipos de datos y empujan a hojas de cálculo paralelas; el fabricante de un ERP con presencia en Costa Rica ofrece formación de T-SQL para que el personal de soporte interno saque consultas y reportes (página de su sitio para Argentina). Con 29,7 % de la población en edad de trabajar usando IA generativa (estimación de un fabricante de software), es razonable suponer que consultas escritas por un asistente ya llegan a los DBA. No hallé evidencia local directa de ello ni de la demanda de este producto (por verificar).
- **Evidencia:** [La República, columna, 2026-06-02](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva); [Semanario Universidad, 2026-06-03](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes); [Softland, 2026-04-14, solo fragmento](https://softland.com/ar/servicios/formacion/capacitaciones/transact-sql-para-consultas-y-reportes-en-softland); [La República, 2026-09-22](https://larepublica.net/trabajadores-de-costa-rica-son-los-que-mas-usan-inteligencia-artificial-en-america-latina-y-el-caribe).
- **A quién le duele:** DBA, desarrolladores y analistas de inteligencia de negocios.
- **Curso que podría salir:** Servicio de consultas en lenguaje natural con controles (V-015).
- **¿Lo cubre el catálogo?** «IA para datos» enseña a usar IA para escribir SQL; no a construir el servicio gobernado. «APIs de IA N2» aporta principios de mínimo privilegio.
- **Estado:** convertido en idea (V-015). Ejemplo del encargo; se diferencia por los controles.

#### IA2. IA dentro de la base de datos: SQL Server 2025

- **Qué pasa:** SQL Server 2025 incorpora tipo vector, funciones de distancia, generación de embeddings desde T-SQL con modelos externos registrados, expresiones regulares y coincidencia aproximada de cadenas; el índice vectorial seguía marcado como vista previa en la documentación consultada. Un anuncio de la bolsa de empleo del CPIC ya pide experiencia en SQL Server 2019, 2022 y 2025 (2026-07-14).
- **Evidencia:** [Microsoft Learn, novedades de SQL Server 2025, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17); [Blog de Azure SQL, 2025-11-18, solo fragmento](https://devblogs.microsoft.com/azure-sql/sql-server-2025-embraces-vectors-setting-the-foundation-for-empowering-your-data-with-ai); [CPIC, bolsa de empleo, 2026-07-14, solo fragmento](https://cpic.or.cr/empleos/administrador-de-base-de-datos-2).
- **A quién le duele:** DBA y desarrolladores de base de datos que quieren usar IA sin montar otra plataforma.
- **Curso que podría salir:** Búsqueda semántica y clasificador CABYS en T-SQL (V-017).
- **¿Lo cubre el catálogo?** «APIs de IA N1» ve embeddings y RAG desde código de aplicación.
- **Estado:** convertido en idea (V-017). Novedad técnica con máximo ajuste al instructor; adopción local todavía incipiente.

#### IA3. Radar regulatorio para TI

- **Qué pasa:** Solo en 2026 conté ocho cambios de origen regulatorio (vigentes, anunciados o en trámite) con efecto directo en sistemas: cédula jurídica alfanumérica (marzo), anexos 4.4 (comunicado el 2026-04-22), PIN de 14 caracteres (julio; por verificar), directriz de cobranza de PRODHAB (rige desde el 2026-07-24), proyecto 25.826 (2026-10-16), registro de SINPE Móvil (2026-10-16 y 2026-11-20), cédula digital obligatoria (2027-01-01) y ATENA (2027). Se publican en fuentes distintas y los equipos de TI se enteran por boletines de firmas o por su proveedor.
- **Evidencia:** [KPMG Costa Rica, 2026-05-08](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html); [Delfino, 2026-03-24](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026); [BDO Costa Rica, 2026-09-07](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026); [BDO Costa Rica, 2026-11-04](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor); [Delfino, 2026-11-20](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil); [Delfino, 2026-12-02](https://delfino.cr/2026/12/tse-insta-a-entidades-publicas-y-privadas-a-solicitar-verificador-gratuito-de-cedula-digital-antes-de-enero); [Diario Extra, 2026-10-01](https://diarioextra.com/noticia/nuevo-sistema-aduanero-entrara-en-funcionamiento-el-proximo-ano).
- **A quién le duele:** Jefaturas de TI, arquitectos y analistas de cumplimiento de empresas reguladas, cooperativas y casas de software.
- **Curso que podría salir:** Agente que vigila fuentes oficiales y cruza cada cambio con el inventario de sistemas (V-016).
- **¿Lo cubre el catálogo?** «APIs de IA N2» enseña a construir agentes; no este producto.
- **Estado:** convertido en idea (V-016). Este mismo informe es la prueba del dolor: cada ángulo urgente empezó como una publicación oficial.

#### IA4. Mesa de ayuda con IA para equipos pequeños

- **Qué pasa:** Hay municipalidades que «a veces no tienen informáticos» y centros de servicios que reducen trabajo transaccional. La base técnica (búsqueda con recuperación sobre una base de conocimiento) ya se enseña en la ruta de IA.
- **Evidencia:** [Teletica, 2026-11-28](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975); [CINDE, 2026-06-29](https://cinde.org/es/noticias/la-ia-redefine-las-habilidades-que-demandan-las-multinacionales-con-servicios-globales-en-costa-rica).
- **A quién le duele:** Equipos de soporte de una a cinco personas.
- **Curso que podría salir:** Clasificación de solicitudes y respuestas sugeridas con base de conocimiento, en C#.
- **¿Lo cubre el catálogo?** «APIs de IA N1» ya enseña RAG, que es el núcleo.
- **Estado:** pendiente de profundizar. Falta evidencia local del volumen de solicitudes y una diferencia clara con N1; podría ser el caso de estudio de N1 en lugar de un curso.

#### IA5. Vigía de carteles de SICOP para proveedores de TI

- **Qué pasa:** SICOP publica datos abiertos con un rezago máximo de 24 horas. Ya existen servicios comerciales de monitoreo de carteles con IA y un servidor abierto para consultarlo desde agentes.
- **Evidencia:** [SICOP, datos abiertos, s. f., consultado 2026-12-03](https://www.sicop.go.cr/app/module/pcont/public/ce-open-data); [IA Licitaciones, s. f., consultado 2026-12-03, solo fragmento](https://ialicitaciones.com/licitaciones-costa-rica/); [repositorio sicop_mcp, s. f., consultado 2026-12-03, solo fragmento](https://github.com/Ale241302/sicop_mcp).
- **A quién le duele:** Pymes de software que le venden al Estado.
- **Curso que podría salir:** Sería una mutación de V-004 (pivotar hacia el proveedor).
- **¿Lo cubre el catálogo?** V-004 mira la contratación desde quien compra.
- **Estado:** descartado. El mercado ya ofrece el producto; solo valdría si se enfoca en evaluar carteles, no en vigilarlos.

#### IA6. Consultar documentación interna con IA

- **Qué pasa:** Es otro ejemplo del encargo, pero coincide con el contenido declarado de «APIs de IA N1» (embeddings y RAG).
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** Cualquier equipo con manuales y procedimientos.
- **Curso que podría salir:** Ninguno nuevo.
- **¿Lo cubre el catálogo?** Cubierto por «APIs de IA N1».
- **Estado:** descartado. Repetiría un curso existente; V-017 ofrece la variante dentro de SQL Server.

#### IA7. Conceptos y alfabetización en IA

- **Qué pasa:** El encargo los excluye: cada curso de IA debe dejar un producto funcionando.
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** No aplica.
- **Curso que podría salir:** Ninguno.
- **¿Lo cubre el catálogo?** Ya existen «Curso 0: alfabetización en IA» y un módulo de productividad con un asistente de IA en el catálogo del CPIC.
- **Estado:** descartado. Excluido por regla y ya cubierto.

### N. Nube, costos y contratación pública

#### N1. Costos de nube

- **Qué pasa:** Hay contrataciones públicas de nube «según demanda» (Grupo INS, publicada en SICOP el 2026-07-06), pero no encontré informes públicos de sobrecostos ni de facturas fuera de control.
- **Evidencia:** [SICOP 2026XE-000107-0001000001, Grupo INS, 2026-07-06, solo fragmento](https://licitacionescostarica.com/licitaciones/2026XE-000107-0001000001).
- **A quién le duele:** Jefaturas de TI y finanzas.
- **Curso que podría salir:** Ninguno nuevo.
- **¿Lo cubre el catálogo?** El tema ya vive en V-001 (costos y salida de proveedor).
- **Estado:** descartado. Sin evidencia pública del dolor; no justifica una idea aparte de V-001.

#### N2. Ediciones y licencias de SQL Server 2025

- **Qué pasa:** En SQL Server 2025 la edición Standard sube a 4 zócalos o 32 núcleos y 256 GB de memoria y recibe el regulador de recursos; la edición Web se descontinúa y Express sube a 50 GB por base. Cambia la respuesta a «¿necesito Enterprise?».
- **Evidencia:** [Microsoft Learn, novedades de SQL Server 2025, s. f., consultado 2026-12-03](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17).
- **A quién le duele:** Jefaturas de TI y DBA que deciden la edición de destino.
- **Curso que podría salir:** Una decisión dentro de V-008 (sesión 1).
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** convertido en idea (V-008). Vale como decisión dentro de la migración, no como curso.

#### N3. Contratos por demanda de mantenimiento y migración

- **Qué pasa:** El INAMU contrata horas por demanda para mantenimiento, actualización, mejoras, modificación y migración de sistemas en producción (2026-09-28); Bomberos contrata según demanda la implementación, migración y operación de un modelo DevOps (2026-10-07), y un anuncio de empleo describe un concurso de cuatro años con atención 7x24x365. No leí los pliegos completos.
- **Evidencia:** [SICOP 2026LD-000038-0015800001, INAMU, 2026-09-28](https://crinteligente.com/contrataciones/sicop-2026ld-000038-0015800001); [SICOP 2026LE-000023-0012800001, Bomberos, 2026-10-07](https://licitayacr.com/licitaciones/2026LE-000023-0012800001); [anuncio de empleo .NET sénior, s. f., consultado 2026-12-03](https://careers-page.com/initiumsoft/job/4R698WYV).
- **A quién le duele:** Fiscalizadores de contratos, jefaturas de TI y proveedores.
- **Curso que podría salir:** Criterios de aceptación verificables para trabajo por demanda; sería un refinamiento de V-004.
- **¿Lo cubre el catálogo?** V-004 y «Arquitectura de Software 2» (contratación por etapas) lo rozan.
- **Estado:** pendiente de profundizar. Leer dos o tres pliegos completos en SICOP antes de proponer la mutación.

### X. Accesibilidad y educación

#### X1. Accesibilidad web (Ley 7600 y WCAG)

- **Qué pasa:** La directriz 051-MTSS-MICITT (2019) pidió WCAG 2.1 a los sitios del Poder Ejecutivo con un plazo de tres años ya vencido; las instituciones publican declaraciones de accesibilidad; para sitios privados no hay requisito técnico específico. No hallé un disparador nuevo en 2026.
- **Evidencia:** [Navhera, 2026-08-12](https://navhera.com/blog/accesibilidad-web-costa-rica); [ICD, declaración de accesibilidad, 2026-03-18, solo fragmento](https://icd.go.cr/portalicd/declaracion-accesibilidad-icd).
- **A quién le duele:** Equipos web del sector público y proveedores del Estado.
- **Curso que podría salir:** Accesibilidad web aplicada.
- **¿Lo cubre el catálogo?** No lo cubre.
- **Estado:** descartado. Marco estable sin urgencia nueva y bajo ajuste: es HTML, CSS y ARIA, no T-SQL ni C#.

#### X2. Sector educación

- **Qué pasa:** No encontré esta semana evidencia específica de un dolor técnico propio de universidades o del sistema educativo (por verificar).
- **Evidencia:** sin fuente externa; se apoya en el catálogo o en la ausencia de hallazgos, según se explica arriba.
- **A quién le duele:** TI de universidades y centros educativos.
- **Curso que podría salir:** Por definir.
- **¿Lo cubre el catálogo?** No aplica.
- **Estado:** pendiente de profundizar. Ángulo sin explorar; entra a la lista de próximas semanas.

## c) Ángulos sorpresa

Cuatro ángulos que no estaban en las pistas del encargo, o que resultaron ser otra cosa al mirarlos de cerca. Todos se justifican por algo que ocurre en Costa Rica en estos meses.

### 1. El «Y2K tico»: una letra en la cédula jurídica (ángulo I1, idea V-006)

**Qué es.** El consecutivo numérico de seis dígitos de las cédulas jurídicas se agota. Las personas jurídicas nuevas recibirán uno alfanumérico, por ejemplo 3-101-A00001; las existentes conservan el suyo ([Delfino, 2026-03-24](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026)).

**Por qué no es obvio.** No es una tecnología nueva ni una ley de TI: es un comunicado registral de una página. Pero toca un supuesto presente en casi todos los sistemas del país: que la cédula jurídica es un número. Quien la guardó como entero, la valida con «solo dígitos», la ordena numéricamente o la pasa por una hoja de cálculo tiene trabajo pendiente. Lo advierten abogados ([Officium Legal, 2026-07-28](https://blog.officiumlegal.com/es/servicios-legales-empresariales/3-101-a00001-la-letra-que-pondra-a-prueba-a-su-empresa)) y proveedores de facturación ([pvf.app, 2026-10-05](https://pvf.app/recursos/cedula-juridica-alfanumerica)), y Hacienda ya ajustó los anexos de la versión 4.4 para admitirla ([KPMG Costa Rica, 2026-05-08](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html); [Delfino, 2026-10-30](https://delfino.cr/2026/10/nuevos-codigos-de-facturacion-electronica-entraran-en-vigor-este-domingo)).

**Por qué en Costa Rica y por qué ahora.** Es un problema exclusivamente costarricense y tiene reloj: el Registro Nacional lo estimó para el cuarto trimestre de 2026 y se comprometió a avisar la fecha con al menos dos meses de antelación, un margen corto para cambiar sistemas. Al cierre de este informe no encontré el anuncio de la fecha (por verificar); si se anunciara hoy, el cambio no entraría antes de febrero de 2027.

**Qué curso sale.** V-006 (89 puntos). El gancho es la cédula; la técnica (expandir y contraer, pruebas de contrato, salida con reversa) sirve para cualquier cambio de identificador o de tipo de dato en una base en producción, y eso le da vida después del evento.

**Riesgo.** El gancho dura poco y la demanda no está medida: muchos equipos lo resolverán sin curso.

### 2. Hacienda ya concilia por usted, y guarda las diferencias cuatro años (ángulo H1, idea V-007)

**Qué es.** Desde octubre de 2025 el IVA se declara en el formulario 150 de TRIBU-CR, organizado por tarifa, y un motor de comparación cruza cada XML 4.4 emitido y recibido contra lo declarado; las diferencias quedan disponibles durante los cuatro años de prescripción ([Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr)).

**Por qué no es obvio.** Parece un tema contable y por eso nadie se lo ofrece a informáticos. Pero el problema es de datos: XML de estructura conocida, llaves, tarifas, periodos y cruces. Un consultor de impuestos describe que muchos sistemas no separan las líneas por tarifa y que los contribuyentes concilian con «fórmulas avanzadas en herramientas ofimáticas», con margen de error significativo ([La República, columna, 2026-06-02](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva)). Es el tipo de trabajo que T-SQL hace mejor que una hoja de cálculo.

**Por qué en Costa Rica y por qué ahora.** Hacienda reconoció en octubre de 2026 que la transición a TRIBU-CR afectó sus propias cifras ([La Nación, 2026-10-22](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story)). El prellenado de la proporcionalidad está anunciado para diciembre de 2026 ([Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr)). Desde el 2026-11-01 las correcciones con los códigos 13 a 15 se atribuyen al periodo del comprobante original, lo que puede tocar periodos cerrados ([Delfino, 2026-10-30](https://delfino.cr/2026/10/nuevos-codigos-de-facturacion-electronica-entraran-en-vigor-este-domingo)). Y el 2027-01-18 entra a regir el registro ante Tributación de los números con que se cobra por SINPE Móvil, con doce meses de plazo para quienes ya están inscritos ([Delfino, 2026-11-20](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil)); que esos cobros deban cuadrar con los comprobantes es mi lectura de la medida, no un texto de la norma.

**Qué curso sale.** V-007 (88 puntos): una base de conciliación que cada participante se lleva funcionando.

**Riesgo.** Las reglas fiscales del caso deben validarse con un contador público, y quien sufre el problema es contabilidad, no TI.

### 3. Un radar regulatorio construido con IA (ángulo IA3, idea V-016)

**Qué es.** Un agente programado que lee fuentes oficiales, decide si un cambio toca sistemas, lo cruza con el inventario de sistemas y datos de la organización y avisa con cita textual y fecha de vigencia.

**Por qué no es obvio.** Los cursos de IA suelen terminar en un chat o en un buscador de documentos. Este deja un vigilante que trabaja solo y cuya materia prima es costarricense. Además nació del método de este informe: casi todos los ángulos urgentes empezaron como una publicación oficial que alguien de TI tenía que haber visto a tiempo.

**Por qué en Costa Rica y por qué ahora.** En 2026 conté ocho cambios de origen regulatorio con efecto directo en sistemas, publicados en sitios distintos: la cédula jurídica alfanumérica ([Delfino, 2026-03-24](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026)), los anexos 4.4 ([KPMG Costa Rica, 2026-05-08](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html)), la directriz de cobranza de PRODHAB ([BDO Costa Rica, 2026-09-07](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026)), el proyecto de reforma a la Ley 8968 ([BDO Costa Rica, 2026-11-04](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor)), el registro de números de SINPE Móvil ([Delfino, 2026-11-20](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil)), la cédula digital obligatoria ([Delfino, 2026-12-02](https://delfino.cr/2026/12/tse-insta-a-entidades-publicas-y-privadas-a-solicitar-verificador-gratuito-de-cedula-digital-antes-de-enero)), ATENA ([Diario Extra, 2026-10-01](https://diarioextra.com/noticia/nuevo-sistema-aduanero-entrara-en-funcionamiento-el-proximo-ano)) y el PIN de 14 caracteres para llaves criptográficas ([HDC Billing, 2026-08-22](https://billingcr.com/recursos/tribu-cr-declaracion-iva-formulario-150), por verificar). Tres fechas de vigencia caen entre el 2026-11-01 y el 2027-01-18.

**Qué curso sale.** V-016 (76 puntos): el más original de los cuatro de IA y también el menos seguro.

**Riesgo.** Quien compra no es quien programa, y la lectura automática de sitios oficiales es frágil: esta semana no se pudo abrir un PDF del Registro Nacional.

### 4. «Los datos pasaron, pero no cuadran» (ángulo D4, idea V-013)

**Qué es.** Lo que más cuesta cuando falla una migración no es el código: es demostrar que los saldos del sistema nuevo son los del viejo.

**Por qué no es obvio.** La modernización se plantea casi siempre como cambio de plataforma (V-002, V-008, V-010). Los casos públicos de 2026 muestran otra cosa. Un año después de estrenar su ERP, la CCSS seguía sin estados financieros actualizados y con registros auxiliares en hojas de cálculo ([Semanario Universidad, 2026-06-03](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes)); su auditoría alertó de ₡4,2 billones en inversiones sin conciliar e inconsistencias al relacionar las cuentas del sistema anterior con las del nuevo, y la administración reconoció que verificar la transmisión entre sistemas no sustituye las conciliaciones ([CRHoy, 2026-11-05](https://crhoy.com/nacionales/alertan-fallas-contables-en-inversiones-por-%E2%82%A142-billones-de-la-ccss)). Una cooperativa pidió seis prórrogas al supervisor tras cambiar su core transaccional ([Coocique, hecho relevante, 2026-06-15](https://coocique.fi.cr/blog/envio-de-clase-de-datos-2)). El propio Ministerio de Hacienda cerró 2025 con ¢35.672 millones que no pudo clasificar por impuesto ([La Nación, 2026-10-22](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story)).

**Por qué en Costa Rica y por qué ahora.** Los casos son de este año y siguen abiertos, hay reemplazos grandes en curso y el fin de soporte de SQL Server 2016 y de Windows Server 2016 obligará a más.

**Qué curso sale.** V-013 (79 puntos), probablemente mejor en formato in house para equipos que están migrando.

**Riesgo.** Las migraciones son esporádicas: el público abierto puede ser pequeño, y los casos citados son de instituciones grandes cuyas causas completas no conozco.

### En reserva

- **Software para plantas reguladas de dispositivos médicos (Z1).** Los dispositivos médicos son 46 % de las exportaciones de bienes ([La República, 2026-11-23, solo fragmento](https://larepublica.net/exportaciones-de-costa-rica-llegan-a-19-621-millones-a-finales-de-noviembre-con-un-crecimiento-de-3)) y sus sistemas necesitan pista de auditoría, firmas electrónicas e integridad de datos. No llegó a idea: la demanda local no está medida y haría falta un coinstructor con experiencia regulatoria.
- **El .NET «moderno» también vence (S3).** .NET 8 y .NET 9 perdieron soporte el mismo día, el 2026-11-10 ([Microsoft, política de soporte de .NET, actualizada 2026-11-10](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)). Quedó como sesión final de V-010.
- **Autenticación moderna para aplicaciones heredadas sin reescribirlas (C1).** Sale de un hallazgo literal de la Contraloría ([Contraloría, DFOE-GOB-IAD-00003-2026, 2026-09-25](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf)). Es la primera candidata de la próxima semana.

## d) Ideas candidatas ordenadas por pertinencia

### Cómo leer el puntaje

La pertinencia suma cinco criterios de 0 a 20: demanda, diferenciación frente al catálogo y a la oferta visible, viabilidad de construir y dictar el curso, urgencia y ajuste con el instructor (T-SQL en SQL Server 2019 o posterior y C# 9 o posterior). El máximo es 100. El puntaje es de un solo evaluador y no está calibrado: una diferencia de uno o dos puntos no significa nada. Conviene leerlo por franjas:

- **85 o más:** prioridad inmediata (V-006, V-007).
- **80 a 84:** sólidas, listas para diseñar (V-008 a V-012).
- **75 a 79:** requieren un paso previo antes de invertir en ellas (V-013 a V-017).

Las cuatro ideas de IA quedan en la franja inferior. No es desinterés: 14 de las 23 entradas del catálogo ya son de IA y cada idea nueva de IA choca con alguna, lo que baja la diferenciación; además el ajuste con el instructor es menor que en T-SQL y C#. La mejor ubicada es V-014.

### Orden general

| # | Id | Idea | Tipo | Etapa | Total | D | Dif | V | U | A | Origen |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | V-006 | Cédula jurídica alfanumérica: cambiar un identificador sin romper producción (SQL Server y C#) | Técnico .NET/datos | explorada | 89 | 15 | 19 | 16 | 20 | 19 | idea nueva |
| 2 | V-007 | Conciliación fiscal con T-SQL: del XML 4.4 al formulario 150 sin hojas de cálculo | Técnico .NET/datos | explorada | 88 | 16 | 18 | 17 | 18 | 19 | idea nueva |
| 3 | V-008 | SQL Server 2016 sin soporte: subir de versión sin regresiones y con evidencia | Técnico .NET/datos | explorada | 84 | 16 | 14 | 18 | 17 | 19 | mutación de V-002 (dividir) |
| 4 | V-009 | Datos personales dentro de SQL Server: cifrado, enmascaramiento, auditoría y expediente de brecha | Técnico .NET/datos | explorada | 83 | 16 | 16 | 18 | 15 | 18 | idea nueva |
| 5 | V-010 | De .NET Framework a .NET 10 por tajadas: WebForms, WCF y EF6 con el sistema en producción | Técnico .NET/datos | explorada | 82 | 18 | 14 | 15 | 16 | 19 | mutación de V-002 (dividir) |
| 6 | V-011 | Recuperación comprobada: respaldos, restauraciones y simulacros en SQL Server con RPO y RTO medidos | Técnico .NET/datos | explorada | 81 | 15 | 15 | 18 | 15 | 18 | idea nueva |
| 7 | V-012 | Bases que solo crecen: archivar, purgar y particionar sin tiempo fuera (y por qué el shrink casi nunca es la respuesta) | Técnico .NET/datos | semilla | 80 | 14 | 15 | 19 | 12 | 20 | idea nueva |
| 8 | V-013 | Migración de datos que cuadra: del sistema viejo al nuevo con conciliación y evidencia | Técnico .NET/datos | explorada | 79 | 14 | 16 | 17 | 13 | 19 | idea nueva |
| 9 | V-014 | Del PDF al asiento: canal de extracción de documentos con IA, validación y revisión humana en C# | IA práctica | explorada | 78 | 17 | 14 | 16 | 15 | 16 | idea nueva |
| 10 | V-015 | Texto a SQL con controles: consultas en lenguaje natural sobre SQL Server que no filtran datos ni tumban el servidor | IA práctica | semilla | 77 | 16 | 12 | 17 | 13 | 19 | idea nueva |
| 11 | V-016 | Radar regulatorio para TI: un agente que vigila las fuentes oficiales y cruza cada cambio con su inventario de sistemas | IA práctica | explorada | 76 | 13 | 18 | 15 | 15 | 15 | idea nueva |
| 12 | V-017 | IA dentro de SQL Server 2025: búsqueda semántica y clasificador CABYS en T-SQL | IA práctica | semilla | 75 | 12 | 17 | 14 | 13 | 19 | idea nueva |

D = demanda, Dif = diferenciación, V = viabilidad, U = urgencia, A = ajuste con el instructor.

### 1. V-006 · Cédula jurídica alfanumérica: cambiar un identificador sin romper producción (SQL Server y C#) — 89 puntos

*Técnico .NET/datos · etapa: explorada · ángulo I1 · idea nueva*

**Resumen.** Taller para que un sistema real en SQL Server y C# acepte cédulas jurídicas con letras: inventario de impacto, cambio de tipo por fases (expandir y contraer), validación, tipo de valor en C#, integraciones y salida a producción con reversa. La técnica sirve para cualquier cambio de identificador o de tipo de dato en una base viva.

**Público.** Desarrolladores C# y administradores de bases de datos que mantienen ERP, sistemas de crédito, facturación o registros de clientes y proveedores en empresas, cooperativas, bancos e instituciones; analistas de calidad que deben probar el cambio.

**Problema en Costa Rica.** El consecutivo numérico de las cédulas jurídicas se agota y las nuevas llevarán letras (3-101-A00001). Muchos sistemas guardan la cédula como número, la validan con «solo dígitos», la usan como llave en integraciones o la pasan por hojas de cálculo: el primer cliente o proveedor nuevo con letra no se podrá registrar, facturar ni pagar.

**Por qué ahora.** El Registro Nacional estimó el agotamiento para el cuarto trimestre de 2026 y avisará la fecha con al menos dos meses de antelación; la fuente más reciente que leí (2026-10-30) no registra fecha oficial y una búsqueda del 2026-12-03 no halló el anuncio (por verificar). Hacienda ya ajustó los anexos 4.4, que rigen desde el 2026-11-01.

**Pertinencia: 89** = demanda 15 + diferenciación 19 + viabilidad 16 + urgencia 20 + ajuste con el instructor 19.

- Demanda (15): Afecta a casi todo sistema que registre personas jurídicas, pero no hay medición de cuántos equipos pagarían 20 horas por un cambio puntual.
- Diferenciación (19): No hallé ningún curso sobre el tema; solo boletines legales y avisos de proveedores.
- Viabilidad (16): Laboratorio reproducible en SQL Server y C#; falta la regla oficial del formato y hay que construir la base de práctica.
- Urgencia (20): Agotamiento estimado para el cuarto trimestre de 2026 y aviso con dos meses de antelación como mínimo.
- Ajuste con el instructor (19): T-SQL y C# de principio a fin.

**Huella.** `cedula juridica alfanumerica` · `identificadores` · `cambio de tipo de datos` · `expandir y contraer` · `validaciones` · `registro nacional` · `c#`

**Choques y diferencias.**

- Ningún curso del catálogo trata el cambio de un identificador en un sistema en producción.
- V-002 (modernización de heredados): aquí no se cambia de plataforma, se cambia un dato dentro del sistema actual; coincidencia de huella: 0 de 7.
- V-007 usa el mismo XML 4.4, pero para conciliar, no para cambiar esquemas.

**Evidencias.**

- [Delfino: Registro Nacional: nuevas cédulas jurídicas comenzarán a ser alfanuméricas a finales de 2026](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026) — 2026-03-24
- [KPMG Costa Rica: Cambios recientes en comprobantes electrónicos y plazos tributarios](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html) — 2026-05-08
- [Officium Legal: 3-101-A00001: la letra que pondrá a prueba a su empresa](https://blog.officiumlegal.com/es/servicios-legales-empresariales/3-101-a00001-la-letra-que-pondra-a-prueba-a-su-empresa) — 2026-07-28
- [pvf.app (proveedor de facturación): Cédula jurídica alfanumérica: qué cambia y cuándo](https://pvf.app/recursos/cedula-juridica-alfanumerica) — 2026-10-05
- [Ministerio de Hacienda: actualización de los Anexos y Estructuras versión 4.4 y validación de comprobantes electrónicos](https://www.hacienda.go.cr/docs/ActualizacionAnexosyEstructurasVersion4.4CEv2.pdf) — 2026-04-22 (comunicado; cambios obligatorios desde 2026-11-01) (solo fragmento)
- [bdvanguardia (proveedor de software financiero): La evolución de SINPE y los cambios que deben considerar las entidades](https://bdvanguardia.com/la-evolucion-de-sinpe-y-los-cambios-que-deben-considerar-las-entidades) — 2026-08-27

**Siguiente paso.** Confirmar en el Registro Nacional la fecha de entrada y la regla exacta del formato (qué posiciones admiten letra); construir la base de laboratorio con 40 tablas dependientes y pilotear la sesión 2.

**Ficha completa:** más abajo, en «Fichas completas».

### 2. V-007 · Conciliación fiscal con T-SQL: del XML 4.4 al formulario 150 sin hojas de cálculo — 88 puntos

*Técnico .NET/datos · etapa: explorada · ángulo H1 · idea nueva*

**Resumen.** Taller de T-SQL para construir una base de conciliación fiscal: carga de los XML 4.4 emitidos y recibidos, cruce contra el ERP y contra los cobros por SINPE, clasificación de diferencias por causa y borrador de casillas del formulario 150 con rastro hasta el comprobante. Reemplaza la conciliación mensual en hojas de cálculo.

**Público.** Analistas de sistemas, desarrolladores y administradores de bases de datos que dan soporte a contabilidad y finanzas en pymes, comercios, cooperativas y despachos contables; contadores con SQL intermedio.

**Problema en Costa Rica.** TRIBU-CR compara cada XML 4.4 contra lo declarado en el formulario 150 y conserva las diferencias cuatro años. Muchos sistemas contables no separan por tarifa y la conciliación se hace a mano con fórmulas en hojas de cálculo: aceptaciones fuera de plazo, notas de crédito huérfanas, facturas electrónicas de compra olvidadas y proporcionalidad mal aplicada terminan en requerimientos.

**Por qué ahora.** El motor de comparación ya opera; el prellenado de la proporcionalidad se anunció para diciembre de 2026; los códigos de referencia nuevos rigen desde el 2026-11-01 y el registro de números de SINPE Móvil rige desde el 2027-01-18.

**Pertinencia: 88** = demanda 16 + diferenciación 18 + viabilidad 17 + urgencia 18 + ajuste con el instructor 19.

- Demanda (16): Dolor mensual de todo contribuyente del IVA con volumen; el público es mixto (técnico y contable) y parte de la demanda la absorben los proveedores de software.
- Diferenciación (18): La oferta visible explica la norma o vende un producto; no encontré formación técnica para construir la conciliación.
- Viabilidad (17): Estructuras XML públicas y datos sintéticos generables; requiere validar las reglas fiscales con un contador.
- Urgencia (18): Motor de comparación activo, prellenado desde diciembre de 2026 y registro de SINPE desde enero de 2027.
- Ajuste con el instructor (19): T-SQL avanzado: XQuery, funciones de ventana y técnicas de conciliación.

**Huella.** `conciliacion fiscal` · `iva formulario 150` · `comprobantes electronicos 4.4` · `tribu-cr` · `xml` · `t-sql` · `sinpe movil`

**Choques y diferencias.**

- «SQL Server y Power BI» (catálogo CPIC): bases de datos y analítica; no conciliación fiscal ni XML 4.4.
- «IA para datos»: usa IA para consultar; aquí no hay IA y el foco es el cruce exacto.
- V-013 aplica la misma técnica a una migración única; V-007 es un proceso mensual.
- Es probable que los colegios de contadores capaciten sobre TRIBU-CR desde la norma (por verificar); este curso sería la contraparte técnica.

**Evidencias.**

- [Siempre al Día (blog de un proveedor de software contable): Conciliar la facturación electrónica 4.4 con IVA en TRIBU-CR](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr) — 2026-05-11
- [La República (columna de un consultor de impuestos de Grant Thornton): TRIBU-CR: implicaciones en la determinación, control y conciliación del IVA](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva) — 2026-06-02
- [La Nación: Hacienda achaca a Tribu-CR parte de la caída en recaudación tributaria](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story) — 2026-10-22
- [Delfino: Nuevos códigos de facturación electrónica entrarán en vigor este domingo](https://delfino.cr/2026/10/nuevos-codigos-de-facturacion-electronica-entraran-en-vigor-este-domingo) — 2026-10-30
- [Delfino: Hacienda da un año a contribuyentes para registrar números utilizados para cobrar por Sinpe Móvil](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil) — 2026-11-20

**Siguiente paso.** Validar las reglas fiscales del caso con un contador público; descargar las estructuras oficiales de la versión 4.4; generar 2.000 XML sintéticos con errores sembrados (aceptaciones tardías, notas huérfanas, tarifas mezcladas).

**Ficha completa:** más abajo, en «Fichas completas».

### 3. V-008 · SQL Server 2016 sin soporte: subir de versión sin regresiones y con evidencia — 84 puntos

*Técnico .NET/datos · etapa: explorada · ángulo S1 · mutación de V-002 (dividir)*

**Resumen.** Taller para sacar una base de SQL Server 2016 o anterior hacia una versión con soporte: inventario, línea base con Query Store, ensayo de nivel de compatibilidad, corrección de regresiones de planes, destino de los reportes de SSRS y corte con reversa. El entregable es un expediente de migración que una auditoría puede revisar.

**Público.** Administradores de bases de datos, desarrolladores de base de datos y jefaturas técnicas de instituciones, municipalidades, cooperativas y pymes con SQL Server 2016 o anterior en producción.

**Problema en Costa Rica.** SQL Server 2016 quedó sin soporte y Windows Server 2016 lo pierde en enero de 2027. Un anuncio para un concurso de cuatro años en Costa Rica pide experiencia desde SQL Server 2008 y la Contraloría halló infraestructura en fin de vida útil en servicios críticos. El temor a que «después de migrar todo se ponga lento» mantiene a muchos equipos en versiones vencidas.

**Por qué ahora.** El soporte extendido de SQL Server 2016 terminó el 2026-07-14 y las actualizaciones de seguridad extendidas llegan solo hasta el 2029-07-17; SSRS 2022 es la última versión de SSRS; SQL Server 2025 subió los límites de la edición Standard, lo que cambia la decisión de destino.

**Pertinencia: 84** = demanda 16 + diferenciación 14 + viabilidad 18 + urgencia 17 + ajuste con el instructor 19.

- Demanda (16): Fin de soporte ya ocurrido y un anuncio que pide experiencia desde SQL Server 2008; no existe un censo de instancias 2016 en el país.
- Diferenciación (14): Abundan la documentación y los cursos genéricos de migración; lo distinto es el método con evidencia y el caso local.
- Viabilidad (18): Todo se practica con la edición de desarrollo en una máquina virtual.
- Urgencia (17): Soporte vencido desde el 2026-07-14; Windows Server 2016 vence en enero de 2027.
- Ajuste con el instructor (19): Administración y rendimiento de SQL Server con T-SQL.

**Huella.** `sql server` · `soporte` · `migracion` · `query store` · `nivel de compatibilidad` · `regresiones de planes` · `ssrs`

**Choques y diferencias.**

- V-002 (padre): esta idea es su mitad de datos; la mitad de aplicación es V-010. Coincidencia de huella: 3 de 7.
- «Arquitectura de Software 2»: decide la migración con datos vivos, sin código; aquí se ejecuta.
- «SQL Server y Power BI» (catálogo CPIC): temario no consultado; podría tocar los reportes de la sesión 5.
- V-011 comparte las prácticas de respaldo previas al corte: ofrecerlas como ruta, no en el mismo bimestre.

**Evidencias.**

- [Microsoft SQL Server Blog: SQL Server 2016 end of support is here: Plan your next steps](https://microsoft.com/en-us/sql-server/blog/2026/07/14/sql-server-2016-end-of-support-is-here-plan-your-next-steps) — 2026-07-14 (solo fragmento)
- [Microsoft Learn: Extended Security Updates FAQ - SQL Server](https://learn.microsoft.com/en-us/sql/sql-server/end-of-support/extended-security-updates-frequently-asked-questions?view=sql-server-ver17) — s. f. (consultado 2026-12-03) (solo fragmento)
- [Microsoft Support: Support for Windows Server 2016 will end in January 2027](https://support.microsoft.com/en-us/servicing/os/windows-10/2025/10/support-for-windows-server-2016-will-end-in-january-2027) — 2025-10 (solo fragmento)
- [Microsoft Learn: Reporting Services consolidation FAQ](https://learn.microsoft.com/en-us/sql/reporting-services/reporting-services-consolidation-faq?view=sql-server-ver17) — s. f. (consultado 2026-12-03)
- [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) — s. f. (consultado 2026-12-03)
- [Anuncio de empleo: Desarrollador web sénior (.NET) para un «gran concurso» de cuatro años (SQL Server 2008 a 2022, WCF, Workflow Foundation)](https://careers-page.com/initiumsoft/job/4R698WYV) — s. f. (consultado 2026-12-03)
- [Contraloría General de la República, informe DFOE-GOB-IAD-00003-2026: Seguridad de información y continuidad de los servicios digitales de Correos de Costa Rica](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf) — 2026-09-25

**Siguiente paso.** Revisar el temario de «SQL Server y Power BI»; armar una base 2016 de laboratorio con consultas que sufran regresión al subir el nivel de compatibilidad; confirmar cuál es hoy la herramienta oficial de evaluación de compatibilidad.

**Ficha completa:** más abajo, en «Fichas completas».

### 4. V-009 · Datos personales dentro de SQL Server: cifrado, enmascaramiento, auditoría y expediente de brecha — 83 puntos

*Técnico .NET/datos · etapa: explorada · ángulo D3 · idea nueva*

**Resumen.** Taller para aplicar en el motor lo que la ley pide en papel: clasificar columnas con datos personales, cifrar en reposo y en tránsito, cifrar columnas sensibles, enmascarar y filtrar por fila, auditar accesos y armar el expediente técnico de una brecha simulada en menos de 72 horas.

**Público.** Administradores de bases de datos, desarrolladores y oficiales de seguridad o cumplimiento con base técnica en cooperativas, financieras, clínicas, colegios profesionales, comercios e instituciones.

**Problema en Costa Rica.** La Ley 8968 ya obliga a adoptar medidas de seguridad (art. 10), pero pocas bases tienen cifrado, enmascaramiento o bitácora de accesos configurados. Los incidentes atendidos por el MICITT en instituciones pasaron de 15 a 35 en un año. Si se aprueba el proyecto 25.826, mantener datos sensibles sin cifrar será falta y habrá 72 horas para notificar una brecha.

**Por qué ahora.** El proyecto 25.826 se publicó el 2026-10-16: cifrado obligatorio, notificación en 72 horas y multas de hasta 80 salarios base con suspensión de la base de datos. Todavía no es ley (por verificar su trámite). PRODHAB emitió directrices nuevas en 2026.

**Pertinencia: 83** = demanda 16 + diferenciación 16 + viabilidad 18 + urgencia 15 + ajuste con el instructor 18.

- Demanda (16): Toda organización que custodia datos de clientes; el interés subirá si la reforma avanza.
- Diferenciación (16): El catálogo cubre la ley, no el motor; fuera del CPIC hay cursos genéricos de seguridad de SQL Server.
- Viabilidad (18): Las funciones existen desde SQL Server 2019 o antes; laboratorio sencillo con datos sintéticos.
- Urgencia (15): Proyecto publicado el 2026-10-16 y aún sin aprobar; la obligación general del artículo 10 ya existe.
- Ajuste con el instructor (18): SQL Server; la lectura legal requiere apoyo puntual.

**Huella.** `datos personales` · `ley 8968` · `cifrado` · `always encrypted` · `enmascaramiento` · `auditoria de accesos` · `notificacion de brechas` · `prodhab`

**Choques y diferencias.**

- «Derecho Informático Módulo II» (catálogo CPIC): marco jurídico; no configura el motor.
- «Gobernanza de IA N1»: incluye la Ley 8968 desde la gobernanza de IA; coincidencia de huella: 1 de 8.
- «Blindaje de aplicaciones web»: seguridad de la capa web en ASP.NET Core; este curso es la capa de datos.
- V-012 toca el plazo de conservación del artículo 6: allá la retención, aquí la protección.

**Evidencias.**

- [BDO Costa Rica: Reforma a Ley de Datos Personales propone cifrado obligatorio y notificación de brechas en 72 horas](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor) — 2026-11-04
- [PwC Interaméricas: Proyecto de reforma a la Ley de Protección de la Persona frente al Tratamiento de sus Datos Personales (PDF)](https://pwc.com/ia/es/publicaciones/Noticias-Tax-Legal/Tax-and-legal-2026/Proyecto-de-Reforma-a-la-Ley-de-Proteccion-de-la-Persona.pdf) — 2026-10-26 (solo fragmento)
- [BDO Costa Rica: Cambios regulatorios de la PRODHAB en 2026](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026) — 2026-09-07
- [Ley 8968, Protección de la Persona frente al Tratamiento de sus Datos Personales (texto completo en el Sistema Costarricense de Información Jurídica)](http://www.pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC) — ley de 2011; texto consultado 2026-12-03
- [Teletica: Micitt: incidentes de ciberseguridad en instituciones públicas pasan de 15 a 35 en un año](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975) — 2026-11-28

**Siguiente paso.** Leer el texto del proyecto 25.826 y seguir su trámite; armar el laboratorio con datos sintéticos de una cooperativa ficticia y un incidente simulado.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Dónde están los datos personales: descubrimiento y clasificación de columnas
2. Cifrado en reposo y en tránsito, incluidos los respaldos
3. Cifrado de columnas sensibles y gestión de llaves
4. Enmascaramiento dinámico y seguridad por fila
5. Auditoría de accesos y alertas
6. Simulacro de brecha: expediente técnico en 72 horas

### 5. V-010 · De .NET Framework a .NET 10 por tajadas: WebForms, WCF y EF6 con el sistema en producción — 82 puntos

*Técnico .NET/datos · etapa: explorada · ángulo S2 · mutación de V-002 (dividir)*

**Resumen.** Taller de migración incremental: se pone una aplicación ASP.NET Core delante del sistema .NET Framework, se mueven tajadas verticales (una pantalla WebForms, un servicio WCF, un módulo con EF6) y se termina con un plan de retiro del sistema viejo y una rutina para no volver a quedar sin soporte.

**Público.** Desarrolladores C# y líderes técnicos de instituciones, bancos, cooperativas y casas de software con aplicaciones WebForms, WCF o EF6 en producción.

**Problema en Costa Rica.** Sistemas de muchos años en .NET Framework siguen en producción: dos anuncios para un proyecto de cuatro años en Costa Rica piden a la vez .NET Framework y .NET 5 a 8, y uno añade WCF, Workflow Foundation y atención 7x24x365; la Contraloría halló aplicaciones heredadas de más de ocho años en servicios críticos. Reescribir de golpe es caro y arriesgado, y la ruta incremental que hoy documenta el fabricante es poco conocida (suposición).

**Por qué ahora.** .NET Framework 4.6.2 pierde soporte el 2027-01-12; .NET 8 y 9 lo perdieron el 2026-11-10, así que el destino correcto hoy es .NET 10 (LTS hasta el 2028-11-14); la guía oficial de migración incremental ya exige el SDK de .NET 10.

**Pertinencia: 82** = demanda 18 + diferenciación 14 + viabilidad 15 + urgencia 16 + ajuste con el instructor 19.

- Demanda (18): Es el primer ejemplo del encargo y ya es idea del vivero (V-002); la evidencia propia es delgada: dos anuncios que piden .NET Framework y WCF junto con .NET moderno, y ninguno nombra WebForms.
- Diferenciación (14): Cuatro cursos del catálogo rozan el tema y la guía del fabricante es pública; lo distinto es la mecánica práctica.
- Viabilidad (15): La aplicación heredada de laboratorio es costosa de construir y el alcance se desborda con facilidad.
- Urgencia (16): .NET Framework 4.6.2 vence el 2027-01-12, pero 4.8 conserva soporte: la presión viene del talento y de las dependencias, no de una fecha.
- Ajuste con el instructor (19): C# en ambos lados de la migración.

**Huella.** `net framework` · `migracion` · `heredados` · `webforms` · `wcf` · `ef6 a ef core` · `net 10` · `proxy inverso`

**Choques y diferencias.**

- V-002 (padre): esta idea es su mitad de aplicación; la mitad de datos es V-008. Coincidencia de huella: 3 de 8.
- «Arquitectura de Software 2»: migración con datos vivos y contratación por etapas, sin código.
- «Microservicios III»: patrón estrangulador hacia microservicios; aquí el destino es un monolito moderno.
- «Aceleración del desarrollo con IA para equipos» y «Desarrollo con agentes N1»: asistente de código sobre heredados; aquí la IA es apoyo y el tema es la mecánica de WebForms, WCF y EF6.

**Evidencias.**

- [Microsoft: .NET Framework official support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-framework) — actualizada 2025-08-18
- [Microsoft: .NET and .NET Core official support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) — actualizada 2026-11-10
- [Microsoft Learn: Get started with incremental ASP.NET to ASP.NET Core migration](https://learn.microsoft.com/en-us/aspnet/core/migration/fx-to-core/start) — s. f. (consultado 2026-12-03)
- [Microsoft Learn: Port from EF6 to EF Core](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/) — s. f. (consultado 2026-12-03)
- [Microsoft: CoreWCF support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/corewcf) — actualizada 2026-10-24
- [Anuncio de empleo: Desarrollo web (.NET) para un proyecto de hasta cuatro años en Costa Rica (.NET Framework, WCF, SSRS)](https://easyapplyrekluti.recruitee.com/o/desarrollo-web-net) — s. f. (consultado 2026-12-03)
- [Anuncio de empleo: Desarrollador web sénior (.NET) para un «gran concurso» de cuatro años (SQL Server 2008 a 2022, WCF, Workflow Foundation)](https://careers-page.com/initiumsoft/job/4R698WYV) — s. f. (consultado 2026-12-03)
- [Contraloría General de la República, informe DFOE-GOB-IAD-00003-2026: Seguridad de información y continuidad de los servicios digitales de Correos de Costa Rica](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf) — 2026-09-25

**Siguiente paso.** Construir la aplicación heredada de laboratorio (WebForms, WCF y EF6 con EDMX); decidir el reemplazo de WebForms (Razor Pages o Blazor); comprobar que una tajada completa cabe en tres sesiones.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Inventario y dependencias de Windows: qué bloquea la migración
2. La fachada: ASP.NET Core con proxy inverso delante del sistema viejo
3. Sesión y autenticación compartidas entre las dos aplicaciones
4. Primera tajada: una pantalla WebForms reescrita
5. Servicios y datos: de WCF a CoreWCF o API, y EF6 junto a EF Core
6. Retiro del sistema viejo, despliegue y rutina de actualización de versión

### 6. V-011 · Recuperación comprobada: respaldos, restauraciones y simulacros en SQL Server con RPO y RTO medidos — 81 puntos

*Técnico .NET/datos · etapa: explorada · ángulo D2 · idea nueva*

**Resumen.** Taller donde cada participante restaura de verdad: estrategia de respaldos según RPO y RTO, restauración a un punto en el tiempo, verificación automática de respaldos, copias inmutables fuera del servidor y un simulacro cronometrado con informe para la jefatura y la auditoría.

**Público.** Administradores de bases de datos, personal de infraestructura y auditores de TI de instituciones, municipalidades, cooperativas y pymes.

**Problema en Costa Rica.** La Contraloría halló en una empresa pública planes de continuidad sin revisión formal desde 2019 y ausencia de pruebas integrales y de ejercicios de recuperación de sistemas críticos. El informe no habla de respaldos de bases de datos (ese vínculo es una inferencia), pero la lección aplica: tener respaldos no equivale a poder restaurar a tiempo, y eso solo se sabe ensayando.

**Por qué ahora.** Los incidentes de ciberseguridad atendidos en instituciones pasaron de 15 en 2025 a 35 en 2026; la Contraloría fijó el 2027-01-29 como plazo para informar las pruebas de recuperación en el caso auditado; SQL Server 2025 añade respaldo a almacenamiento inmutable.

**Pertinencia: 81** = demanda 15 + diferenciación 15 + viabilidad 18 + urgencia 15 + ajuste con el instructor 18.

- Demanda (15): Hallazgo de auditoría con nombre y plazo; quien más lo necesita (equipos pequeños) es quien menos presupuesto de capacitación tiene.
- Diferenciación (15): El catálogo lo trata como riesgo; fuera hay cursos genéricos de administración.
- Viabilidad (18): Se practica completo en una máquina virtual.
- Urgencia (15): Incidentes al alza y plazos de la Contraloría, pero sin una fecha que aplique a todos.
- Ajuste con el instructor (18): Administración de SQL Server; la parte de almacenamiento externo es nueva.

**Huella.** `respaldos` · `restauracion` · `simulacro de recuperacion` · `rpo y rto` · `ransomware` · `continuidad del negocio` · `respaldos inmutables`

**Choques y diferencias.**

- «Gestión de Riesgos de TI» (catálogo CPIC): trata la continuidad como riesgo y plan; aquí se restaura.
- «Microservicios IV»: resiliencia y observabilidad de servicios, no de bases de datos.
- V-008 y V-009 comparten prácticas (respaldo previo al corte, respaldos cifrados): ofrecer como ruta.

**Evidencias.**

- [Contraloría General de la República, informe DFOE-GOB-IAD-00003-2026: Seguridad de información y continuidad de los servicios digitales de Correos de Costa Rica](https://d1qqtien6gys07.cloudfront.net/wp-content/uploads/2026/10/SIGYD_D_2026016073.pdf) — 2026-09-25
- [Delfino: Contraloría advierte que 18 vulnerabilidades críticas en servicios digitales de Correos de Costa Rica siguen sin resolverse](https://delfino.cr/2026/10/contraloria-advierte-que-18-vulnerabilidades-criticas-en-servicios-digitales-de-correos-de-costa-rica-siguen-sin-resolverse) — 2026-10-07
- [Teletica: Micitt: incidentes de ciberseguridad en instituciones públicas pasan de 15 a 35 en un año](https://www.teletica.com/nacional/micitt-incidentes-de-ciberseguridad-en-instituciones-publicas-pasan-de-15-a-35-en-un-ano_421975) — 2026-11-28
- [CRHoy: Fallas en gestión de tecnología exponen al INVU a ciberataques y pérdida de información](https://crhoy.com/nacionales/fallas-en-gestion-de-tecnologia-exponen-al-invu-a-ciberataques-y-perdida-de-informacion) — 2026-03-11 (solo fragmento)
- [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) — s. f. (consultado 2026-12-03)

**Siguiente paso.** Buscar otros dos informes de auditoría con el mismo hallazgo para confirmar que es un patrón; escribir el guion del simulacro con una base dañada a propósito.

**Bosquejo de seis sesiones (aún sin ficha).**

1. RPO y RTO: de la promesa al número, por sistema
2. Estrategia de respaldos: completos, diferenciales y de registro
3. Restaurar a un punto en el tiempo y recuperar una tabla borrada
4. Verificación automática: restauraciones de prueba y comprobación de integridad
5. Copias fuera del servidor e inmutables frente al secuestro de datos
6. Simulacro cronometrado e informe para la jefatura

### 7. V-012 · Bases que solo crecen: archivar, purgar y particionar sin tiempo fuera (y por qué el shrink casi nunca es la respuesta) — 80 puntos

*Técnico .NET/datos · etapa: semilla · ángulo D1 · idea nueva*

**Resumen.** Taller para bases que solo crecen: medir qué ocupa el espacio, definir la retención, purgar por lotes, particionar con ventana deslizante y archivar en formato comprimido y consultable; incluye por qué la reducción de archivos (shrink) no debe usarse como mantenimiento.

**Público.** Administradores de bases de datos y desarrolladores de sistemas transaccionales con muchos años de historia: banca, cooperativas, seguros, comercio e instituciones.

**Problema en Costa Rica.** Bases con diez o más años de transacciones donde nadie se atreve a borrar: los respaldos no caben en la ventana, las consultas se degradan y la salida habitual es reducir archivos, que fragmenta los índices y no resuelve la causa. La Ley 8968 limita además la conservación de datos personales. No hallé evidencia pública local del tamaño del problema (por verificar).

**Por qué ahora.** No hay fecha externa. El detonante es acumulativo: quien salga de SQL Server 2016 (V-008) querrá llegar con menos datos, y SQL Server 2025 mejora la reducción de archivos con índices columnstore y la compresión de respaldos.

**Pertinencia: 80** = demanda 14 + diferenciación 15 + viabilidad 19 + urgencia 12 + ajuste con el instructor 20.

- Demanda (14): Inferida: es un dolor conocido entre administradores de bases de datos, sin evidencia pública local.
- Diferenciación (15): No hay curso local; el tema está disperso en blogs y documentación.
- Viabilidad (19): Laboratorio simple con datos generados.
- Urgencia (12): Sin fecha externa.
- Ajuste con el instructor (20): Es el terreno natural del instructor y un ejemplo de partida del encargo.

**Huella.** `archivado` · `purga` · `particionamiento` · `shrink` · `compresion` · `retencion de datos` · `tablas temporales` · `columnstore`

**Choques y diferencias.**

- Ningún curso del catálogo lo cubre.
- V-009 usa la Ley 8968 desde la protección; aquí se usa desde la retención.
- V-008 y V-011 comparten público: ofrecer como ruta de datos, no en el mismo bimestre.

**Evidencias.**

- [Microsoft Learn: Shrink a database - SQL Server](https://learn.microsoft.com/en-us/sql/relational-databases/databases/shrink-a-database?view=sql-server-ver17) — s. f. (consultado 2026-12-03)
- [Ley 8968, Protección de la Persona frente al Tratamiento de sus Datos Personales (texto completo en el Sistema Costarricense de Información Jurídica)](http://www.pgrweb.go.cr/scij/Busqueda/Normativa/Normas/nrm_texto_completo.aspx?param1=NRTC&nValor1=1&nValor2=70975&nValor3=85989&strTipM=TC) — ley de 2011; texto consultado 2026-12-03
- [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) — s. f. (consultado 2026-12-03)

**Siguiente paso.** Conseguir evidencia local del dolor (anuncios, carteles o informes que mencionen crecimiento, archivado o depuración de bases) antes de pasarla a «explorada».

**Bosquejo de seis sesiones (aún sin ficha).**

1. Por qué crece la base y por qué el shrink no la arregla: medir antes de tocar
2. Política de retención: qué se conserva, qué se archiva y qué se borra
3. Purga por lotes sin bloquear ni inflar el registro de transacciones
4. Particionamiento y ventana deslizante
5. Archivado consultable: compresión, columnstore, tablas con historial y vistas indexadas para los resúmenes
6. Automatización, monitoreo y plan de retención aprobado

### 8. V-013 · Migración de datos que cuadra: del sistema viejo al nuevo con conciliación y evidencia — 79 puntos

*Técnico .NET/datos · etapa: explorada · ángulo D4 · idea nueva*

**Resumen.** Taller de T-SQL para la parte que más falla al reemplazar un sistema: perfilar el origen, mapear catálogos y cuentas, conciliar saldos con totales de control, poner en cuarentena lo que no cumple, ensayar el corte y dejar un expediente que auditoría pueda firmar.

**Público.** Desarrolladores, administradores de bases de datos y analistas que participan en el reemplazo de un core, un ERP o un sistema institucional; auditores internos de TI.

**Problema en Costa Rica.** Un año después de estrenar su ERP, la CCSS seguía sin estados financieros y su auditoría alertó de ₡4,2 billones en inversiones sin conciliar, con inconsistencias al relacionar las cuentas del sistema anterior con las del nuevo. Una cooperativa pidió seis prórrogas al supervisor tras cambiar su core. Comprobar que los datos pasaron no prueba que cuadren.

**Por qué ahora.** Los casos son de 2026 y siguen abiertos; no hay fecha externa. La oportunidad está en los reemplazos de sistemas en curso y en los que obligará el fin de soporte.

**Pertinencia: 79** = demanda 14 + diferenciación 16 + viabilidad 17 + urgencia 13 + ajuste con el instructor 19.

- Demanda (14): Cada reemplazo de sistema lo necesita, pero son proyectos esporádicos; encaja mejor como curso in house.
- Diferenciación (16): No encontré formación local sobre conciliación de migraciones.
- Viabilidad (17): Origen y destino ficticios en SQL Server; exige diseñar bien los errores sembrados.
- Urgencia (13): Casos recientes y muy visibles, sin fecha externa.
- Ajuste con el instructor (19): T-SQL de conciliación y calidad de datos.

**Huella.** `migracion de datos` · `conciliacion de saldos` · `mapeo de cuentas` · `calidad de datos` · `ensayo de corte` · `totales de control` · `evidencia para auditoria`

**Choques y diferencias.**

- «Arquitectura de Software 2»: decide la estrategia de migración con datos vivos, sin código; este sería su complemento práctico.
- V-002: allá se cambia de plataforma; aquí se trasladan y concilian los datos. Coincidencia de huella: 1 de 7.
- V-007 usa las mismas técnicas de cruce para un proceso mensual.

**Evidencias.**

- [Semanario Universidad: CCSS cumple primer año con el sistema ERP-SAP entre problemas de inventarios y estados financieros pendientes](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes) — 2026-06-03
- [CRHoy: Alertan fallas contables por ₡4,2 billones en inversiones de la CCSS](https://crhoy.com/nacionales/alertan-fallas-contables-en-inversiones-por-%E2%82%A142-billones-de-la-ccss) — 2026-11-05
- [Coocique, hecho relevante: envío de clase de datos (prórrogas ante SUGEF por cambio de core transaccional)](https://coocique.fi.cr/blog/envio-de-clase-de-datos-2) — 2026-06-15
- [La Nación: Hacienda achaca a Tribu-CR parte de la caída en recaudación tributaria](https://nacion.com/economia/hacienda-achaca-a-tribu-cr-parte-de-la-caida-en/VLERBQHE3BBWRICLBDJDAWXOUY/story) — 2026-10-22

**Siguiente paso.** Decidir si se ofrece abierto o in house; diseñar el origen y el destino ficticios con planes de cuentas distintos y errores sembrados.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Inventario y perfilado de los datos de origen
2. Mapeo de catálogos y cuentas con tablas de equivalencia
3. Totales de control y conciliación de saldos por cuenta y periodo
4. Reglas de calidad y cuarentena de registros
5. Ensayos de corte cronometrados y diferencias aceptadas
6. Expediente de evidencia para auditoría

### 9. V-014 · Del PDF al asiento: canal de extracción de documentos con IA, validación y revisión humana en C# — 78 puntos

*IA práctica · etapa: explorada · ángulo H6 · idea nueva*

**Resumen.** Cada participante construye en C# un canal que lee facturas del exterior en PDF y comprobantes de transferencia, extrae los campos con un modelo de lenguaje, los valida con reglas, envía a revisión humana lo dudoso y registra todo en SQL Server, con exactitud y costo medidos.

**Público.** Desarrolladores C# y analistas de automatización de cuentas por pagar, tesorería y contabilidad en pymes, centros de servicios compartidos y despachos.

**Problema en Costa Rica.** No todo llega como XML: las facturas de proveedores del exterior llegan en PDF y obligan a emitir una factura electrónica de compra que suele olvidarse; los cobros por SINPE suelen respaldarse con el comprobante que muestra quien paga, y en julio de 2026 se desarticuló un fraude de cerca de ₡5,4 millones con comprobantes falsos que varios proveedores aceptaron sin verificar (dato de un fragmento de buscador). Digitar todo a mano es lento y deja errores.

**Por qué ahora.** En la encuesta de la Cámara de Industrias de 2026, 32,8 % de las manufactureras que usan IA la aplican a gestión contable o financiera y 62,5 % de las que no la usan lo atribuyen a falta de conocimiento interno. El registro de números SINPE ante Tributación rige desde el 2027-01-18.

**Pertinencia: 78** = demanda 17 + diferenciación 14 + viabilidad 16 + urgencia 15 + ajuste con el instructor 16.

- Demanda (17): Contabilidad y finanzas son un uso frecuente de IA entre las manufactureras encuestadas y hay volumen en centros de servicios.
- Diferenciación (14): «APIs de IA N1» ya enseña salidas con esquema y existen productos comerciales de extracción.
- Viabilidad (16): Requiere acceso de pago a una API de modelo de lenguaje y un conjunto de documentos sintéticos etiquetados.
- Urgencia (15): Registro de SINPE en 2027 y presión por automatizar, sin una fecha dura.
- Ajuste con el instructor (16): C# y SQL Server sí; la parte de IA se apoya en la ruta existente.

**Huella.** `extraccion de documentos` · `facturas pdf` · `salidas con esquema` · `revision humana` · `factura electronica de compra` · `comprobantes sinpe` · `medicion de exactitud`

**Choques y diferencias.**

- «APIs de IA N1»: enseña salidas con esquema; coincidencia de huella: 1 de 7. V-014 puede ser su taller de aplicación.
- «Curso 1: IA generativa aplicada al trabajo en TI»: también toca salidas con esquema, sin construir un canal.
- V-007 trabaja los XML que sí existen; V-014, los documentos que no llegan como XML.

**Evidencias.**

- [Siempre al Día (blog de un proveedor de software contable): Conciliar la facturación electrónica 4.4 con IVA en TRIBU-CR](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr) — 2026-05-11
- [Cámara de Industrias de Costa Rica: uso de la inteligencia artificial gana terreno en la industria manufacturera, pero persisten brechas](https://cicr.com/cicr-uso-de-la-inteligencia-artificial-gana-terreno-en-la-industria-manufacturera-pero-persisten-brechas-en-su-adopcion) — 2026-09-07
- [CINDE: la IA redefine las habilidades que demandan las multinacionales con servicios globales en Costa Rica](https://cinde.org/es/noticias/la-ia-redefine-las-habilidades-que-demandan-las-multinacionales-con-servicios-globales-en-costa-rica) — 2026-06-29
- [Delfino: Hacienda da un año a contribuyentes para registrar números utilizados para cobrar por Sinpe Móvil](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil) — 2026-11-20
- [Costa Rica Noticias: OIJ desarticula fraude con comprobantes falsos de Sinpe](https://costaricanoticias.cr/oij-banda-comprobantes-falsos-sinpe-movil) — 2026-07-17 (solo fragmento)

**Siguiente paso.** Preparar 60 documentos sintéticos etiquetados (facturas del exterior y comprobantes de transferencia) y medir la exactitud en un piloto antes de prometer cifras.

**Ficha completa:** más abajo, en «Fichas completas».

### 10. V-015 · Texto a SQL con controles: consultas en lenguaje natural sobre SQL Server que no filtran datos ni tumban el servidor — 77 puntos

*IA práctica · etapa: semilla · ángulo IA1 · idea nueva*

**Resumen.** Cada participante construye un servicio en C# que convierte preguntas en consultas T-SQL sobre una capa semántica de vistas, las valida antes de ejecutarlas, las corre con un usuario de solo lectura y recursos limitados, y registra cada consulta; incluye un conjunto de evaluación con respuestas conocidas.

**Público.** Administradores de bases de datos, desarrolladores y analistas de inteligencia de negocios a quienes ya les piden «que la IA consulte la base».

**Problema en Costa Rica.** Los reportes a pedido saturan a los equipos de datos y empujan a hojas de cálculo paralelas. Con 29,7 % de la población en edad de trabajar usando IA generativa (estimación de un fabricante de software), es razonable suponer que consultas escritas por un asistente ya llegan a las bases de producción sin controles; no hallé evidencia local directa de ello ni de la demanda de este producto (por verificar).

**Por qué ahora.** Sin fecha externa. La edición Standard de SQL Server 2025 recibe el regulador de recursos, lo que pone al alcance de más organizaciones el límite de consumo por carga de trabajo.

**Pertinencia: 77** = demanda 16 + diferenciación 12 + viabilidad 17 + urgencia 13 + ajuste con el instructor 19.

- Demanda (16): Tema muy pedido en general; sin evidencia local directa.
- Diferenciación (12): «IA para datos» y «APIs de IA N2» cubren partes y abundan los tutoriales; lo distinto son los controles.
- Viabilidad (17): Laboratorio directo sobre SQL Server con una API de modelo de lenguaje.
- Urgencia (13): Sin fecha externa.
- Ajuste con el instructor (19): Permisos, vistas, planes y límites de recursos: terreno del instructor.

**Huella.** `texto a sql` · `consultas en lenguaje natural` · `validacion de consultas` · `solo lectura` · `capa semantica` · `limites de recursos` · `bitacora de consultas`

**Choques y diferencias.**

- «IA para datos»: enseña a usar IA para escribir SQL; no a construir el servicio con controles. Traslape por medir.
- «APIs de IA N2»: aporta mínimo privilegio y evaluaciones; V-015 sería una aplicación concreta.
- «SQL Server y Power BI» (catálogo CPIC): mismo público de analistas.

**Evidencias.**

- [La República (columna de un consultor de impuestos de Grant Thornton): TRIBU-CR: implicaciones en la determinación, control y conciliación del IVA](https://www.larepublica.net/noticia/tribu-cr-implicaciones-en-la-determinacion-control-y-conciliacion-del-iva) — 2026-06-02
- [Semanario Universidad: CCSS cumple primer año con el sistema ERP-SAP entre problemas de inventarios y estados financieros pendientes](https://semanariouniversidad.com/pais/ccss-cumple-primer-ano-con-el-sistema-erp-sap-entre-problemas-de-inventarios-y-estados-financieros-pendientes) — 2026-06-03
- [La República: Trabajadores de Costa Rica son los que más usan inteligencia artificial en América Latina y el Caribe](https://larepublica.net/trabajadores-de-costa-rica-son-los-que-mas-usan-inteligencia-artificial-en-america-latina-y-el-caribe) — 2026-09-22
- [Softland: curso Transact-SQL para consultas y reportes en Softland ERP](https://softland.com/ar/servicios/formacion/capacitaciones/transact-sql-para-consultas-y-reportes-en-softland) — 2026-04-14 (solo fragmento)
- [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) — s. f. (consultado 2026-12-03)

**Siguiente paso.** Comparar con el temario real de «IA para datos»; si el traslape supera la mitad, convertirla en mutación (refinar) de ese curso.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Capa semántica: vistas y descripciones que el modelo puede usar
2. Generación de la consulta con salida estructurada
3. Validación antes de ejecutar: solo lectura, objetos permitidos y análisis de la consulta
4. Límites: usuario de mínimo privilegio, regulador de recursos y tiempo máximo
5. Evaluación con preguntas de respuesta conocida
6. Bitácora, costos y despliegue del servicio en C#

### 11. V-016 · Radar regulatorio para TI: un agente que vigila las fuentes oficiales y cruza cada cambio con su inventario de sistemas — 76 puntos

*IA práctica · etapa: explorada · ángulo IA3 · idea nueva*

**Resumen.** Cada participante construye un agente programado que lee fuentes oficiales costarricenses, decide si un cambio toca sistemas, lo cruza con el inventario de sistemas y datos de su organización y emite una alerta con cita textual, enlace y fecha de entrada en vigencia; una persona confirma antes de actuar.

**Público.** Jefaturas de TI, arquitectos, analistas de cumplimiento y líderes técnicos de empresas reguladas, cooperativas, instituciones y casas de software.

**Problema en Costa Rica.** En 2026 conté ocho cambios de origen regulatorio (vigentes, anunciados o en trámite) con efecto directo en sistemas, entre ellos la cédula jurídica alfanumérica, los anexos 4.4, el registro de SINPE Móvil, la cédula digital, el proyecto de reforma a la Ley 8968, una directriz de PRODHAB y ATENA. Se publican en sitios distintos y es probable que los equipos de TI se enteren tarde, por boletines de firmas o por su proveedor (inferencia, sin medición).

**Por qué ahora.** Los cambios se concentran entre noviembre de 2026 y enero de 2027 (2026-11-01, 2027-01-01 y 2027-01-18) y el aviso de la cédula jurídica llegará con dos meses de antelación como mínimo.

**Pertinencia: 76** = demanda 13 + diferenciación 18 + viabilidad 15 + urgencia 15 + ajuste con el instructor 15.

- Demanda (13): El dolor existe, pero el comprador natural es cumplimiento o la jefatura, no quien programa; demanda por comprobar.
- Diferenciación (18): No hallé nada parecido en formato de curso.
- Viabilidad (15): Depende de leer sitios oficiales que cambian de formato y a veces bloquean la lectura automática: esta semana un PDF oficial no se pudo abrir.
- Urgencia (15): Cambios concentrados entre noviembre de 2026 y enero de 2027.
- Ajuste con el instructor (15): Es más construcción de agentes que T-SQL; se apoya en «APIs de IA N2».

**Huella.** `vigilancia regulatoria` · `la gaceta` · `agente programado` · `inventario de sistemas` · `analisis de impacto` · `fuentes oficiales` · `alertas con cita`

**Choques y diferencias.**

- «APIs de IA N2»: enseña a construir agentes; V-016 es un producto concreto encima.
- «Gobernanza de IA N1»: comparte el inventario de sistemas; coincidencia de huella: 1 de 7.
- Los boletines de firmas legales y contables ya resumen la norma; el agente añade el cruce con los sistemas propios.

**Evidencias.**

- [KPMG Costa Rica: Cambios recientes en comprobantes electrónicos y plazos tributarios](https://kpmg.com/cr/es/insights/2026/05/newsflash-may-8.html) — 2026-05-08
- [Delfino: Registro Nacional: nuevas cédulas jurídicas comenzarán a ser alfanuméricas a finales de 2026](https://delfino.cr/2026/03/registro-nacional-nuevas-cedulas-juridicas-comenzaran-a-ser-alfanumericas-a-finales-de-2026) — 2026-03-24
- [BDO Costa Rica: Reforma a Ley de Datos Personales propone cifrado obligatorio y notificación de brechas en 72 horas](https://bdo.cr/es-cr/publicaciones/2026/reforma-a-la-ley-de-datos-personales-propone-cifrado-obligatorio-y-notificacion-de-brechas-en-72-hor) — 2026-11-04
- [Delfino: Hacienda da un año a contribuyentes para registrar números utilizados para cobrar por Sinpe Móvil](https://delfino.cr/2026/11/hacienda-da-un-ano-a-contribuyentes-para-registrar-numeros-utilizados-para-cobrar-por-sinpe-movil) — 2026-11-20
- [Delfino: TSE insta a entidades públicas y privadas a solicitar verificador gratuito de cédula digital antes de enero](https://delfino.cr/2026/12/tse-insta-a-entidades-publicas-y-privadas-a-solicitar-verificador-gratuito-de-cedula-digital-antes-de-enero) — 2026-12-02
- [BDO Costa Rica: Cambios regulatorios de la PRODHAB en 2026](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026) — 2026-09-07
- [Diario Extra: Nuevo sistema aduanero entrará en funcionamiento el próximo año](https://diarioextra.com/noticia/nuevo-sistema-aduanero-entrara-en-funcionamiento-el-proximo-ano) — 2026-10-01 (según metadatos)

**Siguiente paso.** Probar durante dos semanas la lectura automática de siete fuentes (La Gaceta, Hacienda, Banco Central, SUGEF y CONASSIF, PRODHAB, Registro Nacional y MICITT) y armar el conjunto de evaluación con los cambios de 2026.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Fuentes oficiales y cómo leerlas de forma estable
2. El inventario de sistemas y datos como base de conocimiento
3. Clasificar: ¿este cambio toca sistemas?
4. Análisis de impacto con cita textual y enlace
5. Evaluación con los cambios reales de 2026
6. Programación, alertas y revisión humana

### 12. V-017 · IA dentro de SQL Server 2025: búsqueda semántica y clasificador CABYS en T-SQL — 75 puntos

*IA práctica · etapa: semilla · ángulo IA2 · idea nueva*

**Resumen.** Cada participante construye, sin salir de la base de datos, un buscador semántico y un clasificador que propone el código CABYS de cada artículo: vectores y embeddings desde T-SQL, búsqueda híbrida con coincidencia aproximada y revisión humana de las propuestas, con aciertos medidos.

**Público.** Administradores y desarrolladores de bases de datos que quieren usar IA sin montar otra plataforma; implementadores de ERP con catálogos de miles de artículos.

**Problema en Costa Rica.** El código CABYS de cada línea decide la tarifa del IVA y la casilla del formulario 150; clasificar miles de artículos a mano es lento y los errores generan diferencias ante Hacienda. No encontré una medición pública de cuántos catálogos están mal clasificados (por verificar).

**Por qué ahora.** SQL Server 2025 trae tipo vector, funciones de distancia y generación de embeddings desde T-SQL; el índice vectorial seguía como vista previa en la documentación consultada. Un anuncio de la bolsa de empleo del CPIC (2026-07-14) ya pide experiencia en la versión 2025.

**Pertinencia: 75** = demanda 12 + diferenciación 17 + viabilidad 14 + urgencia 13 + ajuste con el instructor 19.

- Demanda (12): Adopción local de SQL Server 2025 desconocida; un solo anuncio lo menciona.
- Diferenciación (17): Nadie lo ofrece localmente.
- Viabilidad (14): El índice vectorial figura como vista previa y hace falta un servicio de embeddings.
- Urgencia (13): Novedad técnica sin fecha externa.
- Ajuste con el instructor (19): T-SQL sobre funciones nuevas del motor.

**Huella.** `sql server 2025` · `busqueda vectorial` · `embeddings` · `cabys` · `clasificacion de productos` · `busqueda semantica` · `t-sql`

**Choques y diferencias.**

- «APIs de IA N1»: embeddings y RAG desde código de aplicación; coincidencia de huella: 1 de 7. Aquí todo ocurre en el motor.
- «SQL Server y Power BI» (catálogo CPIC): mismo producto, otro uso.
- V-007 consume el mapeo CABYS, tarifa y casilla; V-017 ayuda a construirlo.

**Evidencias.**

- [Microsoft Learn: What's new in SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) — s. f. (consultado 2026-12-03)
- [Azure SQL Devs' Corner: SQL Server 2025 Vector and AI features released in RTM](https://devblogs.microsoft.com/azure-sql/sql-server-2025-embraces-vectors-setting-the-foundation-for-empowering-your-data-with-ai) — 2025-11-18 (solo fragmento)
- [Siempre al Día (blog de un proveedor de software contable): Conciliar la facturación electrónica 4.4 con IVA en TRIBU-CR](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr) — 2026-05-11
- [CPIC Servicios, bolsa de empleo: Administrador de Base de Datos](https://cpic.or.cr/empleos/administrador-de-base-de-datos-2) — 2026-07-14 (solo fragmento)

**Siguiente paso.** Verificar el estado del índice vectorial; probar el laboratorio con la edición de desarrollo y un servicio de embeddings local; confirmar con un contador qué tan frecuente es el error de CABYS.

**Bosquejo de seis sesiones (aún sin ficha).**

1. Vectores dentro del motor: tipo vector y funciones de distancia
2. Generar embeddings desde T-SQL con un modelo externo registrado
3. Búsqueda semántica sobre el catálogo CABYS
4. Búsqueda híbrida: texto, coincidencia aproximada y vectores
5. Clasificador CABYS con revisión humana y medición de aciertos
6. Rendimiento, costos y límites de lo que está en vista previa

### Fichas completas

Las cuatro fichas siguen las reglas de diseño del CPIC: 20 horas (seis sesiones sincrónicas de 3 horas más 2 horas asincrónicas); en cada sesión, como máximo tres conceptos y una herramienta nueva, un producto concreto y 10 minutos de panorama que no se evalúan; nota mínima de 80; público de profesionales en ejercicio; caso de estudio costarricense, realista y ficticio.

**Elementos comunes (propuesta por validar con Educación Continua):**

- **Sesión de 3 horas:** 10 minutos de panorama sin evaluación, 50 minutos de conceptos con demostración, 100 minutos de taller sobre el caso y 20 minutos de revisión del producto.
- **Horas asincrónicas (2 h):** una hora antes de la sesión 1 para preparar el entorno y leer el caso, y una hora entre las sesiones 3 y 4 para una autoevaluación con retroalimentación escrita.
- **Trabajo fuera de clase:** seis avances del proyecto, uno por sesión, de entre 1 hora y 1 hora y cuarto (6 a 7,5 horas). Con las 2 horas asincrónicas suman de 8 a 9,5 horas. Supuesto: la regla de 8 a 9,5 horas incluye las horas asincrónicas (por verificar).
- **Evaluación:** los seis productos de sesión valen 10 % cada uno (60 %), el entregable integrador 30 % y la actividad asincrónica 10 %. Se aprueba con 80.

#### Ficha V-006 · Cédula jurídica alfanumérica: cambiar un identificador sin romper producción (SQL Server y C#)

- **Objetivo:** Al terminar, cada participante puede inventariar dónde vive un identificador en un sistema real, cambiar su tipo y sus validaciones por fases sin detener la operación, y demostrar con pruebas que el sistema acepta cédulas jurídicas numéricas y alfanuméricas.
- **Caso de estudio:** «Almacenes Poás del Norte S.A.» (organización ficticia): distribuidora con ERP propio en SQL Server 2019 y portal de clientes en C#. Guarda la cédula jurídica como BIGINT en 43 tablas y la usa como llave en tres integraciones: facturación electrónica, archivo de pagos para un banco ficticio y reporte mensual en CSV para la gerencia.
- **Entregable final:** Repositorio con cinco piezas: inventario de impacto priorizado, guiones T-SQL de migración por fases con reversa, biblioteca de validación con pruebas, pruebas de contrato de las tres integraciones y plan de salida a producción con ensayo cronometrado.

| Sesión | Tema | Conceptos (máximo 3) | Herramienta nueva | Producto de la sesión | Panorama (10 min, sin evaluación) |
|---|---|---|---|---|---|
| 1 | Dónde vive un identificador | supuestos numéricos escondidos (tipos, máscaras, ordenamientos); superficie de impacto: datos, código, integraciones y reportes; criterio de terminado del cambio | vistas de catálogo de SQL Server para rastrear columnas y dependencias | Inventario de impacto priorizado del sistema del caso. | Qué anunció el Registro Nacional y qué falta por saber (fecha y posiciones que admiten letra). |
| 2 | Cambiar el tipo sin detener el sistema | patrón expandir y contraer; cadena de llaves foráneas e índices; carga por lotes y control del registro de transacciones | columna paralela sincronizada con disparador y relleno por lotes | Guion de migración por fases de la tabla maestra y dos dependientes, con reversa probada. | Cómo ajustó Hacienda los anexos 4.4 para admitir identificación alfanumérica. |
| 3 | Validación y forma canónica | formato oficial y normalización (mayúsculas, guiones, espacios); restricciones CHECK y unicidad; intercalación y comparación de cadenas | expresiones regulares en C# y patrones en la base de datos | Biblioteca de validación con casos de borde y restricciones equivalentes en la base. | Lo que dicen los proveedores de facturación sobre el formato (dato por verificar en la fuente oficial). |
| 4 | El identificador en C# | tipo de valor propio en lugar de long o string; ordenamiento, búsqueda y comparación; contratos de API y versionado | conversores de tipo para el acceso a datos y para JSON | Módulo de clientes refactorizado con el tipo CedulaJuridica y sus pruebas. | Qué versiones de .NET tienen soporte hoy y cuáles lo perdieron en noviembre de 2026. |
| 5 | Integraciones que asumen números | campo de identificación en el XML 4.4; archivos planos de ancho fijo y hojas de cálculo; pruebas de contrato | validación de XML contra XSD | Pruebas de contrato para el XML, el archivo plano del banco ficticio y el CSV de gerencia. | Cambios de SINPE para entidades afiliadas en 2026 y 2027, según un proveedor del sector. |
| 6 | Salir a producción y demostrarlo | despliegue por fases con bandera de funcionalidad; monitoreo de rechazos después del cambio; reversa y comunicación a usuarios y contrapartes | ensayo de corte sobre una copia restaurada de la base | Plan de salida con ensayo cronometrado y presentación final del expediente. | Otro cambio de identificación en puerta: la cédula digital será de aceptación obligatoria desde el 2027-01-01. |

#### Ficha V-007 · Conciliación fiscal con T-SQL: del XML 4.4 al formulario 150 sin hojas de cálculo

- **Objetivo:** Al terminar, cada participante tiene una base de datos que carga los comprobantes del mes, los cruza contra el ERP y los cobros por SINPE, explica cada diferencia por su causa y produce un borrador de casillas del formulario 150 con rastro hasta el comprobante.
- **Caso de estudio:** «Ferretería El Roble Alto S.A.» (organización ficticia): tres sucursales, cerca de 9.000 comprobantes al mes entre emitidos y recibidos, dos números de SINPE Móvil para cobrar y compras frecuentes de servicios al exterior. Hoy concilia el IVA en un libro de hojas de cálculo que solo una persona entiende.
- **Entregable final:** Base de datos «Conciliacion» con carga repetible de XML, reglas de cruce, vistas de diferencias clasificadas por causa, borrador de casillas por tarifa y procedimiento de cierre mensual con bitácora y expediente de evidencias.

| Sesión | Tema | Conceptos (máximo 3) | Herramienta nueva | Producto de la sesión | Panorama (10 min, sin evaluación) |
|---|---|---|---|---|---|
| 1 | Del XML a tablas | anatomía del comprobante 4.4 (encabezado, líneas, impuestos, referencias); tipos de documento y mensajes de receptor; carga idempotente: recargar sin duplicar | tipo de dato xml y XQuery en T-SQL (nodes y value) | Procedimiento que carga una carpeta de XML en tablas sin duplicar comprobantes. | De ATV a TRIBU-CR: qué cambió en la declaración del IVA desde octubre de 2025. |
| 2 | Estados y plazos | aceptación, aceptación parcial y rechazo; plazo de aceptación y periodo fiscal; cadena factura, nota de crédito y periodo al que se atribuye | funciones de ventana | Vista de estado por comprobante con tres alertas: sin aceptar, nota huérfana y corrección de otro periodo. | Los cinco errores que, según un proveedor de software contable, disparan requerimientos. |
| 3 | Cruce contra el ERP | llave de cruce y tolerancias; diferencias de existencia, de monto y de fecha; clasificación de cada diferencia por causa | FULL OUTER JOIN y EXCEPT como técnicas de conciliación | Reporte de diferencias entre comprobantes y auxiliares del ERP, clasificado por causa. | Lo que Hacienda reconoció en octubre de 2026 sobre la transición a TRIBU-CR. |
| 4 | Tarifas, CABYS y casillas | mapeo CABYS, tarifa y casilla del formulario; crédito fiscal y compras sin derecho a crédito; proporcionalidad | tablas de mapeo con historial (tablas temporales con versión del sistema) | Borrador de casillas por tarifa con rastro hasta cada línea de comprobante. | El prellenado de la proporcionalidad, anunciado para diciembre de 2026. |
| 5 | Cobros SINPE y servicios del exterior | cobros sin comprobante y comprobantes sin cobro; coincidencia aproximada por monto, fecha y referencia; factura electrónica de compra pendiente | carga de estados de cuenta en CSV con tabla de preparación | Conciliación de cobros SINPE contra comprobantes y lista de facturas electrónicas de compra faltantes. | Registro de números de SINPE Móvil ante Tributación: decreto y resolución que rigen desde el 2027-01-18. |
| 6 | Cierre mensual repetible | orquestación y bitácora de cada corrida; expediente de evidencias por periodo; pruebas con datos sintéticos | trabajos del Agente de SQL Server | Cierre de un mes completo, de la carga al borrador, con bitácora y expediente. | Lo que viene: códigos de referencia nuevos y cédula jurídica alfanumérica en los comprobantes. |

#### Ficha V-008 · SQL Server 2016 sin soporte: subir de versión sin regresiones y con evidencia

- **Objetivo:** Al terminar, cada participante puede planificar y ensayar la subida de versión de una base en producción, demostrar con mediciones que el rendimiento no empeoró y entregar un plan de corte con reversa.
- **Caso de estudio:** «Municipalidad de Valle Sereno» (organización ficticia): sistema de cobro de tributos sobre SQL Server 2016 en Windows Server 2016, base de 180 GB, 60 reportes en SSRS, una sola persona a cargo de las bases de datos y una ventana de mantenimiento de cuatro horas al mes.
- **Entregable final:** Expediente de migración: inventario y matriz de decisión, línea base de rendimiento, resultados del ensayo con regresiones corregidas, lista de hallazgos del entorno, reportes migrados y plan de corte ensayado con informe de antes y después.

| Sesión | Tema | Conceptos (máximo 3) | Herramienta nueva | Producto de la sesión | Panorama (10 min, sin evaluación) |
|---|---|---|---|---|---|
| 1 | Qué vence y a dónde ir | ciclo de vida y actualizaciones de seguridad extendidas; inventario de instancias, bases y dependencias; versión y edición de destino | consultas de inventario con vistas de administración dinámica | Inventario del entorno del caso y matriz de decisión de destino. | Calendario de fin de soporte de 2026 a 2029 para SQL Server y Windows Server. |
| 2 | Línea base con Query Store | qué captura Query Store y cómo configurarlo; carga representativa y periodo de captura; métricas de comparación: duración, lecturas y CPU | Query Store | Línea base con las 20 consultas más costosas del sistema del caso. | Qué cambió en la edición Standard de SQL Server 2025. |
| 3 | Nivel de compatibilidad y planes | nivel de compatibilidad y estimador de cardinalidad; cómo se detecta una regresión de plan; corregir sin tocar el código de la aplicación | forzado de planes y sugerencias de Query Store | Ensayo de subida de nivel de compatibilidad con las regresiones detectadas y corregidas. | Hallazgos recientes de la Contraloría sobre componentes en fin de vida. |
| 4 | Lo que se rompe alrededor | funciones obsoletas o retiradas; trabajos programados, servidores vinculados e inicios de sesión; cifrado de conexiones y controladores de cliente | Eventos Extendidos | Lista de hallazgos del entorno con responsable y corrección propuesta. | Qué versiones piden hoy los anuncios de empleo locales. |
| 5 | Reportes después de SSRS 2022 | inventario de reportes y uso real; qué se migra tal cual y qué se rediseña; seguridad y suscripciones | servidor de informes de Power BI | Cinco reportes del caso migrados y verificados contra el original. | La consolidación de los servicios de reportes locales anunciada por el fabricante. |
| 6 | Corte, reversa y evidencia | estrategia de corte lado a lado y ventana; plan de reversa y punto de no retorno; evidencia de antes y después para auditoría | trasvase de registros (log shipping) | Plan de corte ensayado y cronometrado, con informe de antes y después. | Contratos por demanda de mantenimiento y migración publicados en SICOP en 2026. |

#### Ficha V-014 · Del PDF al asiento: canal de extracción de documentos con IA, validación y revisión humana en C#

- **Objetivo:** Al terminar, cada participante tiene funcionando un servicio en C# que extrae campos de documentos reales de oficina, sabe cuánto acierta y cuánto cuesta, y deja en manos de una persona los casos dudosos.
- **Caso de estudio:** «Servicios Compartidos Río Tárcoles S.A.» (organización ficticia): centro de servicios que procesa cerca de 600 facturas de proveedores del exterior en PDF al mes y concilia cobros por transferencia a partir de capturas de pantalla.
- **Entregable final:** Servicio en segundo plano con extractor, validador, cola de revisión humana y tablas con historial en SQL Server, más un informe de exactitud y costo por documento sobre un conjunto etiquetado.

| Sesión | Tema | Conceptos (máximo 3) | Herramienta nueva | Producto de la sesión | Panorama (10 min, sin evaluación) |
|---|---|---|---|---|---|
| 1 | El documento como dato | esquema de salida como contrato; instrucciones y ejemplos para extraer; conjunto etiquetado de referencia | API de un modelo de lenguaje con salida estructurada desde C# | Primer extractor de facturas y 20 documentos etiquetados a mano. | En qué usan IA las manufactureras costarricenses, según la encuesta de su cámara. |
| 2 | Validar antes de creer | reglas de formato, de aritmética y de coherencia; confianza por campo; errores silenciosos frente a errores visibles | biblioteca de validación con reglas declarativas | Validador con reporte por campo y motivo de rechazo. | La factura electrónica de compra: el error que más se olvida. |
| 3 | Medir exactitud y costo | exactitud por campo y por documento; umbral de aceptación automática; costo por documento | arnés de evaluación automatizado | Tabla de exactitud y costo sobre el conjunto etiquetado, con umbrales definidos. | Cómo leer una tarifa por volumen de texto procesado. |
| 4 | Revisión humana y trazabilidad | cuándo decide una persona; registro de correcciones como datos de mejora; rastro completo de cada documento | tablas con historial en SQL Server | Cola de revisión con historial de cambios por documento. | Qué datos personales viajan en una factura y qué exige la Ley 8968. |
| 5 | Documentos difíciles y datos sensibles | capturas de pantalla y fotografías; duplicados y documentos alterados; qué no se envía a un servicio externo | reconocimiento óptico de caracteres con una biblioteca abierta | Extractor de comprobantes de transferencia con detección de duplicados y cruce contra el estado de cuenta. | El fraude con comprobantes falsos de SINPE que, según un titular de julio de 2026, desarticuló el OIJ (por verificar). |
| 6 | Ponerlo a trabajar | proceso por lotes y reintentos; monitoreo de exactitud en el tiempo; plan de operación y responsables | servicio en segundo plano de .NET | Canal completo en funcionamiento, informe final y demostración. | Centros de servicios: del trabajo transaccional al analítico. |

## e) Ángulos descartados y por qué

Diez ángulos no pasan. Se anota qué los reabriría, porque la exploración se repite cada semana.

| Código | Ángulo | Por qué se descarta | Qué lo reabriría |
|---|---|---|---|
| S5 | Entender código heredado y generar pruebas con IA antes de migrar | Choque casi total con dos cursos del catálogo; se usa como técnica dentro de V-010, no como curso. | Que esos dos cursos salgan del catálogo. |
| D6 | Rendimiento en cierres de mes | Sin evidencia local; lo útil (Query Store, planes) queda dentro de V-008. | Evidencia local (informes o anuncios) de problemas de rendimiento en cierres. |
| P2 | Fraude y estafa informática | Tendencia a la baja, terreno de proveedores especializados y bajo ajuste con T-SQL y C#. | Una norma que traslade responsabilidad técnica a comercios o entidades, o un repunte de denuncias. |
| P3 | CONASSIF 5-24: auditoría externa de TI y pruebas periódicas | Cubierto; se usa como argumento de V-009 y V-011. | Nada: ya vive en V-001 y en «Gobernanza de IA N2». |
| C2 | Vulnerabilidades críticas sin atender y componentes en fin de vida | Es gestión de infraestructura y seguridad; bajo ajuste con el instructor. | Un coinstructor de infraestructura y seguridad. |
| IA5 | Vigía de carteles de SICOP para proveedores de TI | El mercado ya ofrece el producto; solo valdría si se enfoca en evaluar carteles, no en vigilarlos. | Enfocarlo en evaluar carteles, no en vigilarlos (mutación de V-004). |
| IA6 | Consultar documentación interna con IA | Repetiría un curso existente; V-017 ofrece la variante dentro de SQL Server. | Nada mientras exista «APIs de IA N1». |
| IA7 | Conceptos y alfabetización en IA | Excluido por regla y ya cubierto. | Nada: lo excluye el encargo. |
| N1 | Costos de nube | Sin evidencia pública del dolor; no justifica una idea aparte de V-001. | Un informe público de sobrecostos de nube en instituciones. |
| X1 | Accesibilidad web (Ley 7600 y WCAG) | Marco estable sin urgencia nueva y bajo ajuste: es HTML, CSS y ARIA, no T-SQL ni C#. | Una directriz nueva con plazo o sanción, o un coinstructor de diseño web. |

### Qué pasó con cada pista y cada ejemplo del encargo

| Pista o ejemplo | Resultado | Dónde quedó |
|---|---|---|
| Comprobantes electrónicos de Hacienda y cambios de versión | Confirmada | Versión 4.4 obligatoria desde el 2025-09-01 y anexos nuevos desde el 2026-11-01. Convertida en V-007; el emisor propio queda pendiente (H2). |
| Ley 8968 y PRODHAB | Confirmada | Proyecto de reforma 25.826 (2026-10-16) y directrices de PRODHAB de 2026. Convertida en V-009. |
| Firma digital | Parcial | Hay firma móvil con GAUDI y sello electrónico, pero no encontré esta semana un dolor técnico recurrente y documentado. Queda dentro de P1 (pendiente). |
| SINPE | Confirmada | El registro de números de SINPE Móvil ante Tributación entra en V-007 y V-014. Los cambios internos para entidades afiliadas quedan pendientes (P1) por tener una sola fuente. |
| SICOP | Parcial | Los datos abiertos existen. El vigía de carteles se descarta porque el mercado ya lo ofrece (IA5); los contratos por demanda quedan pendientes (N3). |
| Accesibilidad (Ley 7600) | Descartada | Marco estable desde 2019, sin disparador nuevo en 2026 y con bajo ajuste al instructor (X1). |
| Ciberseguridad tras los ataques de 2022 | Confirmada | Con datos de 2026: incidentes al alza y un informe de la Contraloría. Convertida en V-011 y V-009; C1 queda pendiente. |
| Sistemas heredados en banca y gobierno | Confirmada | Fin de soporte y anuncios de empleo. Convertida en V-008, V-010 y V-013. |
| Costos de nube | Sin evidencia | No hallé informes públicos de sobrecostos. Se descarta como idea nueva (N1); el tema ya vive en V-001. |
| Reportes en Excel | Confirmada como síntoma | Aparece en la CCSS y en la conciliación del IVA. Lo atacan V-007 y V-015. |
| Integraciones con ERP | Parcial | Aparece como dato maestro y como conciliación (V-006, V-007, V-013), no como un curso de integración. |
| Ejemplo de partida: de .NET Framework 4.8 a .NET moderno | Convertido | V-010, como mutación de V-002. |
| Ejemplo de partida: optimización de bases (shrink, archivado, purga, particionamiento, vistas indexadas) | Convertido | V-012, que queda como semilla por falta de evidencia local. |
| Ejemplo de partida: Query Store, compresión, columnstore, tablas temporales, versiones sin soporte | Repartido | Query Store y versiones sin soporte en V-008; compresión y columnstore en V-012; tablas temporales como herramienta en V-007 y V-014. |
| Ejemplos de IA: leer facturas, texto a SQL con controles, mesa de ayuda | Convertidos en parte | Facturas en V-014 y texto a SQL en V-015. La mesa de ayuda queda pendiente (IA4). |
| Ejemplos de IA: consultar documentación interna, entender código heredado, generar pruebas para una migración | Descartados | El catálogo ya los cubre (IA6 y S5). |

## f) Revisión adversarial

Esta sección la escribí intentando tumbar el informe.

### Lo que podría estar equivocado

1. **El mapa hereda el sesgo de sus fuentes.** Prensa y auditorías públicas sobrerrepresentan al sector público y a lo que sale mal. De la banca privada, las zonas francas y las pymes casi no hay problemas técnicos publicados; lo que sé de ellas viene de cámaras y de proveedores.
2. **Más de un tercio de las fuentes (28 de 79) no se leyeron completas.** Ninguna idea «explorada» depende solo de ellas, pero varias fechas sí salen de un fragmento: el fin de soporte de SQL Server 2016, el límite de las actualizaciones de seguridad extendidas, el fin de soporte de Windows Server 2016, el peso de los dispositivos médicos en las exportaciones y la vigencia de la regulación de calidad de la FDA.
3. **Proveedores y firmas tienen interés en que el problema parezca grande.** Buena parte de las advertencias sobre la cédula jurídica, la conciliación con TRIBU-CR y los cambios de SINPE viene de quienes venden la solución o la asesoría.
4. **Hay inferencias mías presentadas como problema.** Que «muchos sistemas guardan la cédula como número» lo dicen abogados y proveedores, no una medición. Que los equipos de TI «se enteran tarde» de los cambios normativos (V-016) y que consultas escritas por un asistente ya llegan a producción (V-015) son suposiciones razonables, no hechos documentados.
5. **El puntaje es de un solo evaluador.** La escalera de un punto entre ideas consecutivas es un artefacto; solo las franjas dicen algo.
6. **Fechas dudosas.** Dos notas de Diario Extra muestran en pantalla una fecha distinta a la de sus metadatos. Una nota de El Observador fechada el 2026-08-21 da cifras de SINPE Móvil «entre enero y agosto», así que su fecha o su periodo no calzan. Una nota del TEC sobre un observatorio de accesibilidad apareció con metadatos de 2026, pero su contenido es anterior, y no la usé. El informe de la Contraloría se leyó en una copia alojada por un medio, no en el sitio de la institución.
7. **El catálogo podría cubrir más de lo que creo.** De «SQL Server y Power BI», «IA para datos» y «Desarrollo de Software con IA: De la Especificación al Código» no conozco el temario; V-008, V-015 y V-017 podrían chocar más de lo estimado.
8. **Las fichas son densas.** Tres conceptos, una herramienta y un producto en tres horas, sobre un caso completo, solo se sabe si caben con un piloto.

### Dónde puede estar sobreestimada la demanda

- **V-006.** Muchos equipos lo resolverán en una tarde, sin curso; las 20 horas solo se justifican en sistemas grandes. Además el gancho dura poco: si el cambio entra entre febrero y abril de 2027, un curso que empiece después llega tarde para prevenir. Alternativa: una charla o taller corto cuanto antes y el curso completo planteado como «cambio de identificadores y tipos de datos en producción».
- **V-007.** El dueño del problema es contabilidad, que puede preferir comprar software; el público que sabe SQL y entiende el IVA es estrecho; y si el prellenado de Hacienda funciona bien, parte de la necesidad baja.
- **V-008.** Quien sigue en SQL Server 2016 suele ser quien no tiene presupuesto, tampoco para capacitación. La adopción local de SQL Server 2025 es desconocida.
- **V-009.** Si el proyecto 25.826 no avanza, la urgencia cae a la obligación genérica que existe desde 2011.
- **V-010.** La evidencia de empleo son dos anuncios, que podrían corresponder al mismo concurso, y ninguno nombra WebForms. .NET Framework 4.8 sigue con soporte, y muchas instituciones contratarán la migración en lugar de capacitar a su gente. El 18 en demanda descansa más en que el tema ya es idea del vivero y ejemplo del encargo que en evidencia nueva.
- **V-011.** El público con más necesidad (municipalidades y equipos de una persona) quizá no llega a los cursos del CPIC.
- **V-012.** Demanda inferida, sin evidencia local.
- **V-013.** Las migraciones son esporádicas; puede funcionar mejor in house que en oferta abierta.
- **V-014.** Los proveedores de ERP y de facturación ya integran extracción de documentos, y la exactitud real sobre documentos locales puede decepcionar.
- **V-015.** Puede resultar un capítulo de «IA para datos» más que un curso.
- **V-016.** Quien compra no es quien programa, y el mantenimiento del agente es frágil.
- **V-017.** Depende de una versión cuya adopción local desconozco y de una función en vista previa.
- **Canibalización.** V-008, V-011 y V-012 comparten público (administradores de bases de datos); V-007, V-013 y V-014 comparten técnicas de conciliación. Conviene ofrecerlas como rutas y no a la vez: una ruta de datos en producción (V-012, V-011, V-008) y una ruta fiscal (V-007, V-014, V-017).
- **Capacidad.** Doce ideas son muchas para un solo instructor: dos o tres por semestre es un ritmo creíble.

### Lo que queda por verificar

1. Fecha de entrada en vigencia de la cédula jurídica alfanumérica y qué posiciones admiten letra (el PDF del Registro Nacional no se pudo abrir; la fuente más reciente leída es del 2026-10-30).
2. Si Hacienda admite letras también en la clave del comprobante: lo afirma un proveedor de facturación (2026-10-05) y falta comprobarlo en el anexo oficial.
3. Día exacto del fin de soporte de Windows Server 2016: 12 o 13 de enero de 2027, según la fuente.
4. Trámite y texto final del proyecto de ley 25.826 (publicado el 2026-10-16): todavía no es ley.
5. Artículos concretos del acuerdo CONASSIF 5-24 que exigen auditoría externa y pruebas periódicas.
6. Existencia de una API o SDK público para integrar la verificación de la cédula digital (IDC) en sistemas propios.
7. Cambios de SINPE para entidades afiliadas (Débito en Tiempo Real, Padrón Único de Cuentas, IBAN de origen desde enero de 2027): una sola fuente, de un proveedor; falta la norma del Banco Central.
8. PIN de 14 caracteres para llaves criptográficas nuevas desde julio de 2026: solo aparece como titular en el sitio de un proveedor.
9. Especificaciones técnicas de ATENA y el requerimiento de información previsto para el 2027-01-11 (solo fragmento de buscador).
10. Plazo del registro de números de SINPE Móvil para contribuyentes ya inscritos: doce meses desde la publicación (2026-11-20) según la resolución, con una posible discrepancia frente al decreto.
11. Tope de ₡100.000 diarios para SINPE Móvil por canales no autenticados desde el 2026-06-01 (fragmento de una réplica de la nota).
12. Magnitud real del error de clasificación CABYS en catálogos de comercios.
13. Demanda local de software para plantas reguladas de dispositivos médicos (no hay anuncios fechados) y estado vigente de la guía de la FDA sobre aseguramiento de software.
14. Adopción de SQL Server 2025 en Costa Rica y estado del índice vectorial, que la documentación marcaba como vista previa.
15. Cuál es hoy la herramienta oficial del fabricante para evaluar la compatibilidad antes de subir de versión SQL Server.
16. Fechas de dos notas de Diario Extra (metadatos distintos de lo que muestra la página), de la nota del TEC sobre accesibilidad y de la nota de El Observador sobre SINPE Móvil (fechada el 2026-08-21, con cifras «entre enero y agosto»).
17. Enlace oficial del informe DFOE-GOB-IAD-00003-2026 en el sitio de la Contraloría.
18. Temarios reales de «SQL Server y Power BI», «IA para datos» y «Desarrollo de Software con IA: De la Especificación al Código».
19. Cómo se accede hoy al ambiente de pruebas de comprobantes electrónicos bajo TRIBU-CR.
20. Si los colegios de contadores ya ofrecen capacitación técnica sobre conciliación con TRIBU-CR.
21. Evidencia local de demanda para V-012 (archivado y purga), V-015 (texto a SQL) e IA4 (mesa de ayuda).
22. Si los dos anuncios de empleo de .NET citados corresponden al mismo concurso.
23. Si el curso de T-SQL para consultas y reportes que ofrece el fabricante de un ERP (página de su sitio para Argentina) se dicta también en Costa Rica.
24. Sectores salud y educación: sin investigar.
25. Si la regla de 8 a 9,5 horas de trabajo fuera de clase incluye las 2 horas asincrónicas.
26. Todo dato tomado de una fuente marcada «solo fragmento» en la tabla de fuentes.

## g) Ángulos sugeridos para las próximas semanas

**Para profundizar primero**

1. **Autenticación moderna para aplicaciones heredadas (C1).** Buscar otros dos informes de la Contraloría o de auditorías internas con el mismo hallazgo y revisar qué exige el acuerdo CONASSIF 5-24 sobre autenticación. Si se confirma, es idea para la próxima entrega.
2. **Emisor y receptor 4.4 propios (H2).** Estimar cuántas casas de software y equipos internos mantienen emisor propio y cómo se prueba hoy contra Hacienda.
3. **SINPE por dentro (P1).** Leer la norma primaria del Banco Central sobre Débito en Tiempo Real, Padrón Único de Cuentas e IBAN de origen; decidir si es una mutación de V-003.
4. **Contratos por demanda de mantenimiento y migración (N3).** Leer dos o tres pliegos completos en SICOP y usar los datos abiertos para contar contrataciones de migración y de licencias de base de datos por año.
5. **Software para plantas reguladas (Z1).** Buscar anuncios de empleo fechados y requisitos de proveedores; identificar un posible coinstructor.

**Seguimientos con fecha**

6. **Cédula jurídica alfanumérica:** revisar cada semana el sitio del Registro Nacional y La Gaceta hasta que se publique la fecha.
7. **Proyecto 25.826:** seguir su trámite legislativo; si se dictamina, V-009 sube de urgencia.
8. **Cédula digital (IDC):** después del 2027-01-01, buscar qué problemas reales de integración aparecen.
9. **ATENA:** buscar las especificaciones técnicas de la primera salida a producción (primer trimestre de 2027).
10. **SICVECA (D5):** revisar el calendario de cambios de estructuras XML de la SUGEF para 2027.

**Barridos nuevos**

11. **Salud:** interoperabilidad clínica, expediente digital y datos sensibles en clínicas privadas.
12. **Educación:** sistemas académicos de universidades y colegios.
13. **Mesa de ayuda con IA (IA4):** buscar evidencia local de volumen de solicitudes en equipos pequeños, sobre todo municipales.
14. **Datos biométricos:** un boletín de 2026 menciona una resolución de PRODHAB que los trata como especialmente sensibles ([BDO Costa Rica, 2026-09-07](https://bdo.cr/es-cr/publicaciones/2026/cambios-regulatorios-de-la-prodhab-en-2026)); afecta la verificación de identidad en banca, seguros y comercio.
15. **Recibo electrónico de pago y ventas a crédito:** dos fuentes de proveedores lo presentan como un comprobante que alimenta el formulario 150 según el periodo de cobro ([Siempre al Día, 2026-05-11](https://siemprealdia.co/costa-rica/impuestos/conciliar-la-facturacion-electronica-4-4-con-iva-en-tribu-cr); [HDC Billing, 2026-08-22](https://billingcr.com/recursos/tribu-cr-declaracion-iva-formulario-150)); podría ampliar V-007.

**Rutinas que conviene repetir cada mes**

16. Barrido de anuncios de empleo para registrar qué versiones y tecnologías se piden, como serie de tiempo.
17. Revisión de temarios del catálogo que hoy solo conozco por una línea.
18. Búsqueda de evidencia local para las tres semillas (V-012, V-015 y V-017) antes de invertir en ellas.

## Anexo: comprobación de huellas

Para cada idea, la mayor coincidencia encontrada con las ideas del vivero, con el catálogo y con las otras ideas de esta semana. El primer número usa igualdad exacta de palabras clave; el segundo, la vara laxa (una palabra clave contenida en otra). El denominador es el tamaño de la huella de la idea nueva.

| Idea | Vivero (la más cercana) | Catálogo (el más cercano) | Otras ideas de esta semana | ¿Mutación declarada? |
|---|---|---|---|---|
| V-006 | sin coincidencias | «Aceleración del desarrollo con IA para equipos»: 0/7 exacta, 1/7 laxa (14 %) | sin coincidencias | no |
| V-007 | V-002: 1/7 exacta, 1/7 laxa (14 %) | «Aceleración del desarrollo con IA para equipos»: 0/7 exacta, 1/7 laxa (14 %) | V-017: 1/7 exacta, 1/7 laxa (14 %) | no |
| V-008 | V-002: 3/7 exacta, 3/7 laxa (43 %) | «SQL Server y Power BI»: 0/7 exacta, 1/7 laxa (14 %) | V-010: 1/7 exacta, 1/7 laxa (14 %) | sí: V-002, dividir |
| V-009 | sin coincidencias | «Gobernanza de IA N1»: 1/8 exacta, 1/8 laxa (12 %) | sin coincidencias | no |
| V-010 | V-002: 3/8 exacta, 3/8 laxa (38 %) | «Arquitectura de Software 2»: 0/8 exacta, 1/8 laxa (12 %) | V-008: 1/8 exacta, 1/8 laxa (12 %) | sí: V-002, dividir |
| V-011 | sin coincidencias | sin coincidencias | sin coincidencias | no |
| V-012 | sin coincidencias | sin coincidencias | sin coincidencias | no |
| V-013 | V-002: 0/7 exacta, 1/7 laxa (14 %) | «Gobernanza de IA N2»: 0/7 exacta, 1/7 laxa (14 %) | V-008: 0/7 exacta, 1/7 laxa (14 %) | no |
| V-014 | sin coincidencias | «APIs de IA N1»: 1/7 exacta, 1/7 laxa (14 %) | sin coincidencias | no |
| V-015 | sin coincidencias | «IA para datos»: 0/7 exacta, 1/7 laxa (14 %) | sin coincidencias | no |
| V-016 | sin coincidencias | «Gobernanza de IA N1»: 1/7 exacta, 1/7 laxa (14 %) | sin coincidencias | no |
| V-017 | V-002: 1/7 exacta, 2/7 laxa (29 %) | «IA para datos»: 0/7 exacta, 2/7 laxa (29 %) | V-007: 1/7 exacta, 1/7 laxa (14 %) | no |
