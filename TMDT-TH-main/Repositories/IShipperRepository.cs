using webbandoan.Models;

namespace webbandoan.Repositories
{
    public interface IShipperRepository : IRepository<Shipper>
    {
        Task<Shipper?> LoginAsync(string phone, string password);
    }
}
