using proyecto_Colombian_Coffee.Src.Modules.Catalogo.Application.Services;
using proyecto_Colombian_Coffee.Src.Shared.Context;
using MySqlConnector;


namespace proyecto_Colombian_Coffee.Src.Modules.Catalogo.UI
{
    public class Menu
    {



        public Menu(AppDbContext context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        private static string connectionString = "server=localhost;port=3306;database=pruebaproyecto;user=root;password=camilo;";
        private AppDbContext context;

        public void Mostrar()
        {
            License.LicenseKey = "IRONSUITE.CORZOSANCHEZEDWINCAMILO971.GMAIL.COM.15625-BFF24DA3D8-A33DGVDKLL3AXZ3H-SPUJ7B4NIOV3-HHMACBDCXASQ-VPQH7ALZWY6V-BYXUAVBYLVLV-QCBFHUD3HFIO-55NUUT-TF5T6FMXQIGQEA-DEPLOYMENT.TRIAL-X4WR6G.TRIAL.EXPIRES.11.SEP.2025";

            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== Generar Catálogo PDF ===");
                Console.WriteLine("1. Usar resultados filtrados");
                Console.WriteLine("2. Seleccionar variedades manualmente");
                Console.WriteLine("3. Vista previa PDF");
                Console.WriteLine("4. Exportar PDF");
                Console.WriteLine("5. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("Opción 1: Usar resultados filtrados");

                        Console.Write("Ingrese parte del nombre de la variedad (o deje vacío para todas): ");
                        string? nombreVariedadFiltro = Console.ReadLine();

                        Console.Write("Ingrese grupo genético (o deje vacío para todos): ");
                        string? grupoGeneticoFiltro = Console.ReadLine();

                        var variedadesFiltradas = ObtenerVariedadesFiltradas(nombreVariedadFiltro, grupoGeneticoFiltro);

                        if (variedadesFiltradas.Count == 0)
                        {
                            Console.WriteLine("No se encontraron variedades con esos filtros.");
                            break;
                        }

                        Console.WriteLine("\nVariedades encontradas:");
                        for (int i = 0; i < variedadesFiltradas.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {variedadesFiltradas[i]}");
                        }

                        Console.Write("Seleccione el número de la variedad para generar el PDF: ");
                        if (int.TryParse(Console.ReadLine(), out int seleccion) &&
                            seleccion >= 1 && seleccion <= variedadesFiltradas.Count)
                        {
                            string nombreSeleccionado = variedadesFiltradas[seleccion - 1];
                            var datos = ObtenerDatosVariedad(nombreSeleccionado);
                            if (datos != null)
                            {
                                GenerarPdf(datos, $"{nombreSeleccionado}.pdf");
                                Console.WriteLine($"PDF generado: {nombreSeleccionado}.pdf");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Selección no válida.");
                        }
                        break;



                    case "2":
                        Console.WriteLine("Opción 2: Seleccionar variedades manualmente");
                        Console.Write("Ingrese el nombre de la variedad: ");
                        string? nombreVariedad = Console.ReadLine();
                        if (!string.IsNullOrEmpty(nombreVariedad))
                        {
                            var datos = ObtenerDatosVariedad(nombreVariedad);
                            if (datos != null)
                            {
                                GenerarPdf(datos, $"{nombreVariedad}.pdf");
                                Console.WriteLine($"PDF generado: {nombreVariedad}.pdf");
                            }
                            else
                            {
                                Console.WriteLine("No se encontró la variedad.");
                            }
                        }
                        break;


                    case "3":
                        Console.WriteLine("Opción 3: Vista previa PDF");

                        Console.Write("Ingrese el nombre de la variedad para previsualizar: ");
                        string? nombreVariedadPreview = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nombreVariedadPreview))
                        {
                            var datosPreview = ObtenerDatosVariedad(nombreVariedadPreview);
                            if (datosPreview != null)
                            {
                                string archivoTemp = $"{nombreVariedadPreview}_preview.pdf";
                                GenerarPdf(datosPreview, archivoTemp);
                                Console.WriteLine($"PDF de vista previa generado: {archivoTemp}");

                                try
                                {
                                    // Abrir PDF automáticamente con el visor predeterminado
                                    var p = new System.Diagnostics.Process();
                                    p.StartInfo = new System.Diagnostics.ProcessStartInfo(archivoTemp)
                                    {
                                        UseShellExecute = true
                                    };
                                    p.Start();
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"No se pudo abrir el PDF: {ex.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No se encontró la variedad.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nombre de variedad no válido.");
                        }
                        break;


                    case "4":

                    
                        Console.Write("Ingrese el nombre de la variedad a exportar: ");
                        string? nombreVariedadExport = Console.ReadLine();
                    
                        if (!string.IsNullOrEmpty(nombreVariedadExport))
                        {
                            var datosExport = ObtenerDatosVariedad(nombreVariedadExport);
                            if (datosExport != null)
                            {
                                Console.Write("Ingrese la ruta completa donde guardar el PDF (ej: C:\\Users\\Usuario\\Desktop\\): ");
                                string? ruta = Console.ReadLine();
                    
                                if (!string.IsNullOrEmpty(ruta))
                                {
                                    // Asegurarse de que la ruta termina con barra
                                    if (!ruta.EndsWith("\\") && !ruta.EndsWith("/")) ruta += "\\";
                    
                                    string archivo = $"{ruta}{nombreVariedadExport}.pdf";
                                    GenerarPdf(datosExport, archivo);
                                    Console.WriteLine($"PDF exportado correctamente a: {archivo}");
                                }
                                else
                                {
                                    Console.WriteLine("Ruta no válida.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No se encontró la variedad.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nombre de variedad no válido.");
                        }
                        break;


                    case "5":
                        Console.WriteLine("Volviendo al menú principal...");
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("Presione Enter para continuar...");
                    Console.ReadLine();
                }
            }
        }
        static List<string> ObtenerVariedadesFiltradas(string? nombreVariedad, string? grupoGenetico)
        {
            var lista = new List<string>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT nombre 
                    FROM variedades
                    WHERE (@nombreVariedad IS NULL OR nombre LIKE @nombreVariedad)
                      AND (@grupoGenetico IS NULL OR grupo_genetico LIKE @grupoGenetico)
                ";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombreVariedad", string.IsNullOrEmpty(nombreVariedad) ? DBNull.Value : $"%{nombreVariedad}%");
                cmd.Parameters.AddWithValue("@grupoGenetico", string.IsNullOrEmpty(grupoGenetico) ? DBNull.Value : $"%{grupoGenetico}%");

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(reader.GetString("nombre"));
                }
                reader.Close();
            }

