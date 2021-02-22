SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetLeadTypeByContext] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT = 0
		,@IdRole INT

	SELECT @IdWebsite = IdWebsite
	FROM AppUser_Contexts AC
	INNER JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON AC.IdAccountGroup = CP.IdAccountGroup
		AND AC.IdAccount = CP.IdAccount
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT @IdRole = r.IdRole
	FROM Roles r
	INNER JOIN AppUser_Context_Roles c ON r.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts ac ON c.IdAppUserContext = ac.IdAppUserContext
	WHERE ac.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_LeadTypes_Roles
			WHERE IdRole = @IdRole
			)
	BEGIN
		SELECT DISTINCT a.Idleadtype
			,a.[Name]
			,b.[key]
		FROM Configuration_Website_LeadTypes a
		INNER JOIN Configuration_LeadTypes b ON a.IdLeadType = b.IdLeadType
		INNER JOIN Configuration_LeadTypes_Roles L ON A.IdLeadType = L.IdLeadType
		WHERE L.IdRole = @IdRole
			AND A.IdWebsite = @IdWebsite
		ORDER BY A.Name
	END
	ELSE
	BEGIN
		SELECT a.IdLeadtype
			,c.IdWebsite
			,[Name]
			,[Enabled]
			,a.[Key]
			,AccountHierarchy
		FROM Configuration_LeadTypes a
		INNER JOIN (
			SELECT IdWebsite = MAX(IdWebsite)
				,IdLeadtype
			FROM Configuration_Website_LeadTypes WITH (NOLOCK)
			WHERE IdWebsite IN (
					0
					,@IdWebsite
					)
			GROUP BY IdLeadtype
			) b ON a.IdLeadtype = b.IdLeadtype
		INNER JOIN Configuration_Website_LeadTypes c WITH (NOLOCK) ON b.IdWebsite = c.IdWebsite
			AND b.IdLeadType = c.IdLeadType
		WHERE c.Enabled = 1
		ORDER BY [Name]
	END
END
GO
GRANT EXEC
	ON [dbo].[usp_Configuration_GetLeadTypeByContext]
	TO [crm]