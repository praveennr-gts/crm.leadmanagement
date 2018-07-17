using Gabriels.CRM.Common.Serialization;
using NUnit.Framework;

namespace Gabriels.CRM.Common.Tests.Serialization
{
	[TestFixture]
	public class JSSerializerTest
	{
		[Test]
		public void Test_Serialize_When_Object_Is_Null_Returns_Null()
		{
			//Arrange

			var jsSerializer = new JSSerializer();

			//Act
			var result = jsSerializer.Serialize(null);

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public void Test_Serialize_When_Object_Is_Not_Null_Returns_Serialized_String()
		{
			//Arrange

			var jsSerializer = new JSSerializer();

			//Act
			var result = jsSerializer.Serialize(new object());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
