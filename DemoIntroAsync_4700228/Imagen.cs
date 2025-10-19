using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoIntroAsync_4700228
{
    // Clase simple que guarda la información de una imagen
    public class Imagen
    {
        // Nombre con el que se guardará el archivo (por ejemplo, "Oso 1.jpg")
        public string Nombre { get; set; } = null!;

        // Dirección web donde se descargará la imagen
        public string URL { get; set; } = null!;
    }
}