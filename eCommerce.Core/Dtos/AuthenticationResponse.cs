using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.Dtos
{
    public record AuthenticationResponse(Guid Id, string? Name, string? email, string? Gender, string? Token, bool Success);

}
