using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record RegisterRequestDto
    {
        public RegisterRequestDto()
        {
            Email = null!;
            Password = null!;
        }

        public string Email { get; init; }
        public string Password { get; init; }
    }
}