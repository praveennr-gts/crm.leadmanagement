using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.MetadataMappers
{
	[TestFixture]
	public class ContactRelationshipTypeMetadataMapperTest
	{
		private const string testKey = "test";
		private readonly IEnumerable<ContactRelationshipType> _collection = new List<ContactRelationshipType> { new ContactRelationshipType { Key = testKey } };

		[Test]
		public async Task Test_GetMetadataKeyByIdAsync()
		{
			//Arrange
			var contactsBL = new Mock<IContactsBL>();

			contactsBL.Setup(bl => bl.GetContactRelationshipTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new ContactRelationshipTypeMetadataMapper
			{
				ContactsBL = contactsBL.Object
			}; ;

			//Act
			var result = await mapper.GetMetadataKeyByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMetadataKeysByIdsAsync()
		{
			//Arrange
			var contactsBL = new Mock<IContactsBL>();

			contactsBL.Setup(bl => bl.GetContactRelationshipTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new ContactRelationshipTypeMetadataMapper
			{
				ContactsBL = contactsBL.Object
			};

			//Act
			var result = await mapper.GetMetadataKeysByIdsAsync(new List<int> { It.IsAny<int>() });

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_GetRecordByMetadataKeyAsync()
		{
			//Arrange
			var contactsBL = new Mock<IContactsBL>();

			contactsBL.Setup(bl => bl.GetContactRelationshipTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new ContactRelationshipTypeMetadataMapper
			{
				ContactsBL = contactsBL.Object
			};

			//Act
			var result = await mapper.GetRecordByMetadataKeyAsync(testKey);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRecordsByMetadataKeysAsync()
		{
			//Arrange
			var contactsBL = new Mock<IContactsBL>();

			contactsBL.Setup(bl => bl.GetContactRelationshipTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new ContactRelationshipTypeMetadataMapper
			{
				ContactsBL = contactsBL.Object
			};

			//Act
			var result = await mapper.GetRecordsByMetadataKeysAsync(new List<string> { testKey });

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
