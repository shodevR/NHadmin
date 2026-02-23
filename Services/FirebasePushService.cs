using Google.Apis.Auth.OAuth2;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

namespace NHBackendMigration.Services
{
    public class FirebasePushService
    {
        private readonly string _projectId = "nextholidays-c7edc";
        private readonly string _serviceAccountFile = "App_Data/firebase-key.json"; //  Update the path as needed

        public async Task<string> SendPushNotificationAsync(string fcmToken, string title, string body)
        {
            
            var credential = GoogleCredential.FromFile(_serviceAccountFile)
                .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");

            var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();

            var message = new
            {
                message = new
                {
                    token = fcmToken,
                    notification = new
                    {
                        title = title,
                        body = body
                    },
                    android = new
                    {
                        priority = "high",
                        notification = new
                        {
                            sound = "default"
                        }
                    }
                }
            };

            var jsonMessage = JsonSerializer.Serialize(message);

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri($"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send"),
                Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
