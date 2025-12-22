using Life.Application.Common;
using Life.Application.DTOs;
using System;
using System.Threading.Tasks;

namespace Life.Application.Interfaces
{
    public interface IBiometricService
    {
        Task<ServiceResult<BiometricDto>> RecordBiometricAsync(CreateBiometricDto dto);
        Task<ServiceResult<BiometricDto>> GetBiometricAsync(Guid id);
        Task<ServiceResult> UpdateBiometricAsync(UpdateBiometricDto dto);
        Task<ServiceResult> DeleteBiometricAsync(Guid id);
    }
}
