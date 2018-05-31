	
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GTS_GetCustomers') IS NOT NULL
    DROP PROCEDURE usp_CRM_GTS_GetCustomers
GO
CREATE PROCEDURE usp_CRM_GTS_GetCustomers
	@IdAccountGroup INT,
	@IdAccount INT = NULL,	
	@IdAgent NVARCHAR(50) = NULL

AS BEGIN
	
SELECT 
				IdAgent				= ct.IdAgent, 
				IdWebsite			= a.IdWebsite,
				IdLead				= a.IdLead, 
				IdContact			= ct.IdContact,
				IdAccount			= ct.IdAccount,
				IdAccountGroup		= ct.IdAccountGroup,
				Name				= ct.Name, 
				Email				= cee.Email, 
				Phone				= cp.Phone,
				Tag					= STUFF(
											(SELECT '^' + Ct1.Tag
											FROM ContactTag CT1
											WHERE CT1.IdContact = ct.IdContact AND ISNULL(CT1.Active,1)=1
											FOR XML PATH('')),1,1,''),
				IdUser				= a.IdUser,
				LastActive			= a.DateLastActive,
				IdLeadStatus		= a.IdLeadStatus,
				LeadStatusName		= s.Name,
				IdLeadType			= a.IdLeadType,
				IdEmailPreference	= ct.SubscribedToEmails,
				LeadFlag			= a.LeadFlag
			FROM Lead a 	
				INNER JOIN dbo.Contact ct
					ON a.IdContact = ct.IdContact
				INNER JOIN dbo.LeadStatus s
					ON a.IdLeadStatus = s.IdLeadStatus
				LEFT JOIN ContactEmails cee
					ON a.IdContact=cee.Idcontact AND cee.[Primary]=1
				LEFT JOIN ContactPhones cp
					ON a.IdContact=cp.IdContact AND cp.[Primary]=1				
			WHERE ct.IdAccount = @IdAccount
				AND ct.IdAccountGroup = @IdAccountGroup 
				AND (a.IdLeadStatus >= 1000 AND a.IdLeadStatus <= 2000)
				AND ct.Active = 1
			ORDER BY Name ASC	
			
END


GO

GRANT EXEC ON [dbo].usp_CRM_GTS_GetCustomers TO [crm]
