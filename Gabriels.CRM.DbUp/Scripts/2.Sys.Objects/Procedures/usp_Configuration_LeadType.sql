SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadType') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadType
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadType] @IdAccount INT
	,@IdAccountGroup INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--GTS
	IF @IdWebsite = 434
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		ORDER BY IdLeadType ASC
	END
			-- Turks & Caicos SIR
	ELSE IF @IdWebsite = 295
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType > 2000
			AND IdLeadType < 2100
			OR IdLeadType = 10
		ORDER BY IdLeadType ASC
	END
			--Warren Lewis SIR
	ELSE IF @IdWebsite = 328
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 1600
				AND IdLeadType < 1700
				)
		ORDER BY IdLeadType ASC
	END
			--Barker Realty
	ELSE IF @IdWebsite = 333
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 1100
				AND IdLeadType < 1200
				)
		ORDER BY IdLeadType ASC
	END
			--Malta SIR
	ELSE IF @IdWebsite = 352
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType = 10
			OR (
				IdLeadType >= 1700
				AND IdLeadType < 1800
				)
		ORDER BY IdLeadType ASC
	END
			--Unlimited SIR
	ELSE IF @IdWebsite = 449
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType = 36
			OR (
				IdLeadType > 1000
				AND IdLeadType < 1100
				)
		ORDER BY IdLeadType ASC
	END
			--- Kuper SIR
	ELSE IF @IdWebsite = 452
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 3510
				AND IdLeadType < 3600
				)
		ORDER BY IdLeadType ASC
	END
			--List SIR
	ELSE IF @IdWebsite = 479
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 1800
				AND IdLeadType < 1900
				)
		ORDER BY IdLeadType ASC
	END
			--Willoughby Realty Inc
	ELSE IF @IdWebsite = 483
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE (
				IdLeadType < 100
				AND IdLeadType NOT IN (
					20
					,23
					,27
					)
				) --Ticket CLM-1079
			OR (
				IdLeadType > 1410
				AND IdLeadType < 1500
				)
		ORDER BY IdLeadType ASC
	END
			--Mauritius SIR
	ELSE IF @IdWebsite = 487
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 1200
				AND IdLeadType < 1400
				)
		ORDER BY IdLeadType ASC
	END
			--By the Sea  SIR
	ELSE IF @IdWebsite = 499
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 1900
				AND IdLeadType < 2000
				)
		ORDER BY IdLeadType ASC
	END
			--Alta Realty
	ELSE IF @IdWebsite = 503
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE (
				IdLeadType < 100
				AND IdLeadType NOT IN (
					15
					,20
					,23
					,25
					,27
					,30
					,35
					,40
					)
				) --Ticket CLM-1352
			OR (
				IdLeadType <> 1510
				AND IdLeadType >= 1500
				AND IdLeadType < 1600
				)
		ORDER BY IdLeadType ASC
	END
			--J.J. Elek
	ELSE IF @IdWebsite = 504
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 2100
				AND IdLeadType < 2200
				)
		ORDER BY IdLeadType ASC
	END
			--#1 Properties
	ELSE IF @IdWebsite = 506
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType IN (
				15
				,20
				,25
				,30
				,35
				,40
				)
			OR (
				IdLeadType >= 2300
				AND IdLeadType < 2400
				)
		ORDER BY IdLeadType ASC
	END
			--ProConnect
	ELSE IF @IdWebsite = 513
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType IN (
				15
				,25
				,30
				,35
				,40
				)
			OR (
				IdLeadType >= 2200
				AND IdLeadType < 2300
				)
		ORDER BY IdLeadType ASC
	END
			--BHHS NJ 
	ELSE IF @IdWebsite = 514
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 2400
				AND IdLeadType < 2500
				)
		ORDER BY IdLeadType ASC
	END
			--San Cas Realty
	ELSE IF @IdWebsite = 525
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType IN (
				10
				,25
				)
			OR (
				IdLeadType >= 2500
				AND IdLeadType < 2600
				)
		ORDER BY IdLeadType ASC
	END
			--BHHS Results Realty
	ELSE IF @IdWebsite = 530
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType IN (
				10
				,25
				,30
				,35
				,40
				)
			OR (
				IdLeadType >= 2600
				AND IdLeadType < 2700
				)
			OR IdLeadType = 2420
		ORDER BY IdLeadType ASC
	END
			--Warburg Realty
	ELSE IF @IdWebsite = 533
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 2700
				AND IdLeadType < 2800
				)
		ORDER BY IdLeadType ASC
	END
			--Soleil SIR
	ELSE IF @IdWebsite = 453
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 2800
				AND IdLeadType < 2900
				)
		ORDER BY IdLeadType ASC
	END
			--Xcelerate Demo Account
	ELSE IF @IdWebsite = 493
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 2900
				AND IdLeadType < 3000
				)
			OR IdLeadType = 2515
		ORDER BY IdLeadType ASC
	END
			-- Barbados SIR
	ELSE IF @IdWebsite = 556
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 3000
				AND IdLeadType < 3100
				)
		ORDER BY IdLeadType ASC
	END
			-- Town Residential
	ELSE IF @IdWebsite = 567
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 3100
				AND IdLeadType < 3200
				)
			OR IdLeadType IN (
				1650
				,1610
				)
		ORDER BY IdLeadType ASC
	END
			--- AFH
	ELSE IF @IdWebsite = 258
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 3200
				AND IdLeadType < 3300
				)
			OR IdLeadType = 2530
		ORDER BY IdLeadType ASC
	END
			--- INDIA SIR
	ELSE IF @IdWebsite = 572
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE (
				IdLeadType > = 3410
				AND IdLeadType < 3500
				)
			OR IdLeadType IN (
				10
				,40
				,50
				,55
				,60
				)
		ORDER BY IdLeadType ASC
	END
			--- Douglas Elliman
	ELSE IF @IdWebsite = 526
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType IN (
				10
				,23
				,25
				,27
				,30
				,35
				,3310
				,4100
				,4101
				,4102
				,4103
				,4104
				,4105
				,4106
				,4107
				,4108
				,2210
				,4325
				,4320
				)
		ORDER BY CASE IdLeadType
				WHEN 23
					THEN 25
				WHEN 25
					THEN 27
				WHEN 27
					THEN 30
				WHEN 30
					THEN 35
				WHEN 35
					THEN 3310
				WHEN 3310
					THEN 23
				ELSE IdLeadType
				END
	END
			--- Chestertons Global Network
	ELSE IF @IdWebsite = 577
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE (
				IdLeadType > = 3610
				AND IdLeadType < = 3800
				)
			OR IdLeadType = 2210
		ORDER BY NAME ASC
	END
	ELSE IF @IdWebsite = 569
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR IdLeadType = 3810
		ORDER BY NAME ASC
	END
	ELSE IF @IdWebsite = 198
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE (
				IdLeadType > = 3910
				AND IdLeadType < = 4070
				)
			OR IdLeadType < 100
		ORDER BY NAME ASC
	END
	ELSE IF @IdWebsite = 584
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR IdLeadType = 3920
		ORDER BY IdLeadType ASC
	END
	ELSE IF @IdWebsite = 581
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
			OR (
				IdLeadType >= 4210
				AND IdLeadType <= 4315
				)
		ORDER BY NAME ASC
	END
			--All Others
	ELSE
	BEGIN
		SELECT IdLeadType
			,NAME
		FROM dbo.LeadType
		WHERE IdLeadType < 100
		ORDER BY IdLeadType ASC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadType
	TO [crm]