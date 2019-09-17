SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdatePropertyWebsiteRequest') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdatePropertyWebsiteRequest
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdatePropertyWebsiteRequest] @IdRequest INT
	,@ResponseLog VARCHAR(MAX)
	,@ProcessStatus INT
	,@WebsiteUrl VARCHAR(500)
	,@UserName VARCHAR(500)
	,@Password VARCHAR(500)
AS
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
			OR REPLACE(a.IdListing, '-offline', '') = b.IdListing
			)
		AND b.IdRequest = @IdRequest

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