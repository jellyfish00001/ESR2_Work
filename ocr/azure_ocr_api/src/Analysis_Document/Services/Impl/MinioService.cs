using azure_ocr_api.src.Analysis_Document.Services;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace Analysis_Document.Services.Impl
{
    public class MinioService : IMinioService
    {
        private readonly IMinioClient? _minioClient;
        private readonly string _bucketName;

/**
            * Constructor to initialize Minio client with configuration settings.
            * @param configuration The configuration containing Minio settings.
            * @throws InvalidEndpointException if the Minio configuration is missing or invalid.
            */  
        public MinioService(IConfiguration configuration)
        {
            var endpoint = configuration["Minio:Endpoint"];
            var accessKey = configuration["Minio:AccessKey"];
            var secretKey = configuration["Minio:SecretKey"];
            _bucketName = configuration["Minio:BucketName"];

            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidEndpointException("MinIO configuration is missing or invalid.");
            }
            try
            {

                _minioClient = new MinioClient()
                    .WithEndpoint(endpoint)
                    .WithCredentials(accessKey, secretKey)
                    .WithSSL()
                    .Build();
            }
            catch (Minio.Exceptions.InvalidEndpointException ex)
            {
                Console.WriteLine($"InvalidEndpointException: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        public async Task<string> UploadStreamFileAsync(string objectName, Stream stream)
        {
            if (_minioClient == null)
            {
                throw new InvalidOperationException("Minio client is not initialized .");
            }
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithStreamData(stream)
                .WithObject(objectName)
                .WithObjectSize(stream.Length)
                .WithContentType("application/octet-stream");
            await _minioClient.PutObjectAsync(putObjectArgs);
            return objectName;
        }
        public async Task<string> UploadFileAsync(string objectName, IFormFile file)
        {
            if (_minioClient == null)
            {
                throw new InvalidOperationException("Minio client is not initialized.");
            }
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName)
                .WithContentType(file.ContentType)
                .WithStreamData(file.OpenReadStream())
                .WithObjectSize(file.Length);
            await _minioClient.PutObjectAsync(putObjectArgs);
            return objectName;
        }


        public async Task<string> GetFileAsync(string objectName)
        {
            string result = string.Empty;
            int startIndex=objectName.IndexOf(_bucketName + "/");
            if (startIndex != -1)
            {
                objectName = objectName.Substring(startIndex + _bucketName.Length + 1);
            }
            if (_minioClient == null)
            {
                throw new InvalidOperationException("Minio client is not initialized.");
            }

            var stream = new MemoryStream();
            try
            {
                await _minioClient.GetObjectAsync(new GetObjectArgs()
                    .WithBucket(_bucketName)
                    .WithObject(objectName)
                    .WithCallbackStream(s => s.CopyTo(stream)));
                stream.Position = 0;
                result=Convert.ToBase64String(stream.ToArray());
                return result;
            }
            catch (Minio.Exceptions.ObjectNotFoundException ex)
            {
                // Log the exception or inform the client
                Console.WriteLine($"Object not found: {objectName} in bucket: {_bucketName}");
                throw;
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }


        public async Task RemoveFileAsync(string objectName)
        {
            var removeObjectArgs = new RemoveObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName);
            if (_minioClient == null)
            {
                throw new InvalidOperationException("Minio client is not initialized.");
            }
            await _minioClient.RemoveObjectAsync(removeObjectArgs);
        }
    }
}