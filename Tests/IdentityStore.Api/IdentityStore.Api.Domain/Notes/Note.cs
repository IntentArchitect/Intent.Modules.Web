using Intent.RoslynWeaver.Attributes;

[assembly: IntentTemplate("Intent.Entities.DomainEntity", Version = "2.0")]

namespace IdentityStore.Api.Domain.Notes
{
    /// <summary>
    /// A note owned by the signed-in user. OwnerEmail is the user name claim of the access token that created it.
    /// </summary>
    public class Note
    {
        public Note()
        {
            Title = null!;
            Content = null!;
            OwnerEmail = null!;
        }

        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public string OwnerEmail { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}