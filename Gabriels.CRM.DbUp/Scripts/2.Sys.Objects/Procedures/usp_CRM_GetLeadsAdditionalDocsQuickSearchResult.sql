SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadsAdditionalDocsQuickSearchResult') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadsAdditionalDocsQuickSearchResult
GO

CREATE  Procedure [dbo].[usp_CRM_GetLeadsAdditionalDocsQuickSearchResult]
@IdAppUser INT,
@SearchTerm Varchar(30),
@ResultCount INT=5

As
Begin

Declare @IdAccountGroup INT,@IdAccount INT,@IdAgent Varchar(30)

Select @IdAccountGroup=IdAccountGroup,
@IdAccount=dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount),
@IdAgent=case when Recordtype=2 then IdRecord ELSE NULL END
From AppUser
Where IdAppUser=@IdAppUser

Select top (@ResultCount) ISNULL(a.Firstname,'')+' '+ISNULL(a.LastName,'')+'('+ISNULL(b.Email,'')+')</br>Document: '+fp.FileName as Title,'' as Subtitle,a.IdContact as Id
From GTS_CustomerDocument gt
Inner Join Lead l
on gt.Idlead=l.IdLead
Inner Join File_Protected fp
on gt.IdFile=fp.IdFile and fp.Active='Y'
Inner Join Contact a
ON a.Idcontact=l.IdContact
Left Join ContactEmails b
ON a.Idcontact=b.IdContact AND b.[Primary]=1
Where a.IdAccountGroup=@IdAccountGroup
AND (a.IdAccount=@IdAccount or @IdAccount=0)
AND a.IdAgent=ISNULL(@IdAgent,a.IdAgent)
AND fp.[FileName] like '%'+@SearchTerm+'%' AND fp.Active='Y'
AND a.Active=1

END

	GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadsAdditionalDocsQuickSearchResult
	TO [crm]
