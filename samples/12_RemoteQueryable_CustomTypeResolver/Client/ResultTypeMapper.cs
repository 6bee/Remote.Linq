// Copyright (c) Christof Senn. All rights reserved. See license.txt in the project root for license information.

namespace Client;

using Aqua.TypeSystem;

public class ResultTypeMapper : TypeResolver
{
    public override Type ResolveType(TypeInfo type)
    {
        if (type is null)
        {
            return null;
        }

        if (type.Namespace is "Common.Model")
        {
            type.Namespace = "Client.ClientModel";
        }

        return base.ResolveType(type);
    }
}
