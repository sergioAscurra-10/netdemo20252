using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace net.Models
{
    public class categoria
    {
        public string? categoriaP { get; set; }
        public List<peliculas> peliculas { get; set; } = new List<peliculas>();
    }
}