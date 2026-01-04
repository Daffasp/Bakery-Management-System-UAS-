using MongoDB.Driver;
using ProjectMongoDB.Models;

namespace ProjectMongoDB.Services
{
    public class OrderService
    {
        private readonly IMongoCollection<Order> _orderCollection;
        private readonly IMongoCollection<Produk> _produkCollection;

        public OrderService()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("bakerydb");
            _orderCollection = database.GetCollection<Order>("orders");
            _produkCollection = database.GetCollection<Produk>("produk");
        }

        // Generate Order Number
        public string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmss}";
        }

        // Get All Orders (untuk Admin)
        public async Task<List<Order>> GetAllAsync()
        {
            return await _orderCollection.Find(_ => true)
                .SortByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        // Get Orders by Customer Username
        public async Task<List<Order>> GetByCustomerAsync(string username)
        {
            return await _orderCollection.Find(o => o.CustomerUsername == username)
                .SortByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        // Get Order by ID
        public async Task<Order?> GetByIdAsync(string id)
        {
            return await _orderCollection.Find(o => o.Id == id).FirstOrDefaultAsync();
        }

        // Create Order + Update Stok
        public async Task<(bool Success, string Message)> CreateOrderAsync(Order order)
        {
            try
            {
                // Validate stock availability
                foreach (var item in order.Items)
                {
                    var produk = await _produkCollection.Find(p => p.Id == item.ProductId).FirstOrDefaultAsync();
                    if (produk == null)
                    {
                        return (false, $"Produk {item.ProductName} tidak ditemukan");
                    }
                    if (produk.Stok < item.Quantity)
                    {
                        return (false, $"Stok {item.ProductName} tidak cukup. Tersedia: {produk.Stok}");
                    }
                }

                // Reduce stock
                foreach (var item in order.Items)
                {
                    var filter = Builders<Produk>.Filter.Eq(p => p.Id, item.ProductId);
                    var update = Builders<Produk>.Update.Inc(p => p.Stok, -item.Quantity);
                    await _produkCollection.UpdateOneAsync(filter, update);
                }

                // Generate order number
                order.OrderNumber = GenerateOrderNumber();
                order.OrderDate = DateTime.Now;

                // COD = auto confirmed payment on delivery
                if (order.PaymentMethod == "COD")
                {
                    order.PaymentStatus = "Bayar di Tempat";
                }

                // Insert order
                await _orderCollection.InsertOneAsync(order);

                return (true, "Order berhasil dibuat!");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // Update Order Status (Admin)
        public async Task UpdateStatusAsync(string id, string orderStatus, string paymentStatus)
        {
            var filter = Builders<Order>.Filter.Eq(o => o.Id, id);
            var update = Builders<Order>.Update
                .Set(o => o.OrderStatus, orderStatus)
                .Set(o => o.PaymentStatus, paymentStatus);
            await _orderCollection.UpdateOneAsync(filter, update);
        }

        // Cancel Order + Restore Stock
        public async Task<(bool Success, string Message)> CancelOrderAsync(string id)
        {
            try
            {
                var order = await GetByIdAsync(id);
                if (order == null)
                {
                    return (false, "Order tidak ditemukan");
                }

                if (order.OrderStatus == "Completed")
                {
                    return (false, "Order yang sudah selesai tidak bisa dibatalkan");
                }

                // Restore stock
                foreach (var item in order.Items)
                {
                    var filter = Builders<Produk>.Filter.Eq(p => p.Id, item.ProductId);
                    var update = Builders<Produk>.Update.Inc(p => p.Stok, item.Quantity);
                    await _produkCollection.UpdateOneAsync(filter, update);
                }

                // Update order status
                var orderFilter = Builders<Order>.Filter.Eq(o => o.Id, id);
                var orderUpdate = Builders<Order>.Update
                    .Set(o => o.OrderStatus, "Cancelled")
                    .Set(o => o.PaymentStatus, "Cancelled");
                await _orderCollection.UpdateOneAsync(orderFilter, orderUpdate);

                return (true, "Order berhasil dibatalkan");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        // Get Order Statistics (Admin Dashboard)
        public async Task<(int TotalOrders, int PendingOrders, int CompletedOrders, int TotalRevenue)> GetStatsAsync()
        {
            var allOrders = await GetAllAsync();
            var totalOrders = allOrders.Count;
            var pendingOrders = allOrders.Count(o => o.OrderStatus == "Pending" || o.OrderStatus == "Processing");
            var completedOrders = allOrders.Count(o => o.OrderStatus == "Completed");
            var totalRevenue = allOrders.Where(o => o.OrderStatus == "Completed").Sum(o => o.TotalAmount);

            return (totalOrders, pendingOrders, completedOrders, totalRevenue);
        }
    }
}
