using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class ContactCollectionCompanyInfoProcessorTest
	{
		[Test]
		public async Task Test_ProcessAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();

			contactsDAL.Setup(dal => dal.GetContactCompaniesByIdsAsync(It.IsAny<IEnumerable<IntValueInfo>>()))
				.Returns(Task.FromResult((IEnumerable<ContactCompanyInfo>)new List<ContactCompanyInfo>()));


			var processor = new ContactCollectionCompanyInfoProcessor(contactsDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(It.IsAny<IEnumerable<Contact>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
