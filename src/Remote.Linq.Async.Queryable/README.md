# Remote.Linq.Async.Queryable

Provides [Remote.Linq][remote-linq-package] interoperability with [Interactive Extensions (Ix.NET)][ix-net-repo] ([System.Linq.Async.Queryable][ix-net-async-queryable-package]).

## How to Use

Create an `IAsyncQueryable<T>` backed by a remote data provider:

```C#
System.Linq.IAsyncQueryable<TEntity> asyncQuery =
    RemoteQueryable.Factory.CreateAsyncQueryable<TEntity>(
        asyncStreamProvider: expression => ..., // optional: stream results
        asyncDataProvider: expression => ...); // optional: single result

await foreach (TEntity item in asyncQuery)
{
}
```

## Supported Frameworks

* `netstandard2.0`
* `netstandard2.1`
* `net10.0`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [System.Linq.Async.Queryable][ix-net-async-queryable-package]

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[ix-net-async-queryable-package]: https://www.nuget.org/packages/System.Linq.Async.Queryable/
[ix-net-repo]: https://github.com/dotnet/reactive
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
