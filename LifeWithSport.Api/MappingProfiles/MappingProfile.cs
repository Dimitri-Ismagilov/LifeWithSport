using AutoMapper;
using LifeWithSport.Core.Models;
using LifeWithSport.Api.DTOs;

namespace LifeWithSport.Api.MappingProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Club mappings
        CreateMap<Club, ClubDto>()
            .ForMember(dest => dest.SportsCount, opt => opt.MapFrom(src => src.Sports.Count));

        // Person mappings
        CreateMap<Person, PersonDto>();
        CreateMap<CreatePersonDto, Person>();
        CreateMap<UpdatePersonContactDto, Person>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Team mappings
        CreateMap<Team, TeamDto>()
            .ForMember(dest => dest.AgeGroupName, opt => opt.MapFrom(src => src.AgeGroup.Name))
            .ForMember(dest => dest.SportName, opt => opt.MapFrom(src => src.AgeGroup.Sport.Name))
            .ForMember(dest => dest.MemberCount, opt => opt.MapFrom(src => src.PersonTeams.Count));

        // Booking mappings
        CreateMap<Booking, BookingDto>()
            .ForMember(dest => dest.FacilityName, opt => opt.MapFrom(src => src.Facility.Name))
            .ForMember(dest => dest.TeamName, opt => opt.MapFrom(src => src.Team.Name))
            .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => $"{src.CreatedBy.FirstName} {src.CreatedBy.LastName}"));
        CreateMap<CreateBookingDto, Booking>();

        // Membership mappings
        CreateMap<Membership, MembershipDto>()
            .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src => $"{src.Person.FirstName} {src.Person.LastName}"))
            .ForMember(dest => dest.ClubName, opt => opt.MapFrom(src => src.Club.Name));
        CreateMap<CreateMembershipDto, Membership>();
        CreateMap<UpdateMembershipStatusDto, Membership>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Callout mappings
        CreateMap<Callout, CalloutDto>()
            .ForMember(dest => dest.FacilityName, opt => opt.MapFrom(src => src.Booking.Facility.Name))
            .ForMember(dest => dest.TeamName, opt => opt.MapFrom(src => src.Booking.Team.Name))
            .ForMember(dest => dest.BookingStartTime, opt => opt.MapFrom(src => src.Booking.StartTime))
            .ForMember(dest => dest.AttendanceCount, opt => opt.MapFrom(src => src.Attendances.Count));
        CreateMap<CreateCalloutDto, Callout>();
    }
}