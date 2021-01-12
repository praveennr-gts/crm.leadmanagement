SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_ExtendPropertyWebsiteExpirationDate] @IdPropertyWebsite INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@MonthExpiration INT
		,@IdListing VARCHAR(50)

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_PropertyWebsite
			WHERE IdWebsite = @IdWebsite
			)
		SET @MonthExpiration = (
				SELECT MonthsToExpiration
				FROM Configuration_PropertyWebsite
				WHERE IdWebsite = @IdWebsite
				)
	ELSE
		SET @MonthExpiration = (
				SELECT MonthsToExpiration
				FROM Configuration_PropertyWebsite
				WHERE IdWebsite = 0
				)

	UPDATE Listing_PropertyWebsite
	SET DateExpired = DATEADD(MONTH, @MonthExpiration, DateExpired)
		,RenewedDate = GETDATE()
	WHERE IdPropertyWebsite = @IdPropertyWebsite

	SELECT @IdListing = IdListing
	FROM dbo.Listing_PropertyWebsite
	WHERE IdPropertyWebsite = @IdPropertyWebsite

	EXEC [usp_Listing_GetPropertyWebsite] @IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ExtendPropertyWebsiteExpirationDate
	TO [crm]