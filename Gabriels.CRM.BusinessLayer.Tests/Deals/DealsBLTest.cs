using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Deals
{
	[TestFixture]
	public class DealsBLTest
	{
		[Test]
		public async Task Test_GetDealStatusesAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDAL.Setup(dal => dal.GetDealTypesStatusesAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<DealTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  Website = new Website { IdWebsite = 0 }
			  });

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealTypesStatusesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDealByIdDealAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var contactsByContactIdsAllFieldsResultGetter = new Mock<IContactsByContactIdsAllFieldsResultGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			
			dealsDAL.Setup(dal => dal.GetDealByIdDealAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new DealInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
			  }); 

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, contactsByContactIdsAllFieldsResultGetter.Object, contactInfoByContactESInfoGetter.Object);

			//Act
			var result = await dealsBL.GetDealByIdDealAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
		
	}
}