using Flyweight.App.FlyweightPattern.Factories;
using Flyweight.App.FlyweightPattern.Interfaces;
using Flyweight.App.Models;
using System.Web.Mvc;

namespace Flyweight.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductoFactory _productoFactory;

        public HomeController(ProductoFactory productoFactory)
        {
            _productoFactory = productoFactory;
        }

        public ActionResult Index()
        {
            var carrito = Session["Carrito"] as Carrito ?? new Carrito();
            Session["Carrito"] = carrito;

            var viewModel = new ReporteViewModel
            {
                CarritoUsuario = carrito,
                TotalFlyweightsEnMemoria = _productoFactory.TotalProductosEnMemoria,
                FlyweightsCacheados = _productoFactory.ObtenerSkusCacheados(),
                ProductosDisponibles = _productoFactory.GetAllProducts()
            };

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult AgregarAlCarrito(string sku)
        {
            IProducto producto = _productoFactory.GetProducto(sku);
            if (producto != null)
            {
                var carrito = Session["Carrito"] as Carrito;
                carrito.AgregarProducto(producto);
                Session["Carrito"] = carrito;
            }

            if (Request.IsAjaxRequest())
            {
                var viewModel = new ReporteViewModel
                {
                    CarritoUsuario = Session["Carrito"] as Carrito,
                    TotalFlyweightsEnMemoria = _productoFactory.TotalProductosEnMemoria,
                    FlyweightsCacheados = _productoFactory.ObtenerSkusCacheados()
                };
                return PartialView("_ReporteYCarritoPartial", viewModel);
            }
            return RedirectToAction("Index");
        }
    }
}