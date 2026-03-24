// ================================================================
// File: CoreService.Application/Services/DefaultRolePermissionService.cs
// ================================================================
using TravelMS.Application.CoreService.DTOs.DefaultRolePermissionDto;
using TravelMS.Application.CoreService.DTOs.GeneralDto.TravelMS.Application.CoreService.DTOs;
using TravelMS.Application.CoreService.Interfaces.IRepositories;
using TravelMS.Application.CoreService.Interfaces.IServices;

namespace TravelMS.Application.CoreService.Services
{
    public class DefaultRolePermissionService(IDefaultRolePermissionRepository repository)
        : IDefaultRolePermissionService
    {
        private readonly IDefaultRolePermissionRepository _repository = repository;

        public async Task<GeneralResponseDto<List<DefaultRolePermissionListDto>>> GetAllDefaultsAsync()
        {
            var data = await _repository.GetAllDefaultsAsync();
            return GeneralResponseDto<List<DefaultRolePermissionListDto>>.Success(
                200, "Default permissions fetched successfully", data);
        }

        public async Task<GeneralResponseDto<string>> AddDefaultPermissionsAsync(
            AddDefaultPermissionDto dto, Guid createdBy)
        {
            var validRoles = new[] { "TenantAdmin", "Guide", "Traveler" };
            if (!validRoles.Contains(dto.RoleName))
                throw new ArgumentException($"RoleName must be one of: {string.Join(", ", validRoles)}");

            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one PermissionId is required");

            await _repository.AddDefaultPermissionsAsync(dto, createdBy);

            return GeneralResponseDto<string>.Success(
                200,
                $"{dto.PermissionIds.Count} permission(s) added to '{dto.RoleName}' defaults. " +
                $"New tenants registered from now will receive these permissions automatically.");
        }

        public async Task<GeneralResponseDto<string>> RemoveDefaultPermissionsAsync(
            RemoveDefaultPermissionDto dto, Guid deletedBy)
        {
            if (dto.PermissionIds == null || dto.PermissionIds.Count == 0)
                throw new ArgumentException("At least one PermissionId is required");

            await _repository.RemoveDefaultPermissionsAsync(dto, deletedBy);

            return GeneralResponseDto<string>.Success(
                200,
                $"{dto.PermissionIds.Count} permission(s) removed from '{dto.RoleName}' defaults. " +
                $"Existing tenants are NOT affected. Only new tenant registrations going forward.");
        }
    }
}