using AutoMapper;
using IdentityStore.Api.Domain.Repositories.Notes;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetAllNotes
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetAllNotesQueryHandler : IRequestHandler<GetAllNotesQuery, List<NoteDto>>
    {
        private readonly INoteRepository _noteRepository;
        private readonly IMapper _mapper;

        [IntentManaged(Mode.Merge)]
        public GetAllNotesQueryHandler(INoteRepository noteRepository, IMapper mapper)
        {
            _noteRepository = noteRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Every user's notes. Admin role only.
        /// </summary>
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task<List<NoteDto>> Handle(GetAllNotesQuery request, CancellationToken cancellationToken)
        {
            var notes = await _noteRepository.FindAllAsync(cancellationToken);
            return notes.OrderByDescending(x => x.CreatedAt).ToList().MapToNoteDtoList(_mapper);
        }
    }
}
