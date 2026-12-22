namespace Dragon.API.Helper
{
    /// <summary>
    /// A static class for API routes.
    /// </summary>
    public static class ApiRoutes
    {
        public struct Health
        {
            public const string Ping = "/api/ping";
            public const string PingSecured = "/api/ping/secured";
        }

        public struct User
        {
            public struct Authentication
            {
                public const string Register = "/api/user/register";
                public const string Login = "/api/user/login";
                public const string Delete = "/api/user/delete";
            }
        }

        public struct Ticket
        {
            public const string Create = "/api/ticket/create";
            public const string Update = "/api/ticket/update";
            public const string Delete = "/api/ticket/delete";

            public struct Get
            {
                public const string All = "/api/ticket/all";
                public const string ById = "/api/ticket/id";
                public const string ByName = "/api/ticket/name";
            }

        }
    }
}
