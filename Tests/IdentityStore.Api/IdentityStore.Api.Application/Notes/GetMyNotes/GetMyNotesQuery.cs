using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Application.Common.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetMyNotes
{
    /// <summary>
    /// The signed-in user's notes, newest first.
    /// </summary>
    [Authorize]
    public class GetMyNotesQuery : IRequest<List<NoteDto>>, IQuery
    {
        public GetMyNotesQuery()
        {
        }
    }
}