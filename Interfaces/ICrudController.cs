using Microsoft.AspNetCore.Mvc;

namespace SanVicente.Interfaces;



    public interface ICrudController<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<bool> Create(T entity);
        Task<IActionResult> Update(int id, T entity);
        Task<bool> Delete(int id);
    }
    
    
