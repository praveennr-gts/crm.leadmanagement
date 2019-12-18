SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadLookup') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadLookup
GO

CREATE Procedure [dbo].[usp_CRM_GetLeadLookup]
@IdAppUser INT,
@SearchTerm Varchar(100)

As 
Begin

Declare @IdAccount INT,@IdAccountGroup INT,@IdAgent Varchar(30)



Select @IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount),
@IdAccountGroup=IdAccountGroup,
@IdAgent=Case When RecordType>2 THEN NULL ELSE IdRecord END
From Appuser
Where IdAppUser=@IdAppUser

SELECT
						IdLead				= a.IdLead, 
						IdContact			= ct.IdContact,
						Name				= ISNULL(ct.Firstname,'')+' '+ISNULL(ct.LastName,''), 
						Email				= ce.Email,
						IdContactStatus		= ct.IdContactStatus,
						IdLeadType			= a.IdLeadType,
						IdEmailPreference	= ct.SubscribedToEmails,
						IdAgent				= ISNULL(ct.IdAgent,''),
						LastActive			= a.DateLastActive,
						DateCreated			= ct.DateCreated
					FROM Contact ct  WITH(NOLOCK)
						Left JOIN dbo.lead a  WITH(NOLOCK)
							ON a.IdContact = ct.IdContact
						LEFT JOIN ContactEmails ce
							ON ct.IdContact=ce.IdContact and ce.[Primary] =1
					
					WHERE 
						ct.IdAgent=ISNULL(@IdAgent,ct.IdAgent)
						AND (ct.IdAccount = @IdAccount OR @IdAccount = 0)
						AND ct.IdAccountGroup = @IdAccountGroup
						AND ct.IdContactStatus > 0
						AND ct.Active = 1
						AND 1=Case When ISNULL(@SearchTerm,'')='' THEN 1
									WHEN (ISNULL(ct.Firstname,'')+' '+ISNULL(ct.LastName,'') LIKE '%'+@SearchTerm+'%') THEN 1
									ELSE 0 END
					ORDER BY ct.FirstName+' '+ct.LastName ASC


		END
		
		GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadLookup
	TO [crm]