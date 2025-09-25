using Double_V_Partner_Facturacion.AuxTools.Middleware;
using Double_V_Partner_Facturacion.AuxTools.SqlServices.SqlInicializer;
using Double_V_Partner_Facturacion.IRepositories;
using Double_V_Partner_Facturacion.IRepositories.Invoice;
using Double_V_Partner_Facturacion.IRepositories.Product;
using Double_V_Partner_Facturacion.Repositories.Clients;
using Double_V_Partner_Facturacion.Repositories.Invoices;
using Double_V_Partner_Facturacion.Repositories.Products;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!.ToString();
builder.Services.AddSingleton(connectionString);



builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IProductRepository, ProductsRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (!string.IsNullOrEmpty(connectionString))
{
    // Get the logger from the service provider
    var logger = app.Services.GetRequiredService<ILogger<DataBaseInitializer>>();

    // Pass both the connection string and the logger to the initializer
    var dbInitializer = new DataBaseInitializer(connectionString, logger);
    await dbInitializer.InitializeAsync();
}
app.UseMiddleware<ExceptionResultMiddlewareHandler>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
