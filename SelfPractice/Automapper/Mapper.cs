using AutoMapper;
using SelfPractice.Modals;
using SelfPractice.DataAccessLayer;

namespace SelfPractice.Automapper
{
    public class Mapper: Profile
    {
        public Mapper()
        {
            CreateMap<Modals.RegisterUIModal, RegisterDBModal>().ReverseMap();
            CreateMap<Modals.ProductUIModel, ProductDBModals>().ReverseMap();
        ;
        }
    }
    
    }

