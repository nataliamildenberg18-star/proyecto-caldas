using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using proyecto_caldas.Models;

namespace proyecto_caldas.Services

{
    public interface IUsuarioservice
    {
        void CrearUsuario(Usuario usuario);
    }
}