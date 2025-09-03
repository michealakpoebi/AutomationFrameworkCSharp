using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Automation_Framework.Src.Library.Utility
{
    public class GenerateAccessToken
    {
        public static string AccessToken;

        public static RestResponse fnGenerateAccessToken(string scope)
        {
            var accessTokenUrl = APIUtil.GetProperty("Access_Token_URL");
            var clientId = APIUtil.GetProperty("Client_ID");
            var clientSecret = APIUtil.GetProperty("Client_Secret");

            var client = new RestClient(accessTokenUrl);
            var request = new RestRequest(accessTokenUrl, Method.Post);

            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("grant_type", "client_credentials");
            request.AddParameter("scope", scope);
            request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")));

            RestResponse response = client.Execute(request);

            Console.WriteLine("Status Code: " + (int)response.StatusCode);
            Console.WriteLine("Response: " + response.Content);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception("Invalid response. Please check auth details");
            }

            return response;
        }

        public static string GetAccessToken(string scope)
        {
            var response = fnGenerateAccessToken(scope);
            dynamic jsonResponse = JsonConvert.DeserializeObject(response.Content);
            AccessToken = jsonResponse.access_token;
            return AccessToken;
        }
    }
}
