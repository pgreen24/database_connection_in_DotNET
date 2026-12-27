using database_connection.Models;

namespace database_connection.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync();
    }
}
