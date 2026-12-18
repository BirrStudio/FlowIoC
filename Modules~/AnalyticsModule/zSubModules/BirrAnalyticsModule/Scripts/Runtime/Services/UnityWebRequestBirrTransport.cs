using System;
using System.Text;
using Modules.AnalyticsModule.BirrAnalyticsModule.Data.ValueObjects;
using UnityEngine.Networking;

namespace Modules.AnalyticsModule.BirrAnalyticsModule.Services
{
    /// <summary>The POST through UnityWebRequest; its completed callback runs on the main thread.</summary>
    public class UnityWebRequestBirrTransport : IBirrTransport
    {
        private readonly int _timeoutSeconds;

        public UnityWebRequestBirrTransport(int timeoutSeconds) => _timeoutSeconds = timeoutSeconds;

        public void Post(string url, string json, Action<BirrPostResultVO> done)
        {
            var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = _timeoutSeconds
            };
            request.SetRequestHeader("Content-Type", "application/json");

            request.SendWebRequest().completed += _ =>
            {
                // A status the server sent counts even when Unity calls it an error (413, 429);
                // no status at all is the network's failure.
                int status = request.result == UnityWebRequest.Result.ConnectionError ? 0 : (int) request.responseCode;
                string body = request.downloadHandler?.text ?? string.Empty;
                request.Dispose();
                done(new BirrPostResultVO(status, body));
            };
        }
    }
}
