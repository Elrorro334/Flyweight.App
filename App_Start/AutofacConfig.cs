using Autofac;
using Autofac.Integration.Mvc;
using Flyweight.App.FlyweightPattern.Factories;
using System.Reflection;
using System.Web.Mvc;

namespace Flyweight.App
{
    public class AutofacConfig
    {
        public static void Configure()
        {
            var builder = new ContainerBuilder();
            builder.RegisterControllers(Assembly.GetExecutingAssembly());
            builder.RegisterType<ProductoFactory>().AsSelf().SingleInstance();
            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}