
using GameStore.Api.DTOS;
using GameStore.Api.EndPoints;

namespace GameStore.Api
{
    

    public class Program
    {
        public static void Main(string[] args)

        {

            const string EndpointName = "GetGame";
            var builder = WebApplication.CreateBuilder(args);
             
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddValidation();
            var app = builder.Build();
            app.UseSwagger();
            app.UseSwaggerUI();


            app.UseHttpsRedirection();


            app.MapGameEndpoints();

            app.MapGet("/", () => "Hello");

            app.Run();
        }
    }
}
