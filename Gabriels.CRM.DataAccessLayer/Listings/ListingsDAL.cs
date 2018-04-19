using System.Data;
using System.Threading.Tasks;
using Dapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
    class ListingsDAL : BaseDataAccessLayer, IListingsDAL
    {
        public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
        {
            await ExecuteAsync(async connection =>
            {
                await connection.ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate", new { IdListing = idListing, IdEmailTemplate = idEmailTemplate }, null, Configuration.SqlTimeout, CommandType.StoredProcedure);
            });
        }
    }
}
