SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserByEmail]
	@Email VARCHAR(500)
AS
BEGIN

	SELECT *
		, AuthenticationToken AS Token
		, DATEPART(YYYY, GETDATE()) AS [Year]
		, b.IdAccountGroup
		, b.IdAccount
		, b.IdAgent
		, b.RecordType
		, b.AccountHierarchy
	FROM AppUser a INNER JOIN AppUser_Contexts b
		ON a.IdAppUser = b.IdAppUser AND b.IsDefault = 1
	WHERE Email = @Email AND Active = 'Y'

END

GO

GRANT EXEC ON [dbo].usp_CRM_GetAppUserByEmail TO [crm]
