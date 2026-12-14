using System;
using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Converters;

namespace OdooJsonRpcClient.Models
{
    [JsonConverter(typeof(OdooModelConverter))]
    public class OdooPropertyInfo : IOdooAttributesModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("change_default")]
        public bool ChangeDefault { get; set; }

        [JsonProperty("company_dependent")]
        public bool CompanyDependent { get; set; }

        [JsonProperty("depends")]
        public string[] Depends { get; set; }

        [JsonProperty("manual")]
        public bool Manual { get; set; }

        [JsonProperty("readonly")]
        public bool Readonly { get; set; }

        [JsonProperty("required")]
        public bool ResultRequired { get; set; }

        [JsonProperty("searchable")]
        public bool Searchable { get; set; }

        [JsonProperty("sortable")]
        public bool Sortable { get; set; }

        [JsonProperty("store")]
        public bool Store { get; set; }

        [JsonProperty("string")]
        public string String { get; set; }

        [JsonProperty("help")]
        public string Help { get; set; }

        [JsonProperty("groups")]
        public string Groups { get; set; }

        [JsonProperty("selection")]
        public string[][] Selection { get; set; }

        [JsonProperty("translate")]
        public bool? Translate { get; set; }

        [JsonProperty("trim")]
        public bool? Trim { get; set; }


        [JsonProperty("relation")]
        public string Relation { get; set; }

        [JsonProperty("relation_field")]
        public string RelationField { get; set; }

        [JsonProperty("related")]
        public string Related { get; set; }

        [JsonProperty("group_operator")]
        public string GroupOperator { get; set; }

        [JsonProperty("digits")]
        public long[] Digits { get; set; }

        [JsonProperty("attachment")]
        public bool? Attachment { get; set; }

        [JsonIgnore]
        public OdooValueTypeEnum PropertyValueType => ToOdooValueTypeEnum(this.Type);

        public static OdooValueTypeEnum ToOdooValueTypeEnum(string value)
        {
            // json values are read as text
            if (value == OdooFieldType.Json)
                return OdooValueTypeEnum.Char;

            return (OdooValueTypeEnum)OdooModelMapper.ConvertToDotNetEnum(typeof(OdooValueTypeEnum), value);
        }
    }


    public enum OdooValueTypeEnum
    {
        [OdooEnum(OdooFieldType.Binary)]
        Binary,
        [OdooEnum(OdooFieldType.Boolean)]
        Boolean,
        [OdooEnum(OdooFieldType.Char)]
        Char,
        [OdooEnum(OdooFieldType.Date)]
        Date,
        [OdooEnum(OdooFieldType.Datetime)]
        Datetime,
        [OdooEnum(OdooFieldType.Float)]
        Float,
        [OdooEnum(OdooFieldType.Integer)]
        Integer,

        [OdooEnum(OdooFieldType.Monetary)]
        Monetary,

        [OdooEnum(OdooFieldType.Many2Many)]
        Many2Many,
        [OdooEnum(OdooFieldType.Many2One)]
        Many2One,
        [OdooEnum(OdooFieldType.Many2OneReference)]
        Many2OneReference,
        [OdooEnum(OdooFieldType.One2Many)]
        One2Many,
        [OdooEnum(OdooFieldType.One2One)]
        One2One,
        [OdooEnum(OdooFieldType.Related)]
        Reference,

        [OdooEnum(OdooFieldType.Selection)]
        Selection,
        [OdooEnum(OdooFieldType.Text)]
        Text,
        [OdooEnum(OdooFieldType.Html)]
        Html,
        [OdooEnum(OdooFieldType.PropertiesDefinition)]
        PropertiesDefinition,
        [OdooEnum(OdooFieldType.Properties)]
        Properties
    };
}