            return lista;
        }



        static Dictionary<string, object> ObtenerDatosVariedad(string nombreVariedad)
        {
            var resultado = new Dictionary<string, object>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // 1. Datos básicos de la variedad
                string queryVariedad = @"
                    SELECT v.id, v.nombre, v.imagen, v.tipo_portes, v.tipo_variedad, 
                           v.grupo_genetico, v.linea_genetica, v.anio_primer_produccion, v.descripcion,
                           e.nombre_comun AS especie_comun, e.nombre_cientifico AS especie_cientifico
                    FROM variedades v
                    INNER JOIN especies e ON v.id_especie = e.id
                    WHERE v.nombre = @nombre
                ";
                var cmd = new MySqlCommand(queryVariedad, conn);
                cmd.Parameters.AddWithValue("@nombre", nombreVariedad);
                var reader = cmd.ExecuteReader();

                if (!reader.Read()) return null!;

                int idVariedad = reader.GetInt32("id");
                var rutaImagen = reader["imagen"].ToString();
                string imagenBase64 = "";
                if (!string.IsNullOrEmpty(rutaImagen) && File.Exists(rutaImagen))
                {
                    byte[] bytes = File.ReadAllBytes(rutaImagen);
                    imagenBase64 = Convert.ToBase64String(bytes);
                }
                
                resultado["Variedad"] = new
                {
                    Nombre = reader.GetString("nombre"),
                    Imagen = imagenBase64,
                    TipoPortes = reader.GetString("tipo_portes"),
                    TipoVariedad = reader.GetString("tipo_variedad"),
                    GrupoGenetico = reader["grupo_genetico"]?.ToString(),
                    LineaGenetica = reader["linea_genetica"]?.ToString(),
                    Anio = reader["anio_primer_produccion"]?.ToString(),
                    Descripcion = reader["descripcion"]?.ToString(),
                    EspecieComun = reader.GetString("especie_comun"),
                    EspecieCientifico = reader.GetString("especie_cientifico")
                };

                reader.Close();

                // 2. Sinonimos
                var sinonimos = new List<string>();
                var cmdSinonimos = new MySqlCommand("SELECT nombre_sinonimo FROM sinonimos_variedades WHERE id_variedad = @id", conn);
                cmdSinonimos.Parameters.AddWithValue("@id", idVariedad);
                reader = cmdSinonimos.ExecuteReader();
                while (reader.Read()) sinonimos.Add(reader.GetString("nombre_sinonimo"));
                reader.Close();
                resultado["Sinonimos"] = sinonimos;

                // 3. Paises liberación
                var paises = new List<string>();
                var cmdPaises = new MySqlCommand(@"SELECT p.nombre FROM paises_liberacion pl 
                                                   INNER JOIN paises p ON pl.id_pais = p.id
                                                   WHERE pl.id_variedad = @id", conn);
                cmdPaises.Parameters.AddWithValue("@id", idVariedad);
                reader = cmdPaises.ExecuteReader();
                while (reader.Read()) paises.Add(reader.GetString("nombre"));
                reader.Close();
                resultado["PaisesLiberacion"] = paises;

                // 4. Características agronómicas
                var cmdCarac = new MySqlCommand("SELECT * FROM caracteristicas_agronomicas WHERE id_variedad = @id", conn);
                cmdCarac.Parameters.AddWithValue("@id", idVariedad);
                reader = cmdCarac.ExecuteReader();
                if (reader.Read())
                {
                    resultado["Caracteristicas"] = new
                    {
                        RendimientoMin = reader["rendimiento_min_kg_ha"]?.ToString(),
                        RendimientoMax = reader["rendimiento_max_kg_ha"]?.ToString(),
                        TamanoGrano = reader["tamano_grano"]?.ToString(),
                        ResistenciaRoya = reader["resistencia_roya"]?.ToString(),
                        ResistenciaCBD = reader["resistencia_cbd"]?.ToString(),
                        ResistenciaNematodo = reader["resistencia_nematodo"]?.ToString()
                    };
                }
                reader.Close();
            }
            return resultado;
        }

