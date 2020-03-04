using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Linq.Expressions;
using System;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingSearch
{
	[TestFixture]
	public class ListingSearchContactsBLTests
	{
		[Test]
		public async Task Test_GetContactsByIdCampaignAsync()
		{
			//Arrange

			var listingSearchContactsDAL = new Mock<IListingSearchContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();

			listingSearchContactsDAL.Setup(dal => dal.GetContactsByIdCampaign(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			
			contactsByContactIdsResultGetter
			.Setup(
				getter =>
					getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
			.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			var listingSearchContactsBL = new ListingSearchContactsBL( applicationUserProvider.Object, contactsByContactIdsResultGetter.Object, listingSearchContactsDAL.Object);

			//Act
			var result = await listingSearchContactsBL.GetContactsByIdCampaignAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}