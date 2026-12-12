using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class CertificateManager : GenericManager<Certificate>, ICertificateService
    {
        public CertificateManager(ICertificateDal certificateDal) : base(certificateDal)
        {
        }
    }
}
