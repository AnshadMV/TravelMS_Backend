using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using TravelMS.Application.CoreService.DTOs.RolePermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelMS.Application.CoreService.Interfaces.IRepositories
{
    public interface IRolePermissionRepository
    {
        Task<List<TenantRoleDto>> GetTenantRolesAsync(Guid tenantId);
        Task<RolePermissionsDto?> GetRolePermissionsAsync(Guid tenantId, Guid roleId);
        Task AssignPermissionsAsync(Guid roleId, List<Guid> permissionIds, Guid assignedBy);
        Task RevokePermissionsAsync(Guid roleId, List<Guid> permissionIds, Guid revokedBy);
        Task<GlobalAssignResultDto> GlobalAssignPermissionAsync(GlobalAssignDto dto, Guid assignedBy);
        Task<GlobalRevokeResultDto> GlobalRevokePermissionAsync(GlobalRevokeDto dto, Guid revokedBy);
    }

}
