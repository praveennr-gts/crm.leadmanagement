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
        [Description("undefined")]
        Undefined = 0,
        /// <summary>
        /// Listing record type
        /// </summary>
        [Description("listings")]
        Listing = 1,

        /// <summary>
        /// Agent record type
        /// </summary>
        [Description("agents")]
        Agent = 2,

        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("brokers")]
        Broker = 3,

        /// <summary>
        /// Virtual record type
        /// </summary>
        [Description("Virtual")]
        Virtual = 4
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
        [Description("web")]
        Web,

        /// <summary>
        /// Agent record type
        /// </summary>
        [Description("walkin")]
        Walkin,

        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("call")]
        Call,


        /// <summary>
        /// Broker record type
        /// </summary>
        [Description("misc")]
        Misc
    }
}
