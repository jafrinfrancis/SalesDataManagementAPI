using SalesDataManagementAPI.DataTranser;
using SalesDataManagementAPI.Repository;

namespace SalesDataManagementAPI.Domain
{
    public interface IRevenueCalculationService
    {
        decimal CalculateRevenueByCategory(DateFilter filter, string category);
        decimal CalculateRevenueByProduct(DateFilter filter, string productId);
        decimal CalculateRevenueByRegion(DateFilter filter, string region);
        decimal CalculateTotalRevenue(DateFilter filter);
    }
    public class RevenueCalculationService : IRevenueCalculationService
    {
        private readonly ISalesRepository _repository;
        public RevenueCalculationService(ISalesRepository repository)
        {
            _repository = repository;
        }

        public decimal CalculateTotalRevenue(DateFilter filter)
        {
            var revenue = _repository.GetRevenue(filter.StartDate, filter.EndDate);
            return revenue;
        }

        public decimal CalculateRevenueByProduct(DateFilter filter, string productId)
        {
            var revenue = _repository.GetRevenueByProduct(filter.StartDate, filter.EndDate, productId);
            return revenue;
        }

        public decimal CalculateRevenueByCategory(DateFilter filter, string category)
        {
            var productIds = _repository.GetProductIdsByCategory(category);
            var revenue = _repository.GetRevenueByProductIds(filter.StartDate, filter.EndDate, productIds);
            return revenue;
        }

        public decimal CalculateRevenueByRegion(DateFilter filter, string region)
        {
            var revenue = _repository.GetRevenueByRegion(filter.StartDate, filter.EndDate, region);
            return revenue;
        }
    }
}
