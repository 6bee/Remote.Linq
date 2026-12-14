# Remote.Linq

[![GitHub license][lic-badge]][lic-link]
[![Github Workflow][pub-badge]][pub-link]

| branch | CI Build                                       | Codecov.io         | Codacy            | CodeFactor             |
| ---    | ---                                            | ---                | ---               | ---                    |
| `main` | [![Github CI-Build Status][ci-badge]][ci-link] | [![codecov][5]][6] | [![Codacy][7]][8] | [![CodeFactor][9]][10] |

| package                           | nuget                    | myget                          |
| ---                               | ---                      | ---                            |
| `Remote.Linq`                     | [![NuGet Badge][13]][14] | [![MyGet Pre Release][15]][16] |
| `Remote.Linq.Async.Queryable`     | [![NuGet Badge][17]][18] | [![MyGet Pre Release][19]][20] |
| `Remote.Linq.EntityFramework`     | [![NuGet Badge][21]][22] | [![MyGet Pre Release][23]][24] |
| `Remote.Linq.EntityFrameworkCore` | [![NuGet Badge][25]][26] | [![MyGet Pre Release][27]][28] |
| `Remote.Linq.MessagePack`         | [![NuGet Badge][29]][30] | [![MyGet Pre Release][31]][32] |
| `Remote.Linq.Newtonsoft.Json`     | [![NuGet Badge][33]][34] | [![MyGet Pre Release][35]][36] |
| `Remote.Linq.Protobuf`            | [![NuGet Badge][37]][38] | [![MyGet Pre Release][39]][40] |

## Description

_Remote.Linq_ is a small and easy to use - yet very powerful - library to translate LINQ expression trees to strongly typed, serializable expression trees and vice versa. It provides functionality to send arbitrary LINQ queries to a remote service to be applied and executed against any enumerable or queryable data collection.

Building a LINQ interface for custom services is made a breeze by using _Remote.Linq_.

## Features

* Translate LINQ expressions into serializable expression trees (remote LINQ expression) and vice versa.
* Build remote single-type query services (paging, sorting, filtering).
* Build remote complex LINQ query services (arbitrary LINQ query including joins, groupings, aggregations, projections, etc.).
* Compose remote queries as `IQueryable<T>` (synchronous), `IAsyncRemoteQueryable<T>` (asynchronous) or `IAsyncRemoteStreamQueryable<T>` (async stream).
* Built-in [System.Text.Json][json-text-package] serialization support for _Remote.Linq_ types.

## Scope

In contrast to _[re-linq][re-linq-repo]_, this project enables serialization and deserialization of expression trees and applying LINQ expressions to other LINQ providers e.g. linq-to-object, linq-to-entity, etc.

Remote.Linq makes it super easy to implement a service that executes LINQ queries defined on a client against a data source on a remote server.

Write operations (insert/update/delete) have to be implemented by other means if needed. _[InfoCarrier.Core][infocarrier-repo]_ or _[EfCore.Client][efcore-client-repo]_ might be interesting for such scenarios.

## Packages

Each package ships with its own README (also embedded into the NuGet package) with detailed usage instructions.

| Package                                         | Description                                                                                                                                  |
| ----------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| [Remote.Linq][readme-core]                       | Core library: expression translation, remote queryables (sync, async, async stream), eager-loading (`Include`) and System.Text.Json support. |
| [Remote.Linq.Async.Queryable][readme-async]      | Interoperability with [Interactive Extensions (Ix.NET)][ix-net-repo] / [System.Linq.Async.Queryable][ix-net-async-queryable-package].            |
| [Remote.Linq.EntityFramework][readme-ef]         | Remote LINQ extensions for [Entity Framework 6][ef6-package]: server-side execution, client-side eager-loading.                                |
| [Remote.Linq.EntityFrameworkCore][readme-efcore] | Remote LINQ extensions for [Entity Framework Core][efcore-package]: server-side execution, client-side eager-loading and DB functions.        |
| [Remote.Linq.MessagePack][readme-msgpack]        | [MessagePack][messagepack-package] serialization for _Remote.Linq_ types.                                                                       |
| [Remote.Linq.Newtonsoft.Json][readme-jsonnet]    | [Json.NET][json-net-package] serialization settings for _Remote.Linq_ types.                                                                    |
| [Remote.Linq.Protobuf][readme-proto]             | Schema-first [Google.Protobuf][protobuf-package] serialization for _Remote.Linq_ types.                                                         |

