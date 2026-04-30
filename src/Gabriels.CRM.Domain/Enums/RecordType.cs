using System.ComponentModel;

namespace Gabriels.CRM.Domain.Enums;

public enum RecordType
{
    [Description("undefined")]
    Undefined = 0,

    [Description("listings")]
    Listing = 1,

    [Description("agents")]
    Agent = 2,

    [Description("brokers")]
    Broker = 3,
}
