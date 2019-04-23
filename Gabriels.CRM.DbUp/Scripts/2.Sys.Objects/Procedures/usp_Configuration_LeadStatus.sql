SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadStatus') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadStatus
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadStatus] @IdAccount INT = NULL
	,@IdAccountGroup INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccount IS NULL
		AND @IdAccountGroup IS NULL
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		ORDER BY NAME
	END
			--UK SIR
	ELSE IF @IdWebsite = 204
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				600
				,610
				,620
				,630
				,640
				,650
				)
		ORDER BY NAME
	END
			--Decker Bullock SIR
	ELSE IF @IdWebsite = 288
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,21
				,30
				,40
				,50
				,60
				)
		ORDER BY NAME
	END
			--GTS
	ELSE IF @IdWebsite = 434
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus > 0
		ORDER BY NAME
	END
			--Decker Bullock SIR
	ELSE IF @IdWebsite = 561
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,21
				,30
				,40
				,50
				,60
				)
		ORDER BY NAME
	END
			--Rodeo Realty
	ELSE IF @IdWebsite = 546
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,21
				,30
				,40
				,50
				,60
				)
		ORDER BY NAME
	END
			--List SIR
	ELSE IF @IdWebsite = 479
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,200
				)
		ORDER BY NAME
	END
			--Unlimited SIR
	ELSE IF @IdWebsite = 449
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,90
				)
		ORDER BY NAME
	END
			--Barker Realty
	ELSE IF @IdWebsite = 333
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,90
				)
		ORDER BY NAME
	END
			--venturesir
	ELSE IF @IdWebsite = 470
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,30
				,40
				,50
				,900
				,1000
				,1100
				)
		ORDER BY NAME
	END
			--Realplus
	ELSE IF @IdWebsite = 480
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,80
				)
		ORDER BY NAME
	END
			--Willoughby Realty
	ELSE IF @IdWebsite = 483
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,400
				)
		ORDER BY NAME
	END
			--Alta Realty
	ELSE IF @IdWebsite = 503
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,300
				,310
				,320
				,330
				,340
				)
		ORDER BY NAME
	END
			--ProConnect
	ELSE IF @IdWebsite = 513
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,410
				,420
				)
		ORDER BY NAME
	END
			--BHHSNJ
	ELSE IF @IdWebsite = 514
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,90
				)
		ORDER BY NAME
	END
			--BHHS Result Realty
	ELSE IF @IdWebsite = 530
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,500
				)
		ORDER BY NAME
	END
			--Xcelerate Demo
	ELSE IF @IdWebsite = 493
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,660
				)
		ORDER BY NAME
	END
			-- SIR INDIA
	ELSE IF @IdWebsite = 572
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				911
				,912
				,913
				,914
				,915
				,916
				,917
				,918
				)
		ORDER BY NAME
	END
			--Kuper SIR
	ELSE IF @IdWebsite = 452
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,700
				)
		ORDER BY NAME
	END
			--Douglas Elliman
	ELSE IF @IdWebsite = 526
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,90
				,800
				,919
				,920
				,921
				,922
				,923
				,924
				,925
				,926
				,620
				,700
				)
		ORDER BY NAME
	END
			----- Town Residential
	ELSE IF @IdWebsite = 567
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				,90
				)
		ORDER BY NAME
	END
			--Mauritius SIR
	ELSE IF @IdWebsite = 487
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				) -- https://workflow.gabriels.net/browse/CLM-1155
		ORDER BY CASE IdLeadStatus
				WHEN 30
					THEN 40
				WHEN 40
					THEN 30
				ELSE IdLeadStatus
				END
	END
			--Everything Else
	ELSE
	BEGIN
		SELECT IdLeadStatus
			,Name
			,[Key] AS 'Key'
		FROM dbo.LeadStatus
		WHERE IdLeadStatus IN (
				10
				,20
				,30
				,40
				,50
				,60
				)
		ORDER BY NAME
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadStatus
	TO [crm]