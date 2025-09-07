using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorDeRestaurantePII2025.Models
{
    public class Categorias
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nombre { get; set; } = "";
    }
}
