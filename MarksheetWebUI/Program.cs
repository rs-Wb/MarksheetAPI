var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register HttpClientFactory and configure a named client for our API
builder.Services.AddHttpClient("ApiClient", client =>
{
    // The base address of our backend API
    client.BaseAddress = new Uri("https://localhost:7201/");
});

// --- MODIFICATION 1: Register services for Session State ---
builder.Services.AddDistributedMemoryCache(); // Required to store session data in memory
builder.Services.AddSession(options =>
{
    // Set a timeout for the session.
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    // Make the session cookie essential for the application to function.
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- MODIFICATION 2: Tell the app to use Session State ---
// This must be called before UseAuthorization and MapRazorPages.
app.UseSession();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
