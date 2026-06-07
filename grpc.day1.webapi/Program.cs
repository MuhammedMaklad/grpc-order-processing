using grpc.day1.webapi.Services;

namespace grpc.day1.webapi
{
  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // Add services to the container.

      builder.Services.AddControllers();
      builder.Services.AddCors(opt => opt.AddPolicy("All", p =>
                   p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
                   .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding")));
      
      builder.Services.AddGrpc();
      builder.Services.AddGrpcReflection();

      var app = builder.Build();

      // Configure the HTTP request pipeline.

      app.UseHttpsRedirection();

      app.UseAuthorization();

      app.UseCors();
      app.UseGrpcWeb(new GrpcWebOptions { DefaultEnabled = true });
      app.MapGrpcService<OrderServiceImplementation>().RequireCors("All");
      app.MapGrpcReflectionService();
      app.MapControllers();

      app.Run();
    }
  }
}
