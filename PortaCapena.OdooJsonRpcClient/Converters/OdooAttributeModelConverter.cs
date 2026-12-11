using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// <see cref="OdooModelConverter"/> used automatically for models with <see cref="OdooPropertyAttribute"/>,
    /// so they need no <c>[JsonConverter(typeof(OdooModelConverter))]</c>. Older models (with <c>[JsonProperty]</c> only) are not changed.
    /// </summary>
    internal sealed class OdooAttributeModelConverter : OdooModelConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(IOdooAtributtesModel).IsAssignableFrom(objectType)
                && objectType.IsClass
                && !objectType.IsAbstract
                && OdooPropertyAttributes.UsesOdooProperty(objectType);
        }
    }
}
