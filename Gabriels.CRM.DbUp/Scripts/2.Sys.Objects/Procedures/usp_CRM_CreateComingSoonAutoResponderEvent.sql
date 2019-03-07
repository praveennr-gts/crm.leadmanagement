SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateComingSoonAutoResponderEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateComingSoonAutoResponderEvent
GO

CREATE PROCEDURE usp_CRM_CreateComingSoonAutoResponderEvent @IdPocketListing INT
	,@IdLead INT
	,@IdContact INT
	,@Name NVARCHAR(100) = NULL
AS
BEGIN
	DECLARE @AuthenticationToken VARCHAR(500)
		,@IdCampaign INT
		,@AutoresponderMessage VARCHAR(MAX)

	SELECT TOP 1 @AutoresponderMessage = AutoresponderMessage
	FROM PropertyWebsiteRequest_ComingSoon
	WHERE IdPocketListing = @IdPocketListing
	ORDER BY IdRequest DESC

	SELECT @AuthenticationToken = AuthenticationToken
	FROM AppUser
	WHERE IdAppUser IN (
			SELECT TOP 1 IdAppUser
			FROM PropertyWebsiteRequest_ComingSoon
			WHERE IdPocketListing = @IdPocketListing
			ORDER BY IdRequest DESC
			)

	INSERT INTO Campaign (
		NAME
		,IdLead
		,Active
		,DateCreated
		,CreatedBy
		,IdCampaignType
		)
	VALUES (
		ISNULL('[' + @Name + '] ', '') + 'Coming Soon Auto Responder'
		,@IdLead
		,'Y'
		,GETDATE()
		,'CRM Auto Create'
		,100
		)

	SET @IdCampaign = SCOPE_IDENTITY()

	EXEC dbo.usp_Utility_PushDripCampaignQueue @IdContacts = @IdContact
		,@IdStatusGroups = ''
		,@IdContactGroups = ''
		,@IdTagGroups = ''
		,@IdLeadTypeGroups = ''
		,@IncludeChildrenContactsOnly = 'N'
		,@AuthenticationToken = @AuthenticationToken
		,@IdCampaign = @IdCampaign
		,@ActivityComments = 'Coming Soon Auto Responder Email'
		,@Subject = 'Thanks For Your Interest'
		,@Body = @AutoresponderMessage
		,@BCCAddress = 'gtsautoresponder@gmail.com,praveennrjobs@gmail.com'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateComingSoonAutoResponderEvent
	TO [crm]