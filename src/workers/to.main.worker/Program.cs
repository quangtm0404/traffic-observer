using Microsoft.EntityFrameworkCore;
using to.main.worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDbContext<TrafficDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseNetTopologySuite()));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
