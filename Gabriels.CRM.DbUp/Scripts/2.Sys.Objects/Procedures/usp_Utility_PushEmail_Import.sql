SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_PushEmail_Import] 
	@IdClient INT = 0,
	@DripContactsTVP DripContactsTVP READONLY
AS
BEGIN

	INSERT INTO [DripContactsImport](
		[IdContact],
		[IdCampaign],
		[ActivityComments],
		[ReplyToAddress],
		[ToAddress],
		[CCAddress],
		[BCCAddress],
		[IdRecords],
		[FromAddress],
		[Subject],
		[Body],
		[BodyText],
		[MassEmail],
		[IdAgent],
		[IdDripEmail],
		[IdAccountGroup],
		[IdAccount],
		[AccountName],
		[IdWebsite],
		[PublicAccessToken],
		[ValidationGuid],
		[IsEmailSESVerfied],
		[ProcessStatus],
		[DateCreated],
		[IdClient]
		)
	SELECT [IdContact],
		[IdCampaign],
		[ActivityComments],
		[ReplyToAddress],
		[ToAddress],
		[CCAddress],
		[BCCAddress],
		[IdRecords],
		[FromAddress],
		[Subject],
		[Body],
		[BodyText],
		[MassEmail],
		[IdAgent],
		[IdDripEmail],
		[IdAccountGroup],
		[IdAccount],
		[AccountName],
		[IdWebsite],
		[PublicAccessToken],
		[ValidationGuid],
		[IsEmailSESVerfied],
		0,
		GETDATE(),
		@IdClient
	FROM @DripContactsTVP

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_PushEmail_Import
	TO [crm]