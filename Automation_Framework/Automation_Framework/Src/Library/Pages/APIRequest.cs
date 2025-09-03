using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using Automation_Framework.Src.Library.Utility;

namespace Automation_Framework.Src.Library.Pages
{
    public class APIRequest
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(APIRequest));
        public static string AccessTokenGenerationSkipped;
        private static string Scope;
        private static string BaseUrl;
        private static string EndPoint;

        public static RestResponse RunPostAPICall(object payload)
        {
            return RunPostAPICall(payload, string.Empty, string.Empty);
        }

        public static RestResponse RunPostAPICall(object payload, string pathParamName, string pathParamValue)
        {
            DefineRequest(payload);
            string accessToken;
            if (!string.IsNullOrEmpty(AccessTokenGenerationSkipped) && AccessTokenGenerationSkipped.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                accessToken = string.Empty;
            }
            else
            {
                accessToken = GenerateAccessToken.GetAccessToken(Scope);
            }

            var request = new RestRequest(EndPoint, Method.Post)
                .AddJsonBody(payload)
                .AddHeader("Authorization", accessToken);

            if (!string.IsNullOrEmpty(pathParamName) && !string.IsNullOrEmpty(pathParamValue))
            {
                request.AddUrlSegment(pathParamName, pathParamValue);
            }

            var client = new RestClient(BaseUrl);
            var response = client.Execute(request);

            logger.Info($"API Post Request Status Code = {response.StatusCode}");
            logger.Info($"API Response for Post Request = {response.Content}");

            return response;
        }

        public static RestResponse CheckAPIRunningStatus(object payload)
        {
            DefineRequest(payload);
            var client = new RestClient(BaseUrl);
            var request = new RestRequest(BaseUrl,Method.Head);

            var response = client.Execute(request);

            return response;
        }

        private static void DefineRequest(object payload)
        {
            switch (payload.GetType().Name)
            {
                case "CreateUser":
                    BaseUrl = APIUtil.GetProperty("createUserBaseUrl");
                    EndPoint = APIUtil.GetProperty("createUserEndpoint");
                    break;
                default:
                    throw new ArgumentException(payload.GetType().Name);
            }
        }
    }
}
