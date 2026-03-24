using MediatR;

namespace ASPHw19._0.Application.Products.Commands
{
    public record DeleteProductCommandRequest(int Id) : IRequest<bool>;

}
