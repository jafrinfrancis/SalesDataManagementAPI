namespace SalesDataManagementAPI.Extensions
{
    public static class Services
    {
        public static IServiceCollection AddSalesDataManagementServices(this IServiceCollection services)
        {
            services.AddScoped<Domain.ICsvDataReader, Domain.CsvDataReader>();
            services.AddScoped<Repository.ISalesRepository, Repository.SalesRepository>();
            services.AddScoped<Domain.IRevenueCalculationService, Domain.RevenueCalculationService>();
            services.AddScoped<Domain.ISalesDataManagementService, Domain.SalesDataManagementService>();
            return services;
        }
    }
}
