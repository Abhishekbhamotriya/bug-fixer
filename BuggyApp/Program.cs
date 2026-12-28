using BuggyApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CustomerService>();
var app = builder.Build();

var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

var token = builder.Configuration["BugWebhookToken"];
if (!string.IsNullOrEmpty(token))
    http.DefaultRequestHeaders.Add("X-Bug-Token", token);

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var url = app.Configuration["BugWebhookUrl"];
        if (!string.IsNullOrEmpty(url))
        {
            try
            {
                var response = await http.PostAsJsonAsync(url, new
                {
                    type = ex.GetType().Name,
                    message = ex.Message,
                    stackTrace = ex.StackTrace,
                    path = context.Request.Path.Value
                });
                app.Logger.LogInformation("Bug report sent: {Status}", response.StatusCode);
            }
            catch (Exception sendError)
            {
                app.Logger.LogWarning(sendError, "Could not report the bug");
            }
        }
        throw;
    }
});

app.MapGet("/customers/{id:int}/city",
    (int id, CustomerService service) => service.GetCity(id));

app.Run();