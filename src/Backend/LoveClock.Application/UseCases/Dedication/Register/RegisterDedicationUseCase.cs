using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Exceptions.ExceptionsBase;
using LoveClock.Communication.Responses;
using LoveClock.Communication.Requests;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Extensions;
using AutoMapper;
using LoveClock.Application.Extensions;
using LoveClock.Exceptions;
using LoveClock.Domain.Services.Storage;
using System.Threading.Tasks;

namespace LoveClock.Application.UseCases.Dedication.Register
{
    public class RegisterDedicationUseCase : IRegisterDedicationUseCase
    {
        private readonly IDedicationWriteOnlyRepository _writeRepository;
        private readonly IDedicationReadOnlyRepository _readRepository;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegisterDedicationUseCase(
            IDedicationWriteOnlyRepository writeRepository,
            IDedicationReadOnlyRepository readRepository,
            IBlobStorageService blobStorageService,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;
            _blobStorageService = blobStorageService;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseRegisteredDedicationJson> Execute(RequestRegisterDedicationFormData request)
        {
            var loggedUser = await _loggedUser.User();

            await Validate(request, loggedUser);

            var dedication = _mapper.Map<Domain.Entities.Dedication>(request);
            dedication.UserId = loggedUser.Id;

            if (request.Image is not null)
            {
                var fileStream = request.Image.OpenReadStream();

                (var isValidImage, var extension) = fileStream.ValidateAndGetImageExtension();

                if (isValidImage.IsFalse())
                    throw new ErrorOnValidationException([ResourceMessagesException.ONLY_IMAGES_ACCEPTED]);

                dedication.ImageIdentifier = $"{Guid.NewGuid()}{extension}";

                await _blobStorageService.Upload(loggedUser, fileStream, dedication.ImageIdentifier);
            }

            await _writeRepository.Add(dedication);

            await _unitOfWork.Commit();

            return _mapper.Map<ResponseRegisteredDedicationJson>(dedication);
        }

        private async Task Validate(RequestDedicationJson request, Domain.Entities.User loggedUser)
        {
            var result = new DedicationValidator().Validate(request);

            var dedicationExist = await _readRepository.ExistDedication(loggedUser);
            if (dedicationExist)
                throw new ErrorOnValidationException([ResourceMessagesException.DEDICATION_ALREADY_REGISTERED]);

            if (result.IsValid.IsFalse())
                throw new ErrorOnValidationException([.. result.Errors.Select(error => error.ErrorMessage)]);
        }
    }
}
