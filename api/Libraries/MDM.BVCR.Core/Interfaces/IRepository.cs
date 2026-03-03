using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace MDM.BVCR.Core.Interfaces;

public interface IRepository<T> where T : class
{
    T Find(object id);
    T Find(params object[] keyValues);
    public Task<T> FindAsync(object id);
    public IQueryable<T> GetAll();
    public T GetById(params object[] keyValues);
    public Task<T> AddAsync(T entity);
    public Task<List<T>> AddRangeAsync(List<T> entity);
    public Task<T> UpdateAsync(T entity);
    public Task<List<T>> UpdateRangeAsync(List<T> entity);
    public IQueryable<T> Queryable();
    public IQueryable<T> QueryableAsNoTracking();
    public bool Delete(T entity);
    public bool DeleteById(object id);
    public bool SaveNow();
    public Task<bool> SaveNowAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    bool RemoveRange(IEnumerable<T> entities);
    IQueryable<TViewModel> IncludeMapped<TViewModel>(
            IMapper mapper,
            int maxDepth = 3,
            int maxCollectionDepth = 2)
            where TViewModel : class;
    Task SaveChangesAsync();
}