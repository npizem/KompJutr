using System;
using System.Globalization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using KompJutr.Configuration;
using KompJutr.Data;
using KompJutr.ModelBinding;
using KompJutr.Models.Entities;
using KompJutr.Services.Cart;
using KompJutr.Services.Checkout;
using KompJutr.Services.Images;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KompJutr.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKompJutrServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not configured.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/racun/prijava";
            options.AccessDeniedPath = "/racun/dostop-zavrnjen";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        services.AddAntiforgery(options =>
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always);

        services.AddLocalization();
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var culture = CultureInfo.GetCultureInfo("sl-SI");
            options.DefaultRequestCulture = new RequestCulture(culture);
            options.SupportedCultures = [culture];
            options.SupportedUICultures = [culture];
        });

        services.AddOptions<UploadOptions>()
            .Bind(configuration.GetSection(UploadOptions.SectionName));

        var maximumImageSize = configuration.GetValue<long?>(
            "Uploads:MaxImageSizeBytes") ?? 5 * 1024 * 1024;
        services.Configure<FormOptions>(options =>
            options.MultipartBodyLengthLimit = maximumImageSize + 1024 * 1024);

        services.AddScoped<CartService>();
        services.AddScoped<CheckoutService>();
        services.AddScoped<ProductImageService>();

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
                policy.RequireRole(ApplicationRoles.Admin));

        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(
                new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
            options.ModelBinderProviders.Insert(
                0,
                new FlexibleDecimalModelBinderProvider());
            options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
                fieldName => $"Polje {fieldName} mora biti število.");
        });

        return services;
    }
}
