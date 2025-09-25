using Double_V_Partner_Facturacion.DTOs.Products;

namespace Double_V_Partner_Facturacion.IRepositories.Product
{
    public interface IProductRepository
    {
        Task CreateProduct(CreateProductRequest productRequest);
        Task DeleteProductAsync(int productId);
        Task<IEnumerable<GetproductsDTO>> GetProductList();
        Task UpdateProduct(int productId, UpdateProduct updateProduct);
    }
}
