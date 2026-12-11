// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace MessagePack;
#pragma warning restore IDE0130

using Remote.Linq.MessagePack;
using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class RemoteLinqMessagePackSerializerExtensions
{
    extension(MessagePackSerializerOptions options)
    {
        /// <summary>
        /// Returns a copy of the <see cref="MessagePackSerializerOptions"/> configured to serialize
        /// Remote.Linq and Aqua types using type-safe formatters, with reference preservation enabled.
        /// </summary>
        /// <remarks>
        /// The Remote.Linq formatters are composed before Aqua's formatters, which are composed before
        /// the base chain of <paramref name="options"/>, so the Remote.Linq formatters win for their
        /// types, Aqua's <c>object</c> formatter (the tagged <c>AquaValueFormatter</c>) wins over the
        /// stock fallback, and the base chain keeps serving every other type. Because MessagePack v4
        /// resolvers are sealed and do not expose their factory chain, <paramref name="options"/> must
        /// be based on one of the built-in presets
        /// (<see cref="MessagePackSerializerOptions.Default"/>, <see cref="MessagePackSerializerOptions.DefaultAot"/>,
        /// <see cref="MessagePackSerializerOptions.DotNetOptimized"/>, <see cref="MessagePackSerializerOptions.DotNetOptimizedAot"/>),
        /// recognized by its <c>Resolver</c> instance; <c>with</c> copies of these presets are supported.
        /// The per-call settings (<c>MaxDepth</c>, <c>MessageProcessor</c>, <c>MaxBufferedMessageSize</c>)
        /// and resolver settings (<c>HashFloodingResistant</c>, <c>ThrowOnLegacyFormatter</c>,
        /// <c>ValidateRequiredMembers</c>, <c>ValidateNullableAnnotations</c>) are preserved.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> or its <c>Resolver</c> is null.</exception>
        /// <exception cref="NotSupportedException"><paramref name="options"/> is not based on one of the built-in presets.</exception>
        public MessagePackSerializerOptions ConfigureRemoteLinq()
        {
            options.AssertNotNull();
            var resolver = options.Resolver.CheckNotNull();

            var baseFactory =
                ReferenceEquals(resolver, MessagePackSerializerOptions.Default.Resolver) ? MessagePackFormatterFactory.Default :
                ReferenceEquals(resolver, MessagePackSerializerOptions.DefaultAot.Resolver) ? MessagePackFormatterFactory.DefaultAot :
                ReferenceEquals(resolver, MessagePackSerializerOptions.DotNetOptimized.Resolver) ? MessagePackFormatterFactory.DotNetOptimized :
                ReferenceEquals(resolver, MessagePackSerializerOptions.DotNetOptimizedAot.Resolver) ? MessagePackFormatterFactory.DotNetOptimizedAot :
                throw new NotSupportedException(
                    $"{nameof(ConfigureRemoteLinq)} only supports options based on the built-in presets " +
                    $"({nameof(MessagePackSerializerOptions.Default)}, {nameof(MessagePackSerializerOptions.DefaultAot)}, " +
                    $"{nameof(MessagePackSerializerOptions.DotNetOptimized)}, {nameof(MessagePackSerializerOptions.DotNetOptimizedAot)}), " +
                    "because MessagePack v4 resolvers do not expose their factory chain.");

            var remoteLinqResolver = new MessagePackFormatterResolver(
                    MessagePackFormatterFactory.Combine(
                        new RemoteLinqFormatterFactory(),
                        baseFactory.WithAquaFormatters(ReferenceHandler.Preserve)))
                {
                    HashFloodingResistant = resolver.HashFloodingResistant,
                    ThrowOnLegacyFormatter = resolver.ThrowOnLegacyFormatter,
                    ValidateRequiredMembers = resolver.ValidateRequiredMembers,
                    ValidateNullableAnnotations = resolver.ValidateNullableAnnotations,
                };

            return options with { Resolver = remoteLinqResolver };
        }
    }
}
