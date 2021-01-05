SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetFormSubmission_FTBS') IS NOT NULL
	DROP PROCEDURE usp_Report_GetFormSubmission_FTBS
GO

CREATE PROCEDURE [dbo].[usp_Report_GetFormSubmission_FTBS] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	SELECT b.Firstname + ' ' + b.LastName
		,ce.Email
		,cp.Phone
		,c.Comments AS FormSubmission
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadActivity c WITH (NOLOCK) ON a.IdLead = c.IdLead
		AND c.Comments LIKE '%Registration For First Time%'
	LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount = @IdAccount
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND b.Active = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetFormSubmission_FTBS
	TO [crm]