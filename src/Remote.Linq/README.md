# Remote.Linq

_Remote.Linq_ is a small and easy to use - yet very powerful - library to translate LINQ expression trees to strongly typed, serializable expression trees and vice versa. It provides functionality to send arbitrary LINQ queries to a remote service to be applied and executed against any enumerable or queryable data collection.

Building a LINQ interface for custom services is made a breeze by using _Remote.Linq_.

## Features

* Translate LINQ expressions into serializable expression trees (remote LINQ expression) and vice versa.
* Build remote single-type query services (paging, sorting, filtering).
* Build remote complex LINQ query services (arbitrary LINQ query including joins, groupings, aggregations, projections, etc.).
* Compose remote queries as `IQueryable<T>` (synchronous), `IAsyncRemoteQueryable<T>` (asynchronous) or `IAsyncRemoteStreamQueryable<T>` (async stream).
* Built-in [System.Text.Json][json-text-package] serialization support for _Remote.Linq_ types.

## How to Use

### Client

Implement a repository class to set-up server connection and expose the queryable data sets (`IQueryable<T>`)

```C#
public class ClientDataRepository
{
    private readonly Func<Expression, DynamicObject> _dataProvider;

    public ClientDataRepository(string uri)
    {
        _dataProvider = expression =>
        {
            // setup service connectivity
            using IQueryService service = CreateServerConnection(uri);
            // send expression to service and get back results
            DynamicObject result = service.ExecuteQuery(expression);
            return result;
        };
    }

    public IRemoteQueryable<Blog> Blogs => RemoteQueryable.Factory.CreateQueryable<Blog>(_dataProvider);

    public IRemoteQueryable<Post> Posts => RemoteQueryable.Factory.CreateQueryable<Post>(_dataProvider);

    public IRemoteQueryable<User> Users => RemoteQueryable.Factory.CreateQueryable<User>(_dataProvider);

    // where IRemoteQueryable<out T> is IQueryable<out T>
}
```

Use your repository to compose LINQ query and let the data be retrieved from the backend service

```C#
var repository = new ClientDataRepository("https://myserver/queryservice");

var myBlogPosts = (
    from blog in repository.Blogs
    from post in blog.Posts
    join owner in repository.Users on blog.OwnerId equals owner.Id
    where owner.Login == "hi-its-me"
    select new 
    {
        post.Title,
        post.Date,
        Preview = post.Text.Substring(0, 50)
    }).ToList();
```

### Server

Implement the backend service to handle the client's query expression by applying it to a data source e.g. an ORM

```C#
public interface IQueryService : IDisposable
{
    DynamicObject ExecuteQuery(Expression queryExpression);
}

public class QueryService : IQueryService
{
    // any linq provider e.g. entity framework, nhibernate, ...
    private IDataProvider _datastore = new ObjectRelationalMapper();

    // you need to be able to retrieve an IQueryable by type
    private Func<Type, IQueryable> _queryableProvider = type => _datastore.GetQueryableByType(type);

    public DynamicObject ExecuteQuery(Expression queryExpression)
    {
        // `Execute` is an extension method provided by Remote.Linq
        // it applies an expression to a data source and returns the result
        return queryExpression.Execute(queryableProvider: _queryableProvider);
    }

    public void Dispose() => _datastore.Dispose();
}
```

## Expression Translation

Translate between regular LINQ expression trees and serializable remote LINQ expression trees:

```C#
// System.Linq.Expression -> Remote.Linq.Expression
Remote.Linq.Expression remoteExpression = expression.ToRemoteLinqExpression();

// Remote.Linq.Expression -> System.Linq.Expression
System.Linq.Expression expression = remoteExpression.ToLinqExpression();

// Remote.Linq.LambdaExpression -> System.Linq.Expression<TDelegate>
Func<T, TResult> func = remoteLambda.ToLinqExpression<Func<T, TResult>>();
```

## Async

```C#
IAsyncRemoteQueryable<TEntity> asyncQuery =
    RemoteQueryable.Factory.CreateAsyncQueryable<TEntity>(...);
TEntity[] result = (await asyncQuery.ExecuteAsync()).ToArray();

// where IAsyncRemoteQueryable<out T> is IQueryable<out T>
```

## Async Stream

```C#
IAsyncRemoteStreamQueryable<TEntity> asyncStreamQuery =
    RemoteQueryable.Factory.CreateAsyncStreamQueryable<TEntity>(...);
await foreach (TEntity item in asyncStreamQuery.ExecuteAsyncRemoteStream())
{
}

// where IAsyncRemoteStreamQueryable<out T> is IQueryable<out T>
```

See [MS tutorial on async streams][async-stream-ms-doc] for more info.

## System.Text.Json

Provides [System.Text.Json][json-text-package] serialization settings for _Remote.Linq_ types.

```C#
// Serialization
TValue value = ...;
JsonSerializerOptions serializerOptions = new JsonSerializerOptions().ConfigureRemoteLinq();
string json = JsonSerializer.Serialize(value, serializerOptions);
TValue copy = JsonSerializer.Deserialize<TValue>(json, serializerOptions);
```

```C#
// Microsoft.AspNetCore.Hosting [WebApplicationBuilder]
var builder = WebApplication.CreateBuilder();
builder.Services
  .AddMvcCore()
  .AddJsonOptions(options => options.JsonSerializerOptions.ConfigureRemoteLinq());
```

```C#
// System.Net.Http.HttpClient
TValue value = ...;
Uri uri = ...;
var serializerOptions = new JsonSerializerOptions().ConfigureRemoteLinq();
using var httpClient = new HttpClient();
await httpClient.PostAsJsonAsync(uri, value, serializerOptions);
```

## Eager Loading (Include)

Extension methods to express eager-loading (`Include`-expressions) within remote LINQ queries:

```C#
var blogs = repository.Blogs
    .Include(x => x.Posts)
    .ThenInclude(x => x.Owner)
    .ToList();
```

## Supported Frameworks

* `netstandard2.0`
* `netstandard2.1`
* `net10.0`
* `net11.0`

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[async-stream-ms-doc]: https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/generate-consume-asynchronous-stream
[json-text-package]: https://www.nuget.org/packages/System.Text.Json/
[repo-link]: https://github.com/6bee/Remote.Linq
