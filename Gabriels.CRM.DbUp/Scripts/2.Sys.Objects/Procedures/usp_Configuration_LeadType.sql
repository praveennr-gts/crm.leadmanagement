SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_LeadType] @IdAccount INT = NULL
	,@IdAccountGroup INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup IS NULL
	BEGIN
		SELECT DISTINCT IdLeadType
			,[Key]
		FROM Configuration_LeadTypes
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
	ON [dbo].usp_Configuration_LeadType
	TO [crm]