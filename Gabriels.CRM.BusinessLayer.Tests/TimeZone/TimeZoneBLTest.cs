using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.DataAccessLayerContracts.TimeZone;
using Moq;
using NUnit.Framework;
using TimeZoneInfo = Gabriels.CRM.DataAccessLayer.Entities.TimeZone.TimeZoneInfo;

namespace Gabriels.CRM.BusinessLayer.Tests.TimeZone
{
	[TestFixture]
	public class TestTimeZoneBLTest
	{
		[Test]
		public void Test_ConvertTime()
		{
			//Arrange

			//Act

			//Assert
		}

		[Test]
		public async Task Test_GetTimeZoneInfoByUser()
		{
			//Arrange
			var collectionCount = 5;
			var timezoneInfo = new TimeZoneInfo();
			var timeZoneDal = new Mock<ITimeZoneDAL>();

			timeZoneDal.Setup(dal => dal.GetTimeZoneInfoByUser(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Repeat(timezoneInfo, collectionCount)));

			var timezoneBL = new TimeZoneBL(timeZoneDal.Object);
			
			//Act
			var result = await timezoneBL.GetTimeZoneInfoByUser(It.IsAny<int>());

			//Assert
			Assert.AreEqual(result.Count(), collectionCount);
		}
	}
}
