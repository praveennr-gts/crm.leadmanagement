SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetEmailUnsubscription') IS NOT NULL
	DROP PROCEDURE usp_Report_GetEmailUnsubscription
GO

CREATE PROCEDURE [dbo].[usp_Report_GetEmailUnsubscription]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT
AS

BEGIN

	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------

	DECLARE @IdWebsite INT,
	@AccountHierarchy NVARCHAR(200)

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------

	SELECT
		@IdWebsite		= IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount 

	Select @AccountHierarchy = AccountHierarchy
	From AppUser WITH(NOLOCK)
	Where IdAppUser=@IdUser


	--------------------------------------------------------
	-- Get Unsubscription Email Details
	--------------------------------------------------------

	SELECT	a.email as [Email],
			b.AgentNameFirst+' '+b.AgentNameLast as [Unsubscribed Agent],
			a.DateCreated as [Date Unsubscribed] 
	FROM dbo.Configuration_UnsubscribedEmails a WITH (NOLOCK)
		JOIN Cache_Agent b WITH (NOLOCK)
		ON a.IdAgent=b.IdAgent
	WHERE ((a.IdWebsite=@IdWebsite AND AccountHierarchy LIKE @AccountHierarchy+'%')
			OR (a.IdWebsite=@IdWebsite AND ISNULL(@AccountHierarchy,'') =''))

	UNION

	select	email as [Email],
			'' as [Unsubscribed Agent],
			DateCreated as [Date Unsubscribed]
	FROM dbo.Configuration_UnsubscribedEmails WITH (NOLOCK)
	WHERE IdWebsite=@IdWebsite 
	AND ISNULL(idagent,'')=''
	ORDER BY [Email]

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetEmailUnsubscription
	TO [crm]



