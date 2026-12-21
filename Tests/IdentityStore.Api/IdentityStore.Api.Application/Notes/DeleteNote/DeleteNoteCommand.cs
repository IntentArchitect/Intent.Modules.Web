using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Application.Common.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.DeleteNote
{
    /// <summary>
    /// Deletes one of the signed-in user's notes.
    /// </summary>
    [Authorize]
    public class DeleteNoteCommand : IRequest, ICommand
    {
        public DeleteNoteCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}