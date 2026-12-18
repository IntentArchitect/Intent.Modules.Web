using DotNetBackEndService.Application.Common.Interfaces;
using DotNetBackEndService.Application.Common.Security;
using DotNetBackEndService.Application.Security;
using Intent.RoslynWeaver.Attributes;
using MediatR;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.CommandModels", Version = "1.0")]

namespace DotNetBackEndService.Application.Products.DeleteProduct
{
    [Authorize(Roles = Permissions.RoleAdmin)]
    public class DeleteProductCommand : IRequest, ICommand
    {
        public DeleteProductCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}