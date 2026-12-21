using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record ResetPasswordRequestDto
    {
        public ResetPasswordRequestDto()
        {
            Email = null!;
            ResetCode = null!;
            NewPassword = null!;
        }

        public string Email { get; init; }
        public string ResetCode { get; init; }
        public string NewPassword { get; init; }
    }
}