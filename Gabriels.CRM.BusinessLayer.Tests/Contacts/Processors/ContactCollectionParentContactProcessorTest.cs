using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class ContactCollectionParentContactProcessorTest
	{
		[Test]
		public async Task Test_ProcessAsync()
		{
			//Arrange
			
			var contactDetailsByIdContactResultGetter = new Mock<IContactsByContactIdsResultGetter>();

			contactDetailsByIdContactResultGetter
				.Setup(
					getter => 
					getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			var processor = new ContactCollectionParentContactProcessor(contactDetailsByIdContactResultGetter.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(It.IsAny<IEnumerable<Contact>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