        static void GenerarPdf(Dictionary<string, object> datos, string archivo)
        {
            dynamic variedad = datos["Variedad"];
            dynamic? carac = datos.ContainsKey("Caracteristicas") ? datos["Caracteristicas"] : null;
            var sinonimos = datos.ContainsKey("Sinonimos") ? datos["Sinonimos"] as List<string> : new List<string>();
            var paises = datos.ContainsKey("PaisesLiberacion") ? datos["PaisesLiberacion"] as List<string> : new List<string>();

            string html = $@"
            <!DOCTYPE html>
            <html lang='es'>
            <head>
              <meta charset='UTF-8'>
              <meta name='viewport' content='width=device-width,initial-scale=1' />
              <style>
:root {{
  --bg: #ffffff;
  --card: #f9f9f9;
  --card-strong: #f0f0f0;
  --text: #222;
  --muted: #666;
  --brand: #c49a6c;
  --brand-2: #e7c49a;
  --border: #ddd;
  --radius: 10px;
}}

/* Reset básico */
body {{
  font-family: 'Arial', sans-serif;
  font-size: 14px;
  color: var(--text);
  margin: 25px;
  line-height: 1.5;
}}

/* Encabezado */
.header {{
  display: flex;
  align-items: center;
  gap: 20px;
  margin-bottom: 25px;
}}
.header img {{
  width: 120px;
  border-radius: var(--radius);
}}
.header .title {{
  font-size: 26px;
  font-weight: bold;
  color: var(--brand);
  margin: 0;
}}
.header .subtitle {{
  font-size: 14px;
  color: var(--muted);
}}

/* Cards */
.card {{
  background: var(--card);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  padding: 15px;
}}
.card h3 {{
  margin: 0 0 8px;
  font-size: 14px;
  color: var(--muted);
}}
.card .value {{
  font-size: 16px;
  font-weight: bold;
  color: var(--text);
}}

/* Grilla */
.grid {{
  display: table;
  width: 100%;
  border-spacing: 15px;
}}
.grid .card {{
  display: table-cell;
  vertical-align: top;
}}

/* Tablas */
table {{
  width: 100%;
  border-collapse: collapse;
  margin-top: 25px;
  font-size: 13px;
}}
table th, table td {{
  border: 1px solid var(--border);
  padding: 8px 10px;
}}
table th {{
  background: var(--card-strong);
  font-weight: bold;
  color: var(--text);
}}

/* Secciones */
h2 {{
  font-size: 18px;
  margin-top: 30px;
  margin-bottom: 12px;
  color: var(--brand);
}}

/* Barras (representación simple en PDF) */
.bar-container {{
  background: var(--card-strong);
  border-radius: 5px;
  height: 10px;
  margin-top: 6px;
  overflow: hidden;
}}
.bar {{
  height: 10px;
  background: var(--brand);
  width: 60%;
}}


              </style>
            </head>
            <body>
              <div class='container'>
                <section class='hero'>
                  <img class='hero__image' src='data:image/jpeg;base64,{variedad.Imagen}' alt='Coffea' />

                  <div>
                    <h1 class='title'>{variedad.Nombre}</h1>
                    <p class='subtitle'>{variedad.Descripcion}</p>
            
                    <div class='badges'>
                      <span class='badge'><span class='dot'></span> {variedad.EspecieComun} <small style='opacity:.7'>(<i>{variedad.EspecieCientifico}</i>)</small></span>
                      <span class='badge'>Porte: <strong>{variedad.TipoPortes}</strong></span>
                      <span class='badge'>Tipo: <strong>{variedad.TipoVariedad}</strong></span>
                      {(variedad.GrupoGenetico is null ? "" : $"<span class='badge'>Grupo genético: <strong>{variedad.GrupoGenetico}</strong></span>")}
                    </div>
                  </div>
                </section>
            
                <div class='grid'>
                  <div class='card'>
                    <h3>Rendimiento estimado</h3>
                    <div class='value'>{(carac != null ? $"{carac.RendimientoMin} - {carac.RendimientoMax} kg/ha" : "Desconocido")}</div>
                    <div class='meter'><span style='width:60%'></span></div>
                  </div>
                  <div class='card'>
                    <h3>País(es) de liberación</h3>
                    <div class='value'>{(!(paises?.Count > 0) ? "Desconocido" : string.Join(", ", paises))}</div>
                    <div class='meter'><span style='width:45%'></span></div>
                  </div>
                  <div class='card'>
                    <h3>Tamaño de grano</h3>
                    <div class='value'>{(carac != null ? carac.TamanoGrano : "Desconocido")}</div>
                    <div class='meter'><span style='width:35%'></span></div>
                  </div>
                </div>
            
                <div class='divider'></div>
            
                <h2 class='section-title'>Resistencias</h2>
                <div class='grid'>
                  <div class='card'>
                    <h3>Roya</h3>
                    <div class='value'>{(carac != null ? carac.ResistenciaRoya : "—")}</div>
                    <div class='meter'><span style='width:70%'></span></div>
                  </div>
                  <div class='card'>
                    <h3>CBD</h3>
                    <div class='value'>{(carac != null ? carac.ResistenciaCBD : "—")}</div>
                    <div class='meter'><span style='width:40%'></span></div>
                  </div>
                  <div class='card'>
                    <h3>Nematodos</h3>
                    <div class='value'>{(carac != null ? carac.ResistenciaNematodo : "—")}</div>
                    <div class='meter'><span style='width:20%'></span></div>
                  </div>
                </div>
            
                <div class='divider'></div>
            
                <h2 class='section-title'>Agronomía</h2>
                <div class='data'>
                  <div class='data__item'>
                    <div class='label'>Año primera producción</div>
                    <div class='text'>{variedad.Anio}</div>
                  </div>
                  <div class='data__item'>
                    <div class='label'>Línea genética</div>
                    <div class='text'>{variedad.LineaGenetica}</div>
                  </div>
                </div>
            
                {(sinonimos != null && sinonimos.Count > 0 ? $@"
                  <div class='divider'></div>
                  <h2 class='section-title'>Sinónimos</h2>
                  <div class='chips'>
                    {string.Join("", sinonimos.Select(s => $"<span class='chip'>{s}</span>"))}
                  </div>
                " : "")}
            
                {(paises != null && paises.Count > 0 ? $@"
                  <div class='divider'></div>
                  <h2 class='section-title'>Países de liberación</h2>
                  <div class='chips'>
                    {string.Join("", paises.Select(p => $"<span class='chip'>{p}</span>"))}
                  </div>
                " : "")}
              </div>
            </body>
            </html>";


            var renderer = new ChromePdfRenderer();
            var pdf = renderer.RenderHtmlAsPdf(html);
            pdf.SaveAs(archivo);
        }
    }
}
