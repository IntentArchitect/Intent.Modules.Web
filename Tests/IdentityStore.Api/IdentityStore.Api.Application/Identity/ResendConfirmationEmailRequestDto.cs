using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record ResendConfirmationEmailRequestDto
    {
        public ResendConfirmationEmailRequestDto()
        {
            Email = null!;
        }

        public string Email { get; init; }
    }
}