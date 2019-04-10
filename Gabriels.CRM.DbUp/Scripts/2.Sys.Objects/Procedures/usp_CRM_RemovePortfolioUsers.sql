SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RemovePortfolioUsers') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemovePortfolioUsers
GO

CREATE PROCEDURE usp_CRM_RemovePortfolioUsers
AS
BEGIN
	DECLARE @TempIdWebsite INT
		,@TempEmail VARCHAR(200)
		,@MinId INT
		,@MaxId INT

	CREATE TABLE #RemovedUsers (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,Email VARCHAR(200)
		)

	OPEN SYMMETRIC KEY GDPREncryptKey DECRYPTION BY CERTIFICATE GDPREncryptCertificate

	INSERT INTO #RemovedUsers (
		IdWebsite
		,Email
		)
	SELECT IdClient
		,Email = CONVERT(NVARCHAR(150), DECRYPTBYKEY(Email_Encrypted))
	FROM [ext].[vw_Personalization_User_Deletion] a
	INNER JOIN Configuration_Website_Settings b ON a.IdClient = b.IdWebsite
		AND b.RemovePortFolioUsers = 1
	WHERE convert(DATE, DeletedDate) = convert(DATE, DATEADD(D, - 1, GETDATE()))

	CLOSE SYMMETRIC KEY GDPREncryptKey

	SELECT @MinId = Min(IdNo)
		,@MaxId = Max(IdNo)
	FROM #RemovedUsers

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @TempIdWebsite = IdWebsite
			,@TempEmail = Email
		FROM #RemovedUsers
		WHERE IdNo = @MinId

		EXEC usp_CRM_RemovePortfolioUserContacts @IdWebsite = @TempIdWebsite
			,@Email = @TempEmail

		SET @TempIdWebsite = 0
		SET @TempEmail = ''
		SET @MinId = @MinId + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RemovePortfolioUsers
	TO [crm]