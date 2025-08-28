using CoreWCF;
using System.ServiceModel;
using OperationContractAttribute = CoreWCF.OperationContractAttribute;
using ServiceContractAttribute = CoreWCF.ServiceContractAttribute;

namespace oy_kullan.SOAP
{
    [ServiceContract] //Hizmet sözleşmesi
    public interface IResetPasswordService
    {
        [OperationContract]
        Task<bool> SendResetEmail(string email);

    }
}
