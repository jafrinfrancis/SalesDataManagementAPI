using SalesDataManagementAPI.Models;
using SalesDataManagementAPI.Repository;

namespace SalesDataManagementAPI.Domain
{
    public interface ISalesDataManagementService
    {
        void AddOrUpdateSalesData(Dictionary<string, OrderInfo> orders, Dictionary<string, ProductInfo> products, Dictionary<string, CustomerInfo> customers);
    }
    public class SalesDataManagementService : ISalesDataManagementService
    {
        private readonly ISalesRepository _repository;

        public SalesDataManagementService(ISalesRepository repository)
        {
            _repository = repository;
        }

        public void AddOrUpdateSalesData(Dictionary<string,OrderInfo> orders, Dictionary<string, ProductInfo> products, Dictionary<string, CustomerInfo> customers)
        {
            AddOrUpdateProducts(products);
            AddOrUpdateCustomers(customers);
            AddOrUpdateOrders(orders);
        }

        private void AddOrUpdateProducts(Dictionary<string, ProductInfo> products)
        {
            var existingProducts = _repository.GetProductsByIds(products.Keys);
            var modifiedProducts = new List<ProductInfo>();
            foreach (var product in existingProducts)
            {
                var newProduct = products[product.ProductId];
                product.ProductName = newProduct.ProductName;
                product.Category = newProduct.Category;
                product.UnitPrice = newProduct.UnitPrice;
                products.Remove(product.ProductId);
                modifiedProducts.Add(product);
            }
            if(products.Any()) _repository.AddProducts(products.Values.ToList());
            if(modifiedProducts.Any()) _repository.ModifyProducts(modifiedProducts);
        }

        private void AddOrUpdateCustomers(Dictionary<string, CustomerInfo> customers)
        {
            var existingCustomers = _repository.GetCustomersByIds(customers.Keys);
            var modifiedCustomers = new List<CustomerInfo>();
            foreach (var customer in existingCustomers)
            {
                var newCustomer = customers[customer.CustomerId];
                customer.CustomerName = newCustomer.CustomerName;
                customer.CustomerEmail = newCustomer.CustomerEmail;
                customer.CustomerAddress = newCustomer.CustomerAddress;
                customers.Remove(customer.CustomerId);
                modifiedCustomers.Add(customer);
            }
            if(customers.Any()) _repository.AddCustomers(customers.Values.ToList());
            if(modifiedCustomers.Any()) _repository.ModifyCustomers(modifiedCustomers);
        }

        private void AddOrUpdateOrders(Dictionary<string, OrderInfo> orders)
        {
            var existingOrders = _repository.GetOrdersByIds(orders.Keys);
            var modifiedOrders = new List<OrderInfo>();
            foreach (var order in existingOrders)
            {
                var newOrder = orders[order.OrderId];
                order.ProductId = newOrder.ProductId;
                order.CustomerId = newOrder.CustomerId;
                order.Region = newOrder.Region;
                order.DateOfSale = newOrder.DateOfSale;
                order.QuantitySold = newOrder.QuantitySold;
                order.Discount = newOrder.Discount;
                order.ShippingCost = newOrder.ShippingCost;
                order.PaymentMethod = newOrder.PaymentMethod;
                orders.Remove(order.OrderId);
                modifiedOrders.Add(order);
            }
            if(orders.Any()) _repository.AddOrders(orders.Values.ToList());
            if(modifiedOrders.Any()) _repository.ModifyOrders(modifiedOrders);
        }

    }
}
