using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetServerTime
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetServerTimeQueryHandler : IRequestHandler<GetServerTimeQuery, DateTime>
    {
        [IntentManaged(Mode.Merge)]
        public GetServerTimeQueryHandler()
        {
        }

        /// <summary>
        /// Unsecured endpoint: the server's UTC time.
        /// </summary>
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task<DateTime> Handle(GetServerTimeQuery request, CancellationToken cancellationToken)
        {
            return await Task.FromResult(DateTime.UtcNow);
        }
    }
}
