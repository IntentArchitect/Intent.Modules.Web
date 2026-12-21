using IdentityStore.Api.Domain.Notes;
using Intent.RoslynWeaver.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.EntityFrameworkCore.EntityTypeConfiguration", Version = "1.0")]

namespace IdentityStore.Api.Infrastructure.Persistence.Configurations.Notes
{
    public class NoteConfiguration : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                    .IsRequired();

            builder.Property(x => x.Content)
                    .IsRequired();

            builder.Property(x => x.OwnerEmail)
                    .IsRequired();

            builder.Property(x => x.CreatedAt)
                    .IsRequired();
        }
    }
}