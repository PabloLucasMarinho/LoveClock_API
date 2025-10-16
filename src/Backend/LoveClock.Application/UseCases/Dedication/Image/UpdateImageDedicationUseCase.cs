using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Exceptions.ExceptionsBase;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Extensions;
using FileTypeChecker.Extensions;
using Microsoft.AspNetCore.Http;
using LoveClock.Exceptions;
using FileTypeChecker.Types;
using LoveClock.Domain.Services.Storage;

namespace LoveClock.Application.UseCases.Dedication.Image
{
    public class UpdateImageDedicationUseCase : IUpdateImageDedicationUseCase
    {
        private readonly IDedicationUpdateOnlyRepository _repository;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateImageDedicationUseCase(
            IDedicationUpdateOnlyRepository repository,
            IBlobStorageService blobStorageService,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _blobStorageService = blobStorageService;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(IFormFile file)
        {
            var loggedUser = await _loggedUser.User();

            var dedication = await _repository.GetDedication(loggedUser);

            if (dedication is null)
                throw new NotFoundException(ResourceMessagesException.DEDICATION_NOT_FOUND);

            var fileStream = file.OpenReadStream();

            if (fileStream.Is<PortableNetworkGraphic>().IsFalse() && fileStream.Is<JointPhotographicExpertsGroup>().IsFalse())
            {
                throw new ErrorOnValidationException([ResourceMessagesException.ONLY_IMAGES_ACCEPTED]);
            }

            if (string.IsNullOrEmpty(dedication.ImageIdentifier))
            {
                dedication.ImageIdentifier = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                _repository.Update(dedication);

                await _unitOfWork.Commit();
            }

            fileStream.Position = 0;

            await _blobStorageService.Upload(loggedUser, fileStream, dedication.ImageIdentifier);
        }
    }
}
