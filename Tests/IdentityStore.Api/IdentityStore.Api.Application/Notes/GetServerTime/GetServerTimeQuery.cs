using IdentityStore.Api.Application.Common.Interfaces;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace IdentityStore.Api.Application.Notes.GetServerTime
{
    /// <summary>
    /// Unsecured endpoint: the server's UTC time.
    /// </summary>
    public class GetServerTimeQuery : IRequest<DateTime>, IQuery
    {
        public GetServerTimeQuery()
        {
        }
    }
}