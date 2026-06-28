using AutoMapper;
using traffic_helper_backend.Models;
using traffic_helper_backend.DTOs.VehicleFine;
using traffic_helper_backend.DTOs.NewItem;

namespace traffic_helper_backend.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // VehicleFine
            CreateMap<VehicleFine, VehicleFineDto>();
            CreateMap<CreateVehicleFineDto, VehicleFine>();
            CreateMap<UpdateVehicleFineDto, VehicleFine>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // NewItem
            CreateMap<NewItem, NewItemDto>();
            CreateMap<CreateNewItemDto, NewItem>();
            CreateMap<UpdateNewItemDto, NewItem>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
