var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles(); //pozwala uzywac css i js

app.MapRazorPages(); // mapuje strony razor do aplikacji

app.Run();
