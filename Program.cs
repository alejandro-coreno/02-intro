using _02_intro.Services;
using _02_intro.Services.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Creacion de servicios para poder realizar la inyeccion de dependencias
// Agregamos el servicio del repositorio de proyectos a la coleccion de servicios
// Esto permite que el controlador HomeController pueda recibir una instancia de IProyectoRepo a traves de su constructor
// Por lo cual podemos utilizar la implementacion ProyectosRepo para obtener los proyectos en el controlador
builder.Services.AddTransient<IProyectoRepo, ProyectosRepo>();

// Agregamos los servicios para demostrar los diferentes tipos de ciclo de vida de los servicios
builder.Services.AddTransient<ServicioTransitorio1>();
builder.Services.AddScoped<ServicioDelimitado1>();
builder.Services.AddSingleton<ServicioUnico1>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
