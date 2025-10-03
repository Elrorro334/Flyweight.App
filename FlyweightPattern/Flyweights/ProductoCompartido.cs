using Flyweight.App.FlyweightPattern.Interfaces;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Flyweight.App.FlyweightPattern.Flyweights
{
    internal class ProductoCompartido : IProducto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("sku")]
        public string SKU { get; private set; }

        [BsonElement("nombre")]
        public string Nombre { get; private set; }

        [BsonElement("precio")]
        public double Precio { get; private set; }

        public ProductoCompartido(string sku, string nombre, double precio)
        {
            SKU = sku;
            Nombre = nombre;
            Precio = precio;
        }
    }
}