using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class EducationManager : GenericManager<Education>, IEducationService
    {
        public EducationManager(IEducationDal educationDal) : base(educationDal)
        {
        }
    }
}
