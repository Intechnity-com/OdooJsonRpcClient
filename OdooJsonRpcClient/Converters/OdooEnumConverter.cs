using System;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Sends selection enums (members with <c>[OdooEnum("...")]</c> or <c>[EnumMember(Value = "...")]</c>) as Odoo keys,
    /// so they need no <c>[JsonConverter(typeof(StringEnumConverter))]</c>. Enums with own converter are not changed.
    /// Like <c>StringEnumConverter</c>: members without attribute are sent by name, undefined values as numbers.
    /// </summary>
    internal sealed class OdooEnumConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return enumType.IsEnum
                && !enumType.IsDefined(typeof(JsonConverterAttribute), false)
                && OdooEnumValue.IsOdooEnum(enumType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var field = value.GetType().GetField(value.ToString(), BindingFlags.Public | BindingFlags.Static);
            if (field == null)
                writer.WriteValue(Convert.ToInt64(value));
            else
                writer.WriteValue(OdooEnumValue.Find(field) ?? field.Name);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            var token = JToken.Load(reader);

            switch (token.Type)
            {
                case JTokenType.Null:
                case JTokenType.Boolean: // Odoo sends false for empty selection
                    return null;
                case JTokenType.Integer:
                    return Enum.ToObject(enumType, token.Value<long>());
                default:
                    var text = token.ToString();
                    foreach (var field in enumType.GetFields(BindingFlags.Public | BindingFlags.Static))
                        if (OdooEnumValue.Find(field) == text || field.Name == text)
                            return field.GetValue(null);
                    throw new JsonSerializationException($"Value: '{text}' not found in enum : '{enumType.FullName}'");
            }
        }
    }
}
