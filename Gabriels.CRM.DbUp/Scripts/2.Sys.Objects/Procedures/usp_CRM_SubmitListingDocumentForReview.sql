SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SubmitListingDocumentForReview]
	@IdDocument INT
AS
BEGIN
	

	DECLARE @FromAddress VARCHAR(4000) = 'Xcelerate CRM <gts.xcelerate@gmail.com>',
			@CCAddress VARCHAR(4000) = '',
			@Subject VARCHAR(200) = 'Listing Document Review',
			@Body VARCHAR(MAX) = '',
			@TemplateName VARCHAR(500),
			@AgentName VARCHAR(500),
			@IdListing VARCHAR(500),
			@ClientLogo VARCHAR(500),
			@ListingURL VARCHAR(500),
			@IdDocumentTemplate VARCHAR(10),
			@ToEmail VARCHAR(100),
			@IdAccountGroup INT,
			@IdAccount INT,
			@AgentEmail VARCHAR(50),
			@IdWebsite INT
			
	
	;WITH Document AS
	(
		SELECT IdAppuser,DocumentName,b.IdListing,IdDocumentTemplate 
		FROM dbo.PrintDocuments a
		INNER JOIN Listing_PrintDocuments b
		ON a.IdDocument=b.IdprintDocument 
		WHERE a.IdDocument = @IdDocument
	)	
	SELECT 
		@AgentName	= ISNULL(B.FirstName+' '+B.LastName,''),
		@AgentEmail =B.Email,
		@TemplateName =  ISNULL(DocumentName,''),
		@IdListing = ISNULL(IdListing,''),
		@IdDocumentTemplate=A.IdDocumentTemplate,
		@IdAccountGroup=B.IdAccountGroup,
		@IdAccount=B.IdAccount
	FROM Document A
	LEFT JOIN dbo.vw_AppUser_AppUserContexts B
	ON A.IdAppuser = B.IdAppUser
	AND B.DefaultContext = 1
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @ClientLogo=TemplateHeaderLogo 
		FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	SELECT TOP 1 @ListingURL='http://'+WebsiteUrl+'/ListingDetail/'+ @IdListing
		FROM dbo.[Configuration_AccountGroupCRMUrlAssociation]
		WHERE IdAccountGroup = @IdAccountGroup
		AND (IdAccount=0 OR IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount))
	
	SELECT @Body=BODY, @Subject=[Subject]
	FROM dbo.EmailTemplate
	WHERE IdAccountGroup=@IdAccountGroup
	AND (IdAccount=0 OR IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount))
	AND Name='Listing Document Review'

	SET @Body=REPLACE(@Body,'{{ClientLogo}}',@ClientLogo)
	SET @Body=REPLACE(@Body,'{{AgentName}}',@AgentName)
	SET @Body=REPLACE(@Body,'{{TemplateName}}',@TemplateName)
	SET @Body=REPLACE(@Body,'{{ListingURL}}',@ListingURL)

	SET @Body='<html><body>'+@Body+'</body></html>'
			
	---marketing@warburgrealty.com

	--Get respective email address for the document to send approval mail
	SELECT @ToEmail = EmailAddress 
		FROM Listing_Documents_Approval
		WHERE IdAccountGroup = @IdAccountGroup
		AND (IdAccount=0 OR IdAccount = @IdAccount) 
		AND (IdDocumentTemplate	IS NULL OR @IdDocumentTemplate IN (SELECT Value FROM [dbo].[Split](IdDocumentTemplate,',')))

		--SET @ToEmail='praveen@gabriels.net'
		--SET @AgentEmail='ragul@gabriels.net'


	 IF(ISNULL(@ToEmail,'')<>'' AND @ToEmail LIKE '%_@__%.__%') --TO CHECK VALID EMAIL ADDRESS
	  BEGIN
		INSERT INTO dbo.Queue_Email
		(
			FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig
		)
		VALUES
		(
			@FromAddress, '', @ToEmail, @AgentEmail, 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net,mrahming@GABRIELS.NET', @Subject, @Body, '', '', GETDATE(), 100
		)
	  END



	  IF EXISTS(SELECT TOP 1 1 FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)
			AND lower(replace(Configuration,' ','')) like '%"enableprintapproval":true%')
	  UPDATE PrintDocuments SET [IdApprovalStatus]=1 WHERE IdDocument=@IdDocument AND [IdApprovalStatus]=0


	
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_SubmitListingDocumentForReview
	TO [crm]