## How to Use

Check-out _Remote.Linq.Samples.sln_ and the _samples_ folder for a number of sample use cases.

### Client Code Sample

Implement a repository class to set-up server connection and expose the queryable data sets (`IQueryable<>`)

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
    where owner.login == "hi-its-me"
    select new 
    {
        post.Title,
        post.Date,
        Preview = post.Text.Substring(0, 50)
    }).ToList();
```

### Server Code Sample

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

### Async Code Sample

```C#
IAsyncRemoteQueryable<TEntity> asyncQuery =
    RemoteQueryable.Factory.CreateAsyncQueryable<TEntity>(...);
TEntity[] result = (await asyncQuery.ExecuteAsync()).ToArray();

// where IAsyncRemoteQueryable<out T> is IQueryable<out T>
```

### Async Stream Code Sample

```C#
IAsyncRemoteStreamQueryable<TEntity> asyncStreamQuery =
    RemoteQueryable.Factory.CreateAsyncStreamQueryable<TEntity>(...);
await foreach (TEntity item in asyncStreamQuery.ExecuteAsyncRemoteStream())
{
}

// where IAsyncRemoteStreamQueryable<out T> is IQueryable<out T>
```

See [MS tutorial on async streams][async-stream-ms-doc] for more info.

## Serialization Backends

_Remote.Linq_ expression trees are strongly typed and serializable. Pick the serialization backend that fits your stack - each one registers the required converters, formatters or mappers for _Remote.Linq_ types:

| Package                       | Backend                                   | Configuration                                                                              |
| ----------------------------- | ----------------------------------------- | ------------------------------------------------------------------------------------------ |
| `Remote.Linq`                 | [System.Text.Json][json-text-package]     | `new JsonSerializerOptions().ConfigureRemoteLinq()`                                         |
| `Remote.Linq.Newtonsoft.Json` | [Json.NET][json-net-package]              | `new JsonSerializerSettings().ConfigureRemoteLinq()`                                        |
| `Remote.Linq.MessagePack`     | [MessagePack][messagepack-package]        | `MessagePackSerializerOptions.Default.ConfigureRemoteLinq()`                                |
| `Remote.Linq.Protobuf`        | [Google.Protobuf][protobuf-package]       | `ProtoOptions.WithRemoteLinqTypesOptimized` with `RemoteLinqProtobufSerializer`             |

```C#
// System.Text.Json (included in Remote.Linq)
JsonSerializerOptions options = new JsonSerializerOptions().ConfigureRemoteLinq();
string json = JsonSerializer.Serialize(value, options);

// Json.NET (Remote.Linq.Newtonsoft.Json)
JsonSerializerSettings settings = new JsonSerializerSettings().ConfigureRemoteLinq();
string json = JsonConvert.SerializeObject(value, settings);

// MessagePack (Remote.Linq.MessagePack)
MessagePackSerializerOptions mpOptions = MessagePackSerializerOptions.Default.ConfigureRemoteLinq();
byte[] bin = MessagePackSerializer.Serialize(value, mpOptions);

