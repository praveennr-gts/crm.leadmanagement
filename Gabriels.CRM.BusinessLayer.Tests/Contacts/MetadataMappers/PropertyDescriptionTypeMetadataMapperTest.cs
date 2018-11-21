using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.MetadataMappers
{
	[TestFixture]
	public class PropertyDescriptionTypeMetadataMapperTest
	{
		private const string testKey = "test";
		private readonly IEnumerable<PropertyDescriptionType> _collection = new List<PropertyDescriptionType> { new PropertyDescriptionType { Key = testKey } };

		[Test]
		public async Task Test_GetMetadataKeyByIdAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();

			configurationBL.Setup(bl => bl.GetPropertyDescriptionTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new PropertyDescriptionTypeMetadataMapper(configurationBL.Object);

			//Act
			var result = await mapper.GetMetadataKeyByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMetadataKeysByIdsAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();

			configurationBL.Setup(bl => bl.GetPropertyDescriptionTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new PropertyDescriptionTypeMetadataMapper(configurationBL.Object);

			//Act
			var result = await mapper.GetMetadataKeysByIdsAsync(new List<int> { It.IsAny<int>() });

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_GetRecordByMetadataKeyAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();

			configurationBL.Setup(bl => bl.GetPropertyDescriptionTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new PropertyDescriptionTypeMetadataMapper(configurationBL.Object);

			//Act
			var result = await mapper.GetRecordByMetadataKeyAsync(testKey);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRecordsByMetadataKeysAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();

			configurationBL.Setup(bl => bl.GetPropertyDescriptionTypesAsync())
				.Returns(Task.FromResult(_collection));

			var mapper = new PropertyDescriptionTypeMetadataMapper(configurationBL.Object);

			//Act
			var result = await mapper.GetRecordsByMetadataKeysAsync(new List<string> { testKey });

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
