using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;
using JWT;
using JWT.Algorithms;
using JWT.Serializers;

namespace Gabriels.CRM.LeadManagement
{
    public class JsonWebToken
    {
        //nuget package 
        //examples are found on https://github.com/jwt-dotnet/jwt
        public static string GenerateToken(string userId)
        {
            var utc0 = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            var issueTime = DateTime.Now.ToUniversalTime();           
            var iat = (int)issueTime.Subtract(utc0).TotalSeconds;
            var exp = (int)issueTime.AddMinutes(55).Subtract(utc0).TotalSeconds; //60 minutes - we add 55 - to be safe

            var payload = new Dictionary<string, object>
            {
                { "provider", "Town" },
                { "agentId", userId },
                { "expiration", exp }
            };
            var secret = "akpQ8KwB4NSymGuZ2kLqevrkM7AVXsmn";

            IJwtAlgorithm algorithm = new HMACSHA256Algorithm();
            IJsonSerializer serializer = new JsonNetSerializer();
            IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
            IJwtEncoder encoder = new JwtEncoder(algorithm, serializer, urlEncoder);

            #region decode example
            //or we can use it to decode if we will use it on our side
            /*IDateTimeProvider provider = new UtcDateTimeProvider();
            IJwtValidator validator = new JwtValidator(serializer, provider);
            IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder);
            
            var temp = decoder.DecodeToObject<IDictionary<string, object>>("eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJwcm92aWRlciI6IlRvd24iLCJhZ2VudElkIjo5NzI2NiwiZXhwaXJhdGlvbiI6MTQ3MjE0OTE1M30.g-BHNGN2-bhuFdfs2bjnR2TTEXV8ycpGHU-clTBBAww", secret, false);
            var d = temp["expiration"];*/
            #endregion

            var token = encoder.Encode(payload, secret);
            return token;            

        }
    }

}