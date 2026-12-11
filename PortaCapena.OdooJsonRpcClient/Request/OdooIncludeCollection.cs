using System;
using System.Collections.Generic;
using System.Linq;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// Includes of one level. Including the same navigation property again returns the existing include,
    /// so <c>Include(x =&gt; x.Lines).ThenInclude(...)</c> can be repeated for several nested includes.
    /// </summary>
    internal sealed class OdooIncludeCollection : List<OdooInclude>
    {
        public OdooInclude GetOrAdd(OdooInclude include)
        {
            var existing = this.FirstOrDefault(x => x.Navigation == include.Navigation);
            if (existing == null)
            {
                Add(include);
                return include;
            }

            if (include.HasQuery)
                throw new ArgumentException($"Navigation '{include.Navigation.DeclaringType.Name}.{include.Navigation.Name}' is already included - give the include query only in its first Include, repeat Include without query for more ThenInclude");

            return existing;
        }
    }
}
