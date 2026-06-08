using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Runtime.CompilerServices;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



//----------------------------------------------------------
//          NECESSARI PER AUTENTICAZIONE
//----------------------------------------------------------
builder.Services.AddHttpContextAccessor();

builder.Services
    .AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Home/Index";
    });

builder.Services.AddAuthorization();
//---------------------------------------------------------- 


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


//----------------------------------------------------------
//          NECESSARI PER AUTENTICAZIONE
//----------------------------------------------------------
app.UseAuthentication();
app.UseAuthorization();
//----------------------------------------------------------


app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


//------------------------------------------------------------------
// METODO REST PER CREAZIONE CLAIM UTENTE (RETURN URL PER SPID/CIE)
//------------------------------------------------------------------
#region Auth EndPoints
app.MapPost("/account/login", async (HttpContext httpContext) =>
{    
    var form = await httpContext.Request.ReadFormAsync();
    var nome = form["nome"].ToString();
    var cognome = form["cognome"].ToString();
    var codicefiscale = form["codicefiscale"].ToString();
    var dataNascita = form["dataNascita"].ToString();
    
    var claims = new List<Claim>
    {     
        new(ClaimTypes.Name, nome),                
        new(ClaimTypes.Surname, cognome),
        new("https://eid.gov.it", codicefiscale),
        new(ClaimTypes.DateOfBirth, dataNascita) 
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await httpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = false //Il cookie non sarà persistente, si chiuderà quando il browser viene chiuso
                    });     

    return Results.Redirect("/Home/Denuncia");

}).DisableAntiforgery();
#endregion
//------------------------------------------------------------------



app.Run();
