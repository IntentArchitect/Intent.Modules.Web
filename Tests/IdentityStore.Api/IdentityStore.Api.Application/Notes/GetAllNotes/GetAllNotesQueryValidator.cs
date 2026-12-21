using FluentValidation;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.FluentValidation.QueryValidator", Version = "2.0")]

namespace IdentityStore.Api.Application.Notes.GetAllNotes
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class GetAllNotesQueryValidator : AbstractValidator<GetAllNotesQuery>
    {
        [IntentManaged(Mode.Merge)]
        public GetAllNotesQueryValidator()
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