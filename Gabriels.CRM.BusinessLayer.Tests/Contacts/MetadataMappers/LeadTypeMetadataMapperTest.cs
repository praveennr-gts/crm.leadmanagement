using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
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
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object, dynamicDataProviderFactory.Object);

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
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object, dynamicDataProviderFactory.Object);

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
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);
			
			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(null);

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object, dynamicDataProviderFactory.Object);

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
			var dynamicDataProviderFactory = new Mock<IDynamicDataProviderFactory>();
			var contextGetter = new Mock<IContextGetter>();
			var contextSetter = new Mock<IContextSetter>();
			var dynamicDataProvider = new DynamicDataProvider(contextGetter.Object, contextSetter.Object);

			configurationBL.Setup(bl => bl.GetLeadTypesAsync(It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult(_collection));
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
							.Returns(new ApplicationUser { CurrentContext = new Context() });

			dynamicDataProviderFactory.Setup(factory => factory.CacheDataProvider).Returns(dynamicDataProvider);

			contextGetter.Setup(getter => getter.GetData(It.IsAny<string>())).Returns(null);

			var mapper = new LeadTypeMetadataMapper(configurationBL.Object, applicationUserProvider.Object, dynamicDataProviderFactory.Object);

			//Act
			var result = await mapper.GetRecordsByMetadataKeysAsync(new List<string> { testKey });

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
