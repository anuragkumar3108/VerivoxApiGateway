using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Values;
using System.Net;
using System.Security.Cryptography.X509Certificates;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("configuration.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("https://localhost:3000")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
});


builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ConfigureEndpointDefaults(listenOptions =>
    {
        //Uncomment this when u are directly running apigateway 
        //listenOptions.UseHttps("C:\\Users\\Anurag\\Documents\\CustomerFeedbackForm\\FeedbackForm\\VeriVoxApiGateway\\cert\\ApiGatewaySslCertificate.pfx", "password");

        //Uncomment this when u r running from docker
        listenOptions.UseHttps("/https/ApiGatewaySslCertificate.pfx", "password");
    });
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.UseRouting();

app.UseCors(MyAllowSpecificOrigins); 


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

await app.UseOcelot(); 

app.Run();
