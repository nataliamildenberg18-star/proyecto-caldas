using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace proyecto_caldas.Services
{
    public interface IPaswordServicio
    {
        string HashPassword(string password, out string salt);
        bool CompararContrasenas(string Contrasena, string ContrasenaBD , string salt); 
    }
}