using OdooJsonRpcClient;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.DependencyInjection
{
    /// <summary>
    /// <see cref="OdooRepository{T}"/> with one constructor - the container can not choose between
    /// <c>OdooRepository(OdooConfig)</c> and <c>OdooRepository(OdooClient)</c>, and this one uses the client with HttpClient from the factory.
    /// </summary>
    internal sealed class OdooClientRepository<T> : OdooRepository<T> where T : class, IOdooModel, new()
    {
        public OdooClientRepository(OdooClient odooClient) : base(odooClient)
        {
        }
    }
}
