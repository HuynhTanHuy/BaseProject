using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;
using System.Reflection;
using System.Collections;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore.Storage;

namespace MDM.BVCR.Core.Repositories;

public sealed class Repository<T> : IRepository<T>
    where T : class
{
    private readonly MDMDbContext _context;
    public Repository(MDMDbContext context)
    {
        _context = context;
    }
    public T Find(object id)
    {
        return _context.Set<T>().Find(id);
    }

    public T Find(params object[] keyValues)
    {
        return _context.Set<T>().Find(keyValues);
    }
    
    public async Task<T> FindAsync(object id)
    {
        return await _context.Set<T>().FindAsync(id);
    }
    
    public async Task<T> AddAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException($"{nameof(AddAsync)} entity must not be null");
        }

        try
        {
            await _context.AddAsync(entity);

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"{nameof(entity)} could not be saved: {ex.Message}");
        }
    }
    
    public async Task<List<T>> AddRangeAsync(List<T> entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException($"{nameof(AddAsync)} entity must not be null");
        }

        try
        {
            await _context.AddRangeAsync(entity);

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"{nameof(entity)} could not be saved: {ex.Message}");
        }
    }
    
    public IQueryable<T> GetAll()
    {
        try
        {
            return _context.Set<T>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }

    public IQueryable<T> Queryable()
    {
        try
        {
            return _context.Set<T>();
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }
    
    public IQueryable<T> QueryableAsNoTracking()
    {
        try
        {
            return _context.Set<T>().AsNoTracking();
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");

        }
    }
    public Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return _context.Database.BeginTransactionAsync();
    }
    public async Task<T> UpdateAsync(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException($"{nameof(AddAsync)} entity must not be null");
        }

        try
        {
            await Task.Run(() => _context.Update(entity));
            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"{nameof(entity)} could not be saved: {ex.Message}");
        }
    }
    
    public async Task<List<T>> UpdateRangeAsync(List<T> entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException($"{nameof(AddAsync)} entity must not be null");
        }
        try
        {
            await Task.Run(() => _context.UpdateRange(entity));
            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"{nameof(entity)} could not be saved: {ex.Message}");
        }
    }
    
    public T GetById(params object[] keyValues)
    {
        try
        {
            return _context.Set<T>().Find(keyValues);
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }

    public bool Delete(T entity)
    {
        try
        {
            _context.Remove(entity);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }
    
    public bool DeleteById(object id)
    {
        try
        {
            var data = GetById(id);
            Delete(data);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }
    
    public IQueryable<T> Select(
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        List<Expression<Func<T, object>>> includes = null,
        int? page = null,
        int? pageSize = null)
    {
        IQueryable<T> query = _context.Set<T>();

        if (includes != null) query = includes.Aggregate(query, (current, include) => current.Include(include));

        if (orderBy != null)
            query = orderBy(query);

        if (filter != null)
            query = query.Where(filter);

        if (page != null && pageSize != null)
            query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);

        return query;
    }

    //internal async Task<IEnumerable<T>> SelectAsync(
    //    Expression<Func<T, bool>> query = null,
    //    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
    //    List<Expression<Func<T, object>>> includes = null,
    //    int? page = null,
    //    int? pageSize = null)
    //{
    //    return Select(query, orderBy, includes, page, pageSize).AsEnumerable();
    //}

    public bool SaveNow()
    {
        try
        {
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }
    
    public async Task<bool> SaveNowAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't retrieve entities: {ex.Message}");
        }
    }
    public bool RemoveRange(IEnumerable<T> entities)
    {
        try
        {
            _context.Set<T>().RemoveRange(entities);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Couldn't remove entities: {ex.Message}");
        }
    }

    /// <summary>
    /// Include tất cả navigation dựa trên AutoMapper mapping từ Entity sang ViewModel
    /// </summary>
    public IQueryable<TViewModel> IncludeMapped<TViewModel>(
            IMapper mapper,
            int maxDepth = 3,
            int maxCollectionDepth = 2)
            where TViewModel : class
    {
        // Lấy entity type
        var entityType = _context.Model.FindEntityType(typeof(T));
        if (entityType == null) return Enumerable.Empty<TViewModel>().AsQueryable();

        // Lấy tên các property của ViewModel
        var vmProps = GetViewModelProps<TViewModel>();

        var visitedPaths = new HashSet<string>();
        var visitedEntities = new HashSet<Type>();

        // Build query với includes tự động
        IQueryable<T> query = _context.Set<T>();
        query = IncludeNavigations(query, entityType, "", vmProps, visitedPaths, visitedEntities, 0, 0);

        // Dùng ProjectTo để map trực tiếp sang ViewModel
        return query.ProjectTo<TViewModel>(mapper.ConfigurationProvider);

        // Recursive include
        IQueryable<T> IncludeNavigations(
            IQueryable<T> q,
            IEntityType et,
            string prefix,
            HashSet<string> viewModelProps,
            HashSet<string> visitedPaths,
            HashSet<Type> visitedEntities,
            int depth,
            int collectionDepth)
        {
            if (et == null || depth >= maxDepth || visitedEntities.Contains(et.ClrType))
                return q;

            visitedEntities.Add(et.ClrType);

            foreach (var nav in et.GetNavigations())
            {
                var path = string.IsNullOrEmpty(prefix) ? nav.Name : $"{prefix}.{nav.Name}";
                if (visitedPaths.Contains(path)) continue;
                if (!viewModelProps.Contains(nav.Name)) continue;

                if (nav.IsCollection)
                {
                    if (collectionDepth >= maxCollectionDepth) continue;
                    q = q.Include(path);
                    visitedPaths.Add(path);
                    q = IncludeNavigations(q, nav.TargetEntityType, path, viewModelProps, visitedPaths, visitedEntities, depth + 1, collectionDepth + 1);
                }
                else
                {
                    q = q.Include(path);
                    visitedPaths.Add(path);
                    q = IncludeNavigations(q, nav.TargetEntityType, path, viewModelProps, visitedPaths, visitedEntities, depth + 1, collectionDepth);
                }
            }

            visitedEntities.Remove(et.ClrType);
            return q;
        }
    }

    private static HashSet<string> GetViewModelProps<TViewModel>()
    {
        var result = new HashSet<string>();
        void Recurse(Type type)
        {
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                result.Add(prop.Name);
                if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string))
                    Recurse(prop.PropertyType);
            }
        }
        Recurse(typeof(TViewModel));
        return result;
    }

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}