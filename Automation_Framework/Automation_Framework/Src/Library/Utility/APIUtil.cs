using RestSharp;
using System.Text;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

namespace Automation_Framework.Src.Library.Utility
{
    public class APIUtil
    {
        private static readonly string FILE_DIRECTORY = "src/test/resources";
        private static readonly string CONFIG_FILE = "api_config.properties";
        static IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        public static string GetProperty(string key)
        {
            string apiUrl = configuration.GetSection("AppConfig:" + key).Value;
            return apiUrl;
        }


        public static RestRequest GivenRequestSpecification(string baseUrl, string accessToken, string pathParamName, string pathParamValue)
        {
            var log = new StringBuilder();
            var request = new RestRequest();

            // set base url
            request = request
                .AddHeader("Authorization", accessToken)
                .AddHeader("Content-Type", "application/json");

            // set path param if exists
            if (!string.IsNullOrEmpty(pathParamName))
            {
                request.Resource = "{" + pathParamName + "}";
                request.AddParameter(pathParamName, pathParamValue, ParameterType.UrlSegment);
            }

            // set header and logs
            return request;
        }

        private static int GetTenantId(string tenant)
        {
            dynamic jsonObject = JsonConvert.DeserializeObject<dynamic>(tenant);
            return Convert.ToInt32(jsonObject["id"]);
        }

        public static void CreateData(string url, string bearerToken, string tenant)
        {
            int tenantId = GetTenantId(tenant);
            var client = new RestClient(url);
            var request = new RestRequest(url, Method.Post);
            request.AddHeader("Authorization", "Bearer " + bearerToken);
            request.AddHeader("X-TenantID", tenantId.ToString());

            var response = client.Execute(request);
            Console.WriteLine($"Post call to create tenant data {tenantId}: {response.StatusCode}");
        }

        public static void DeleteData(string url, string bearerToken, string tenant)
        {
            int tenantId = GetTenantId(tenant);
            var client = new RestClient(url);
            var request = new RestRequest(url, Method.Delete);
            request.AddHeader("Authorization", "Bearer " + bearerToken);
            request.AddHeader("X-TenantID", tenantId.ToString());

            var response = client.Execute(request);
            Console.WriteLine($"Delete call to delete tenant data {tenantId}: {response.StatusCode}");
        }
    }
}
