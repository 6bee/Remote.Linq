# Remote.Linq.MessagePack

Provides [MessagePack][messagepack-package] serialization for [Remote.Linq][remote-linq-package] types.

## How to Use

Configure `MessagePackSerializerOptions` to serialize _Remote.Linq_ and _Aqua_ types using type-safe formatters:

```C#
// Serialization
MessagePackSerializerOptions options = MessagePackSerializerOptions.Default.ConfigureRemoteLinq();

TValue value = ...;
byte[] bin = MessagePackSerializer.Serialize(value, options);
TValue copy = MessagePackSerializer.Deserialize<TValue>(bin, options);
```

> **Note:** `ConfigureRemoteLinq` only supports options based on the built-in presets
> (`MessagePackSerializerOptions.Default`, `DefaultAot`, `DotNetOptimized`, `DotNetOptimizedAot`),
> because MessagePack v4 resolvers do not expose their factory chain.

## Supported Frameworks

* `netstandard2.0`
* `net10.0`
* `net11.0`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [aqua-core-messagepack][aqua-messagepack-package] (brings in [MessagePack][messagepack-package])

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[aqua-messagepack-package]: https://www.nuget.org/packages/aqua-core-messagepack
[messagepack-package]: https://www.nuget.org/packages/MessagePack
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
