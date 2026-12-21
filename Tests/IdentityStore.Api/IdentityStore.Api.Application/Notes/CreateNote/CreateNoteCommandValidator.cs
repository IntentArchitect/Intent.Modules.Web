using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace IdentityStore.Api.Application.Notes.CreateNote
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
    {
        [IntentManaged(Mode.Merge)]
        public CreateNoteCommandValidator()
        {
            ConfigureValidationRules();
        }

        [IntentManaged(Mode.Merge)]
        private void ConfigureValidationRules()
        {
            RuleFor(v => v.Title)
                .NotNull()
                .NotEmpty();

            RuleFor(v => v.Content)
                .NotNull();
        }
    }
}