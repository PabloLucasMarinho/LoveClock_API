using LoveClock.Communication.Requests;
using LoveClock.Domain.Extensions;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.User;
using LoveClock.Domain.Security.Cryptography;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Exceptions;
using LoveClock.Exceptions.ExceptionsBase;

namespace LoveClock.Application.UseCases.User.ChangePassword
{
    public class ChangePasswordUseCase : IChangePasswordUseCase
    {
        private readonly IUserUpdateOnlyRepository _repository;
        private readonly IPasswordEncripter _passwordEncripter;
        private readonly ILoggedUser _loggedUser;
        private readonly IUnitOfWork _unitOfWork;

        public ChangePasswordUseCase(
            IUserUpdateOnlyRepository repository,
            IPasswordEncripter encripter,
            ILoggedUser loggedUser,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _passwordEncripter = encripter;
            _loggedUser = loggedUser;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(RequestChangePasswordJson request)
        {
            var loggedUser = await _loggedUser.User();

            Validate(request, loggedUser);

            var user = await _repository.GetById(loggedUser.Id);

            user.Password = _passwordEncripter.Encrypt(request.NewPassword);

            _repository.Update(user);

            await _unitOfWork.Commit();
        }

        private void Validate(RequestChangePasswordJson request, Domain.Entities.User loggedUser)
        {
            var result = new ChangePasswordValidator().Validate(request);

            if (_passwordEncripter.IsValid(request.Password, loggedUser.Password).IsFalse())
                result.Errors.Add(new FluentValidation.Results.ValidationFailure(string.Empty,
                    ResourceMessagesException.PASSWORD_DIFFERENT_CURRENT_PASSWORD));

            if (result.IsValid.IsFalse())
                throw new ErrorOnValidationException([.. result.Errors.Select(error => error.ErrorMessage)]);
        }
    }
}
