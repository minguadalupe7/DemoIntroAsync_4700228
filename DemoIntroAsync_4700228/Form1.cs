using System.Diagnostics;

namespace DemoIntroAsync_4700228
{
    public partial class Form1 : Form
    {
        // Cliente HTTP que se usa para descargar las imágenes desde internet
        HttpClient httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        // Método asíncrono que se ejecuta cuando se hace clic en el botón
        private async Task button1_ClickAsync(object sender, EventArgs e)
        {
            // Muestra la imagen de carga.
            pictureBox1.Visible = true;

            // Obtiene la ruta actual del programa y crea carpetas donde se guardarán las imágenes procesadas
            var directorioActual = AppDomain.CurrentDomain.BaseDirectory;
            var destinoBaseSecuencial = Path.Combine(directorioActual, @"Imagenes\resultado-secuencial");
            var destinoBaseParalelo = Path.Combine(directorioActual, @"Imagenes\resultado-paralelo");
            PrepararEjecución(destinoBaseParalelo, destinoBaseSecuencial);

            Console.WriteLine("Inicio");
            // Obtiene la lista de imágenes a descargar
            List<Imagen> imagenes = ObtenerImagenes();

            // ---- PARTE SECUENCIAL ----
            var sw = new Stopwatch();
            sw.Start(); // Inicia el cronómetro

            // Descarga y procesa cada imagen una por una
            foreach (var imagen in imagenes)
            {
                await ProcesarImagen(destinoBaseSecuencial, imagen);
            }

            Console.WriteLine("Secuencial - duración en segundos: {0}", sw.ElapsedMilliseconds / 1000.0);

            // ---- PARTE PARALELA ----
            sw.Reset();
            sw.Start();

            // Descarga y procesa las imágenes al mismo tiempo (en paralelo)
            var tareasEnumerable = imagenes.Select(async imagen =>
            {
                await ProcesarImagen(destinoBaseParalelo, imagen);
            });

            await Task.WhenAll(tareasEnumerable); // Espera que terminen todas las tareas

            Console.WriteLine("Paralelo - duración en segundos: {0}", sw.ElapsedMilliseconds / 1000.0);

            sw.Stop();

            // Oculta la imagen de carga cuando termina
            pictureBox1.Visible = false;
        }

        // Descarga y rota una imagen desde internet, luego la guarda en disco
        private async Task ProcesarImagen(string directorio, Imagen imagen)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, imagen.URL);
            request.Headers.Add("User-Agent", "Mozilla/5.0");

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode(); // Lanza error si la descarga falla

            using var ms = new MemoryStream(await response.Content.ReadAsByteArrayAsync());
            using var bitmap = new Bitmap(ms);
            bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone); // Gira la imagen 90 grados
            bitmap.Save(Path.Combine(directorio, imagen.Nombre)); // Guarda la imagen procesada
        }

        // Crea una lista con varias imágenes (de oso, ballena y pingüinos)
        private static List<Imagen> ObtenerImagenes()
        {
            var imagens = new List<Imagen>();

            for (int i = 0; i < 7; i++)
            {
                imagens.Add(new Imagen()
                {
                    Nombre = $"Oso {i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4b/Ursidae-01.jpg/500px-Ursidae-01.jpg"
                });

                imagens.Add(new Imagen()
                {
                    Nombre = $"Ballena {i}.jpg",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/6/6a/Eubalaena_glacialis_with_calf.jpg"
                });

                imagens.Add(new Imagen()
                {
                    Nombre = $"Oso {i}.png",
                    URL = "https://upload.wikimedia.org/wikipedia/commons/0/0b/Penguins_collage.png"
                });
            }

            return imagens;
        }

        // Elimina todos los archivos dentro de un directorio
        private void BorrarArchivos(string directorio)
        {
            var archivos = Directory.EnumerateFiles(directorio);
            foreach (var archivo in archivos)
            {
                File.Delete(archivo);
            }
        }

        // Crea las carpetas necesarias y borra los archivos antiguos
        private void PrepararEjecución(string destinoBaseParalelo, string destinoBaseSecuencial)
        {
            if (!Directory.Exists(destinoBaseParalelo))
            {
                Directory.CreateDirectory(destinoBaseParalelo);
            }

            if (!Directory.Exists(destinoBaseSecuencial))
            {
                Directory.CreateDirectory(destinoBaseSecuencial);
            }

            BorrarArchivos(destinoBaseSecuencial);
            BorrarArchivos(destinoBaseParalelo);
        }
    }
}