using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Npgsql.Replication;
using proyecto_caldas.Models;
using proyecto_caldas.Services;

namespace proyecto_caldas.Controllers

{
        [Route("user")]
        
        public class UsuarioController : Controller


        {
                private readonly IUsuarioservice usuarioservice;
                public UsuarioController(IUsuarioservice usuarioservice)

                {
                        this.usuarioservice = usuarioservice;
                }

                [HttpPost]
                [Route("register")]
                public async Task<IActionResult> Register(Usuario usuario)
                {
                        if (usuario != null)
                        {
                                await usuarioservice.CrearUsuario(usuario);
                                return Ok("usuario creado");
                        }
                        else
                        {
                                return BadRequest("usuario no puede ser null");
                        }
                }
                [HttpGet]
                [Route("register")]
                public IActionResult Register()
        {
                        return View();
        }
        }
}



