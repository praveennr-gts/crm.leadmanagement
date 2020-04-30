using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Record.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Abstract
{
    public interface IRawAgentBrokerRecord : IRawRecord
    {
        AgentBrokerDescriptionBase Description { get; }
        AgentBrokerFeatures Features { get; }
        FlagsBase Flags { get; }
        new AgentBrokerMediaBase Media { get; }
        new AgentBrokerMetaBase Meta { get; }
    }
}