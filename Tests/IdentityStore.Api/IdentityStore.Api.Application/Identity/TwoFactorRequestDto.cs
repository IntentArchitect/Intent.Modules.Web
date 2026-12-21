using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Identity
{
    public record TwoFactorRequestDto
    {
        public TwoFactorRequestDto()
        {
        }

        public bool? Enable { get; init; }
        public string? TwoFactorCode { get; init; }
        public bool ResetSharedKey { get; init; }
        public bool ResetRecoveryCodes { get; init; }
        public bool ForgetMachine { get; init; }
    }
}