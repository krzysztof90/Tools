using System;
using System.Net.Mail;

namespace Tools
{
    public static class EmailOperations
    {
        public static bool ValidateEmail(string email)
        {
            bool validEmail;
            try
            {
                MailAddress address = new MailAddress(email);
                validEmail = (address.Address == email);
            }
            catch (FormatException)
            {
                validEmail = false;
            }

            return validEmail;
        }
    }
}
