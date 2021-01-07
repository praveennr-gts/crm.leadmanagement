SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Cache_Refresh_UnengagedContacts]
AS
BEGIN
	DECLARE @Websites TABLE (
		Id INT IDENTITY(1, 1)
		,IdWebsite INT
		)
	DECLARE @Accounts TABLE (
		IdAccountGroup INT
		,IdAccount INT
		)
	DECLARE @Contacts TABLE (IdContact INT)
	DECLARE @Contacts_Engaged TABLE (IdContact INT)
	DECLARE @Contacts_Unengaged TABLE (IdContact INT)
	DECLARE @NoOfEmails INT
		,@NoOfDays INT
		,@MinId INT = 1
		,@MaxId INT
		,@IdWebsite INT

	INSERT INTO @Websites (IdWebsite)
	SELECT CASE 
			WHEN CW.IdWebsite IS NOT NULL
				THEN CW.IdWebsite
			ELSE CF.IdAccountGroup
			END
	FROM dbo.Configuration_Feature CF
	LEFT JOIN dbo.Configuration_WebsitePrimaryAccount CW ON CW.IdAccountPrimary = CF.IdAccount
		AND CF.IdAccount <> 0
	WHERE JSON_VALUE(CF.[Configuration], '$.enableUnengagedContacts') = 'true'

	SELECT @MaxId = MAX(Id)
	FROM @Websites

	IF (@MinId <= @MaxId)
	BEGIN
		DELETE
		FROM @Accounts

		DELETE
		FROM @Contacts

		DELETE
		FROM @Contacts_Engaged

		DELETE
		FROM @Contacts_Unengaged

		SELECT @IdWebsite = IdWebsite
		FROM @Websites
		WHERE Id = @MinId

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_UnengagedContacts
				WHERE IdWebsite = @IdWebsite
				)
			SELECT @NoOfDays = NoOfDays
				,@NoOfEmails = NoOfUnopenedEmails
			FROM Configuration_UnengagedContacts
			WHERE IdWebsite = @IdWebsite
		ELSE
			SELECT @NoOfDays = NoOfDays
				,@NoOfEmails = NoOfUnopenedEmails
			FROM Configuration_UnengagedContacts
			WHERE IdWebsite = 0

		INSERT INTO @Accounts (
			IdAccountGroup
			,IdAccount
			)
		SELECT DISTINCT IdAccountGroup
			,IdAccount
		FROM dbo.Cache_ParentAccounts CP
		INNER JOIN @Websites W ON CP.IdWebsite = W.IdWebsite

		INSERT INTO @Contacts (IdContact)
		SELECT C.IdContact
		FROM dbo.Contact C
		INNER JOIN @Accounts A ON C.IdAccount = A.IdAccount
			AND C.IdAccountGroup = A.IdAccountGroup
		LEFT JOIN dbo.Log_EngagedContacts L ON L.IdContact = C.IdContact
			AND L.IdWebsite = @IdWebsite
		WHERE C.Active = 1
			AND L.IdContact IS NULL

		INSERT INTO @Contacts_Engaged (IdContact)
		SELECT DISTINCT C.IdContact
		FROM @Contacts C
		INNER JOIN dbo.CampaignEmail CE ON C.IdContact = CE.IdContact
		WHERE CE.ValidationStatus > 0

		INSERT INTO Log_EngagedContacts (
			IdContact
			,IdWebsite
			,DateCreated
			)
		SELECT IdContact
			,@IdWebsite
			,GETDATE()
		FROM @Contacts_Engaged

		UPDATE C
		SET C.Unengaged = 0
		FROM Contact C
		INNER JOIN @Contacts_Engaged T ON C.IdContact = T.IdContact
		WHERE C.Unengaged = 1

		DELETE C
		FROM @Contacts C
		INNER JOIN @Contacts_Engaged T ON C.IdContact = T.IdContact

		INSERT INTO @Contacts_Unengaged (IdContact)
		SELECT CE.IdContact
		FROM dbo.CampaignEmail CE
		INNER JOIN @Contacts T ON CE.IdContact = T.IdContact
		LEFT JOIN Log_EngagedContacts L ON CE.IdContact = L.IdContact
			AND L.IdWebsite = @IdWebsite
		WHERE CE.ValidationStatus <= 0
			AND L.IdContact IS NULL
		GROUP BY CE.IdContact
		HAVING COUNT(CE.IdContact) > = @NoOfEmails
			AND MAX(CE.DateCreated) < = GETDATE() - @NoOfDays

		UPDATE C
		SET C.Unengaged = 1
		FROM Contact C
		INNER JOIN @Contacts_Unengaged T ON C.IdContact = T.IdContact

		INSERT INTO ContactChangeLogs (
			IdContact
			,[Action]
			,Source
			)
		SELECT IdContact
			,'update'
			,'Manual'
		FROM @Contacts_Unengaged
		
		UNION ALL
		
		SELECT IdContact
			,'update'
			,'Manual'
		FROM @Contacts_Engaged

		SET @MinId = @MinId + 1
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_Cache_Refresh_UnengagedContacts]
	TO [crm]