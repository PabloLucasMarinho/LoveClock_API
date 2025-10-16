using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Repositories.User;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Domain.Services.Storage;

namespace LoveClock.Application.UseCases.User.Delete.Delete
{
    public class DeleteUserAccountUseCase : IDeleteUserAccountUseCase
    {
        private readonly IUserDeleteOnlyRepository _deleteRepository;
        private readonly IUserUpdateOnlyRepository _updateRepository;
        private readonly IDedicationReadOnlyRepository _readDedicationRepository;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserAccountUseCase(
            IUserDeleteOnlyRepository deleteRepository,
            IUserUpdateOnlyRepository updateRepository,
            IDedicationReadOnlyRepository readDedicationRepository,
            IBlobStorageService blobStorageService,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork)
        {
            _deleteRepository = deleteRepository;
            _updateRepository = updateRepository;
            _blobStorageService = blobStorageService;
            _readDedicationRepository = readDedicationRepository;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute()
        {
            var loggedUser = await _loggedUser.User();

            var user = await _updateRepository.GetById(loggedUser.Id);

            var dedication = await _readDedicationRepository.GetDedication(user);

            user.Active = false;
            _updateRepository.Update(user);

            await _unitOfWork.Commit();

            if (dedication?.ImageIdentifier is not null)
            {
                await _blobStorageService.Delete(user, dedication.ImageIdentifier);

                await _blobStorageService.DeleteBucket(user.UserIdentifier);
            }

            await _deleteRepository.DeleteAccount(user.UserIdentifier);

            await _unitOfWork.Commit();
        }
    }
}
