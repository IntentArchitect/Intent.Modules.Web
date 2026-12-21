using IdentityStore.Api.Domain.Notes;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Entities.Repositories.Api.EntityRepositoryInterface", Version = "1.0")]

namespace IdentityStore.Api.Domain.Repositories.Notes
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public interface INoteRepository : IEFRepository<Note, Note>
    {
        [IntentManaged(Mode.Fully)]
        Task<TProjection?> FindByIdProjectToAsync<TProjection>(Guid id, CancellationToken cancellationToken = default);
        [IntentManaged(Mode.Fully)]
        Task<Note?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
        [IntentManaged(Mode.Fully)]
        Task<Note?> FindByIdAsync(Guid id, Func<IQueryable<Note>, IQueryable<Note>> queryOptions, CancellationToken cancellationToken = default);
        [IntentManaged(Mode.Fully)]
        Task<List<Note>> FindByIdsAsync(Guid[] ids, CancellationToken cancellationToken = default);
    }
}