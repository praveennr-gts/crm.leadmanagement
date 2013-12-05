using System;
using System.Text;
namespace Gabriels.CRM.LeadCore.Exceptions
{
    /// <summary>
    /// General class for exception handling in CRM
    /// </summary>
    public class CRMException : Exception
    {
        #region Fields
        
        #region Debug Fields

        /// <summary>
        /// Date time when error occurred
        /// </summary>
        public DateTime OcurredAt;

        /// <summary>
        /// GUID
        /// </summary>
        public String GUID;

        ///// <summary>
        ///// Lead related data
        ///// </summary>
        //public String LeadPostInfo;

        /// <summary>
        /// Exception Message
        /// </summary>
        public String ExceptionMessage;

        #endregion

        #endregion
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CRMException"/> class with a 
        /// specified error message.
        /// </summary>
        /// <param name="Message">The message that describes the error.</param>
        public CRMException(String Message)
            : base(Message)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CRMException"/> class with a 
        /// default error message and an inner exception.
        /// </summary>
        /// <param name="Ex">The inner exception that caused the error.</param>
        public CRMException(Exception Ex)
            : base("There was an error with lead processing.", Ex)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CRMException"/> class with a 
        /// specified error message and an inner exception that is the source of the error.
        /// </summary>
        /// <param name="Message">The message that describes the error.</param>
        /// <param name="Ex">The inner exception that caused the error.</param>
        public CRMException(String Message, Exception Ex)
            : base(Message, Ex)
        {
            
        }

        #endregion
        #region Methods

        #region PopulateFields

        /// <summary>
        /// Used to populate the fields of the current exception based on the exception members
        /// </summary>
        /// <param name="ExceptionGUID">The GUID of the exception</param>
        public void PopulateFields(String ExceptionGUID)
        {
            OcurredAt = DateTime.Now.ToUniversalTime();
            GUID = ExceptionGUID;
            ExceptionMessage = GetExceptionMessageAndStackTrace(this);
        }


        #endregion

        /// <summary>
        /// Used to populate the fields of the current exception based on the exception members
        /// </summary>
        /// <param name="Exception">The GUID of the exception</param>
        public static String GetExceptionMessageAndStackTrace(Exception Exception)
        {
            // initialize a new string builder to write the exception details to
            StringBuilder sb = new StringBuilder();

            // tab character for indentation
            String tab = String.Empty;
            while (Exception != null)
            {
                // add exception type and message
                sb.AppendLine(tab + "Exception        :: " + Exception.GetType());
                sb.AppendLine(tab + "Message          :: " + Exception.Message);

                // if stack trace exists
                if (Exception.StackTrace != null)
                {
                    sb.AppendLine(tab + "Stack Trace      :: ");
                    sb.AppendLine(tab + Exception.StackTrace.Replace("\r\n", "\r\n" + tab));
                }

                // get the inner exception
                Exception = Exception.InnerException;
                // increase indenting
                tab += "\t";
            }

            return sb.ToString();
        }

        #endregion
    }
}