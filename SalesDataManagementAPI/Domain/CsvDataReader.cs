using SalesDataManagementAPI.Models;
using SalesDataManagementAPI.Repository;

namespace SalesDataManagementAPI.Domain
{
    public interface ICsvDataReader
    {
        void ParseOrders();
    }
    public class CsvDataReader : ICsvDataReader
    {
        private readonly ISalesDataManagementService _salesDataManagementService;
        private readonly IConfiguration _configuration;
        private readonly string _filePath;
        public CsvDataReader(ISalesRepository salesRepository, ISalesDataManagementService salesDataManagementService, IConfiguration configuration)
        {
            _salesDataManagementService = salesDataManagementService;
            _configuration = configuration;
            _filePath = _configuration.GetValue<string>("CsvFilePath");
        }

        private IEnumerable<string[]> ReadCsv(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1)) // Skip header
            {
                var values = line.Split(',', 15);
                yield return values;
            }
        }

        public void ParseOrders()
        {
            var lines = ReadCsv(_filePath);
            Dictionary<string,OrderInfo> orders = new Dictionary<string, OrderInfo>();
            Dictionary<string, ProductInfo> products = new Dictionary<string, ProductInfo>();
            Dictionary<string, CustomerInfo> customers = new Dictionary<string, CustomerInfo>();
            foreach (var values in lines)
            {
                OrderInfo order = new OrderInfo
                {
                    OrderId = values[0],
                    ProductId = values[1],
                    CustomerId = values[2],
                    Region = values[5],
                    DateOfSale = DateTime.Parse(values[6]),
                    QuantitySold = int.Parse(values[7]),
                    Discount = decimal.Parse(values[9]),
                    ShippingCost = decimal.Parse(values[10]),
                    PaymentMethod = values[11]
                };

                orders.Add(order.OrderId,order);

                if (!products.ContainsKey(order.ProductId))
                {
                    ProductInfo product = new ProductInfo
                    {
                        ProductId = values[1],
                        ProductName = values[3],
                        Category = values[4],
                        UnitPrice = decimal.Parse(values[8])
                    };
                    products[product.ProductId] = product;
                }

                if (!customers.ContainsKey(order.CustomerId))
                {
                    Address address = GetAddress(values[14]);
                    CustomerInfo customer = new CustomerInfo
                    {
                        CustomerId = values[2],
                        CustomerName = values[12],
                        CustomerEmail = values[13],
                        CustomerAddress = address
                    };
                    customers[customer.CustomerId] = customer;
                }
            }
            _salesDataManagementService.AddOrUpdateSalesData(orders, products, customers);
        }

        private Address GetAddress(string v)
        {
            var addressParts = v.Split(';');
            return new Address
            {
                Street = addressParts.Length > 0 ? addressParts[0] : string.Empty,
                City = addressParts.Length > 1 ? addressParts[1] : string.Empty,
                State = addressParts.Length > 2 ? addressParts[2] : string.Empty,
                ZipCode = addressParts.Length > 3 ? addressParts[3] : string.Empty
            };
        }
    }
}
