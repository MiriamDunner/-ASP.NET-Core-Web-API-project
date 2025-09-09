using clothes_project.Core.model;
using AutoMapper;
using clothes_project.Model;


namespace clothes_project
{
    public class MappingPostModel:Profile
    {
        public  MappingPostModel()
        {
            CreateMap<CoustomerPostModel,Coustomer>().ReverseMap();
            CreateMap<TurnPostModel,Turn>().ReverseMap();
            CreateMap<ClothesPostModel,Clothes>().ReverseMap();
        }
    }
}


