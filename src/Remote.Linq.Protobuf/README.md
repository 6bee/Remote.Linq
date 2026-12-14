# Remote.Linq.Protobuf

Provides schema-first [Google.Protobuf][protobuf-package] serialization for [Remote.Linq][remote-linq-package] types.

## How to Use

Serialize and deserialize _Remote.Linq_ types with the protobuf-based serializer:

```C#
// Serialization
ProtoOptions options = ProtoOptions.WithRemoteLinqTypesOptimized;

TValue value = ...;
byte[] data = RemoteLinqProtobufSerializer.Serialize(value, options);
TValue copy = RemoteLinqProtobufSerializer.Deserialize<TValue>(data, options);
```

`ProtoOptions` extensions:

* `ProtoOptions.WithRemoteLinqTypes` - registers remote linq types
* `ProtoOptions.WithRemoteLinqTypesOptimized` - registers remote linq types with a performance-optimized resolver that caches resolved instances for fast lookup

## Supported Frameworks

* `netstandard2.0`
* `net10.0`
* `net11.0`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [aqua-core-protobuf][aqua-protobuf-package] (brings in [Google.Protobuf][protobuf-package])

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[aqua-protobuf-package]: https://www.nuget.org/packages/aqua-core-protobuf
[protobuf-package]: https://www.nuget.org/packages/Google.Protobuf
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
