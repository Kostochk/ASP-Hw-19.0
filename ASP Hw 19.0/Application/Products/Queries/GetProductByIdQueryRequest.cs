using ASPHw19._0.Domain;
using MediatR;

namespace ASPHw19._0.Application.Products.Queries
{
    public record GetProductByIdQueryRequest(int Id) : IRequest<Product?>;
}
