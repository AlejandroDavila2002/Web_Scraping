using web_scraping_1._1;



namespace web_scraping
{
    class Program
    {
        // Define el intervalo de actualización (en milisegundos). 
        private const int INTERVALO_ACTUALIZACION = 60;

        static async Task Main(string[] args)
        {
            Console.WriteLine(" Iniciando el Web Scraper de Tipos de Cambio del BCV.");
            Console.WriteLine($"Los datos se actualizarán automáticamente cada {INTERVALO_ACTUALIZACION / 60000} minutos.");
            Console.WriteLine("Presiona Ctrl+C para detener el programa.");
            Console.WriteLine("-------------------------------------------------------");

            // Bucle infinito para actualizar los datos constantemente
            while (true)
            {
                // Llama al método que contiene la lógica de raspado
                await new ObtenerYMostrarTasas().ObtenerYMostrarTiposDeCambio();

                // Espera el tiempo definido antes de volver a ejecutar el raspado
                await Task.Delay(INTERVALO_ACTUALIZACION);
            }
        }

    }
}