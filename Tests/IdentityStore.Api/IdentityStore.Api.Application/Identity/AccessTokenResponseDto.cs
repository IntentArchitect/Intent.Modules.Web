using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record AccessTokenResponseDto
    {
        public AccessTokenResponseDto()
        {
            TokenType = null!;
            AccessToken = null!;
            RefreshToken = null!;
        }

        public string TokenType { get; init; }
        public string AccessToken { get; init; }
        public long ExpiresIn { get; init; }
        public string RefreshToken { get; init; }
    }
}