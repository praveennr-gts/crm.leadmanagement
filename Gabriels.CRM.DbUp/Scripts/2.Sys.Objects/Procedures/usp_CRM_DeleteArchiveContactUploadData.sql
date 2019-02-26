SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteArchiveContactUploadData') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteArchiveContactUploadData
GO

CREATE PROCEDURE usp_CRM_DeleteArchiveContactUploadData @Days INT = 14
AS
BEGIN
	DELETE
	FROM Archive_Contact_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_Contact_Note_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactTag_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactPhones_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactEmails_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactAddresses_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactTypes_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_ContactPreference_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days

	DELETE
	FROM Archive_RenterPreference_Upload
	WHERE Datediff(dd, DateAdded, Getdate()) > @Days
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteArchiveContactUploadData
	TO [crm]