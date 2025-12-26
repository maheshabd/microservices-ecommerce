using eCommerce.Core.Dtos.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Dtos
{
    public record RegistrationDto(string? name, string? email, string? password, Gender Gender);
}
