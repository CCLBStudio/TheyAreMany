using Sirenix.Utilities;

namespace CCLBStudio.WWW
{
    public class Response
    {
        public bool IsSuccess { get; private set; }
        public string ErrorMessage { get; private set; }
        
        public Response(bool isSuccess, string errorMessage = null)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage.IsNullOrWhitespace() ? string.Empty : errorMessage;
        }
    }
    
    public class Response<T> : Response
    {
        public T Data { get; private set; }
        
        public Response(bool isSuccess, T data = default, string errorMessage = null) : base(isSuccess, errorMessage)
        {
            Data = data;
        }
    }
}