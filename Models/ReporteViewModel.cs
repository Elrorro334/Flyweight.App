using Flyweight.App.FlyweightPattern.Interfaces;
using Flyweight.App.Models;
using System.Collections.Generic;

namespace Flyweight.App.Models
{
    public class ReporteViewModel
    {
        public Carrito CarritoUsuario { get; set; }
        public int TotalFlyweightsEnMemoria { get; set; }
        public IEnumerable<string> FlyweightsCacheados { get; set; }

        public IEnumerable<IProducto> ProductosDisponibles { get; set; }
    }
}