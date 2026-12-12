namespace OdooJsonRpcClient.Models
{
    public interface IOdooModel : IOdooAttributesModel
    {
         long Id { get; set; }
    }
}