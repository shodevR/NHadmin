namespace NHBackendMigration
{
    public class SessionMiddlewares
    {
        private readonly RequestDelegate _next;

        public SessionMiddlewares(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.ToString();

            // Exclude login-related requests from checks
            if (!path.Contains("/Login") && !path.Contains("/Login/Logins"))
            {
                var session = context.Session;
                string isLoggedIn = session.GetString("IsLoggedIn");
                string accessName = session.GetString("AccessName");

                if (string.IsNullOrEmpty(isLoggedIn) || isLoggedIn != "1")
                {
                    // Redirect to login if not logged in
                    context.Response.Redirect("/Login/Logins");
                    return;
                }
                else if (string.IsNullOrEmpty(accessName))
                {
                    // Clear session and redirect to login
                    session.Clear();
                    context.Response.Redirect("/Login/Logins");
                    return;
                }
            }

            await _next(context);
        }
    }
}
