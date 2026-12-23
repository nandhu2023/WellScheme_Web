using Model;

namespace BAL
{
    public class CommonBAL
    {
        public EmailTemplateModel GetEmailTemplate(string status)
        {
            EmailTemplateModel model = new EmailTemplateModel();

            // Call Letter
            if (status == "SCHEDULED")
            {
                model.Subject = "Meeting Scheduled : Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Application Access: {APPLICATION_URL}\n\n";
                model.Body += "Meeting scheduled date {DATE} : {FROM} - {TO}.\n\n";
                model.Body += "Comment: {COMMENT}.\n\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";
            }
            else if (status == "RESCHEDULED")
            {
                model.Subject = "Meeting Re-scheduled : Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Application Access: {APPLICATION_URL}\n\n";
                model.Body += "Meeting Re-scheduled date {DATE} : {FROM} - {TO}.\n\n";
                model.Body += "Comment: {COMMENT}.\n\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";
            }
            else if (status == "CANCELED")
            {
                model.Subject = "Meeting Canceled : Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Application Access: {APPLICATION_URL}\n\n";
                model.Body += "Meeting is canceled date {DATE} : {FROM} - {TO}.\n\n";
                model.Body += "Comment: {COMMENT}.\n\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";

            }


            // Applicant
            else if (status == "APPLICANT_SAVED")
            {
                model.Subject = "Your Application {APPLICATION_ID}  not submitted";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Your application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Your " + BrandContext.ShortName + " scheme application has not been sent for processing yet.\r\n";
                model.Body += "Please complete the rest of the application and SUBMIT in order for " + BrandContext.ShortName + " to begin processing.\r\n";
                model.Body += "Application Access: {APPLICATION_URL}\n\n";
                model.Body += "Note: This saved (draft) application will be removed from the list after 7 days from the last updated date.\r\n";
                model.Body += "Once Removed, New application has to be submitted.\n\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";
                model.Body += "You receive this email because a loan scheme application has been submitted by you or your behalf\r\n";
            }
            else if (status == "APPLICANT_DEFAULTMAILTEMPLATE")
            {
                model.Subject = "Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Application Access: {APPLICATION_URL}\n\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";
                model.Body += "You receive this email because a loan scheme application has been submitted by you or your behalf\r\n";
            }

            // Role
            else if (status == "DM" || status == "GM" || status == "HQ")
            {
                model.Subject = "Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Your application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Do the approval action on the application, if its relevant. Otherwise its informational only.\r\n";
                model.Body += BrandContext.ShortName + " Scheme Application: {APPLICATION_URL}\n\n";
                model.Body += "Don't reply to this email.\n";
            }
            else if (status == "LB")
            {
                model.Subject = "Your Application {APPLICATION_ID} status";

                model.Body += "Dear {RECIPIENTFIRSTNAME}, {RECIPIENTLASTNAME}\n\n";
                model.Body += "Application {APPLICATION_ID} current status is {STATUS}.\r\n";
                model.Body += "Don't reply to this email.\n\n";
                model.Body += "Do the approval action on the application, if its relevant. Otherwise its informational only.\r\n";
                model.Body += BrandContext.ShortName + " Scheme Application: {APPLICATION_URL}\n\n";
                model.Body += "Please call or email " + BrandContext.ShortName + " District Manager for any questions you have regarding the scheme application.\r\n";
                model.Body += "Manager Name: {MANAGER_NAME}\r\n";
                model.Body += "Manager Email: {MANAGER_EMAIL}\r\n";
                model.Body += "Manager Contact Number: {MANAGER_CONTACT}\n\n";

                model.Body += "You receive this email because a loan scheme application has been submitted by you or your behalf\r\n";
            }



            return model;
        }
    }
}
