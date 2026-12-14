# Remote.Linq.EntityFrameworkCore

Remote LINQ extensions for [Entity Framework Core][efcore-package].

These packages are used on server side to apply queries to EF Core's `DbContext`.

The only reason to include this package in a client side project is to enable utilization of query features specific to _EF Core_:

* Apply eager-loading (`Include`-expressions)

* Make use of DB functions<br/>
  e.g. `queryable.Where(x => Microsoft.EntityFrameworkCore.EF.Functions.Like(x.Name, "%fruit%"))`

## How to Use

### Client

Query blogs including (i.e. eager loading) posts and owners

```C#
using var repository = new RemoteRepository();
var blogs = repository.Blogs
    .Include(x => x.Posts)
    .ThenInclude(x => x.Owner)
    .ToList();
```

### Server

Execute query on database via _EF Core_

```C#
public DynamicObject ExecuteQuery(Expression queryExpression)
{
    using var dbContext = new DbContext();
    return queryExpression.ExecuteWithEntityFrameworkCore(dbContext);
}
```

Asynchronous execution:

```C#
public async ValueTask<DynamicObject> ExecuteQueryAsync(Expression queryExpression, CancellationToken cancellation)
{
    await using var dbContext = new DbContext();
    return await queryExpression.ExecuteWithEntityFrameworkCoreAsync(dbContext, cancellation);
}
```

Async stream execution:

```C#
public IAsyncEnumerable<DynamicObject> ExecuteQueryAsyncStream(Expression queryExpression)
{
    using var dbContext = new DbContext();
    return queryExpression.ExecuteAsyncStreamWithEntityFrameworkCore(dbContext.GetQueryableSetProvider());
}
```

## Supported Frameworks

* `netstandard2.0`
* `netstandard2.1`
* `net10.0`
* `net11.0`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [Microsoft.EntityFrameworkCore][efcore-package]

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[efcore-package]: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
