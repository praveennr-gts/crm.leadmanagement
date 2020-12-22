SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetEmailUnsubscription_GGSIR] --10,83246,''
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT
AS

BEGIN

	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------

	SELECT DISTINCT  ce.email as [Email],
			d.AgentNameFirst+' '+d.AgentNameLast as [Unsubscribed Agent],
			b.DateValidated as [Date Unsubscribed],
			c.Subject as [Email Subject]
	 FROM Contact A with(nolock)
	INNER JOIN CampaignEmail B with(nolock)
	ON a.IdContact = b.IdContact
	INNER JOIN Queue_DripEmail C with(nolock)
	ON b.IdDripEmail = c.IdDripEmail
	LEFT JOIN ContactEmails ce
     ON a.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN Cache_agent D With(nolock)
	ON a.IdAgent = d.IdAgent 
	WHERE a.IdAccountGroup = @IdAccountGroup
	AND a.IdAccount = @IdAccount
	AND a.Active = 1
	AND b.ValidationStatus = -1

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetEmailUnsubscription_GGSIR
	TO [crm]



