using LoveClock.Domain.Extensions;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Domain.Services.Storage;
using LoveClock.Exceptions;
using LoveClock.Exceptions.ExceptionsBase;

namespace LoveClock.Application.UseCases.Dedication.Delete
{
    public class DeleteDedicationUseCase : IDeleteDedicationUseCase
    {
        private readonly IDedicationWriteOnlyRepository _writeRepository;
        private readonly IDedicationReadOnlyRepository _readRepository;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDedicationUseCase(
            IDedicationWriteOnlyRepository writeRepository,
            IDedicationReadOnlyRepository readRepository,
            IBlobStorageService blobStorageService,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;
            _blobStorageService = blobStorageService;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            var loggedUser = await _loggedUser.User();

            var dedication = await _readRepository.GetDedication(loggedUser);

            if (dedication is null)
                throw new NotFoundException(ResourceMessagesException.DEDICATION_NOT_FOUND);

            if (dedication.ImageIdentifier.NotEmpty())
                await _blobStorageService.Delete(loggedUser, dedication.ImageIdentifier);

            await _writeRepository.Delete(dedication.Id);

            await _unitOfWork.Commit();
        }
    }
}
