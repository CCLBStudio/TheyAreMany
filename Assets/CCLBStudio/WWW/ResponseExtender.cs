using UnityEngine;

namespace CCLBStudio.WWW
{
    public static class ResponseExtender
    {
        public static Response<T> ThrowIfError<T>(this Response<T> response)
        {
            return response.IsSuccess ? response : throw new System.Exception(response.ErrorMessage);
        }
        
        public static async Awaitable<Response<T>> ThrowIfError<T>(this Awaitable<Response<T>> request)
        {
            return (await request).ThrowIfError();
        }
        
        public static async Awaitable<T> ParsedData<T>(this Awaitable<Response<T>> request)
        {
            return (await request).Data;
        }
    }
}