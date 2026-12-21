using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.DtoModel", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes
{
    public record NoteDto
    {
        public NoteDto()
        {
            Title = null!;
            Content = null!;
            OwnerEmail = null!;
        }

        public Guid Id { get; init; }
        public string Title { get; init; }
        public string Content { get; init; }
        public string OwnerEmail { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}