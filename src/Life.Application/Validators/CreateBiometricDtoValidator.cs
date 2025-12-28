using FluentValidation;
using Life.Application.DTOs;

namespace Life.Application.Validators
{
    public class CreateBiometricDtoValidator : AbstractValidator<CreateBiometricDto>
    {
        public CreateBiometricDtoValidator()
        {
            RuleFor(x => x.Hrv)
                .GreaterThan(0).WithMessage("HRV must be greater than 0")
                .LessThan(201).WithMessage("HRV must be less than 201");

            RuleFor(x => x.RestingHeartRate)
                .GreaterThan(29).WithMessage("Resting heart rate must be at least 30 BPM")
                .LessThan(221).WithMessage("Resting heart rate must be less than 221 BPM");

            RuleFor(x => x.Vo2Max)
                .GreaterThan(0).When(x => x.Vo2Max.HasValue)
                .WithMessage("VO2Max must be greater than 0 when provided");

            RuleFor(x => x.BodyFatPercentage)
                .GreaterThanOrEqualTo(0).When(x => x.BodyFatPercentage.HasValue)
                .WithMessage("Body fat percentage must be at least 0 when provided")
                .LessThanOrEqualTo(100).When(x => x.BodyFatPercentage.HasValue)
                .WithMessage("Body fat percentage must be at most 100 when provided");

            RuleFor(x => x.RecordedAt)
                .NotEmpty().WithMessage("Recorded date is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Recorded date cannot be in the future");
        }
    }

    public class UpdateBiometricDtoValidator : AbstractValidator<UpdateBiometricDto>
    {
        public UpdateBiometricDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("ID is required");

            When(x => x.Hrv.HasValue, () =>
            {
                RuleFor(x => x.Hrv!.Value)
                    .GreaterThan(0).WithMessage("HRV must be greater than 0")
                    .LessThan(201).WithMessage("HRV must be less than 201");
            });

            When(x => x.RestingHeartRate.HasValue, () =>
            {
                RuleFor(x => x.RestingHeartRate!.Value)
                    .GreaterThan(29).WithMessage("Resting heart rate must be at least 30 BPM")
                    .LessThan(221).WithMessage("Resting heart rate must be less than 221 BPM");
            });

            When(x => x.Vo2Max.HasValue, () =>
            {
                RuleFor(x => x.Vo2Max!.Value)
                    .GreaterThan(0).WithMessage("VO2Max must be greater than 0");
            });

            When(x => x.BodyFatPercentage.HasValue, () =>
            {
                RuleFor(x => x.BodyFatPercentage!.Value)
                    .GreaterThanOrEqualTo(0).WithMessage("Body fat percentage must be at least 0")
                    .LessThanOrEqualTo(100).WithMessage("Body fat percentage must be at most 100");
            });
        }
    }
}
