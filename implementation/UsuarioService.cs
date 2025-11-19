using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using proyecto_caldas.Data;
using proyecto_caldas.Models;
using proyecto_caldas.Services;

namespace proyecto_caldas.implementation
{ 
    public class UsuarioService : IUsuarioservice 
    {
        private readonly DBContext dBContext;
        private readonly IPaswordServicio passwordServicio;

        public UsuarioService(DBContext dBContext, IPaswordServicio passwordServicio)
        {
            this.dBContext = dBContext;
            this.passwordServicio = passwordServicio; 

        }
        public async Task CrearUsuario(Usuario usuario)
        { 
           if (usuario != null)
            {
                usuario.Usuario_Contrasena = passwordServicio.HashPassword(usuario.Usuario_Contrasena, out string salt);
                usuario.Usuario_Salt = salt;
                dBContext.Usuario.Add(usuario);
                await dBContext.SaveChangesAsync();
            }
        }
    }
}