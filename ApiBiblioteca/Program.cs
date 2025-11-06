using ApiBiblioteca.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//agregar servicios:
builder.Services.AddRazorPages();

//hacer uso del servicio
//UseSqlServer proveedor de la base de datos
builder.Services.AddDbContext<ApplicationDBContextCRM>(opciones =>
opciones.UseSqlServer("name=DefaultConnection"));

//agregar el automapper al contenedor de servicios
//typeof: para que automapper busque sus perfiles de mapeo dentro del proyecto
builder.Services.AddAutoMapper(typeof(Program));

// Habilitación de CORS
// Este es un comentario que indica la sección del código que configura las políticas de CORS.

builder.Services.AddCors(options =>
// Se utiliza el objeto 'builder' para acceder a la colección de servicios de la aplicación y se llama al método 'AddCors' para añadir la configuración de CORS.

{
    options.AddPolicy("NuevaPolitica", app =>
    // Se define una nueva política de CORS con el nombre "NuevaPolitica".

    {
        app.AllowAnyOrigin() //permitir cualquier origen
        // La aplicación permitirá solicitudes desde cualquier origen (dominio).

        .AllowAnyHeader() //permitir cualquier cabecera
        // La aplicación permitirá cualquier tipo de cabecera en las solicitudes HTTP.

        .AllowAnyMethod(); //permitir cualquier método
        // La aplicación permitirá cualquier método HTTP (GET, POST, PUT, DELETE, etc.).

    });
});


//servicio para el interprete json
builder.Services.AddControllers().AddNewtonsoftJson(opciones =>
opciones.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore); 

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Aquí se activa la política de CORS.
app.UseCors("NuevaPolitica");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
