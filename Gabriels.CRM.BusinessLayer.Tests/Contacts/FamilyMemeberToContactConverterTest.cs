using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class FamilyMemeberToContactConverterTest
	{
		[Test]
		public async Task Test_ConvertContactFamilyMemberToContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();

			contactsDAL.Setup(
				dal =>
					dal.ConvertContactFamilyMemberToContactAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<IEnumerable<ContactTypeInfo>>())).Returns(Task.FromResult(new ContactFamilyMemberInfo { IdContactConverted = 1 }));

			contactsDAL.Setup(
				dal =>
					dal.SearchContactsByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<int>(), null))
					.Returns(Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo> { new ContactESInfo() }, 1)));

			var familyMemeberToContactConverter = new FamilyMemeberToContactConverter(contactsDAL.Object, metadataMapperFactory.Object);

			//Act
			var result =
				await
					familyMemeberToContactConverter.ConvertContactFamilyMemberToContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<IEnumerable<ContactType>>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
