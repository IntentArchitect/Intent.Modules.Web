using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Application.Common.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.CreateNote
{
    /// <summary>
    /// Creates a note owned by the signed-in user (OwnerEmail from the current user, CreatedAt now).
    /// </summary>
    [Authorize]
    public class CreateNoteCommand : IRequest<Guid>, ICommand
    {
        public CreateNoteCommand(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public string Title { get; set; }
        public string Content { get; set; }
    }
}