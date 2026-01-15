using SalesDataManagementAPI.Models;
using System.Collections.Generic;

namespace SalesDataManagementAPI.Repository
{
    public interface ISalesRepository
    {
        void AddCustomers(IEnumerable<CustomerInfo> customers);
        void AddOrders(IEnumerable<OrderInfo> orders);
        void AddProducts(IEnumerable<ProductInfo> products);
        IEnumerable<CustomerInfo> GetCustomersByIds(IEnumerable<string> ids);
        IEnumerable<OrderInfo> GetOrdersByIds(IEnumerable<string> ids);
        List<string> GetProductIdsByCategory(string category);
        IEnumerable<ProductInfo> GetProductsByIds(IEnumerable<string> ids);
        decimal GetRevenue(DateTime startDate, DateTime endDate);
        decimal GetRevenueByProduct(DateTime startDate, DateTime endDate, string productId);
        decimal GetRevenueByProductIds(DateTime startDate, DateTime endDate, List<string> productIds);
        decimal GetRevenueByRegion(DateTime startDate, DateTime endDate, string region);
        void ModifyCustomers(IEnumerable<CustomerInfo> customers);
        void ModifyOrders(IEnumerable<OrderInfo> orders);
        void ModifyProducts(IEnumerable<ProductInfo> products);
    }
    public class SalesRepository : ISalesRepository
    {
        private readonly SalesContext _context;
        public SalesRepository(SalesContext context)
        {
            _context = context;
        }

        public IEnumerable<CustomerInfo> GetCustomersByIds(IEnumerable<string> ids)
        {
            return _context.Customers.Where(x=>ids.Contains(x.CustomerId)).ToList();
        }
        public IEnumerable<ProductInfo> GetProductsByIds(IEnumerable<string> ids)
        {
            return _context.Products.Where(x => ids.Contains(x.ProductId)).ToList();
        }
        public IEnumerable<OrderInfo> GetOrdersByIds(IEnumerable<string> ids)
        {
            return _context.Orders.Where(x => ids.Contains(x.OrderId)).ToList();
        }

        public void AddCustomers(IEnumerable<CustomerInfo> customers)
        {
            _context.Customers.AddRange(customers);
            _context.SaveChanges();
        }

        public void ModifyCustomers(IEnumerable<CustomerInfo> customers)
        {
            _context.Customers.UpdateRange(customers);
            _context.SaveChanges();
        }

        public void AddProducts(IEnumerable<ProductInfo> products)
        {
            _context.Products.AddRange(products);
            _context.SaveChanges();
        }

        public void ModifyProducts(IEnumerable<ProductInfo> products)
        {
            _context.Products.UpdateRange(products);
            _context.SaveChanges();
        }

        public void AddOrders(IEnumerable<OrderInfo> orders)
        {
            _context.Orders.AddRange(orders);
            _context.SaveChanges();
        }

        public void ModifyOrders(IEnumerable<OrderInfo> orders)
        {
            _context.Orders.UpdateRange(orders);
            _context.SaveChanges();
        }

        public decimal GetRevenue(DateTime startDate, DateTime endDate)
        {
            var totalRevenue = _context.Orders
                .Where(o => o.DateOfSale >= startDate && o.DateOfSale <= endDate)
                .Sum(o => (o.QuantitySold * o.ShippingCost) - o.Discount);
            return totalRevenue;
        }

        public List<string> GetProductIdsByCategory(string category)
        {
            return _context.Products.Where(p => p.Category == category).Select(x=>x.ProductId).ToList();
        }

        public decimal GetRevenueByProduct(DateTime startDate, DateTime endDate, string productId)
        {
            var totalRevenue = _context.Orders
                .Where(o => o.ProductId == productId && o.DateOfSale >= startDate && o.DateOfSale <= endDate)
                .Sum(o => (o.QuantitySold * o.ShippingCost) - o.Discount);
            return totalRevenue;
        }

        public decimal GetRevenueByProductIds(DateTime startDate, DateTime endDate, List<string> productIds)
        {
            var totalRevenue = _context.Orders
                .Where(o => productIds.Contains(o.ProductId) && o.DateOfSale >= startDate && o.DateOfSale <= endDate)
                .Sum(o => (o.QuantitySold * o.ShippingCost) - o.Discount);
            return totalRevenue;
        }

        public decimal GetRevenueByRegion(DateTime startDate, DateTime endDate, string region)
        {
            var totalRevenue = _context.Orders
                .Where(o => o.Region == region && o.DateOfSale >= startDate && o.DateOfSale <= endDate)
                .Sum(o => (o.QuantitySold * o.ShippingCost) - o.Discount);
            return totalRevenue;
        }
    }
}
