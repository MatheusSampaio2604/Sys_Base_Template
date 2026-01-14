using System;
using System.Collections.Generic;
using System.Text;

namespace _2_SERVICES.Configurations
{
    public class GeneralConfigs
    {
        public ApiRoutes? ApiBaseUrl { get; set; }

        public JWTSettings? JWTSettings { get; set; }


    }










    public class ApiRoutes
    {
        public string? ApiBase { get; set; }
        //public string? ProductApi { get; set; }
        //public string? OrderApi { get; set; }
    }

    public class JWTSettings
    {
        public string? SecretKey { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public int ExpiryInMinutes { get; set; }
        public int RefreshTokenExpiryInDays { get; set; }
        public string? Algorithm { get; set; }
    }
}
