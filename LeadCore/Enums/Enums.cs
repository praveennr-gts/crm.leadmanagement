using System.ComponentModel;

namespace Gabriels.CRM.LeadCore
{
    /// <summary>
    /// Types of record types to search
    /// </summary>
    /// <summary>
    /// Types of record types available in the pipeline
    /// </summary>
    public enum RecordType
    {
        /// <summary>
        /// Listing record type
        /// </summary>
        [Description("Listings")]
        Listing = 1,

        /// <summary>
        /// Agent record type
        /// </summary>
        [Description("Agents")]
        Agent = 2,

        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("Brokers")]
        Broker = 3
    }
    /// <summary>
    /// LeadType
    /// </summary>
    /// <summary>
    /// Types of leads 
    /// </summary>
    public enum LeadType
    {
        /// <summary>
        /// Listing record type
        /// </summary>
        [Description("Web")]
        Web,

        /// <summary>
        /// Agent record type
        /// </summary>
        [Description("Walkin")]
        Walkin,

        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("Call")]
        Call,


        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("Misc")]
        Misc
    }
}
