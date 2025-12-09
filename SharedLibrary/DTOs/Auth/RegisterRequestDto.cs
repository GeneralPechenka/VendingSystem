using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.DTOs.Auth
{
    public record RegisterRequestDto(string Email, string Password, string Fullname, Guid RoleId);
}