// Google.Protobuf (Remote.Linq.Protobuf)
ProtoOptions protoOptions = ProtoOptions.WithRemoteLinqTypesOptimized;
byte[] data = RemoteLinqProtobufSerializer.Serialize(value, protoOptions);
```

> **Note:** The former _Remote.Linq.Text.Json_ package has been deprecated and its functionality is now included in the _Remote.Linq_ package.

## Development

* Main solution: `Remote.Linq.slnx`
* Samples solution: `Remote.Linq.Samples.sln`
* Build & test: `build.bat` (runs `dotnet test` on the main solution in `Release`)
* Clean: `clean.bat`
* Run all samples: `run_all_samples.bat`

## License

Remote.Linq is licensed under the [MIT License][lic-link].

[5]: https://codecov.io/gh/6bee/Remote.Linq/branch/main/graph/badge.svg
[6]: https://codecov.io/gh/6bee/Remote.Linq
[7]: https://app.codacy.com/project/badge/Grade/e13355ef6833454daa3860963025f270
[8]: https://app.codacy.com/gh/6bee/Remote.Linq/dashboard
[9]: https://www.codefactor.io/repository/github/6bee/Remote.Linq/badge
[10]: https://www.codefactor.io/repository/github/6bee/Remote.Linq
[13]: https://img.shields.io/nuget/v/Remote.Linq.svg
[14]: https://www.nuget.org/packages/Remote.Linq
[15]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.svg?label=myget
[16]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq
[17]: https://img.shields.io/nuget/v/Remote.Linq.Async.Queryable.svg
[18]: https://www.nuget.org/packages/Remote.Linq.Async.Queryable
[19]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.Async.Queryable.svg?label=myget
[20]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.Async.Queryable
[21]: https://img.shields.io/nuget/v/Remote.Linq.EntityFramework.svg
[22]: https://www.nuget.org/packages/Remote.Linq.EntityFramework
[23]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.EntityFramework.svg?label=myget
[24]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.EntityFramework
[25]: https://img.shields.io/nuget/v/Remote.Linq.EntityFrameworkCore.svg
[26]: https://www.nuget.org/packages/Remote.Linq.EntityFrameworkCore
[27]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.EntityFrameworkCore.svg?label=myget
[28]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.EntityFrameworkCore
[29]: https://img.shields.io/nuget/v/Remote.Linq.MessagePack.svg
[30]: https://www.nuget.org/packages/Remote.Linq.MessagePack
[31]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.MessagePack.svg?label=myget
[32]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.MessagePack
[33]: https://img.shields.io/nuget/v/Remote.Linq.Newtonsoft.Json.svg
[34]: https://www.nuget.org/packages/Remote.Linq.Newtonsoft.Json
[35]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.Newtonsoft.Json.svg?label=myget
[36]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.Newtonsoft.Json
[37]: https://img.shields.io/nuget/v/Remote.Linq.Protobuf.svg
[38]: https://www.nuget.org/packages/Remote.Linq.Protobuf
[39]: https://img.shields.io/myget/aqua/vpre/Remote.Linq.Protobuf.svg?label=myget
[40]: https://www.myget.org/feed/aqua/package/nuget/Remote.Linq.Protobuf

[lic-badge]: https://img.shields.io/github/license/6bee/Remote.Linq.svg
[lic-link]: https://github.com/6bee/Remote.Linq/blob/main/license.txt

[ci-badge]: https://github.com/6bee/Remote.Linq/actions/workflows/ci-tests.yml/badge.svg
[ci-link]: https://github.com/6bee/Remote.Linq/actions/workflows/ci-tests.yml

[pub-badge]: https://github.com/6bee/Remote.Linq/actions/workflows/publish.yml/badge.svg
[pub-link]: https://github.com/6bee/Remote.Linq/actions/workflows/publish.yml

[async-stream-ms-doc]: https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/generate-consume-asynchronous-stream
[ef6-package]: https://www.nuget.org/packages/EntityFramework/
[efcore-package]: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/
[infocarrier-repo]: https://github.com/azabluda/InfoCarrier.Core
[efcore-client-repo]: https://github.com/JohnGoldInc/EfCore.Client
[ix-net-repo]: https://github.com/dotnet/reactive
[ix-net-async-queryable-package]: https://www.nuget.org/packages/System.Linq.Async.Queryable/
[json-net-package]: https://www.nuget.org/packages/Newtonsoft.Json/
[json-text-package]: https://www.nuget.org/packages/System.Text.Json/
[messagepack-package]: https://www.nuget.org/packages/MessagePack
[protobuf-package]: https://www.nuget.org/packages/Google.Protobuf
[re-linq-repo]: https://github.com/re-motion/Relinq
[readme-core]: src/Remote.Linq/README.md
[readme-async]: src/Remote.Linq.Async.Queryable/README.md
[readme-ef]: src/Remote.Linq.EntityFramework/README.md
[readme-efcore]: src/Remote.Linq.EntityFrameworkCore/README.md
[readme-msgpack]: src/Remote.Linq.MessagePack/README.md
[readme-jsonnet]: src/Remote.Linq.Newtonsoft.Json/README.md
[readme-proto]: src/Remote.Linq.Protobuf/README.md
