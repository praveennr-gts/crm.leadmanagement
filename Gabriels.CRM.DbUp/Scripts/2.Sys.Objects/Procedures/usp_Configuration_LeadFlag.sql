SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadFlag') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadFlag
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadFlag] @IdAccount INT
	,@IdAccountGroup INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdWebsite = 434
		SELECT LeadFlag
			,LabelClass
		FROM (
			SELECT 'Affinity Platform' AS LeadFlag
				,'label-primary' AS LabelClass
			
			UNION ALL
			
			SELECT 'Xcelerate CRM' AS LeadFlag
				,'label-warning' AS LabelClass
			) T
		ORDER BY LeadFlag
	ELSE IF @IdWebsite = 561 --Decker Bullock SIR
		SELECT LeadFlag
			,LabelClass
		FROM (
			SELECT 'GGSIR' AS LeadFlag
				,'label-blue' AS LabelClass
			
			UNION ALL
			
			SELECT 'Company Lead' AS LeadFlag
				,'label-blue' AS LabelClass
			) T
		ORDER BY LeadFlag
	ELSE IF @IdWebsite = 452 --Kuper SIR
		SELECT LeadFlag
			,LabelClass
		FROM (
			SELECT 'Company Lead' AS LeadFlag
				,'label-red' AS LabelClass
			
			UNION ALL
			
			SELECT 'Recruiting' AS LeadFlag
				,'label-blue' AS LabelClass
			) T
		ORDER BY LeadFlag
	ELSE IF @IdWebsite = 567 --Town Residential
		SELECT LeadFlag
			,LabelClass
		FROM (
			SELECT 'International / Referral' AS LeadFlag
				,'label-blue' AS LabelClass
			
			UNION ALL
			
			SELECT 'International Sales' AS LeadFlag
				,'label-blue' AS LabelClass
			
			UNION ALL
			
			SELECT 'Corporate Relocation' AS LeadFlag
				,'label-blue' AS LabelClass
			) T
		ORDER BY LeadFlag
	ELSE
		SELECT LeadFlag
			,LabelClass
		FROM (
			SELECT 'Company Lead' AS LeadFlag
				,'label-red' AS LabelClass
			) T
		ORDER BY LeadFlag
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadFlag
	TO [crm]