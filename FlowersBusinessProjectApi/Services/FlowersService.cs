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

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _db.AssortmentInfos.FindAsync(id);
        if (product is null) return false;

        _db.AssortmentInfos.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }


    // ---------------------- CLIENTS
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
            ClientPhoneNumber = dto.PhoneNumber,
            ClientBlock = dto.Block
        };
        
        _db.ClientInfos.Add(client);
        await _db.SaveChangesAsync();
        return ToDto(client);
    }

    
    // TODO check the progress
    public async Task<bool> BlockClientAsync(int id)
    {
        var client = await _db.ClientInfos.FindAsync(id);
        if (client is null) return false;

        client.ClientBlock = true;
        _db.ClientInfos.Update(client);
        await _db.SaveChangesAsync();
        return true;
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

    public async Task<OrderResponceDto?> CreateOrderAsync(CreateOrderDto dto)
    {
        var order = new CustomerOrder()
        {
            CustomerClientId = dto.ClientId,
            CustomerOrderPrice = dto.Price,
            CustomerOrderDescription = dto.Description,
            CustomerOrderDate = DateTime.Now
        };
        
        _db.CustomerOrders.Add(order);
        await _db.SaveChangesAsync();
        return ToDto(order);
    }
    
    public async Task<bool> DeleteOrderAsync(int id)
    {
        var order = await _db.CustomerOrders.FindAsync(id);
        if (order is null) return false;

        _db.CustomerOrders.Remove(order);
        await _db.SaveChangesAsync();
        return true;
    }


    // ---------------------------------------
    private static ProductResponceDto ToDto(AssortmentInfo product) => new()
    {
        Id = product.AssortmentId,
        Title = product.AssortmentTitle,
        Quantity = product.AssortmentQuantity,
        Availability = product.AssortmentAvailability,
        ExpirationDate = DateTime.Today,
        Price = product.AssortmentUnitPrice
    };
    
    private static ClientResponceDto ToDto(ClientInfo client) => new()
    {
        Id = client.ClientId,
        Name = client.ClientName,
        PhoneNumber = client.ClientPhoneNumber,
        Payment = client.ClientPaymentMethod,
        ExpirationDate = DateTime.Today,
        Block = client.ClientBlock
    };

    private static OrderResponceDto ToDto(CustomerOrder order) => new()
    {
        Id = order.CustomerOrderId,
        Description = order.CustomerOrderDescription,
        MadeToOrderDate = DateTime.Today,
        Price = order.CustomerOrderPrice,
        ClientId = order.CustomerClientId
    };
    
    
    
    // --------
    public Task<ClientResponceDto?> UpdateClientAsync(UpdateClientDto dto, int id)
    {
        throw new NotImplementedException();
    }

    public Task<OrderResponceDto?> UpdateOrderAsync(UpdateOrderDto dto, int id)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponceDto?> UpdateProductAsync(UpdateProductDto dto, int id)
    {
        throw new NotImplementedException();
    }
}