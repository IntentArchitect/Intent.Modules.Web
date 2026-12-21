using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Domain.Common.Exceptions;
using IdentityStore.Api.Domain.Repositories.Notes;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace IdentityStore.Api.Application.Notes.DeleteNote
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
    {
        private readonly INoteRepository _noteRepository;
        private readonly ICurrentUserService _currentUserService;

        [IntentManaged(Mode.Merge)]
        public DeleteNoteCommandHandler(INoteRepository noteRepository, ICurrentUserService currentUserService)
        {
            _noteRepository = noteRepository;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Deletes one of the signed-in user's notes.
        /// </summary>
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            var user = await _currentUserService.GetAsync() ?? throw new UnauthorizedAccessException();
            var owner = user.Name ?? user.Id ?? "unknown";
            var note = await _noteRepository.FindByIdAsync(request.Id, cancellationToken);
            if (note is null || note.OwnerEmail != owner)
            {
                throw new NotFoundException($"Could not find Note '{request.Id}'");
            }

            _noteRepository.Remove(note);
        }
    }
}
