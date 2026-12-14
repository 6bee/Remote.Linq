# Remote.Linq.EntityFramework

Remote LINQ extensions for [Entity Framework 6][ef6-package].

These packages are used on server side to apply queries to EF's `DbContext`.

The only reason to include this package in a client side project is to enable utilization of query features specific to _EF6_:

* Apply eager-loading (`Include`-expressions)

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

Execute query on database via _Entity Framework 6_

```C#
public DynamicObject ExecuteQuery(Expression queryExpression)
{
    using var dbContext = new DbContext();
    return queryExpression.ExecuteWithEntityFramework(dbContext);
}
```

Asynchronous execution:

```C#
public async ValueTask<DynamicObject> ExecuteQueryAsync(Expression queryExpression, CancellationToken cancellation)
{
    using var dbContext = new DbContext();
    return await queryExpression.ExecuteWithEntityFrameworkAsync(dbContext, cancellation);
}
```

## Supported Frameworks

* `net462`
* `netstandard2.1`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [EntityFramework][ef6-package]

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[ef6-package]: https://www.nuget.org/packages/EntityFramework/
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
