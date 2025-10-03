using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight.App.FlyweightPattern.Interfaces
{
    public interface IProducto
    {
        string SKU { get; }
        string Nombre { get; }
        double Precio { get; }
    }
}
