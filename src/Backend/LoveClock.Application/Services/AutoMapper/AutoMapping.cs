using AutoMapper;
using LoveClock.Communication.Requests;
using LoveClock.Communication.Responses;
using Sqids;

namespace LoveClock.Application.Services.AutoMapper
{
    public class AutoMapping : Profile
    {
        private readonly SqidsEncoder<long> _idEncoder;
        public AutoMapping(SqidsEncoder<long> idEncoder)
        {
            _idEncoder = idEncoder;

            RequestToDomain();
            DomainToResponse();
        }

        private void RequestToDomain()
        {
            CreateMap<RequestRegisterUserJson, Domain.Entities.User>()
                .ForMember(destine => destine.Password, option => option.Ignore());

            CreateMap<RequestDedicationJson, Domain.Entities.Dedication>();
        }

        private void DomainToResponse()
        {
            CreateMap<Domain.Entities.User, ResponseUserProfileJson>();

            CreateMap<Domain.Entities.Dedication, ResponseRegisteredDedicationJson>()
                .ForMember(destine => destine.Id, config => config.MapFrom(source => _idEncoder.Encode(source.Id)));

            CreateMap<Domain.Entities.Dedication, ResponseDedicationJson>()
                .ForMember(destine => destine.Id, option => option.MapFrom(source => _idEncoder.Encode(source.Id)));
        }
    }
}
