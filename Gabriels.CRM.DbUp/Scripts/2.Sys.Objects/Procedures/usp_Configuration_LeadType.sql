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

	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_WebsiteLeadTypes
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT IdLeadType
			,NAME
			,[Key]
		FROM Configuration_WebsiteLeadTypes
		WHERE IdWebsite = 0
		ORDER BY CASE 
				WHEN IdLeadType = 0
					THEN 1
				ELSE 2
				END
			,NAME ASC
	END
	ELSE
	BEGIN
		SELECT IdLeadType
			,NAME
			,[Key]
		FROM Configuration_WebsiteLeadTypes
		WHERE IdWebsite = @IdWebsite
		ORDER BY CASE 
				WHEN IdLeadType = 0
					THEN 1
				ELSE 2
				END
			,NAME ASC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadType
	TO [crm]