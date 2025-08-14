
using AutoMapper;
using Task_Management_System.Models;

namespace Task_Management_System.InMemoryDataAccessLayer
{
    public class Automapper : Profile
    {
        public Automapper()
        {
            CreateMap<ProjectDBModel, ProjectUIModel>().ReverseMap();
            CreateMap<TaskDBModel, TaskUIModel>().ReverseMap();
            CreateMap<UserDBModel, UserUIModel>().ReverseMap();
        }
    }
    
}
