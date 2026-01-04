using HtmlAgilityPack;
using ScrapySharp.Extensions;
using System.Text.RegularExpressions;


namespace web_scraping_1._1
{
    internal class ObtenerYMostrarTasas()
    {
        //Método asíncrono que se encarga de cargar la página, extraer los datos y mostrarlos.
        public async Task ObtenerYMostrarTiposDeCambio()
        {
            try
            {
                // 1. Cargar la página
                HtmlWeb web = new HtmlWeb();
                HtmlDocument oDoc = await Task.Run(() => web.Load("https://www.bcv.org.ve/"));
                HtmlNode bodyNode = oDoc.DocumentNode.CssSelect("body").First();
                string bodyText = bodyNode.InnerText;

                // 2. Definir patrones de Regex
                // Patrón para las monedas (código y valor)
                string patronMonedas = @"(EUR|CNY|TRY|RUB|USD)\s+(\d{1,3}(?:,\d{3})*,\d+)";
                // Patrón para la explicación inicial
                string patronExplicacion = @"El tipo de cambio publicado por el BCV.*?participantes\.";
                // Patrón para la Fecha Valor
                string patronFecha = @"Fecha Valor:\s*(.+)";

                // 3. Extracción y Almacenamiento

                // Explicación
                Match matchExplicacion = Regex.Match(bodyText, patronExplicacion, RegexOptions.Singleline);
                string explicacion = matchExplicacion.Success ? matchExplicacion.Value.Trim() : "Explicación no encontrada.";

                // Tipos de cambio (usamos un Dictionary temporal para facilitar la extracción)
                MatchCollection matchesMonedas = Regex.Matches(bodyText, patronMonedas);
                Dictionary<string, string> tiposDeCambio = new Dictionary<string, string>();
                foreach (Match match in matchesMonedas)
                {
                    tiposDeCambio[match.Groups[1].Value] = match.Groups[2].Value;
                }

                // Asignación a variables individuales (para mantener el formato requerido)
                string euro = tiposDeCambio.ContainsKey("EUR") ? $"EUR: {tiposDeCambio["EUR"]}" : "EUR no encontrado.";
                string cny = tiposDeCambio.ContainsKey("CNY") ? $"CNY: {tiposDeCambio["CNY"]}" : "CNY no encontrado.";
                string try_val = tiposDeCambio.ContainsKey("TRY") ? $"TRY: {tiposDeCambio["TRY"]}" : "TRY no encontrado.";
                string rublo = tiposDeCambio.ContainsKey("RUB") ? $"RUB: {tiposDeCambio["RUB"]}" : "RUB no encontrado.";
                string usd = tiposDeCambio.ContainsKey("USD") ? $"USD: {tiposDeCambio["USD"]}" : "USD no encontrado.";

                // Fecha Valor
                Match matchFecha = Regex.Match(bodyText, patronFecha);
                string fechaValor = matchFecha.Success ? matchFecha.Groups[1].Value.Trim() : "Fecha no encontrada.";

                // 4. Imprimir en pantalla
                Console.WriteLine($"\n--- Datos Actualizados: {DateTime.Now:hh:mm:ss tt} ({fechaValor}) ---");
                Console.WriteLine($"1. Explicación: {explicacion}");
                Console.WriteLine($"2. {euro}");
                Console.WriteLine($"3. {cny}");
                Console.WriteLine($"4. {try_val}");
                Console.WriteLine($"5. {rublo}");
                Console.WriteLine($"6. {usd}");
                Console.WriteLine("-------------------------------------------------------");
            }
            catch (Exception ex)
            {
                // Manejo de errores de red o parsing
                Console.WriteLine($"\n Error al intentar obtener o procesar los datos a las {DateTime.Now:hh:mm:ss tt}: {ex.Message}");
                Console.WriteLine("-------------------------------------------------------");
            }
        }
    }
}
