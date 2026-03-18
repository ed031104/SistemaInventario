using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Producto
    {
        private string _nombre;
        private float _precio;
        private int _stock;


        public int Id { get; set; }
        public string Nombre { 
            get {
                return _nombre;
            } 
            set { 
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre del producto no puede estar vacío.");
                }
                _nombre = value;
            } 
        }
        public float Precio { 
            get { return _precio; } 
            set { 
                if (value < 0)
                {
                    throw new ArgumentException("El precio del producto no puede ser negativo.");
                }
                _precio = value;
            } 
        }
        public int Stock { 
            get { return _stock; } 
            set {
                if(value < 0)
                {
                    throw new ArgumentException("El stock del producto no puede ser negativo.");
                }
                _stock = value;
            } 
        }
        public int IdCategoria { get; set; }
        public virtual Categoria Categoria { get; set; }
    }
}
