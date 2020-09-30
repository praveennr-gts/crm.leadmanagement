SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_GetApproverIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_AQ_GetApproverIdAppUser
GO

CREATE PROCEDURE [dbo].[usp_AQ_GetApproverIdAppUser] @IdAppUser INT, @IdDocumentType INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdWebSite INT
		,@AssigneeIdAppUser INT		

	SELECT @IdWebSite = a.IdWebsite	
	FROM Cache_ParentAccounts a
	INNER JOIN dbo.AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser AND IsActive = 1

	SELECT @AssigneeIdAppUser = IdAppUser
	FROM Configuration_AQApprovers
	WHERE IdWebSite = @IdWebSite AND (IdDocumentType = @IdDocumentType OR IdDocumentType IS NULL)

	RETURN @AssigneeIdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_AQ_GetApproverIdAppUser
	TO [crm]