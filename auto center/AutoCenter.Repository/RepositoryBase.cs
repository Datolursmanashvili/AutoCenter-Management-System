using AutoCenter.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AutoCenter.Repository;

public abstract class RepositoryBase<TModel> : IRepositoryBase<TModel> where TModel : class
{
    public readonly MyDbContext _dbContext;
    private DbSet<TModel> _entitiySet;

    public RepositoryBase(MyDbContext dbContext)
    {
        _dbContext = dbContext;
        _entitiySet = _dbContext.Set<TModel>();
    }

    public TModel Get(Expression<Func<TModel, bool>> expression)
        => _entitiySet.First(expression);

    public IEnumerable<TModel> GetAll()
        => _entitiySet.AsEnumerable();

    public IEnumerable<TModel> GetAll(Expression<Func<TModel, bool>> expression)
        => _entitiySet.Where(expression).AsEnumerable();

    public void Add(TModel entity)
        => _dbContext.Add(entity);

    public void AddRange(IEnumerable<TModel> entities)
        => _dbContext.AddRange(entities);

    public void Remove(TModel entity)
        => _dbContext.Remove(entity);

    public void RemoveRange(IEnumerable<TModel> entities)
        => _dbContext.RemoveRange(entities);


    public void Update(TModel entity)
        => _dbContext.Update(entity);


    public void UpdateRange(IEnumerable<TModel> entities)
        => _dbContext.UpdateRange(entities);

    public void MyAddTransaction(TModel model)
    {
        var mytransaction = _dbContext.Database.BeginTransaction();
        try
        {
            _entitiySet.Add(model);
            _dbContext.SaveChanges();
            mytransaction.Commit();
        }
        catch (Exception)
        {

            mytransaction.Rollback();
        }

    }

    public void MyDeleteTransaction(TModel model)
    {
        var mytransaction = _dbContext.Database.BeginTransaction();
        try
        {
            _entitiySet.Remove(model);
            _dbContext.SaveChanges();
            mytransaction.Commit();
        }
        catch (Exception)
        {
            mytransaction.Rollback();
        }

    }

    public void MyUpdateTransaction(TModel model)
    {
        var mytransaction = _dbContext.Database.BeginTransaction();
        try
        {
            _entitiySet.Update(model);
            _dbContext.SaveChanges();
            mytransaction.Commit();
        }
        catch (Exception)
        {

            mytransaction.Rollback();
        }

    }

}

#region CommentTestCode
#region
//public TModel Get(int id) => _dbSet.Find(id);

//public IEnumerable<TModel> Select() => _dbSet.ToList();

//public IEnumerable<TModel> Find(Expression<Func<TModel, bool>> predicate) => _dbSet.Where(predicate);

//public void Insert(TModel entity) => _dbSet.Add(entity);

//public void Remove(TModel entity) => _dbSet.Remove(entity);

//public void Update(TModel entity) => throw new NotImplementedException();
#endregion

//public class GenericRepository<T> : IGenericRepository<T> where T : class
//{
//    protected readonly LibraryDbContext _dbContext;
//    private readonly DbSet<T> _entitiySet;


//    public GenericRepository(LibraryDbContext dbContext)
//    {
//        _dbContext = dbContext;
//        _entitiySet = _dbContext.Set<T>();
//    }

//  public T Get(Expression<Func<T, bool>> expression)
//        => _entitiySet.FirstOrDefault(expression);

//    public IEnumerable<T> GetAll()
//        => _entitiySet.AsEnumerable();

//    public IEnumerable<T> GetAll(Expression<Func<T, bool>> expression)
//        => _entitiySet.Where(expression).AsEnumerable();

//    public void Add(T entity)
//        => _dbContext.Add(entity);

//    public void AddRange(IEnumerable<T> entities)
//        => _dbContext.AddRange(entities);  

//    public void Remove(T entity)
//        => _dbContext.Remove(entity);

//    public void RemoveRange(IEnumerable<T> entities)
//        => _dbContext.RemoveRange(entities);


//    public void Update(T entity)
//        => _dbContext.Update(entity);


//    public void UpdateRange(IEnumerable<T> entities)
//        => _dbContext.UpdateRange(entities);
//}

#region
//protected MyDbContext _context;

//public RepositoryBase(MyDbContext context)
//{
//    _context = context;
//}

//public IEnumerable<TModel> Find(Expression<Func<TModel, bool>> predicate) =>
//    _context.Set<TModel>().Where(predicate);

//public TModel Get(int id)
//{
//    return _context.Set<TModel>().Find(id);
//}

//public IEnumerable<TModel> Select()
//{
//    return _context.Set<TModel>().ToList();
//}

//public void Insert(TModel entity)
//{
//    _context.Set<TModel>().Add(entity);
//}

//public void Remove(TModel entity)
//{
//    _context.Set<TModel>().Remove(entity);
//}
#endregion

//public interface IGenericRepository<T> where T : class
//{
//    T Get(Expression<Func<T, bool>> expression);

//    IEnumerable<T> GetAll();
//    IEnumerable<T> GetAll(Expression<Func<T, bool>> expression);
//    void Add(T entity);
//    void AddRange(IEnumerable<T> entities);
//    void Remove(T entity);
//    void RemoveRange(IEnumerable<T> entities);
//    void Update(T entity);
//    void UpdateRange(IEnumerable<T> entities);  
//}
#endregion
