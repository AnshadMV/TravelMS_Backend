using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using TravelMS.Application.CoreService.DTOs.Permission;
using TravelMS.Application.CoreService.DTOs.PermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    public interface IPermissionService
    {
        Task<GeneralResponseDto<List<PermissionListDto>>> GetAllPermissionsAsync();
        Task<GeneralResponseDto<PermissionDetailDto>> GetPermissionByIdAsync(Guid id);
        Task<GeneralResponseDto<string>> CreatePermissionAsync(CreatePermissionDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> UpdatePermissionAsync(Guid id, UpdatePermissionDto dto, Guid modifiedBy);
        Task<GeneralResponseDto<string>> DeletePermissionAsync(Guid id, Guid deletedBy);
        Task<GeneralResponseDto<string>> TogglePermissionAsync(Guid id, Guid modifiedBy);
    }

}
