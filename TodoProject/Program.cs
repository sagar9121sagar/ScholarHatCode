

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using Todoproject.Services.Concrete;
using Todoproject.Services.Contracts;
using Todoproject.Services.Uitls;
using TodoProject.Domain;
using TodoProject.Repositories.Repositories.Concrete;
using TodoProject.Repositories.Repositories.Contracts;
using System.Text;
namespace TodoProject
{
    public class Program
    {
        // always Mail is the entry file or startup point.
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            /*Step 5 : for database
             *          saying we are using SQL server 
             *          Run migrations using => Add-Migration anyName  and Update-Database
             * 
             * we will observer thyat all the string are MAX and the name witgh ID as primary key 
             *          So create a config folder in DB context as CONFIGURATIONS and Check step:6
             *          
             */
            builder.Services.AddDbContext<TodoDbcontext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("LocalDb"));
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddAuthorization(); // JWT -- middle were

            //DI
            builder.Services.AddSingleton<TokenGenerator>();

            builder.Services.AddTransient<ITodoService, TodoService>();
            builder.Services.AddTransient<IUserService, UserService>();

            builder.Services.AddTransient<ITodoRepository, TodoRepository>();
            builder.Services.AddTransient<IUserRepository, UserRepository>();
         

            //Authenticationuse -- for JWT
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options=>
                {
                    //same values which we have defined in config file for JWT generation
                    //Token Expecting part 
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secerate"]!)),
                        // encidng will be sae which use for tioken generation 
                        ValidIssuer = builder.Configuration["JWT:Issuer"],
                        ValidAudience = builder.Configuration["JWT:Audience"],
                        ClockSkew = TimeSpan.Zero
                    };
                    // used to validate user
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.UseAuthorization(); // JWTtoken
            app.UseAuthorization(); // JWT token

            app.Run();
        }
    }
}
