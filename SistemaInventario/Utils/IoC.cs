using ControllerInversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaInventario.Utils
{
    public static class IoC
    {
        public static T Get<T>()
        {
            return (T)Dependecy.ServiceProvider.GetService(typeof(T));
        }
    }
}