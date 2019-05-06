SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RemovePortfolioUserContacts') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemovePortfolioUserContacts
GO

CREATE PROCEDURE usp_CRM_RemovePortfolioUserContacts @IdWebsite INT
	,@Email VARCHAR(200)
AS
BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@TempIdContact INT

	CREATE TABLE #DeleteContacts (
		IdNo INT IDENTITY(1, 1)
		,IdContact INT
		)

	INSERT INTO #DeleteContacts
	SELECT a.Idcontact
	FROM Contact a
	INNER JOIN ContactEmails b ON a.Idcontact = b.IdContact
		AND b.[Primary] = 1
	INNER JOIN Cache_ParentAccounts c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND c.IdWebsite = @IdWebsite
		AND a.Active = 1
	WHERE b.Email = @Email

	SELECT @MinId = Min(IdNo)
		,@MaxId = Max(IdNo)
	FROM #DeleteContacts

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @TempIdContact = IdContact
		FROM #DeleteContacts
		WHERE IdNo = @MinId

		EXEC [usp_CRM_DeleteContact] @IdContact = @TempIdContact

		SET @MinId = @MinId + 1
		SET @TempIdContact = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RemovePortfolioUserContacts
	TO [crm]