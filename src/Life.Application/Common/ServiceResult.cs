namespace Life.Application.Common
{
    public class ServiceResult
    {
        public bool Success { get; }
        public string Message { get; }

        protected ServiceResult(bool success, string message = null)
        {
            Success = success;
            Message = message ?? string.Empty;
        }

        public static ServiceResult Ok(string message = null) => new ServiceResult(true, message);
        public static ServiceResult Fail(string message) => new ServiceResult(false, message);
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T Data { get; }

        private ServiceResult(T data, bool success, string message = null) 
            : base(success, message)
        {
            Data = data;
        }

        public static ServiceResult<T> Ok(T data, string message = null) => 
            new ServiceResult<T>(data, true, message);
            
        public new static ServiceResult<T> Fail(string message) => 
            new ServiceResult<T>(default, false, message);
    }
}
