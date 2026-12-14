// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Client;

using Aqua.TypeSystem;

public class QueryTypeMapper : TypeInfoProvider
{
    public override TypeInfo GetTypeInfo(Type type, bool? includePropertyInfos = null, bool? setMemberDeclaringTypes = null)
    {
        TypeInfo typeInfo = base.GetTypeInfo(type, includePropertyInfos, setMemberDeclaringTypes);
        if (typeInfo?.Namespace == "Client.ClientModel")
        {
            typeInfo.Namespace = "Common.Model";
        }

        return typeInfo;
    }
}
