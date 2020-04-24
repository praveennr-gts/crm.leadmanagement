using Gabriels.CRM.BusinessLayer.Contacts.Processors;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	/// <summary>
	/// Summary description for ContactPhoneProcessorTest
	/// </summary>
	[TestFixture]
	public class ContactPhoneProcessorTest
	{
		[Test]
		public void Test_HasContactDuplicatedPhoneNumbers_ReturnFalse_WhenContactOrContactPhoneIsNull()
		{
			//Arrange
			var contactPhoneProcessor = new ContactPhoneProcessor();

			//Act
			var result = contactPhoneProcessor.HasContactDuplicatedPhoneNumbers(It.IsAny<Contact>());

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_HasContactDuplicatedPhoneNumbers_ReturnTrue_WhenContactPhonesAreIdentical()
		{
			//Arrange
			var contact = new Contact
			{
				Phones = new List<ContactPhone>
				{
					new ContactPhone {Phone = "123-456-7788"},
					new ContactPhone {Phone = "123 (456) 7788"}
				}
			};

			var contactPhoneProcessor = new ContactPhoneProcessor();

			//Act
			var result = contactPhoneProcessor.HasContactDuplicatedPhoneNumbers(contact);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_HasContactDuplicatedPhoneNumbers_ReturnFalse_WhenContactPhonesAreDifferent()
		{
			//Arrange
			var contact = new Contact
			{
				Phones = new List<ContactPhone>
				{
					new ContactPhone {Phone = "123-456-7788"},
					new ContactPhone {Phone = "123 (456) 0000"}
				}
			};

			var contactPhoneProcessor = new ContactPhoneProcessor();

			//Act
			var result = contactPhoneProcessor.HasContactDuplicatedPhoneNumbers(contact);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_GetContactPhonesByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			contactsDAL.Setup(dal => dal.GetContactPhonesByIdContactAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactPhoneInfo>>(new List<ContactPhoneInfo>()));

			var contactPhoneProcessor = new ContactPhoneProcessor(contactsDAL.Object);

			//Act
			var result = await contactPhoneProcessor.GetContactPhonesByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
