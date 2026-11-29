using RoomBooking2.WebAPI;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddFeatureServices();

WebApplication app = builder.Build();
app.UseHttpsRedirection();
app.UseFeatureMiddlewares();
app.MapFeatureEndpoints();
await app.RunAsync();