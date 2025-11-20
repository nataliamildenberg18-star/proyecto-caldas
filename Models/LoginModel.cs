using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_caldas.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage ="El Correo es obligatorio")]
        public required string Login_Correo { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La Contraseña debe tener al menos 6 caracteres")]
        public required string Login_Contrasena { get; set; }
    }
}