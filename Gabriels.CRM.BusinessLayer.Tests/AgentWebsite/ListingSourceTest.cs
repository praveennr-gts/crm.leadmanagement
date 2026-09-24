using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The one rule for what a listing-source value means. Every call site in the BL, the handler
	/// and the sync service goes through these three methods, so this fixture is the rule's
	/// specification: values arrive from the database and from requests in any case, or empty.
	/// </summary>
	[TestFixture]
	public class ListingSourceTest
	{
		// ---- IsBrokerListings ----

		[TestCase("BrokerListings")]
		[TestCase("brokerlistings")]
		[TestCase("BROKERLISTINGS")]
		public void IsBrokerListings_BrokerListingsInAnyCase_IsTrue(string value)
		{
			Assert.That(ListingSource.IsBrokerListings(value), Is.True);
		}

		[TestCase("AgentListings")]
		[TestCase(null)]
		[TestCase("")]
		[TestCase("   ")]
		[TestCase("Broker Listings")]
		[TestCase("BrokerListings ")]
		[TestCase("garbage")]
		public void IsBrokerListings_AnythingElse_IsFalse(string value)
		{
			Assert.That(ListingSource.IsBrokerListings(value), Is.False);
		}

		// ---- Normalize: for values being read ----

		[TestCase("BrokerListings")]
		[TestCase("brokerListings")]
		public void Normalize_BrokerListingsInAnyCase_IsTheBrokerListingsConstant(string value)
		{
			Assert.That(ListingSource.Normalize(value), Is.EqualTo(ListingSource.BrokerListings));
		}

		[TestCase("AgentListings")]
		[TestCase("agentlistings")]
		[TestCase(null)]
		[TestCase("")]
		[TestCase("garbage")]
		public void Normalize_AnythingElse_IsTheAgentListingsConstant(string value)
		{
			// Unknown reads as AgentListings: pointing a carousel at the brokerage feed on the
			// strength of a bad value would be visible to site visitors.
			Assert.That(ListingSource.Normalize(value), Is.EqualTo(ListingSource.AgentListings));
		}

		[TestCase("BrokerListings")]
		[TestCase("AgentListings")]
		[TestCase("garbage")]
		public void Normalize_IsIdempotent(string value)
		{
			var once = ListingSource.Normalize(value);

			Assert.That(ListingSource.Normalize(once), Is.EqualTo(once));
		}

		// ---- TryParse: for values being written ----

		[TestCase("BrokerListings", "BrokerListings")]
		[TestCase("brokerlistings", "BrokerListings")]
		[TestCase("AgentListings", "AgentListings")]
		[TestCase("AGENTLISTINGS", "AgentListings")]
		public void TryParse_EitherValueInAnyCase_SucceedsWithTheConstant(string value, string expected)
		{
			var parsed = ListingSource.TryParse(value, out var result);

			Assert.That(parsed, Is.True);
			Assert.That(result, Is.EqualTo(expected));
		}

		[TestCase(null)]
		[TestCase("")]
		[TestCase("Broker Listings")]
		[TestCase("garbage")]
		public void TryParse_AnythingElse_FailsWithNull(string value)
		{
			// A typo from the front end must be refused, not read as AgentListings.
			var parsed = ListingSource.TryParse(value, out var result);

			Assert.That(parsed, Is.False);
			Assert.That(result, Is.Null);
		}
	}
}
