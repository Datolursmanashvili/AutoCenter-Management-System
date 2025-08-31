using AutoCenter.Repository;
using Xunit;

namespace AutoCenter.Tests;

public abstract class RepositoryTestBase<TModel, TRepository> where TModel : class, new() where TRepository : RepositoryBase<TModel>
{
    protected readonly TRepository _repository ;
    
}