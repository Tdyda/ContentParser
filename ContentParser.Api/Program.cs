using ContentParser.Api.Host;

var builder = WebApplication.CreateBuilder(args);

builder.AddServices();

var app = builder.Build();

app.UsePipeline();
app.Run();