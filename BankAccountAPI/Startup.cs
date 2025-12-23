using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using BankAccountAPI.Models;
using BankAccountAPI.Services;
using BankAccountAPI.Builders; // Add this using directive
using Microsoft.EntityFrameworkCore;

namespace BankAccountAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
                services.AddCors(options =>
                    {
                        options.AddPolicy("AllowBankAccountUI",
                            builder => builder
                            .WithOrigins("http://localhost:5074")
                            .AllowAnyMethod()
                            .AllowAnyHeader());
                    });
            services.AddControllers();
            services.AddScoped<IBankAccountService, BankAccountService>();
            services.AddScoped<PrimeService>();

            // Fix the method group conversion error by calling the method properly
            var accounts = AccountCollectionBuilder.Create()
                .AddRandomAccounts(10)
                .Build(); // Make sure to call Build() to get the List<BankAccount>

            // If you're trying to add as a singleton service:
            services.AddSingleton(accounts);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider serviceProvider)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseCors("AllowBankAccountUI");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            var bankAccountService = serviceProvider.GetRequiredService<IBankAccountService>();
            PopulateAccountData(bankAccountService);
        }

        public void PopulateAccountData(IBankAccountService bankAccountService)
        {
            try
            {
                var accounts = AccountCollectionBuilder.Create()
                    .AddRandomAccounts(20)
                    .SimulateTransfers()
                    .Build();

                bankAccountService.InitializeAccounts(accounts);

                Console.WriteLine($"Successfully initialized {accounts.Count} bank accounts");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to populate account data: {ex.Message}");
            }
        }
    }
}