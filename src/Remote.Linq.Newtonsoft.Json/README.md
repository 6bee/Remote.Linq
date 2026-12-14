# Remote.Linq.Newtonsoft.Json

Provides [Json.NET][json-net-package] serialization settings for [Remote.Linq][remote-linq-package] types.

## How to Use

Configure `JsonSerializerSettings` to serialize _Remote.Linq_ types:

```C#
// Serialization
TValue value = ...;
JsonSerializerSettings serializerSettings = new JsonSerializerSettings().ConfigureRemoteLinq();
string json = JsonConvert.SerializeObject(value, serializerSettings);
TValue copy = JsonConvert.DeserializeObject<TValue>(json, serializerSettings);
```

## Supported Frameworks

* `netstandard2.0`

## Dependencies

* [Remote.Linq][remote-linq-package]
* [aqua-core-newtonsoft-json][aqua-newtonsoft-json-package] (brings in [Newtonsoft.Json][json-net-package])

## See Also

* [Remote.Linq repository][repo-link]
* `Remote.Linq.Samples.sln` in the repository for a number of sample use cases

[aqua-newtonsoft-json-package]: https://www.nuget.org/packages/aqua-core-newtonsoft-json
[json-net-package]: https://www.nuget.org/packages/Newtonsoft.Json/
[remote-linq-package]: https://www.nuget.org/packages/Remote.Linq
[repo-link]: https://github.com/6bee/Remote.Linq
