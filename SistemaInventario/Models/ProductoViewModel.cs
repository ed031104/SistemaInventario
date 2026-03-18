using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaInventario.Models
{
    public class ProductoViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public float Precio { get; set; }
        public int Stock { get; set; }
        public string categoria { get; set; }

        public float TotalInversion
        {
            get
            {
                return Precio * Stock;
            }
        }
    }
}