using LoveClock.Domain.Entities;
using LoveClock.Domain.Services.Storage;
using Oci.ObjectstorageService;
using Oci.ObjectstorageService.Models;
using Oci.ObjectstorageService.Requests;
using Oci.ObjectstorageService.Responses;

namespace LoveClock.Infrastructure.Services.Storage
{
    public class OracleStorageService : IBlobStorageService
    {
        private readonly ObjectStorageClient _client;
        private readonly string _compartmentId;
        private readonly string _namespaceName;

        public OracleStorageService(ObjectStorageClient client, string compartmentId)
        {
            _client = client;
            _compartmentId = compartmentId;
            _namespaceName = GetNamespaceName();
        }

        public async Task Upload(User user, Stream file, string fileName)
        {
            var bucketName = user.UserIdentifier.ToString();

            await CreateBucketIfNotExists(bucketName);

            var uploadRequest = new PutObjectRequest
            {
                NamespaceName = _namespaceName,
                BucketName = bucketName,
                ObjectName = fileName,
                PutObjectBody = file
            };

            await _client.PutObject(uploadRequest);
        }
        public async Task<string> GetFileUrl(User user, string fileName)
        {
            var bucketName = user.UserIdentifier.ToString();

            try
            {
                var response = await _client.CreatePreauthenticatedRequest(new CreatePreauthenticatedRequestRequest
                {
                    NamespaceName = _namespaceName,
                    BucketName = bucketName,
                    CreatePreauthenticatedRequestDetails = CreateRequestDetails(fileName)
                });

                return GenerateObjectUrl(response);
            }
            catch
            {
                return string.Empty;
            }
        }

        public async Task Delete(User user, string fileName)
        {
            var bucketName = user.UserIdentifier.ToString();

            var request = new DeleteObjectRequest
            {
                NamespaceName = _namespaceName,
                BucketName = bucketName,
                ObjectName = fileName
            };

            await _client.DeleteObject(request);
        }

        public async Task DeleteAllPars(string bucketName)
        {
            var listRquest = new ListPreauthenticatedRequestsRequest
            {
                NamespaceName = _namespaceName,
                BucketName = bucketName
            };

            var listResponse = await _client.ListPreauthenticatedRequests(listRquest);

            foreach (var parSummary in listResponse.Items)
            {
                var deleteRequest = new DeletePreauthenticatedRequestRequest
                {
                    NamespaceName = _namespaceName,
                    BucketName = bucketName,
                    ParId = parSummary.Id
                };
                
                await _client.DeletePreauthenticatedRequest(deleteRequest);
            }
        }

        public async Task DeleteBucket(Guid userIdentifier)
        {
            var bucketName = userIdentifier.ToString();

            await DeleteAllPars(bucketName);

            var request = new DeleteBucketRequest
            {
                NamespaceName = _namespaceName,
                BucketName = bucketName,
            };

            await _client.DeleteBucket(request);
        }

        private async Task CreateBucketIfNotExists(string bucketName)
        {
            try
            {
                var getRequest = new GetBucketRequest
                {
                    NamespaceName = _namespaceName,
                    BucketName = bucketName
                };

                await _client.GetBucket(getRequest);
            }
            catch
            {
                var createRequest = new CreateBucketRequest
                {
                    NamespaceName = _namespaceName,
                    CreateBucketDetails = new CreateBucketDetails
                    {
                        Name = bucketName,
                        CompartmentId = _compartmentId,
                        PublicAccessType = CreateBucketDetails.PublicAccessTypeEnum.NoPublicAccess
                    }
                };

                await _client.CreateBucket(createRequest);
            }
        }

        private string GetNamespaceName()
        {
            return _client.GetNamespace(new GetNamespaceRequest()).Result.Value;
        }

        private static string GenerateObjectUrl(CreatePreauthenticatedRequestResponse response)
        {
            return $"https://objectstorage.sa-saopaulo-1.oraclecloud.com{response.PreauthenticatedRequest.AccessUri}";
        }

        private static CreatePreauthenticatedRequestDetails CreateRequestDetails(string fileName)
        {
            return new CreatePreauthenticatedRequestDetails
            {
                Name = $"PAR-{fileName}",
                ObjectName = fileName,
                AccessType = CreatePreauthenticatedRequestDetails.AccessTypeEnum.ObjectRead,
                TimeExpires = DateTime.UtcNow.AddMinutes(10),
            };
        }
    }
}
