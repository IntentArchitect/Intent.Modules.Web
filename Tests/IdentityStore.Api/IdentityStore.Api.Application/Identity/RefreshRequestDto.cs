using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record RefreshRequestDto
    {
        public RefreshRequestDto()
        {
            RefreshToken = null!;
        }

        public string RefreshToken { get; init; }
    }
}