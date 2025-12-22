using Life.Application.Common;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Life.Domain.Interfaces;
using Life.Domain.Physiology;
using System;
using System.Threading.Tasks;

namespace Life.Application.Services
{
    public class BiometricService : IBiometricService
    {
        private readonly IBiometricRepository _repository;

        public BiometricService(IBiometricRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ServiceResult<BiometricDto>> RecordBiometricAsync(CreateBiometricDto dto)
        {
            try
            {
                var biometric = new BiometricSnapshot(
                    dto.Hrv,
                    dto.RestingHeartRate,
                    dto.RecordedAt,
                    dto.Vo2Max,
                    dto.BodyFatPercentage);

                await _repository.AddAsync(biometric);
                await _repository.UnitOfWork.SaveChangesAsync();

                return ServiceResult<BiometricDto>.Ok(MapToDto(biometric), "Biometric record created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResult<BiometricDto>.Fail($"Failed to create biometric record: {ex.Message}");
            }
        }

        public async Task<ServiceResult<BiometricDto>> GetBiometricAsync(Guid id)
        {
            try
            {
                var biometric = await _repository.GetByIdAsync(id);
                if (biometric == null)
                    return ServiceResult<BiometricDto>.Fail("Biometric record not found.");

                return ServiceResult<BiometricDto>.Ok(MapToDto(biometric));
            }
            catch (Exception ex)
            {
                return ServiceResult<BiometricDto>.Fail($"Failed to retrieve biometric record: {ex.Message}");
            }
        }

        public async Task<ServiceResult> UpdateBiometricAsync(UpdateBiometricDto dto)
        {
            var biometric = await _repository.GetByIdAsync(dto.Id);
            if (biometric == null)
                return ServiceResult.Fail("Biometric record not found.");

            if (dto.Hrv.HasValue) biometric.UpdateHrv(dto.Hrv.Value);
            if (dto.RestingHeartRate.HasValue) biometric.UpdateRestingHeartRate(dto.RestingHeartRate.Value);
            if (dto.Vo2Max.HasValue) biometric.UpdateVo2Max(dto.Vo2Max.Value);
            if (dto.BodyFatPercentage.HasValue) biometric.UpdateBodyFatPercentage(dto.BodyFatPercentage.Value);

            _repository.Update(biometric);
            await _repository.UnitOfWork.SaveChangesAsync();

            return ServiceResult.Ok("Biometric record updated successfully.");
        }

        public async Task<ServiceResult> DeleteBiometricAsync(Guid id)
        {
            var biometric = await _repository.GetByIdAsync(id);
            if (biometric == null)
                return ServiceResult.Fail("Biometric record not found.");

            _repository.Delete(biometric);
            await _repository.UnitOfWork.SaveChangesAsync();

            return ServiceResult.Ok("Biometric record deleted successfully.");
        }

        private static BiometricDto MapToDto(BiometricSnapshot biometric)
        {
            return new BiometricDto
            {
                Id = biometric.Id,
                Hrv = biometric.Hrv,
                RestingHeartRate = biometric.RestingHeartRate,
                Vo2Max = biometric.Vo2Max,
                BodyFatPercentage = biometric.BodyFatPercentage,
                RecordedAt = biometric.RecordedAt,
                CreatedAt = biometric.CreatedAt
            };
        }
    }
}
