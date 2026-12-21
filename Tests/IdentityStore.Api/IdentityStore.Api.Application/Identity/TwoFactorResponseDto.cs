using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record TwoFactorResponseDto
    {
        public TwoFactorResponseDto()
        {
            SharedKey = null!;
        }

        public string SharedKey { get; init; }
        public int RecoveryCodesLeft { get; init; }
        public List<string>? RecoveryCodes { get; init; }
        public bool IsTwoFactorEnabled { get; init; }
        public bool IsMachineRemembered { get; init; }
    }
}