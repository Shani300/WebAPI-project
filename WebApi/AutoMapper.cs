using AutoMapper;
using DTOs;
using Entity;
namespace WebApi
{
    //In C#, each file is named after the type it declares: rename this file to AutoMapping.cs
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
            CreateMap<Order, OrderDTORequest>().ReverseMap();
            CreateMap<OrderItem, OrderItemDTO>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            //CreateMap<OrderItem, OrderItemDTORequest>().ReverseMap();

        }
    }
}