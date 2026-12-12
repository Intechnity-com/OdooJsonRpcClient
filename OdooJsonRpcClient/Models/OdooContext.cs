using System.Collections.Generic;
using OdooJsonRpcClient.Consts;
using System.Linq;

namespace OdooJsonRpcClient.Models
{
    /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="OdooContext"]/*'/>
    public class OdooContext : Dictionary<string, object>
    {
        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="Language"]/*'/>
        public string Language
        {
            get => TryGetValue(OdooContextKey.Lang, out var result) ? result as string : default;
            set => SetValue(OdooContextKey.Lang, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="Timezone"]/*'/>
        public string Timezone
        {
            get => TryGetValue(OdooContextKey.Tz, out var result) ? result as string : default;
            set => SetValue(OdooContextKey.Tz, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="Tag"]/*'/>
        public string Tag
        {
            get => TryGetValue(OdooContextKey.Tag, out var result) ? result as string : default;
            set => SetValue(OdooContextKey.Tag, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ActiveModel"]/*'/>
        public string ActiveModel
        {
            get => TryGetValue(OdooContextKey.ActiveModel, out var result) ? result as string : default;
            set => SetValue(OdooContextKey.ActiveModel, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="DefaultIsCompany"]/*'/>
        public bool? DefaultIsCompany
        {
            get => TryGetValue(OdooContextKey.DefaultIsCompany, out var result) ? result as bool? : default;
            set => SetValue(OdooContextKey.DefaultIsCompany, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ForceCompany"]/*'/>
        public long? ForceCompany
        {
            get => TryGetValue(OdooContextKey.ForceCompany, out var result) ? ToNullableLong(result) : default;
            set => SetValue(OdooContextKey.ForceCompany, value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="AllowedCompanyId"]/*'/>
        public long? AllowedCompanyId
        {
            get => TryGetValue(OdooContextKey.AllowedCompanyIds, out var result) ? ToNullableLong((result as System.Collections.IEnumerable)?.Cast<object>().FirstOrDefault()) : default;
            set => SetValue(OdooContextKey.AllowedCompanyIds, value.HasValue ? new long[] { value.Value } : default);
        }


        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ctor"]/*'/>
        public OdooContext() { }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ctor.Language"]/*'/>
        public OdooContext(string language)
        {
            Language = language;
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ctor.LanguageTimezone"]/*'/>
        public OdooContext(string language, string timezone) : this(language)
        {
            Timezone = timezone;
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ctor.Dictionary"]/*'/>
        public OdooContext(Dictionary<string, object> dict)
        {
            if (dict == null) return;

            foreach (var keyValuePair in dict)
                SetValue(keyValuePair.Key, keyValuePair.Value);
        }

        /// <include file='../Docs/OdooContext.xml' path='docs/member[@name="ctor.Merge"]/*'/>
        public OdooContext(params OdooContext[] dicts)
        {
            if (dicts == null) return;

            foreach (var dict in dicts.Where(x => x != null))
                foreach (var keyValuePair in dict)
                    SetValue(keyValuePair.Key, keyValuePair.Value);
        }

        private static long? ToNullableLong(object value)
        {
            switch (value)
            {
                case null:
                    return null;
                case long l:
                    return l;
                case int i:
                    return i;
                default:
                    try { return System.Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture); }
                    catch (System.Exception) { return null; }
            }
        }


        private void SetValue(string key, object value)
        {
            if (value == null && ContainsKey(key))
                Remove(key);
            else
                this[key] = value;
        }
    }
}
