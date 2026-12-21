using AutoMapper;
using IdentityStore.Api.Domain.Notes;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.Dtos.AutoMapper.DtoMappingProfile", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes
{
    public class NoteDtoProfile : Profile
    {
        public NoteDtoProfile()
        {
            CreateMap<Note, NoteDto>();
        }
    }

    public static class NoteDtoMappingExtensions
    {
        public static NoteDto MapToNoteDto(this Note projectFrom, IMapper mapper) => mapper.Map<NoteDto>(projectFrom);

        public static List<NoteDto> MapToNoteDtoList(this IEnumerable<Note> projectFrom, IMapper mapper) => projectFrom.Select(x => x.MapToNoteDto(mapper)).ToList();
    }
}