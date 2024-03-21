SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_UpdatePropertyWebsiteRequest] @IdRequest INT
	,@ResponseLog VARCHAR(MAX)
	,@ProcessStatus INT
	,@WebsiteUrl VARCHAR(500)
	,@UserName VARCHAR(500)
	,@Password VARCHAR(500)
	,@RequestType INT = NULL
AS
BEGIN
	IF @RequestType = 3
		AND @ProcessStatus = 1
	BEGIN
		UPDATE PropertyWebsiteRequest
		SET RequestType = @RequestType
			,ResponseLog = @ResponseLog
			,ProcessStatus = @ProcessStatus
		WHERE IdRequest = @IdRequest

		INSERT INTO Archive_Listing_PropertyWebsite (
			IdPropertyWebsite
			,IdListing
			,ProcessStatus
			,WebsiteUrl
			,DedicatedDomain
			,Username
			,Password
			,ResponseLog
			,DateCreated
			,DateExpired
			,IdTemplate
			,IncludeBilling
			,InitialDedicatedDomain
			,RenewedDate
			,RedirectURL
			,DateAddedInitialDedicatedDomain
			,DateDeleted
			)
		SELECT A.IdPropertyWebsite
			,A.IdListing
			,A.ProcessStatus
			,A.WebsiteUrl
			,A.DedicatedDomain
			,A.Username
			,A.Password
			,A.ResponseLog
			,A.DateCreated
			,A.DateExpired
			,A.IdTemplate
			,A.IncludeBilling
			,A.InitialDedicatedDomain
			,A.RenewedDate
			,A.RedirectURL
			,A.DateAddedInitialDedicatedDomain
			,GETDATE()
		FROM Listing_PropertyWebsite A
		INNER JOIN PropertyWebsiteRequest B ON (
				A.IdListing = B.IdListing
				OR REPLACE(A.IdListing, '-offline', '') = REPLACE(B.IdListing, '-offline', '')
				)
			AND B.IdRequest = @IdRequest

		DELETE A
		FROM Listing_PropertyWebsite A
		INNER JOIN PropertyWebsiteRequest B ON (
				A.IdListing = B.IdListing
				OR REPLACE(A.IdListing, '-offline', '') = REPLACE(B.IdListing, '-offline', '')
				)
			AND B.IdRequest = @IdRequest
	END
	ELSE
	BEGIN
		UPDATE PropertyWebsiteRequest
		SET ResponseLog = @ResponseLog
			,ProcessStatus = @ProcessStatus
		WHERE IdRequest = @IdRequest

		UPDATE a
		SET a.ResponseLog = @ResponseLog
			,a.ProcessStatus = @ProcessStatus
			,a.WebsiteUrl = @WebsiteUrl
			,a.Username = @UserName
			,a.Password = @Password
			,a.DedicatedDomain = ISNULL(b.DomainName, a.DedicatedDomain)
			,a.IdTemplate = b.IdTemplate
		FROM Listing_PropertyWebsite a
		INNER JOIN PropertyWebsiteRequest b ON (
				a.IdListing = b.IdListing
				OR REPLACE(a.IdListing, '-offline', '') = REPLACE(b.IdListing, '-offline', '')
				)
			AND b.IdRequest = @IdRequest

		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			)
		SELECT 'Velocity CRM <crm@gabriels.net>'
			,''
			,'tmorgan@gabriels.net,karthikbalaji@gabriels.net,suganya@gabriels.net'
			,''
			,'ragul@gabriels.net,ramkumar@gabriels.net'
			,'Property Website Purchased Email'
			,REPLACE(A.Body, '{DomainPurchased}', 'http://' +ISNULL(B.DedicatedDomain,B.WebsiteUrl))
			,''
			,''
			,GETDATE()
			,3
		FROM PropertyWebsitePurchasedEmail A WITH (NOLOCK)
		INNER JOIN Listing_PropertyWebsite B WITH (NOLOCK) ON A.IdPropertyWebsite = B.IdPropertyWebsite
		INNER JOIN PropertyWebsiteRequest C WITH (NOLOCK) ON B.IdPropertyWebsite = C.IdPropertyWebsite
		WHERE C.IdRequest = @IdRequest
			AND A.ProcessStatus = 0

		UPDATE A
		SET A.ProcessStatus = 1
		FROM PropertyWebsitePurchasedEmail A WITH (NOLOCK)
		INNER JOIN PropertyWebsiteRequest B WITH (NOLOCK) ON A.IdPropertyWebsite = B.IdPropertyWebsite
		WHERE B.IdRequest = @IdRequest
			AND A.ProcessStatus = 0
	END

	IF @ProcessStatus = - 1
	BEGIN
		DECLARE @IdListing VARCHAR(50)

		SELECT @IdListing = Idlisting
		FROM PropertyWebsiteRequest WITH (NOLOCK)
		WHERE IdRequest = @IdRequest

		INSERT INTO dbo.Queue_Email (
			FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			)
		VALUES (
			'Xcelerate CRM <crm@gabriels.net>'
			,'praveen@gabriels.net,robertg@GABRIELS.NET,ragul@gabriels.net,vinoth@gabriels.net'
			,'Property Website Request in Error Status'
			,'Hi Team,<br><br>Please check on the Error Property Website request for the listing ' + @IdListing + ' .<br><br>Thank You,<br>CRM'
			,GETDATE()
			)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdatePropertyWebsiteRequest
	TO [crm]