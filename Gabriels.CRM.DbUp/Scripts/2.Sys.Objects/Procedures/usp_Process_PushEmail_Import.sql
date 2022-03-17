SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Process_PushEmail_Import]
AS
BEGIN

	WHILE EXISTS(SELECT TOP 1 1 FROM [DripContactsImport] WITH(NOLOCK) WHERE ProcessStatus = 0)
	BEGIN

		DECLARE @DripContactsTVP DripContactsTVP

		INSERT INTO @DripContactsTVP (
		[IdContact]
		,[IdCampaign]
		,[ActivityComments]
		,[ReplyToAddress]
		,[ToAddress]
		,[CCAddress]
		,[BCCAddress]
		,[IdRecords]
		,[FromAddress]
		,[Subject]
		,[Body]
		,[BodyText]
		,[MassEmail]
		,[IdAgent]
		,[IdDripEmail]
		,[IdAccountGroup]
		,[IdAccount]
		,[AccountName]
		,[IdWebsite]
		,[PublicAccessToken]
		,[ValidationGuid]
		,[IsEmailSESVerfied]
		,[IdClient]
		)
		SELECT TOP 50
		[IdContact]
		,[IdCampaign]
		,[ActivityComments]
		,[ReplyToAddress]
		,[ToAddress]
		,[CCAddress]
		,[BCCAddress]
		,[IdRecords]
		,[FromAddress]
		,[Subject]
		,[Body]
		,[BodyText]
		,[MassEmail]
		,[IdAgent]
		,[IdDripEmail]
		,[IdAccountGroup]
		,[IdAccount]
		,[AccountName]
		,[IdWebsite]
		,[PublicAccessToken]
		,[ValidationGuid]
		,[IsEmailSESVerfied]
		,[IdClient]
		FROM [DripContactsImport] WITH(NOLOCK)
		WHERE ProcessStatus = 0
		ORDER BY Datecreated

		EXEC [usp_Utility_PushEmailQueue] @DripContactsTVP = @DripContactsTVP
		
		DELETE @DripContactsTVP


	END	
END
GO

GRANT EXEC
	ON [dbo].usp_Process_PushEmail_Import
	TO [crm]