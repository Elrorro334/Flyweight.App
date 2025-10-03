using Flyweight.App.FlyweightPattern.Flyweights;
using Flyweight.App.FlyweightPattern.Interfaces;
using MongoDB.Driver;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Flyweight.App.FlyweightPattern.Factories
{
    public class ProductoFactory
    {
        private readonly ConcurrentDictionary<string, IProducto> _productosEnMemoria = new ConcurrentDictionary<string, IProducto>();
        private readonly IMongoCollection<ProductoCompartido> _productosCollection;

        public ProductoFactory()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["MongoDbConnection"].ConnectionString;
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase("Ecom");
            _productosCollection = database.GetCollection<ProductoCompartido>("productos");
        }

        public IProducto GetProducto(string sku)
        {
            if (_productosEnMemoria.TryGetValue(sku, out IProducto producto))
            {
                System.Diagnostics.Debug.WriteLine($"--- FLYWEIGHT REUTILIZADO DESDE CACHE: {sku} ---");
                return producto;
            }

            System.Diagnostics.Debug.WriteLine($"--- BUSCANDO EN MONGODB: {sku} ---");
            var productoDesdeDb = _productosCollection.Find(p => p.SKU == sku).FirstOrDefault();

            if (productoDesdeDb != null)
            {
                var nuevoFlyweight = new ProductoCompartido(
                    productoDesdeDb.SKU,
                    productoDesdeDb.Nombre,
                    productoDesdeDb.Precio
                );

                _productosEnMemoria.TryAdd(sku, nuevoFlyweight);
                return nuevoFlyweight;
            }

            return null;
        }

        public IEnumerable<IProducto> GetAllProducts()
        {
            return _productosCollection.Find(p => true).ToList();
        }

        public int TotalProductosEnMemoria => _productosEnMemoria.Count;
        public IEnumerable<string> ObtenerSkusCacheados() => _productosEnMemoria.Keys.ToList();
    }
}