using FluentMigrator.Runner;
using LoveClock.Domain.Repositories;
using LoveClock.Domain.Repositories.Dedication;
using LoveClock.Domain.Repositories.Token;
using LoveClock.Domain.Repositories.User;
using LoveClock.Domain.Security.Cryptography;
using LoveClock.Domain.Security.Tokens;
using LoveClock.Domain.Services.LoggedUser;
using LoveClock.Domain.Services.Storage;
using LoveClock.Infrastructure.DataAccess;
using LoveClock.Infrastructure.DataAccess.Repositories;
using LoveClock.Infrastructure.Extensions;
using LoveClock.Infrastructure.Security.Cryptography;
using LoveClock.Infrastructure.Security.Tokens.Access.Generator;
using LoveClock.Infrastructure.Security.Tokens.Access.Validator;
using LoveClock.Infrastructure.Security.Tokens.Refresh;
using LoveClock.Infrastructure.Services.LoggedUser;
using LoveClock.Infrastructure.Services.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Oci.Common.Auth;
using Oci.ObjectstorageService;
using System.Reflection;

namespace LoveClock.Infrastructure
{
    public static class DependencyInjectionExtension
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddFluentMigrator(services, configuration);
            AddOracleStorage(services, configuration);
            AddDbContext(services, configuration);
            AddTokens(services, configuration);
            AddPasswordEncripter(services);
            AddRepositories(services);
            AddLoggedUser(services);
        }

        private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.ConnectionString();
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 42));

            services.AddDbContext<LoveClockDbContext>(dbContextOptions =>
            {
                dbContextOptions.UseMySql(connectionString, serverVersion);
            });
        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IUserWriteOnlyRepository, UserRepository>();
            services.AddScoped<IUserReadOnlyRepository, UserRepository>();
            services.AddScoped<IUserUpdateOnlyRepository, UserRepository>();
            services.AddScoped<IUserDeleteOnlyRepository, UserRepository>();

            services.AddScoped<IDedicationWriteOnlyRepository, DedicationRepository>();
            services.AddScoped<IDedicationReadOnlyRepository, DedicationRepository>();
            services.AddScoped<IDedicationUpdateOnlyRepository, DedicationRepository>();

            services.AddScoped<ITokenRepository, TokenRepository>();
        }

        private static void AddFluentMigrator(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.ConnectionString();

            services.AddFluentMigratorCore().ConfigureRunner(options =>
            {
                options.AddMySql8()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(Assembly.Load("LoveClock.Infrastructure")).For.All();
            });
        }

        private static void AddTokens(IServiceCollection services, IConfiguration configuration)
        {
            var expirationTimeMinutes = configuration.GetValue<uint>("Settings:Jwt:ExpirationTimeMinutes");
            var signingKey = configuration.GetValue<string>("Settings:Jwt:SigningKey");

            services.AddScoped<IAccessTokenGenerator>(option => new JwtTokenGenerator(expirationTimeMinutes, signingKey!));
            services.AddScoped<IAccessTokenValidator>(option => new JwtTokenValidator(signingKey!));

            services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        }

        private static void AddLoggedUser(IServiceCollection services) => services.AddScoped<ILoggedUser, LoggedUser>();

        private static void AddPasswordEncripter(IServiceCollection services)
        {
            services.AddScoped<IPasswordEncripter, BCryptNet>();
        }

        private static void AddOracleStorage(IServiceCollection services, IConfiguration configuration)
        {
            var compartmentId = configuration.GetValue<string>("Settings:BlobStorage:Oracle");

            var provider = new ConfigFileAuthenticationDetailsProvider("DEFAULT");

            var objectStorageClient = new ObjectStorageClient(provider);

            services.AddScoped<IBlobStorageService>(connection => new OracleStorageService(objectStorageClient, compartmentId!));
        }
    }
}
