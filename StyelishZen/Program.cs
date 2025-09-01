using StyelishZen.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<IEmailSender, SendEmail>();

// Add services to the container.
builder.Services.AddRazorPages();


//session data
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Enable static file serving (e.g., for videos, images, etc.)
app.UseStaticFiles();
app.UseRouting();

app.UseSession();


app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
