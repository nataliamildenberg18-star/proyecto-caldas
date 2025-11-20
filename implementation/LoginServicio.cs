using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using proyecto_caldas.Data;
using proyecto_caldas.Models;
using proyecto_caldas.Services;

namespace proyecto_caldas.implementation
{
    public class LoginServicio : ILoginServicio
    {
        private readonly DBContext dBContext;
        private readonly IPaswordServicio paswordServicio;

        public LoginServicio(DBContext dBContext, IPaswordServicio paswordServicio)
        {
            this.dBContext = dBContext;
            this.paswordServicio = paswordServicio;
        }
        public async Task<Usuario?> Login(LoginModel login)

        {
            var usuario = await dBContext.Usuario.FirstOrDefaultAsync(u => u.Usuario_Correo == login.Login_Correo);
            if (usuario == null)
            {
                return null;
            }
            bool esContrasenaValida = paswordServicio
            .CompararContrasenas(login.Login_Contrasena, usuario.Usuario_Contrasena, usuario.Usuario_Salt!);
            if (esContrasenaValida)
            {
                return usuario;
            }
            return null;
        }



    }
}
