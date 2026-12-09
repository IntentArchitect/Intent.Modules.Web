using AutoMapper;
using Intent.RoslynWeaver.Attributes;
using MediatR;
using ProductStore.Api.Application.Common.Pagination;
using ProductStore.Api.Domain.Repositories.Products;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Application.MediatR.QueryHandler", Version = "1.0")]

namespace ProductStore.Api.Application.Products.GetProducts
{
    [IntentManaged(Mode.Merge, Signature = Mode.Fully)]
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        [IntentManaged(Mode.Merge)]
        public GetProductsQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var searchText = request.SearchText?.Trim().ToLower();
            var products = string.IsNullOrEmpty(searchText)
                ? await _productRepository.FindAllAsync(
                    request.PageNo,
                    request.PageSize,
                    queryOptions: query => query.OrderBy(x => x.Name),
                    cancellationToken: cancellationToken)
                : await _productRepository.FindAllAsync(
                    x => x.Name.ToLower().Contains(searchText) || x.Sku.ToLower().Contains(searchText),
                    request.PageNo,
                    request.PageSize,
                    queryOptions: query => query.OrderBy(x => x.Name),
                    cancellationToken: cancellationToken);

            return products.MapToPagedResult(x => x.MapToProductDto(_mapper));
        }
    }
}
