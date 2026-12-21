using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Domain.Notes;
using IdentityStore.Api.Domain.Repositories.Notes;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandHandler", Version = "2.0")]

namespace IdentityStore.Api.Application.Notes.CreateNote
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, Guid>
    {
        private readonly INoteRepository _noteRepository;
        private readonly ICurrentUserService _currentUserService;

        [IntentManaged(Mode.Merge)]
        public CreateNoteCommandHandler(INoteRepository noteRepository, ICurrentUserService currentUserService)
        {
            _noteRepository = noteRepository;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Creates a note owned by the signed-in user (OwnerEmail from the current user, CreatedAt now).
        /// </summary>
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task<Guid> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
        {
            var user = await _currentUserService.GetAsync() ?? throw new UnauthorizedAccessException();
            var note = new Note
            {
                Title = request.Title,
                Content = request.Content,
                OwnerEmail = user.Name ?? user.Id ?? "unknown",
                CreatedAt = DateTime.UtcNow
            };

            _noteRepository.Add(note);
            await _noteRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
            return note.Id;
        }
    }
}
