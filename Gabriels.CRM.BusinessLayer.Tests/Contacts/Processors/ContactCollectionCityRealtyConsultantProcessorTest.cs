using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class ContactCollectionCityRealtyConsultantProcessorTest
	{
		[Test]
		public async Task Test_ProcessAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();

			accountDAL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<IntValueInfo>>()))
				.Returns(Task.FromResult(Enumerable.Empty<ApplicationUserInfo>()));

			var processor = new ContactCollectionCityRealtyConsultantProcessor(accountDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(new List<Contact>
			{
				new Contact
				{
					SecondaryOwners = new List<SecondaryOwner>
					{
						new SecondaryOwner { AssignmentType = SecondaryOwnerAssignmentType.CityRealty }
					}
				}
			});

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
