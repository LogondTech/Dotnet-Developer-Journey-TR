var app = WebApplication.Create(args);
app.MapGet("/health",()=>Results.Ok());
app.MapGet("/stock/{id:int}", IResult (int id) => id==1 ? Results.Ok(new {id,available=10}) : Results.NotFound());
app.Run();
