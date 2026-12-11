using DemoVS;

// configuração Buider
var builder = WebApplication.CreateBuilder(args);

// configuração do Pipeline
builder.AddSerilog();

builder.Services.AddControllersWithViews();

//Middlewares
//Services 

// configuração da App

var app = builder.Build();

app.UseLogTempo();

// configuração de comportamentos da app

app.MapGet("/", () => "Hello World!"); 

// mapear outra rota teste
app.MapGet("/teste", () =>
{
    Thread.Sleep(1500);  // verificar o log 
    return "Teste 2";
}); 

app.Run();
