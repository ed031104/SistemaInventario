using Application.Implementation;
using Application.Interface;
using Infraestructure.DBContext;
using Infraestructure.Implementation;
using Infraestructure.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControllerInversion
{
    public static class Dependecy
    {

        public static IServiceProvider ServiceProvider { get; private set; }

        public static void RegisterServices()
        {
            var services = new ServiceCollection();

            // DBContext
            services.AddTransient<InventarioContext>();

            // Registrar servicios
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddTransient<ICategoriaService, CategoriaService>();
            services.AddTransient<IProductoService, ProductoService>();
            services.AddTransient<IReportService, ReportService>();

            // Construir el proveedor de servicios
            ServiceProvider = services.BuildServiceProvider();
        }
    }
}
