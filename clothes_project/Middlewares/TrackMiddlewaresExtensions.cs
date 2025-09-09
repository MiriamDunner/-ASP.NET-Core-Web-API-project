namespace clothes_project.Middlewares
{
    public static class TrackMiddlewaresExtensions
    {
        public static IApplicationBuilder UseTooLaete(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ToolLateMiddlewares>();
        }
    }
}