using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProjectMongoDB.Models
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("order_number")]
        public string OrderNumber { get; set; } = string.Empty;

        [BsonElement("customer_username")]
        public string CustomerUsername { get; set; } = string.Empty;

        [BsonElement("customer_name")]
        public string CustomerName { get; set; } = string.Empty;

        [BsonElement("customer_phone")]
        public string CustomerPhone { get; set; } = string.Empty;

        [BsonElement("customer_address")]
        public string CustomerAddress { get; set; } = string.Empty;

        [BsonElement("items")]
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        [BsonElement("total_amount")]
        public int TotalAmount { get; set; }

        [BsonElement("payment_method")]
        public string PaymentMethod { get; set; } = "COD"; // COD, QRIS, DANA

        [BsonElement("payment_status")]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid

        [BsonElement("order_status")]
        public string OrderStatus { get; set; } = "Pending"; // Pending, Processing, Completed, Cancelled

        [BsonElement("order_date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [BsonElement("notes")]
        public string Notes { get; set; } = string.Empty;
    }

    public class OrderItem
    {
        [BsonElement("product_id")]
        public string ProductId { get; set; } = string.Empty;

        [BsonElement("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [BsonElement("gambar_url")]
        public string GambarUrl { get; set; } = string.Empty;

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("price")]
        public int Price { get; set; }

        [BsonElement("subtotal")]
        public int Subtotal { get; set; }
    }
}
