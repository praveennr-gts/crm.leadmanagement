using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayerContracts.Templates;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Templates
{
	[TestFixture]
	public class TemplatesBLTest
	{
		[Test]
		public async Task Test_GetTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.GetTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult<IEnumerable<TemplateDraftInfo>>(
				new List<TemplateDraftInfo>
				{
					new TemplateDraftInfo()
				}));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object,
				timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.GetTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_GetEmailTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.GetEmailPrintTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult<IEnumerable<EmailTemplateDraftInfo>>(
				new List<EmailTemplateDraftInfo>
				{
					new EmailTemplateDraftInfo()
				}));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.GetEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<TemplateType>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_SaveTemplateDraftAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.SaveTemplateDraftAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object, 
				timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.SaveTemplateDraftAsync(It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_SaveEmailTemplateDraftAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.SaveEmailTemplateDraftAsync(It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object,
				timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.SaveEmailTemplateDraftAsync(It.IsAny<int>(), It.IsAny<TemplateType>(),
				It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_DeleteTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.DeleteTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object,
				timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.DeleteTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<TemplateType>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_DeleteEmailTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.DeleteEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var emailTemplatesBL = new TemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object,
				timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.DeleteEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<TemplateType>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetTemplateShareOptionAsync()
		{
			//Arrange
			var shareTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			var testValue = new ShareOptionInfo
			{
				Type = ShareType.Private,
				Users = new List<ShareUserInfo> { new ShareUserInfo { IdAppUser = 1, Name = "test name" } }
			};
			shareTemplatesDAL.Setup(dal => dal.GetTemplateShareOptionAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(testValue));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var templatesBL = new TemplatesBL(shareTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetTemplateShareOptionAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.AreEqual(result.Type, ShareType.Private);
			Assert.AreEqual(result.Users[0].IdAppUser, 1);
			Assert.AreEqual(result.Users[0].Name, "test name");
		}

		[Test]
		public async Task Test_GetTemplateSharingRulesAsync()
		{
			//Arrange
			var shareTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			shareTemplatesDAL.Setup(dal => dal.GetEmailTemplateSharingRulesAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<SharingRuleInfo>)new List<SharingRuleInfo>()));

			var templatesBL = new TemplatesBL(shareTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetEmailTemplateSharingRulesAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SaveTemplateShareOptionAsync()
		{
			//Arrange
			var shareTemplatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			shareTemplatesDAL.Setup(dal => dal.SaveTemplateShareOptionAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<SharingRuleInfo>>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var templatesBL = new TemplatesBL(shareTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.SaveTemplateShareOptionAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<SharingRule>>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetTemplateByIdAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetTemplateByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new TemplateInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetTemplateByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTemplateByIdAsync_WhenTemplateIsNullShouldReturnNull()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetTemplateByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult((TemplateInfo)null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetTemplateByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetTemplatesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetTemplatesAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<TemplateInfo>, int>(Enumerable.Empty<TemplateInfo>(), 0)));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetTemplatesAsync(It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.AddTemplateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>()))
				.Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.AddTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdateTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.UpdateTemplateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(),
				It.IsAny<IEnumerable<IntValueInfo>>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.UpdateTemplateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_DeleteTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.DeleteTemplateAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.DeleteTemplateAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetCrossMarketingWebsiteTemplatesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetCrossMarketingWebsiteTemplatesAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<TemplateInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetCrossMarketingWebsiteTemplatesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_EnableCrossMarketingSettingForTemplatesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.EnableCrossMarketingSettingForTemplatesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<IntValueInfo>>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.EnableCrossMarketingSettingForTemplatesAsync(It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetTemplatesTagsAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetTemplatesTagsAsync()).Returns(Task.FromResult(Enumerable.Empty<TemplatesTagsInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetTemplatesTagsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetEmailTemplatesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetEmailTemplatesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<EmailTemplateInfo>, int>(Enumerable.Empty<EmailTemplateInfo>(), 0)));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });
			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetEmailTemplatesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetThemesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetThemesAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Empty<ThemeInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetThemesAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetFavoriteTemplatesAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetFavoriteTemplatesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<EmailTemplateInfo>, int>(Enumerable.Empty<EmailTemplateInfo>(), 0)));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});
			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetFavoriteTemplatesAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetFavoriteEmailTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.SetFavoriteEmailTemplateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.SetFavoriteEmailTemplateAsync(It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetEmailTemplateByIdAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			templatesDAL.Setup(dal => dal.GetEmailTemplateByIdAsync(It.IsAny<int>(),
					It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult(new EmailTemplateInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object,
				listingsBL.Object, configurationBL.Object);

			//Act
			var result = await templatesBL.GetEmailTemplateByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetEmailSubjectInvalidTermsAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.GetEmailSubjectInvalidTermsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<string>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.GetEmailSubjectInvalidTermsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateEmailTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			templatesDAL.Setup(dal => dal.UpdateEmailTemplateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, listingsBL.Object, configurationBL.Object);

			//Act
			var result = await templatesBL.UpdateEmailTemplateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetTemplateFooterHtmlAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			templatesDAL.Setup(dal => dal.GetTemplateFooterHtmlAsync(It.IsAny<int>())).Returns(Task.FromResult(String.Empty));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await templatesBL.GetTemplateFooterHtmlAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddEmailTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			templatesDAL.Setup(dal => dal.AddEmailTemplateAsync(
				It.IsAny<int>(),
				It.IsAny<int>(),
				It.IsAny<int>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int?>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>())
			).Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, listingsBL.Object, configurationBL.Object);

			//Act
			var result = await templatesBL.AddEmailTemplateAsync(
				It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int?>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>(),
				It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MoveEmailTemplateGroupAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			templatesDAL.Setup(dal => dal.MoveEmailTemplateGroupAsync(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult<int>(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await templatesBL.MoveEmailTemplateGroupAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetEmailTemplateListingSectionAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			templatesDAL.Setup(dal => dal.GetEmailTemplateListingSectionAsync())
			.Returns(Task.FromResult<IEnumerable<TemplateListingSectionInfo>>(new List<TemplateListingSectionInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await templatesBL.GetEmailTemplateListingSectionAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetEmailTemplateGroupsAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			templatesDAL.Setup(dal => dal.GetEmailTemplateGroupsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
			.Returns(Task.FromResult<List<KeyValuePair<string, int>>>(new List<KeyValuePair<string, int>>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await templatesBL.GetEmailTemplateGroupsAsync();

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_DeleteEmailTemplateAsync()
		{
			//Arrange
			var templatesDAL = new Mock<ITemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			templatesDAL.Setup(dal => dal.DeleteEmailTemplateAsync(It.IsAny<int>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var templatesBL = new TemplatesBL(templatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await templatesBL.DeleteEmailTemplateAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result > 0);
		}
	}
}