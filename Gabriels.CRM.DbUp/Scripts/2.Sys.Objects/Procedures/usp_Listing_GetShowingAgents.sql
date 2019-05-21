SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetShowingAgents') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetShowingAgents
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetShowingAgents] 
	@IdAccountGroup INT = NULL, -- IdAgent is uniquely identified under each IdAccountGroup	
	@IdAccount INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT
		a.IdContact,
		IdParentContact,
		IdAgent,
		a.IdAccount,
		a.IdAccountGroup,
		a.Name,
		ce.Email,
		cp.Phone,
		ExtraInfo,
		Tag= STUFF(
(SELECT '^' + Ct.Tag
FROM ContactTag CT
WHERE CT.IdContact = a.IdContact AND ISNULL(CT.Active,1)=1
FOR XML PATH('')),1,1,''),
		DateCreated				=  DateCreated,
		a.Active,
		SubscribedToEmails 
	FROM dbo.Contact a
	Inner Join ContactTag b
	ON a.Idcontact=b.IdContact
	Inner Join Configuration_Tags c
	ON b.IdTag=c.IdTag AND c.Name='Showing Agents' AND c.IsCompanySendOnly=1
	LEFT JOIN ContactEmails ce
					ON a.IdContact=ce.IdContact and ce.[Primary] =1
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE IdContactGroup = 1
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount	
END

GO

GRANT EXEC
	ON [dbo].usp_Listing_GetShowingAgents
	TO [crm]