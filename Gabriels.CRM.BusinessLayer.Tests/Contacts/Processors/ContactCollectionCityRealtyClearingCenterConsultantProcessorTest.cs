using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Constants;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts.Processors
{
	[TestFixture]
	public class ContactCollectionCityRealtyClearingCenterConsultantProcessorTest
	{
		private IEnumerable<ApplicationUser> appUsers;
		private IEnumerable<Contact> contacts;
		private IEnumerable<ContactAssignment> contactAssignments;

		[SetUp]
		public void Setup()
		{
			appUsers = new List<ApplicationUser>
			{
				new ApplicationUser{IdAppUser = 1, FirstName = "cityrealty", LastName = "consultant"},
				new ApplicationUser{IdAppUser = 2, FirstName = "cityrealty", LastName = "manager"},
				new ApplicationUser{IdAppUser = 3, FirstName = "clearingcenter", LastName = "consultant"},
				new ApplicationUser{IdAppUser = 4, FirstName = "clearingcenter", LastName = "manager"},
			};

			contacts = new List<Contact>
			{
				new Contact
				{
					SecondaryOwners = new List<SecondaryOwner>
					{
						new SecondaryOwner{IdAppUser = 1, IdAgent = "idagent", AssignmentType = SecondaryOwnerAssignmentType.CityRealty},
						new SecondaryOwner{IdAppUser = 2, IdAgent = null, AssignmentType = SecondaryOwnerAssignmentType.CityRealty},
						new SecondaryOwner{IdAppUser = 3, IdAgent = "idagent", AssignmentType = SecondaryOwnerAssignmentType.ClearingCenter},
						new SecondaryOwner{IdAppUser = 4, IdAgent = null, AssignmentType = SecondaryOwnerAssignmentType.ClearingCenter},
					}
				}
			};

			contactAssignments = new List<ContactAssignment>
			{
				new ContactAssignment()
			};
		}

		[Test]
		public async Task Test_ProcessForCityRealtyConsultantAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			//Act
			await processor.ProcessAsync(contacts.FirstOrDefault());

			//Assert
			Assert.IsTrue(string.Equals(contacts.First().Consultant, "cityrealty consultant"));
		}

		[Test]
		public async Task Test_ProcessForCityRealtyManagerAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers.Where(item => item.IdAppUser > 1)));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 1);

			//Act
			await processor.ProcessAsync(contacts.FirstOrDefault());

			//Assert
			Assert.IsTrue(string.Equals(contacts.First().Consultant, "cityrealty manager"));
		}

		[Test]
		public async Task Test_ProcessForClearingCenterConsultantAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers.Where(item => item.IdAppUser > 2)));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 2);

			//Act
			await processor.ProcessAsync(contacts.FirstOrDefault());

			//Assert
			Assert.IsTrue(string.Equals(contacts.First().Consultant, "clearingcenter consultant"));
		}

		[Test]
		public async Task Test_ProcessForClearingCenterManagerAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers.Where(item => item.IdAppUser > 3)));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 3);

			//Act
			await processor.ProcessAsync(contacts.FirstOrDefault());

			//Assert
			Assert.IsTrue(string.Equals(contacts.First().Consultant, "clearingcenter manager"));
		}

		[Test]
		public async Task Test_ProcessContactAssignmentsForCityRealtyConsultantAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			//Act
			await processor.ProcessAsync(contacts, contactAssignments);

			//Assert
			Assert.IsTrue(string.Equals(contactAssignments.First().ConsultantName, "cityrealty consultant"));
		}

		[Test]
		public async Task Test_ProcessContactAssignmentsForCityRealtyManagerAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 1);

			//Act
			await processor.ProcessAsync(contacts, contactAssignments);

			//Assert
			Assert.IsTrue(string.Equals(contactAssignments.First().ConsultantName, "cityrealty manager"));
		}

		[Test]
		public async Task Test_ProcessContactAssignmentsForClearingCenterConsultantAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 2);

			//Act
			await processor.ProcessAsync(contacts, contactAssignments);

			//Assert
			Assert.IsTrue(string.Equals(contactAssignments.First().ConsultantName, "clearingcenter consultant"));
		}

		[Test]
		public async Task Test_ProcessContactAssignmentsForClearingCenterManagerAsync()
		{
			//Arrange
			var accountBL = new Mock<IAccountBL>();

			accountBL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>()))
				.Returns(Task.FromResult(appUsers));

			var processor = new ContactCollectionCityRealtyClearingCenterConsultantProcessor(accountBL.Object);

			contacts.First().SecondaryOwners = contacts.First().SecondaryOwners.Where(item => item.IdAppUser > 3);

			//Act
			await processor.ProcessAsync(contacts, contactAssignments);

			//Assert
			Assert.IsTrue(string.Equals(contactAssignments.First().ConsultantName, "clearingcenter manager"));
		}
	}
}
