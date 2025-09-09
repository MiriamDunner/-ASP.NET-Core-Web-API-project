namespace clothes_project.Middlewares
{
    public class ToolLateMiddlewares
    {
        private readonly RequestDelegate _next;
        public ToolLateMiddlewares(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var currentTime = DateTime.Now.TimeOfDay;

            var start = new TimeSpan(14, 0, 0);
            var end = new TimeSpan(16, 0, 0);
            if (!(currentTime >= start && currentTime <= end))
            {
                Console.WriteLine("the sale is close");
                return;
            }
            Console.WriteLine("welcome");
            await _next(context);
        }
    }
}
