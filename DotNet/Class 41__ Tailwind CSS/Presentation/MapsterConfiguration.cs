using Demo.Web.Areas.Admin.Models;
using Mapster;
using Domain.Entities;

namespace Demo.Web
{
    public class MapsterConfiguration : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CategoryFormModel, Category>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Name, src => src.Name.Trim())
                .Map(dest => dest.Slug, src => src.Slug.Trim())
                .Map(dest => dest.CreatedAt, src => src.CreatedAt)
                .Map(dest => dest.UpdatedAt, src => src.UpdatedAt)
                .Map(dest => dest.Description, src => src.Description)
                .Map(dest => dest.IsVisible, src => src.IsVisible);
        }
    }
}
