using FluentValidation;
using Life.Application.DTOs;

namespace Life.Application.Validators
{
    public class CreateCbtJournalEntryDtoValidator : AbstractValidator<CreateCbtJournalEntryDto>
    {
        public CreateCbtJournalEntryDtoValidator()
        {
            RuleFor(x => x.Trigger)
                .NotEmpty().WithMessage("Le déclencheur est requis")
                .MaximumLength(500).WithMessage("Le déclencheur ne peut pas dépasser 500 caractères");

            RuleFor(x => x.AutomaticThought)
                .NotEmpty().WithMessage("La pensée automatique est requise")
                .MaximumLength(1000).WithMessage("La pensée automatique ne peut pas dépasser 1000 caractères");

            RuleFor(x => x.RationalResponse)
                .NotEmpty().WithMessage("La réponse rationnelle est requise")
                .MaximumLength(1000).WithMessage("La réponse rationnelle ne peut pas dépasser 1000 caractères");

            RuleFor(x => x.MoodBefore.Valence)
                .InclusiveBetween(-1.0, 1.0).WithMessage("La valence doit être entre -1 et 1");

            RuleFor(x => x.MoodBefore.Arousal)
                .InclusiveBetween(-1.0, 1.0).WithMessage("L'éveil doit être entre -1 et 1");
        }
    }
}
