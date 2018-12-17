using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.MetadataMappers
{
	[TestFixture]
	public class LeadTypeMetadataMapperTest
	{
		private const string testKey = "test";
		private readonly IEnumerable<LeadType> _collection = new List<LeadType> { new LeadType { Key = testKey } };

		[Test]
		public async Task Test_GetMetadataKeyByIdAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object);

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
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object);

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
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object);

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
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object);

			//Act
			var result = await mapper.GetRecordsByMetadataKeysAsync(new List<string> { testKey });

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
