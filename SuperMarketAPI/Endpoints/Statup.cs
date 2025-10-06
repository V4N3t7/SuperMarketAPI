namespace SuperMarketAPI.Endpoints
{
    public static class Statup
    {
        public static void UseEndpoints(this WebApplication app)
        {
         ProductEndpoints.Add(app);
            UserEndpoints.Add(app);
        }
    }
}
