using MyOrderCart.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace MyOrderCart.Services
{
	public interface IFakeApiService
	{
		Task<List<Product>> GetProductsAsync(string category = null);
		Task<List<Product>> GetProductsSortedAsync(bool descending);
		Task<List<Product>> GetFirstProductsAsync();
		Task<Product> GetProductAsync(int id);
	}
}
