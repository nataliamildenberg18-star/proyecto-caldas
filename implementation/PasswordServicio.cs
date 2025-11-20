using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Identity;
using proyecto_caldas.Services;

namespace proyecto_caldas.implementation
{
    public class PasswordServicio : IPaswordServicio
    {
        public bool CompararContrasenas(string Contrasena, string ContrasenaBD, string salt)
        {
          byte[] SaltBytes = Convert.FromBase64String(salt);
          string hashedPassowrdToCheck = EncryptPassword(Contrasena, SaltBytes);
          return hashedPassowrdToCheck == ContrasenaBD;
            
        }

        public string HashPassword(string password, out string salt)

        {
            string hashedPassowrd;
            byte[] saltBytes = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            salt = Convert.ToBase64String(saltBytes);
            hashedPassowrd = EncryptPassword(password, saltBytes);
            return hashedPassowrd;
        }
        private string EncryptPassword(string Contrasena, Byte[] saltBytes)
        {
               string hashedPassowrd = Convert.ToBase64String(KeyDerivation.Pbkdf2(
password: Contrasena,
salt: saltBytes,
prf: KeyDerivationPrf.HMACSHA256,
iterationCount: 100000,
numBytesRequested: 256 / 8));
            return hashedPassowrd;
        }
    }
}
