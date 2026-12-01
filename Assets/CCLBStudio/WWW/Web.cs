using System;
using UnityEngine;
using UnityEngine.Networking;

namespace CCLBStudio.WWW
{
    public static class Web
    {
        public static async Awaitable<Response<T>> Get<T>(string url)
        {
            try
            {
                var request = UnityWebRequest.Get(url);
                await request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var data = JsonUtility.FromJson<T>(request.downloadHandler.text);
                    return new Response<T>(true, data);
                }
                else
                {
                    return new Response<T>(false, default, request.error);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                throw;
            }

        }
        
        public static async Awaitable<Response<T>> Post<T>(string url, object body)
        {
            try
            {
                var jsonBody = JsonUtility.ToJson(body);
                var request = UnityWebRequest.PostWwwForm(url, jsonBody);
                byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                
                await request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var data = JsonUtility.FromJson<T>(request.downloadHandler.text);
                    return new Response<T>(true, data);
                }
                else
                {
                    return new Response<T>(false, default, request.error);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                throw;
            }
        }
    }
}
