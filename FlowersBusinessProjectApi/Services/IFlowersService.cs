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
    Task<ProductResponceDto?> DeleteProductAsync(int id);
    
    Task<ProductResponceDto?> GetProductByIdAsync(int id);
    Task<ProductResponceDto?> GetAllProductsAsync();
    
    
    // ------- Tasks для списку клієнтів ----------
    Task<ClientResponceDto?> AddClientAsync(AddClientDto dto);
    Task<ClientResponceDto?> UpdateClientAsync(UpdateClientDto dto, int id);
    Task<ClientResponceDto?> BlockClientAsync(int id);

    Task<ClientResponceDto?> GetClientByIdAsync(int id);
    Task<ClientResponceDto?> GetAllClientsByIdAsync();
    
    
    // ------- Tasks для списку замовлень ----------
    Task<OrderResponceDto?> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderResponceDto?> UpdateOrderAsync(UpdateProductDto dto, int id);
    Task<OrderResponceDto?> DeleteOrderAsync(int id);

    Task<OrderResponceDto?> GetOrderByIdAsync(int id);
    Task<OrderResponceDto?> GetAllOrdersByIdAsync();
}