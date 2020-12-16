SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentUnsubscription') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentUnsubscription
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentUnsubscription]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@IdAgent NVARCHARTVP READONLY


AS

BEGIN

	DECLARE @AgentFlag BIT = 0,
	@AccountHierarchy NVARCHAR(200)

	IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
	SET @AgentFlag = 1

	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------

	DECLARE @IdWebsite INT

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------

	SELECT
		@IdWebsite		= IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount 


	Select @AccountHierarchy = AccountHierarchy
	From AppUser_Contexts WITH(NOLOCK)
	Where IdAppUser=@IdAppUserContext
	AND IsActive = 1


	--------------------------------------------------------
	-- Get Unsubscription Email Details
	--------------------------------------------------------
	
	
	SELECT	DISTINCT	a.email as [Email],
					b.AgentNameFirst+' '+b.AgentNameLast as [Unsubscribed Agent],
					a.DateCreated as [Date Unsubscribed] 
				FROM dbo.Configuration_UnsubscribedEmails a WITH (NOLOCK)
				INNER JOIN [dbo].Cache_Agent b WITH (NOLOCK)
				ON a.IdAgent=b.IdAgent AND b.IdWebsite=@IdWebsite
				LEFT JOIN @IdAgent T ON A.IdAgent = T.Value
				WHERE ((a.IdWebsite=@IdWebsite AND b.AccountHierarchy LIKE @AccountHierarchy+'%')
						OR (a.IdWebsite=@IdWebsite AND ISNULL(@AccountHierarchy,'')=''))
				AND (@AgentFlag = 0 OR T.Value IS NOT NULL)

	UNION
	
	select	email as [Email],
			'' as [Unsubscribed Agent],
			DateCreated as [Date Unsubscribed]
	FROM dbo.Configuration_UnsubscribedEmails a WITH (NOLOCK)
	LEFT JOIN @IdAgent T ON A.IdAgent = T.Value
				WHERE IdWebsite=@IdWebsite 
				AND ISNULL(a.IdAgent,'')=''
				AND (@AgentFlag = 0 OR T.Value IS NOT NULL)			

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentUnsubscription
	TO [crm]

