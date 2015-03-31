using System;
using System.Text;
using log4net;


namespace Gabriels.CRM.LeadCore.Exceptions
{
    /// <summary>
    /// Class to log the exceptions - stolen from cms 
    /// </summary>
    public class ExceptionLogger
    {
        #region Fields
        private static readonly ILog Log;
        #endregion
        #region Fields
        private static readonly ILog LeadLog;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes the exception logger
        /// </summary>
        static ExceptionLogger()
        {
            // initialize the logger
            Log = LogManager.GetLogger("CRMExceptionLogger");
            LeadLog = LogManager.GetLogger("CRMFailedLeadLogger");
        }
        #endregion

        #region Log Exception
        /// <summary>
        /// Static method used to build the exception details message
        /// </summary>
        /// <param name="CRMException">The exception to write error details about.</param>
        /// <param name="GUID">The exception GUID stored.</param>
        /// <returns>The message to log</returns>
        public static String BuildExceptionMessage(LeadCore.Exceptions.CRMException CRMException, out String GUID)
        {
            // create a new GUID for this exceptions
            GUID = Guid.NewGuid().ToString();

            // create a string builder based off the formatted details of the exception and guid
            StringBuilder sb = new StringBuilder(FormatExceptionDetails(CRMException, GUID));

            // add end line separators for easier reading
            sb.AppendLine("==============================================================================================================================================");
            sb.AppendLine("==============================================================================================================================================");

            // set log4net properties
            ThreadContext.Properties["GUID"] = CRMException.GUID;
            ThreadContext.Properties["ExceptionMessage"] = CRMException.ExceptionMessage;

            // return the error data
            return sb.ToString();
        }

        /// <summary>
        /// Static method used to write exception details to the log file.
        /// </summary>
        /// <param name="CRMException">The exception to write error details about.</param>
        /// <param name="AddToFailedLeadLog">If True logs the exception into separate log</param>
        /// <returns>Returns a unique identifier for this errors</returns>
        public static String LogException(LeadCore.Exceptions.CRMException CRMException, bool AddToFailedLeadLog = false)
        {
            // create a new GUID for this exceptions
            String guid;
            String message = BuildExceptionMessage(CRMException, out guid);

            // write the error data
            Log.Error(message);


            //if AddToFailedLeadLog writes the error data to separate log for ease of processing
            if (AddToFailedLeadLog)
            {
                LeadLog.Error(message);
            }
            

            // return the GUID
            return guid;
        }

        /// <summary>
        /// Static method used to write debug exception details to the log file.
        /// </summary>
        /// <param name="CMSException">The exception to write error details about.</param>
        /// <returns>Returns a unique identifier for this errors</returns>
        public static String LogDebugError(LeadCore.Exceptions.CRMException CMSException)
        {
            // create a new GUID for this exceptions
            String guid;
            String message = BuildExceptionMessage(CMSException, out guid);

            // write the error data
            Log.Debug(message);

            // return the GUID
            return guid;
        }

        
        
        #endregion

        #region FormatExceptionDetails
        /// <summary>
        /// Helper method used to format exception details to be used for display or logging.
        /// </summary>
        /// <param name="CRMException">The <see cref="CRMException"/> to write error details about.</param>
        /// <param name="GUID">A <see cref="Guid"/> uniquely associated with the exception.</param>
        /// <returns>A string with the formatted details of the exception.</returns>
        public static String FormatExceptionDetails(LeadCore.Exceptions.CRMException CRMException, String GUID)
        {
            // initialize a new string builder to write the exception details to
            StringBuilder sb = new StringBuilder();

            CRMException.PopulateFields(GUID);

            // add the error details
            sb.AppendLine("Occurred At         :: " + CRMException.OcurredAt);
            sb.AppendLine("Error ID            :: " + CRMException.GUID);
            sb.AppendLine("----------------------");
            sb.AppendLine(CRMException.ExceptionMessage);

            return sb.ToString();
        }
        #endregion
    }

    

}