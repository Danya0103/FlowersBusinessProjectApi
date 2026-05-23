using FlowersBusinessProjectApi.Data;
using FlowersBusinessProjectApi.DTOs.Assortment;
using FlowersBusinessProjectApi.DTOs.ClientList;
using FlowersBusinessProjectApi.DTOs.OrderList;
using FlowersBusinessProjectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowersBusinessProjectApi.Services;

public class FlowersService : IFlowersService
{
    private readonly ShopDbContext _db;

    public FlowersService(ShopDbContext db)
    {
        _db = db;
    }
    
    // ----------------------------------------- PRODUCT
    
    
    public async Task<ProductResponceDto?> GetProductByIdAsync(int id)
    {
        var product = await _db.AssortmentInfos.FindAsync(id);
        return (product is null) ? null : ToDto(product);
        
        // умова ? дії-якщо-умова-тру : дії-якщо-умова_false
    }

    public async Task<IEnumerable<ProductResponceDto?>> GetAllProductsAsync()
    {
        return await _db.AssortmentInfos
            .OrderBy(x => x.AssortmentTitle)
            .Select(x => ToDto(x))
            .ToListAsync();
    }

    public async Task<ProductResponceDto?> CreateProductAsync(CreateProductDto dto)
    {
        // stage1:  перевірка на унікальність якщо треба | false: return null;
        bool exists = await _db.AssortmentInfos
            .AnyAsync(x => x.AssortmentTitle == dto.Title);

        if (exists) return null;

        // stage2: dto -> AssortmentInfo (Model)
        var product = new AssortmentInfo()
        {
            AssortmentAvailability = dto.Availability,
            AssortmentQuantity = dto.Quantity,
            AssortmentTitle = dto.Title,
            AssortmentUnitPrice = dto.Price
        };

        // stage3: 1. Model add to DbSet ; 2. SaveChanges; 3. return ToDto(Model)
        _db.AssortmentInfos.Add(product);
        await _db.SaveChangesAsync();
        return ToDto(product);
    }


    
    public async Task<ClientResponceDto?> GetClientByIdAsync(int id)
    {
        var client = await _db.ClientInfos.FindAsync(id);
        return (client is null) ? null : ToDto(client);
    }
    
    public async Task<IEnumerable<ClientResponceDto?>> GetAllClientsAsync()
    {
        return await _db.ClientInfos
            .OrderBy(x => x.ClientName)
            .Select(x => ToDto(x))
            .ToListAsync();
    }

    public async Task<ClientResponceDto?> AddClientAsync(AddClientDto dto)
    {
        bool exists = await _db.ClientInfos
            .AnyAsync(x => x.ClientPhoneNumber == dto.PhoneNumber);

        if (exists) return null;
        
        var client = new ClientInfo()
        {
            ClientName = dto.Name,
            ClientPaymentMethod = dto.Payment,
            ClientPhoneNumber = dto.PhoneNumber
        };
        
        _db.ClientInfos.Add(client);
        await _db.SaveChangesAsync();
        return ToDto(client);
    }
    
    
    
    public async Task<OrderResponceDto?> GetOrderByIdAsync(int id)
    {
        var order = await _db.CustomerOrders.FindAsync(id);
        return (order is null) ? null : ToDto(order);
    }
    
    public async Task<IEnumerable<OrderResponceDto?>> GetAllOrdersAsync()
    {
        return await _db.CustomerOrders
            .OrderBy(x => x.CustomerOrderId)
            .Select(x => ToDto(x))
            .ToListAsync();
    }

    public async Task<OrderResponceDto?> AddOrderAsync(OrderResponceDto dto)
    {
        var order = new CustomerOrder()
        {
            CustomerOrderId = dto.Id,
            CustomerClientId = dto.ClientId,
            CustomerOrderPrice = dto.Price,
            CustomerOrderDescription = dto.Description,
            CustomerOrderDate = DateTime.Now
        };
        
        _db.CustomerOrders.Add(order);
        await _db.SaveChangesAsync();
        return ToDto(order);
    }
    
    
    
    // ---------------------------------------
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
        ClientId = order.CustomerClientId
    };
}