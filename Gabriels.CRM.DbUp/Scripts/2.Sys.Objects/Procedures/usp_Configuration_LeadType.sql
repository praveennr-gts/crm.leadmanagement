SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadType') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadType
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadType] @IdAccount INT = NULL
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
			;

		WITH DefaultLeadType
		AS (
			SELECT DISTINCT b.Idleadtype
				,a.[Name]
				,b.[key]
			FROM Configuration_Website_LeadTypes a
			INNER JOIN Configuration_LeadTypes b ON a.IdLeadType = b.IdLeadType
			WHERE a.IdWebsite = 0
			)
		SELECT Idleadtype
			,[Name]
			,[key]
		FROM DefaultLeadType
		ORDER BY CASE 
				WHEN IdLeadType = 0
					THEN 1
				ELSE 2
				END
			,[NAME] ASC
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