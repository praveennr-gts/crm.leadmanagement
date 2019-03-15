using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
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
			var contactsDAL = new Mock<IContactsDAL>();

			contactsDAL.Setup(
				dal =>
					dal.SearchContactsAsync(It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(),
						It.IsAny<IEnumerable<int>>(), It.IsAny<string>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));


			var processor = new ContactCollectionParentContactProcessor(contactsDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await processor.ProcessAsync(It.IsAny<IEnumerable<Contact>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
