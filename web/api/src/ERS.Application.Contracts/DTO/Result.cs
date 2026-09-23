namespace ERS.DTO
{
    public class Result<T>
    {
        public int status { get; set; } = 1;
        public string message { get; set; }
        public T data { get; set; }
        public int total { get; set; }
    }

    public class ResultHelper
    {
        public static Result<T> Success<T>(T data, string message = "Success", int total = 0)
        {
            var result = new Result<T>
            {
                status = 1,
                message = message,
                total = total,
                data = data 
            };
            return result;
        }

        public static Result<T> Error<T>(Result<T> result, string message = "Error")
        {
            result.status = 2;
            result.message = message;
            return result;
        }

        public static Result<T> SystemError<T>(Result<T> result, string message = "SystemError")
        {
            result.status = 3;
            result.message = message;
            return result;
        }
    }
}

