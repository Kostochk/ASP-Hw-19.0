using ASPHw19._0.Domain;
using AutoMapper;

namespace ASPHw19._0.Application.Products.Mappings
{
    public class ProductMapper : Profile
    {
        public ProductMapper()
        {
            CreateMap<UpdateProductCommandRequest, Product>();
        }
    }
}
