using TravelMS.Application.CoreService.DTOs.DefaultRolePermissionDto;
using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelMS.Application.CoreService.Interfaces.IServices
{
    public interface IDefaultRolePermissionService
    {
        Task<GeneralResponseDto<List<DefaultRolePermissionListDto>>> GetAllDefaultsAsync();
        Task<GeneralResponseDto<string>> AddDefaultPermissionsAsync(AddDefaultPermissionDto dto, Guid createdBy);
        Task<GeneralResponseDto<string>> RemoveDefaultPermissionsAsync(RemoveDefaultPermissionDto dto, Guid deletedBy);
    }

}
