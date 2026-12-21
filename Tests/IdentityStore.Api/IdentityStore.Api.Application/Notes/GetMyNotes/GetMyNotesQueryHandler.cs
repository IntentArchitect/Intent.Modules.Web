using AutoMapper;
using IdentityStore.Api.Application.Common.Interfaces;
using IdentityStore.Api.Domain.Repositories.Notes;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetMyNotes
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetMyNotesQueryHandler : IRequestHandler<GetMyNotesQuery, List<NoteDto>>
    {
        private readonly INoteRepository _noteRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        [IntentManaged(Mode.Merge)]
        public GetMyNotesQueryHandler(INoteRepository noteRepository, ICurrentUserService currentUserService, IMapper mapper)
        {
            _noteRepository = noteRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        /// <summary>
        /// The signed-in user's notes, newest first.
        /// </summary>
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task<List<NoteDto>> Handle(GetMyNotesQuery request, CancellationToken cancellationToken)
        {
            var user = await _currentUserService.GetAsync() ?? throw new UnauthorizedAccessException();
            var owner = user.Name ?? user.Id ?? "unknown";
            var notes = await _noteRepository.FindAllAsync(x => x.OwnerEmail == owner, cancellationToken);
            return notes.OrderByDescending(x => x.CreatedAt).ToList().MapToNoteDtoList(_mapper);
        }
    }
}
