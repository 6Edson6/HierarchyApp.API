using HierarchyApp.API.Models;
using HierarchyApp.API.Repositories;

namespace HierarchyApp.API.Services;

public interface IEmpleadoService
{
    Task<IEnumerable<EmpleadoNodo>> GetHierarchyAsync();
    Task<IEnumerable<Empleado>> GetAllAsync();
    Task<Empleado?> GetByIdAsync(int id);
    Task<int> InsertAsync(EmpleadoRequest request);
    Task UpdateAsync(int id, EmpleadoRequest request);
    Task DeleteAsync(int id);
}

public class EmpleadoService : IEmpleadoService
{
    private readonly IEmpleadoRepository _repo;

    public EmpleadoService(IEmpleadoRepository repo) => _repo = repo;

    public Task<IEnumerable<EmpleadoNodo>> GetHierarchyAsync() => _repo.GetHierarchyAsync();
    public Task<IEnumerable<Empleado>> GetAllAsync()           => _repo.GetAllAsync();
    public Task<Empleado?> GetByIdAsync(int id)                => _repo.GetByIdAsync(id);
    public Task<int> InsertAsync(EmpleadoRequest request)      => _repo.InsertAsync(request);
    public Task UpdateAsync(int id, EmpleadoRequest request)   => _repo.UpdateAsync(id, request);
    public Task DeleteAsync(int id)                            => _repo.DeleteAsync(id);
}
