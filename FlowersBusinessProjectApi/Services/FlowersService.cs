using FlowersBusinessProjectApi.Data;
using FlowersBusinessProjectApi.DTOs.Assortment;
using FlowersBusinessProjectApi.DTOs.ClientList;
using FlowersBusinessProjectApi.DTOs.OrderList;
using FlowersBusinessProjectApi.Models;

namespace FlowersBusinessProjectApi.Services;

public class FlowersService : IFlowersService
{
    private readonly ShopDbContext _db;

    public FlowersService(ShopDbContext db)
    {
        _db = db;
    }

    public async Task<ProductResponceDto?> GetProductByIdAsync(int id)
    {
        var product = await _db.AssortmentInfos.FindAsync(id);
        return (product is null) ? null : ToDto(product);
        
        // умова ? дії-якщо-умова-тру : дії-якщо-умова_false
    }
    
    public async Task<ClientResponceDto?> GetClientByIdAsync(int id)
    {
        var client = await _db.ClientInfos.FindAsync(id);
        return (client is null) ? null : ToDto(client);
    }
    
    public async Task<OrderResponceDto?> GetOrderByIdAsync(int id)
    {
        var order = await _db.CustomerOrders.FindAsync(id);
        return (order is null) ? null : ToDto(order);
    }
    
    private static ProductResponceDto ToDto(AssortmentInfo product) => new()
    {
        Id = product.AssortmentId,
        Title = product.AssortmentTitle,
        Quantity = product.AssortmentQuantity,
        Availability = product.AssortmentTitle,
        ExpirationDate = DateTime.Today,
        Price = product.AssortmentUnitPrice
    };
    
    private static ClientResponceDto ToDto(ClientInfo client) => new()
    {
        Id = client.ClientId,
        Name = client.ClientName,
        PhoneNumber = client.ClientPhoneNumber,
        Payment = client.ClientPaymentMethod,
        ExpirationDate = DateTime.Today
    };

    private static OrderResponceDto ToDto(CustomerOrder order) => new()
    {
        Id = order.CustomerOrderId,
        Description = order.CustomerOrderDescription,
        MadeToOrderDate = DateTime.Today,
        Price = order.CustomerOrderPrice,
        ClientId = order.CustomerClientId // TODO
    };
}