using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pos.Application.DTOs
{
    public sealed record CategoryDto(Guid Id, string Name, int SortOrder);


}
