using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.CommandValidator", Version = "2.0")]

namespace IdentityStore.Api.Application.Notes.DeleteNote
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class DeleteNoteCommandValidator : AbstractValidator<DeleteNoteCommand>
    {
        [IntentManaged(Mode.Merge)]
        public DeleteNoteCommandValidator()
        {
            ConfigureValidationRules();
        }

        [IntentManaged(Mode.Merge)]
        private void ConfigureValidationRules()
        {
            // Implement custom validation logic here if required
        }
    }
}