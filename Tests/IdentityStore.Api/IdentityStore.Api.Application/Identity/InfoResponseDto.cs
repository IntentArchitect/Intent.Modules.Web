using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record InfoResponseDto
    {
        public InfoResponseDto()
        {
            Email = null!;
        }

        public string Email { get; init; }
        public bool IsEmailConfirmed { get; init; }
    }
}