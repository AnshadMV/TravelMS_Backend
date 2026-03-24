using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelMS.Application.CoreService.DTOs.DefaultRolePermissionDto
{
    public class RemoveDefaultPermissionDto
    {
        public string RoleName { get; set; } = default!;
        public List<Guid> PermissionIds { get; set; } = new();
    }

}
