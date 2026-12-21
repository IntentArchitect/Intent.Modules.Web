using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Application.Common.Security;
using IdentityStore.Api.Application.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetAllNotes
{
    /// <summary>
    /// Every user's notes. Admin role only.
    /// </summary>
    [Authorize(Roles = Permissions.RoleAdmin)]
    public class GetAllNotesQuery : IRequest<List<NoteDto>>, IQuery
    {
        public GetAllNotesQuery()
        {
        }
    }
}