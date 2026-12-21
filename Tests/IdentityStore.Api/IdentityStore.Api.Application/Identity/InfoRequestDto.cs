using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record InfoRequestDto
    {
        public InfoRequestDto()
        {
        }

        public string? NewEmail { get; init; }
        public string? NewPassword { get; init; }
        public string? OldPassword { get; init; }
    }
}