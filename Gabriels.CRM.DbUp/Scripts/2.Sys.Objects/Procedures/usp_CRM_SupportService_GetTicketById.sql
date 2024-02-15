SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetTicketById] @IdAppUser INT
	,@IdTicket INT
AS
BEGIN
	DECLARE @RecordType INT

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT A.IdTicket
		,A.Title
		,A.IdAppUser
		,ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') AS UserName
		,B.AuthenticationToken AS Token
		,A.DateCreated
		,A.DateApproved
		,A.DateCompleted
		,A.Amount
		,A.GTSAssignee
		,A.IdProductType
		,A.IdTicketType
		,A.IdTicketStatusType
		,A.IdTicketCostType
	FROM SupportService_Tickets A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
	WHERE IdTicket = @IdTicket
		AND (
			A.IdAppUser = @IdAppUser
			OR @RecordType > 2
			OR A.GTSAssignee = @IdAppUser
			)

	SELECT DISTINCT A.Author AS IdAppUser
		,ISNULL(B.Firstname, '') + ' ' + ISNULL(B.LastName, '') AS UserName
		,CASE 
			WHEN ISNULL(C.ProfileImageUrl, '') <> ''
				THEN C.ProfileImageUrl
			ELSE D.AgentPhoto
			END AS UserLogo
		,CASE 
			WHEN F.RoleName = 'Support Team Member'
				THEN 1
			WHEN B.RecordType > 2
				THEN 1
			ELSE 0
			END AS IsStaffMember
	FROM SupportService_Ticket_Comments A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.Author = B.IdAppUser
	INNER JOIN AppUser_Context_Roles E WITH (NOLOCK) ON B.IdAppUserContext = E.IdAppUserContext
	LEFT JOIN Roles F WITH (NOLOCK) ON E.IdRole = F.IdRole
		AND F.IdWebsite = 493
	LEFT JOIN AppUser_ProfileInfo C WITH (NOLOCK) ON B.IdAppUser = C.IdAppUser
	LEFT JOIN Cache_Agent D WITH (NOLOCK) ON B.IdAgent = D.IdAgent
	WHERE A.IdTicket = @IdTicket

	SELECT Author AS IdAppUser
		,IdTicket
		,IdComment
		,[Comment]
		,AttachedName
		,AttachedUrl
		,DateCreated
		,DateUpdated
	FROM SupportService_Ticket_Comments WITH (NOLOCK)
	WHERE IdTicket = @IdTicket
	ORDER BY DateCreated ASC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetTicketById
	TO [crm]