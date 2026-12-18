using MyOrderCart.Data;
using System.Threading.Tasks;

namespace MyOrderCart.Services
{
	public interface IDummyRequestAPI
	{
		Task<bool> ConfirmOrderInExternalSystemAsync(ExternalConfirmationData request);
		Task<bool> RefundOrderAsync(int orderId, double amount);
	}
}
