using System;
using System.Text;
using log4net;


namespace Gabriels.CRM.ExchangeWebServicesSync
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
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes the exception logger
        /// </summary>
        static ExceptionLogger()
        {
            // initialize the logger
            Log = LogManager.GetLogger("ExceptionLogger");
        }
        #endregion

        #region Log Exception
        /// <summary>
        /// Static method used to build the exception details message
        /// </summary>
        /// <param name="CRMException">The exception to write error details about.</param>
        /// <param name="GUID">The exception GUID stored.</param>
        /// <returns>The message to log</returns>
        public static String BuildExceptionMessage(EWSException EWSException, out String GUID)
        {
            // create a new GUID for this exceptions
            GUID = Guid.NewGuid().ToString();

            // create a string builder based off the formatted details of the exception and guid
            StringBuilder sb = new StringBuilder(FormatExceptionDetails(EWSException, GUID));

            // add end line separators for easier reading
            sb.AppendLine("==============================================================================================================================================");
            sb.AppendLine("==============================================================================================================================================");

            // set log4net properties
            ThreadContext.Properties["GUID"] = EWSException.GUID;
            ThreadContext.Properties["ExceptionMessage"] = EWSException.ExceptionMessage;

            // return the error data
            return sb.ToString();
        }

        /// <summary>
        /// Static method used to write exception details to the log file.
        /// </summary>
        /// <param name="EWSException">The exception to write error details about.</param>
        /// <param name="AddToFailedLeadLog">If True logs the exception into separate log</param>
        /// <returns>Returns a unique identifier for this errors</returns>
        public static String LogException(EWSException EWSException, bool AddToFailedLeadLog = false)
        {
            // create a new GUID for this exceptions
            String guid;
            String message = BuildExceptionMessage(EWSException, out guid);

            // write the error data
            Log.Error(message);


           
            // return the GUID
            return guid;
        }

        /// <summary>
        /// Static method used to write debug exception details to the log file.
        /// </summary>
        /// <param name="EWSException">The exception to write error details about.</param>
        /// <returns>Returns a unique identifier for this errors</returns>
        public static String LogDebugError(EWSException EWSException)
        {
            // create a new GUID for this exceptions
            String guid;
            String message = BuildExceptionMessage(EWSException, out guid);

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
        /// <param name="EWSException">The <see cref="EWSException"/> to write error details about.</param>
        /// <param name="GUID">A <see cref="Guid"/> uniquely associated with the exception.</param>
        /// <returns>A string with the formatted details of the exception.</returns>
        public static String FormatExceptionDetails(EWSException EWSException, String GUID)
        {
            // initialize a new string builder to write the exception details to
            StringBuilder sb = new StringBuilder();

            EWSException.PopulateFields(GUID);

            // add the error details
            sb.AppendLine("Occurred At         :: " + EWSException.OcurredAt);
            sb.AppendLine("Error ID            :: " + EWSException.GUID);
            sb.AppendLine("----------------------");
            sb.AppendLine(EWSException.ExceptionMessage);

            return sb.ToString();
        }
        #endregion
    }

    

}
