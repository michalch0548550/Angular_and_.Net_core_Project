
namespace EventlyServer
{
    public class Program
    {
        public static void Main(string[] args)
        {


            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy.AllowAnyOrigin()   // 1. מאשר קריאות מכל כתובת בעולם
                          .AllowAnyHeader()   // 2. מאשר לשלוח את כל סוגי ה-Headers (כמו Content-Type)
                          .AllowAnyMethod();  // 3. מאשר את כל סוגי הפעולות (GET, POST, PUT, DELETE)
                });
            });

            
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<Services.EventServices>();
            builder.Services.AddScoped<Repository.EventRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAngular");


            app.UseAuthorization();


            app.MapControllers();

            app.Run();

        }
    }
}
