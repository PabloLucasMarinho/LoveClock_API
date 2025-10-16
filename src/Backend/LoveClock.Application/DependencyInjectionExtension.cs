using LoveClock.Application.Services.AutoMapper;
using LoveClock.Application.UseCases.Dedication.Delete;
using LoveClock.Application.UseCases.Dedication.GetById;
using LoveClock.Application.UseCases.Dedication.Image;
using LoveClock.Application.UseCases.Dedication.Register;
using LoveClock.Application.UseCases.Dedication.Update;
using LoveClock.Application.UseCases.Login.DoLogin;
using LoveClock.Application.UseCases.Token.RefreshToken;
using LoveClock.Application.UseCases.User.ChangePassword;
using LoveClock.Application.UseCases.User.Delete.Delete;
using LoveClock.Application.UseCases.User.Profile;
using LoveClock.Application.UseCases.User.Register;
using LoveClock.Application.UseCases.User.Update;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sqids;

namespace LoveClock.Application
{
    public static class DependencyInjectionExtension
    {
        public static void AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            AddAutoMapper(services, configuration);
            AddUseCases(services);
        }

        private static void AddUseCases(IServiceCollection services)
        {
            services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
            services.AddScoped<IDoLoginUseCase, DoLoginUseCase>();
            services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
            services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
            services.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
            services.AddScoped<IDeleteUserAccountUseCase, DeleteUserAccountUseCase>();

            services.AddScoped<IRegisterDedicationUseCase, RegisterDedicationUseCase>();
            services.AddScoped<IGetDedicationUseCase, GetDedicationUseCase>();
            services.AddScoped<IDeleteDedicationUseCase, DeleteDedicationUseCase>();
            services.AddScoped<IUpdateDedicationUseCase, UpdateDedicationUseCase>();
            services.AddScoped<IUpdateImageDedicationUseCase, UpdateImageDedicationUseCase>();

            services.AddScoped<IUseRefreshTokenUseCase, UseRefreshTokenUseCase>();
        }

        private static void AddAutoMapper(IServiceCollection services, IConfiguration configuration)
        {
            var sqids = new SqidsEncoder<long>(new()
            {
                MinLength = 3,
                Alphabet = configuration.GetValue<string>("Settings:IdCryptographyAlphabet")!
            });

            services.AddScoped(option => new AutoMapper.MapperConfiguration(options =>
            {
                options.AddProfile(new AutoMapping(sqids));
            }).CreateMapper());
        }
    }
}
