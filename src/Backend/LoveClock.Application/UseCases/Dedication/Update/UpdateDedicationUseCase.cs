using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Exceptions.ExceptionsBase;
using LoveClock.Communication.Requests;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Extensions;
using LoveClock.Exceptions;
using AutoMapper;

namespace LoveClock.Application.UseCases.Dedication.Update
{
    public class UpdateDedicationUseCase : IUpdateDedicationUseCase
    {
        private readonly IDedicationUpdateOnlyRepository _repository;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateDedicationUseCase(
            IDedicationUpdateOnlyRepository repository,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task Execute(RequestDedicationJson request)
        {
            Validate(request);

            var loggedUser = await _loggedUser.User();

            var dedication = await _repository.GetDedication(loggedUser);

            if (dedication is null)
                throw new NotFoundException(ResourceMessagesException.DEDICATION_NOT_FOUND);

            _mapper.Map(request, dedication);

            _repository.Update(dedication);

            await _unitOfWork.Commit();
        }

        private static void Validate(RequestDedicationJson request)
        {
            var result = new DedicationValidator().Validate(request);

            if (result.IsValid.IsFalse())
                throw new ErrorOnValidationException([.. result.Errors.Select(error => error.ErrorMessage)]);
        }
    }
}
