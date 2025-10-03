using Flyweight.App.FlyweightPattern.Interfaces;
using System.Collections.Generic;

namespace Flyweight.App.Models
{
    public class CarritoItem { public string Sku { get; set; } public int Cantidad { get; set; } }

    public class Carrito
    {
        public List<CarritoItem> Items { get; set; } = new List<CarritoItem>();

        public void AgregarProducto(IProducto producto)
        {
            var itemExistente = Items.Find(i => i.Sku == producto.SKU);
            if (itemExistente != null) { itemExistente.Cantidad++; }
            else { Items.Add(new CarritoItem { Sku = producto.SKU, Cantidad = 1 }); }
        }
    }
}