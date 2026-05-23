using FlowersBusinessProjectApi.DTOs;
using System.Threading.Tasks;
using FlowersBusinessProjectApi.DTOs.Assortment;
using FlowersBusinessProjectApi.DTOs.ClientList;
using FlowersBusinessProjectApi.DTOs.OrderList;

namespace FlowersBusinessProjectApi.Services;

public interface IFlowersService
{
    // ------- Tasks для асортименту --------
    Task<ProductResponceDto?> CreateProductAsync(CreateProductDto dto);
    Task<ProductResponceDto?> UpdateProductAsync(UpdateProductDto dto, int id);
    Task<bool> DeleteProductAsync(int id);
    
    Task<ProductResponceDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductResponceDto?>> GetAllProductsAsync();
    
    
    // ------- Tasks для списку клієнтів ----------
    Task<ClientResponceDto?> AddClientAsync(AddClientDto dto);
    Task<ClientResponceDto?> UpdateClientAsync(UpdateClientDto dto, int id);
    Task<bool> BlockClientAsync(int id);

    Task<ClientResponceDto?> GetClientByIdAsync(int id);
    Task<IEnumerable<ClientResponceDto?>> GetAllClientsAsync();
    
    
    // ------- Tasks для списку замовлень ----------
    Task<OrderResponceDto?> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderResponceDto?> UpdateOrderAsync(UpdateOrderDto dto, int id);
    Task<bool> DeleteOrderAsync(int id);

    Task<OrderResponceDto?> GetOrderByIdAsync(int id);
    Task<IEnumerable<OrderResponceDto?>> GetAllOrdersAsync();
}