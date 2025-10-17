using System;
using System.Collections.Generic;

namespace WebApp_Backend.DTOs.UsuariosDTOs
{
    public class UsuarioAdminDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<string> Roles { get; set; }
    }
}
