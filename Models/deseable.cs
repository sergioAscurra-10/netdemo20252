using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace net.Models
{
    public class deseable
    {

        public int id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        public string categoria { get; set; }
        [Required(ErrorMessage = "El año es obligatorio.")]
        public int año { get; set; }
    }
}