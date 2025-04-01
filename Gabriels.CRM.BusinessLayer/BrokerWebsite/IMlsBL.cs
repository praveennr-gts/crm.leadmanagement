using Gabriels.CRM.BusinessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public interface IMlsBL
    {        
        Task<bool> AddOfficeAsync(int idMLS, List<StringValue> idOffices);        
        Task<bool> DeleteOfficeAsync(string idOffice);
        Task<bool> UpdateOfficeAsync(int idMLS, string idOffice, bool officeStatus);
        Task<bool> UpdateOfficeStatusAsync(string idOffice, bool officeStatus);
    }
}
