using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using NetGearLTE.Library;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

var app = WebApplication.CreateBuilder(args).Build();

string url = app.Configuration["Settings:netgear:url"];
string password = app.Configuration["Settings:netgear:password"];
if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(password))
{
    Log.Fatal("Set Settings__netgear__url and Settings__netgear__password");
    return 1;
}

var client = new Client(url, password);
var oneAtATime = new object();

app.MapGet("/", () => "NetGear LTE exporter. Metrics are at /metrics");
app.MapGet("/metrics", () =>
{
    Model model = null;
    lock (oneAtATime)
    {
        try
        {
            model = client.GetModel();
        }
        catch (Exception ex)
        {
            Log.Error("Could not read the modem: {Message}", ex.Message);
        }
    }

    return Results.Text(PrometheusText.Format(model), "text/plain; version=0.0.4; charset=utf-8");
});

app.Run();
return 0;
