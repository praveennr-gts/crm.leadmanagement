using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Abstract
{
    public interface IAgentESInfo : IRawAgentBrokerRecord
    {
        new AgentFeatures Features { get; }
        AgentAdvertiser Advertiser { get; }
        Elements.Broker Broker { get; }
        Team Team { get; }
        new AgentDescription Description { get; }
        new AgentFlags Flags { get; }
        new AgentMedia Media { get; }
        new AgentMeta Meta { get; }
    }
}