using System;

namespace OdooJsonRpcClient.Models
{
    /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="OdooConfig"]/*'/>
    public class OdooConfig
    {
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ApiUrl"]/*'/>
        public string ApiUrl { get; }
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ApiUrlJson"]/*'/>
        public string ApiUrlJson => this.ApiUrl + "/jsonrpc";
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="DbName"]/*'/>
        public string DbName { get; }
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="UserName"]/*'/>
        public string UserName { get; }
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="Password"]/*'/>
        public string Password { get; }
        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="Timeout"]/*'/>
        public TimeSpan Timeout { get; }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="Context"]/*'/>
        public OdooContext Context { get; }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="Protocol"]/*'/>
        public Consts.OdooApiProtocol Protocol { get; } = Consts.OdooApiProtocol.JsonRpc;

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="RetryCount"]/*'/>
        public int RetryCount { get; set; } = 1;

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="RetryDelay"]/*'/>
        public TimeSpan RetryDelay { get; set; } = TimeSpan.FromMilliseconds(100);

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ValidateServerCertificate"]/*'/>
        public bool ValidateServerCertificate { get; set; } = true;

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="BasicAuthentication"]/*'/>
        public string BasicAuthentication { get; set; }

        /// <summary>Key of <c>HttpRequestMessage.Properties</c> with the config of the request (read by the certificate check).</summary>
        internal const string HttpRequestProperty = "OdooJsonRpcClient.OdooConfig";


        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ctor"]/*'/>
        public OdooConfig(string apiUrl, string dbName, string userName, string password, TimeSpan timeout = default(TimeSpan), Consts.OdooApiProtocol protocol = Consts.OdooApiProtocol.JsonRpc)
        {
            if (string.IsNullOrWhiteSpace(apiUrl)) throw new ArgumentException("Odoo url is required", nameof(apiUrl));
            this.ApiUrl = apiUrl.TrimEnd(new[] { '/' });
            this.DbName = dbName;
            this.UserName = userName;
            this.Password = password;
            this.Context = new OdooContext();
            this.Timeout = timeout;
            this.Protocol = protocol;
        }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ctor.Context"]/*'/>
        public OdooConfig(string apiUrl, string dbName, string userName, string password, OdooContext context, TimeSpan timeout = default(TimeSpan), Consts.OdooApiProtocol protocol = Consts.OdooApiProtocol.JsonRpc) : this(apiUrl, dbName, userName, password, timeout, protocol)
        {
            this.Context = new OdooContext(context);
        }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ctor.Language"]/*'/>
        public OdooConfig(string apiUrl, string dbName, string userName, string password, string language, TimeSpan timeout = default(TimeSpan), Consts.OdooApiProtocol protocol = Consts.OdooApiProtocol.JsonRpc) : this(apiUrl, dbName, userName, password, timeout, protocol)
        {
            this.Context = new OdooContext(language);
        }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="ctor.LanguageTimezone"]/*'/>
        public OdooConfig(string apiUrl, string dbName, string userName, string password, string language, string timezone, TimeSpan timeout = default(TimeSpan), Consts.OdooApiProtocol protocol = Consts.OdooApiProtocol.JsonRpc) : this(apiUrl, dbName, userName, password, timeout, protocol)
        {
            this.Context = new OdooContext(language, timezone);
        }

        /// <include file='../Docs/OdooConfig.xml' path='docs/member[@name="WithUser"]/*'/>
        public OdooConfig WithUser(string userName, string password)
        {
            return new OdooConfig(ApiUrl, DbName, userName, password, Context, Timeout, Protocol)
            {
                RetryCount = RetryCount,
                RetryDelay = RetryDelay,
                ValidateServerCertificate = ValidateServerCertificate,
                BasicAuthentication = BasicAuthentication
            };
        }
    }
}
