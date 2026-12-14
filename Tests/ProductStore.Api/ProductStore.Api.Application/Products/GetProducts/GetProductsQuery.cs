using Intent.RoslynWeaver.Attributes;
using MediatR;
using ProductStore.Api.Application.Common.Interfaces;
using ProductStore.Api.Application.Common.Pagination;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryModels", Version = "1.0")]

namespace ProductStore.Api.Application.Products.GetProducts
{
    public class GetProductsQuery : IRequest<PagedResult<ProductDto>>, IQuery
    {
        public GetProductsQuery(string? searchText, int pageNo = 1, int pageSize = 20)
        {
            SearchText = searchText;
            PageNo = pageNo;
            PageSize = pageSize;
        }

        public string? SearchText { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
    }
}