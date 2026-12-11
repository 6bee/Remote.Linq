// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Remote.Linq.MessagePack.Tests;

using Aqua.TypeSystem;
using RemoteLinq = Remote.Linq.Expressions;

/// <summary>
/// Small factory helpers for building remote expression and query-argument payloads in tests.
/// </summary>
internal static class Payloads
{
    public static RemoteLinq.ConstantExpression Constant(object value, Type type = null)
        => new(value, type);

    public static RemoteLinq.ParameterExpression Parameter(Type type, string name, int instanceId = 0)
        => new(type, name, instanceId);

    public static RemoteLinq.LabelTarget Label(string name, Type type = null, int instanceId = 0)
        => new(name, type, instanceId);

    public static MethodInfo Method(string name, Type declaringType, Type returnType, params Type[] parameterTypes)
        => new(name, declaringType, parameterTypes, returnType);

    public static ConstructorInfo Constructor(Type declaringType, params Type[] parameterTypes)
        => new(".ctor", declaringType, parameterTypes);

    public static MemberInfo Field(string name, Type declaringType)
        => new FieldInfo(name, declaringType);

    public static MemberInfo Property(string name, Type propertyType, Type declaringType)
        => new PropertyInfo(name, propertyType, declaringType);

    public static TypeInfo TypeInfoOf(Type type)
        => new(type, includePropertyInfos: false);
}
