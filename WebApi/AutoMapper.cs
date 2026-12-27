using AutoMapper;
using DTOs;
using Entities;

namespace WebApi
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTOResponse>().ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName)).ReverseMap();
            CreateMap<User, UserDTOResponse>().ReverseMap();
            CreateMap<User,UserDTORequest>().ReverseMap();
            CreateMap<LoginUser,LoginUserDTO>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>().ReverseMap();
            CreateMap<OrderDTORequest, Order>();
            CreateMap<OrderItem, OrderItemDTOResponse>()
                .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName))
                .ForCtorParam("Price", opt => opt.MapFrom(src => src.Product.Price));
            CreateMap<OrderItemDTORequest, OrderItem>();

        }
    }
}