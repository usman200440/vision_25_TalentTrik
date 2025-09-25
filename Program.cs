using Microsoft.AspNetCore.Mvc;
using Vision_2025__GigHire_.Models;

namespace Vision_2025__GigHire_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<GigHireContext>();
            builder.Services.AddMvc(options =>
            {
                options.Filters.Add(new ResponseCacheAttribute
                {
                    Location = ResponseCacheLocation.None,
                    NoStore = true
                });
            });
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddHttpClient();
            var app = builder.Build();


            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();


            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Admin}/{action=Index}/{id?}");

            app.Run();
        }
    }
}