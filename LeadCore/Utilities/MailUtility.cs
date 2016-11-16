using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Gabriels.CRM.LeadCore.Utilities
{
    /// <summary>
    /// Provides various helper methods.
    /// </summary>
    public static class MailUtility
    {
        private const String EmailAddressPattern = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
        private static readonly String[] DefaultMailAddressSeparators = new[] { ";", ",", "^", "\n", "\t" };
        private static readonly Regex ValidEmailAddressRegex = new Regex(EmailAddressPattern);

        /// <summary>
        /// Gets a list of <see cref="MailMessage"/> instances from splitting the given string using the default separators.
        /// </summary>
        /// <param name="MailAddressesAsText">A string rerpesenting a bunch of mail addresses.</param>
        /// <returns>A list of <see cref="MailMessage"/> instances.</returns>
        public static IList<MailAddress> GetMailAddresses(String MailAddressesAsText)
        {
            return GetMailAddresses(MailAddressesAsText, DefaultMailAddressSeparators);
        }

        /// <summary>
        /// Gets a list of <see cref="MailMessage"/> instances from splitting the given string using the given separators.
        /// This method will discard any value which is not a valid mail address.
        /// </summary>
        /// <param name="MailAddressesAsText">A string rerpesenting a bunch of mail addresses.</param>
        /// <param name="Separators">The separators used for splitting the mail addresses string.</param>
        /// <returns>A list of <see cref="MailMessage"/> instances.</returns>
        public static IList<MailAddress> GetMailAddresses(String MailAddressesAsText, String[] Separators)
        {
            String[] mailAddresses = MailAddressesAsText.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

            return (from mailAddress in mailAddresses where IsValidEmailAddress(mailAddress) select new MailAddress(mailAddress)).ToList();
        }

        /// <summary>
        /// Checks if the given string is a valid mail address.
        /// </summary>
        /// <param name="EmailAddress">The strign to check.</param>
        /// <returns>True, if the given strign denotes a valid mail address; false, otherwise.</returns>
        public static Boolean IsValidEmailAddress(String EmailAddress)
        {
            return ValidEmailAddressRegex.IsMatch(EmailAddress);
        }


        /// <summary>
        /// Returns a new mail message with the email address as from, possible multiple addresses as to, DisplayName (optional empty), message, sender and reply to
        /// and the subject
        /// </summary>
        /// <param name="ReplyTo"></param>
        /// <param name="EmailAddressesTo"></param>
        /// <param name="DisplayName"></param>
        /// <param name="Subject"></param>
        /// <param name="Message"></param>
        /// <param name="IsBodyHTML"> </param>
        /// <param name="LocalTestEmail"> </param>
        /// <param name="CC"></param>
        /// <param name="BCC"></param>
        /// <returns></returns>
        public static MailMessage GetMailMessage(
            string EmailAddressesTo,
            String Subject, 
            string Message, 
            string LocalTestEmail = "",
            string ReplyTo = "crm@gabriels.net",
            string EmailAddressFrom = "crm@gabriels.net",
            string EmailAddressFromDisplayName = "Xcelerate CRM",
            string EmailAddressCC = null)
        {
            // Simplified logic for notification email only
            MailAddress fromAddress = new MailAddress(EmailAddressFrom, EmailAddressFromDisplayName);
            ReplyTo = string.IsNullOrEmpty(ReplyTo) ? "crm@gabriels.net" : ReplyTo;
            MailAddress replyToAddress = new MailAddress(ReplyTo);

            MailMessage mailMessage = new MailMessage
            {
                From = fromAddress,
                Sender = fromAddress,
                Subject = Subject
            };
            mailMessage.ReplyToList.Add(replyToAddress);
            mailMessage.Body = Message;
            
            SetMailMessageBCC(mailMessage, "cyzhang@gabriels.net");

            if (!String.IsNullOrEmpty(EmailAddressCC))
                SetMailMessageCC(mailMessage, EmailAddressCC);            

            PopulateMailAddressCollection(mailMessage.To, EmailAddressesTo, "", LocalTestEmail);
            // set the encoding type for email body, header and subject to UTF8

            mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
            mailMessage.HeadersEncoding = System.Text.Encoding.UTF8;
            mailMessage.SubjectEncoding = System.Text.Encoding.UTF8;
            mailMessage.IsBodyHtml = true;
            return mailMessage;
        }
        /// <summary>
        /// Tries to populate the BCC mail addresses of the given mail message.
        /// </summary>
        /// <param name="MailMessage">The mail message.</param>
        /// <param name="EmailAddresses">The account bcc mail which will be splitted in order to generate a list of mail addresses to be used for populating the BCC mail addresses.</param>
        public static void SetMailMessageBCC(MailMessage MailMessage, String EmailAddresses)
        {
            if (String.IsNullOrEmpty(EmailAddresses))
            {
                return;
            }

            PopulateMailAddressCollection(MailMessage.Bcc, EmailAddresses, String.Empty);

            if (MailMessage.Bcc.Count == 0)
            {
                //raise an error?
            }
        }

        /// <summary>
        /// Tries to populate the CC mail addresses of the given mail message.
        /// </summary>
        /// <param name="MailMessage">The mail message.</param>
        /// <param name="EmailAddresses">The account cc mail which will be splitted in order to generate a list of mail addresses to be used for populating the CC mail addresses.</param>
        public static void SetMailMessageCC(MailMessage MailMessage, String EmailAddresses)
        {
            if (String.IsNullOrEmpty(EmailAddresses))
            {
                return;
            }

            PopulateMailAddressCollection(MailMessage.CC, EmailAddresses, String.Empty);

            if (MailMessage.CC.Count == 0)
            {
                //raise an error?
            }
        }

        /// <summary>
        /// Adds email addresses to the incoming collection.
        /// </summary>
        /// <param name="MailAddressCollectionToPopulate">The collection to populate</param>
        /// <param name="EmailAddresses">The email address(es) to add to the collection.</param>
        /// <param name="DisplayName">The display name to add to a <see cref="MailAddress"/>. Used only if there is one email address to add.</param>
        public static void PopulateMailAddressCollection(MailAddressCollection MailAddressCollectionToPopulate, String EmailAddresses, String DisplayName, string LocalTestEmail = "")
        {
            if (!string.IsNullOrEmpty(LocalTestEmail))
            {
                // assume one email addr. throw away multiple email address.
                MailAddressCollectionToPopulate.Add(EmailAddresses.IndexOf("@gabriels.net") > 0
                                                        ? new MailAddress(EmailAddresses, DisplayName)
                                                        : new MailAddress(LocalTestEmail, DisplayName));

                return;
            }

            IList<MailAddress> mailAddressList = GetMailAddresses(EmailAddresses);

            if (!String.IsNullOrEmpty(DisplayName) && mailAddressList.Count == 1)
            {
                MailAddress singleMailAddress = mailAddressList[0];
                MailAddressCollectionToPopulate.Add(new MailAddress(singleMailAddress.Address, DisplayName));
            }
            else
            {
                foreach (MailAddress mailAddress in mailAddressList)
                {
                    MailAddressCollectionToPopulate.Add(mailAddress);
                }
            }
        }

        #region GetSmtpClient
        /// <summary>
        /// Gets the default SMTP client for sending mail
        /// </summary>
        /// <returns>SmtpClient object</returns>
        public static SmtpClient GetSmtpClient(string SmtpPort, string SmtpHost)
        {
            SmtpClient sender = new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };
            // get the smtp settings
            sender.Host = SmtpHost;
            if (!String.IsNullOrEmpty(SmtpPort))
            {
                sender.Port = Convert.ToInt32(SmtpPort);
            }
            
            return sender;
        }

        #endregion
    }
}