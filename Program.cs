using Microsoft.EntityFrameworkCore;
using web_Api_Task;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
string dbPassword = builder.Configuration["dbPassword"];
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection").Replace("DBpassword",dbPassword)));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/healthCheck", () => "the server is runing");
app.MapGet("/dogs", async (ApplicationDbContext context) =>await context.Dogs.ToListAsync());
app.MapPost("/dogs", async (ApplicationDbContext context,Dog dog) => {
    await context.Dogs.AddAsync(dog);
    await context.SaveChangesAsync();
    return Results.Created($"/dogs/{dog.Id}", dog);
    });
app.MapGet("/dogs/{id}", async (ApplicationDbContext context, int Id) => await context.Dogs.FirstOrDefaultAsync(d=>d.Id ==Id));
app.MapPut("/dogs/{id}", async (ApplicationDbContext context, Dog update , int Id) =>
{
    Dog? dog = await context.Dogs.FirstOrDefaultAsync(p => p.Id == Id);
    if(dog != null)
    {
        dog.Name = update.Name;
        dog.breed = update.breed;
        dog.gender = update.gender;
        dog.age = update.age;
        await context.SaveChangesAsync();
        return Results.NoContent();
    }
    return Results.NotFound();
} );
app.MapDelete("/dogs/{id}", async (ApplicationDbContext context, int Id) =>
{
    Dog? dog = await context.Dogs.FirstOrDefaultAsync(p => p.Id == Id);
    if (dog is null) return Results.NotFound();
    context.Dogs.Remove(dog);
    await context.SaveChangesAsync();
    return Results.Ok();
} );
app.Run();