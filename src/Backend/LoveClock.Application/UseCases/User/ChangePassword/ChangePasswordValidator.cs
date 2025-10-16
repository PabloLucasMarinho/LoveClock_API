using FluentValidation;
using LoveClock.Application.SharedValidators;
using LoveClock.Communication.Requests;

namespace LoveClock.Application.UseCases.User.ChangePassword
{
    public class ChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
    {
        public ChangePasswordValidator()
        {
            RuleFor(user => user.NewPassword).SetValidator(new PasswordValidator<RequestChangePasswordJson>());
        }
    }
}
