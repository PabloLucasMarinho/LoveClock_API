using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Exceptions.ExceptionsBase;
using LoveClock.Communication.Responses;
using LoveClock.Domain.Services.Storage;
using LoveClock.Exceptions;
using AutoMapper;
using LoveClock.Domain.Extensions;

namespace LoveClock.Application.UseCases.Dedication.GetById
{
    public class GetDedicationUseCase : IGetDedicationUseCase
    {
        private readonly IDedicationReadOnlyRepository _repository;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILoggedUser _loggedUser;
        private readonly IMapper _mapper;

        public GetDedicationUseCase(
            IDedicationReadOnlyRepository repository,
            IBlobStorageService blobStorageService,
            ILoggedUser loggedUser,
            IMapper mapper)
        {
            _repository = repository;
            _blobStorageService = blobStorageService;
            _loggedUser = loggedUser;
            _mapper = mapper;
        }

        public async Task<ResponseDedicationJson> Execute()
        {
            var loggedUser = await _loggedUser.User();

            var dedication = await _repository.GetDedication(loggedUser);

            if (dedication is null)
                throw new NotFoundException(ResourceMessagesException.DEDICATION_NOT_FOUND);

            var response = _mapper.Map<ResponseDedicationJson>(dedication);

            if (dedication.ImageIdentifier.NotEmpty())
            {
                var url = await _blobStorageService.GetFileUrl(loggedUser, dedication.ImageIdentifier);

                response.ImageUrl = url;
            }

            return response;
        }
    }
}
