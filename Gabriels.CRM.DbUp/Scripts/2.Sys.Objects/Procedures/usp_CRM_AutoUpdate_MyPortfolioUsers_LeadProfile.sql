SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AutoUpdate_MyPortfolioUsers_LeadProfile') IS NOT NULL
	DROP PROCEDURE usp_CRM_AutoUpdate_MyPortfolioUsers_LeadProfile
GO


CREATE PROCEDURE [dbo].[usp_CRM_AutoUpdate_MyPortfolioUsers_LeadProfile]
AS
BEGIN
	CREATE TABLE #AutoUpdate (
		Id INT Identity(1, 1)
		,IdContact INT
		,CallString VARCHAR(30)
		,Datecreated DATETIME
		,Channel VARCHAR(30)
		)

	INSERT INTO #AutoUpdate (
		Idcontact
		,CallString
		,Datecreated
		,Channel
		)
	SELECT a.idcontact
		,c.CallString
		,c.DateCreated
		,'Sales'
	FROM Contact a
	INNER JOIN lead b ON a.idcontact = b.idcontact
	INNER JOIN vw_Personalization_Saved_Searches_Listings c ON b.iduser = c.iduser
	---Left Join ContacttListings d
	---on a.idcontact=d.idcontact AND c.CallString=d.IdListing
	LEFT JOIN BuyerPreference e ON a.idcontact = e.IdContact
	WHERE c.EntryType = 'Listing'
		AND isnull(c.callstring, '') <> '' ---and d.Idcontact is null
		AND (
			NOT EXISTS (
				SELECT 1
				FROM BuyerPreference
				WHERE IdContact = a.IdContact
				)
			OR (
				e.AutoUpdateProfileDateTime IS NULL
				OR c.DateCreated > e.AutoUpdateProfileDateTime
				)
			)
		AND c.Channel = 'Sales'
		AND a.IdContact = 3377232
		AND a.Active = 1
	
	UNION ALL
	
	SELECT a.idcontact
		,c.CallString
		,c.DateCreated
		,'Rental'
	FROM Contact a
	INNER JOIN lead b ON a.idcontact = b.idcontact
	INNER JOIN vw_Personalization_Saved_Searches_Listings c ON b.iduser = c.iduser
	---Left Join ContacttListings d
	----on a.idcontact=d.idcontact AND c.CallString=d.IdListing
	LEFT JOIN RenterPreference e ON a.idcontact = e.IdContact
	WHERE c.EntryType = 'Listing'
		AND isnull(c.callstring, '') <> '' ---- and d.Idcontact is null
		AND (
			NOT EXISTS (
				SELECT 1
				FROM RenterPreference
				WHERE IdContact = a.IdContact
				)
			) --OR
		--(e.AutoUpdateProfileDateTime IS NULL OR c.DateCreated>e.AutoUpdateProfileDateTime))
		AND c.Channel = 'rentals'
		AND a.IdContact = 3377232
		AND a.Active = 1

	DECLARE @Min INT
		,@Max INT
		,@Idcontact INT
		,@IdListing VARCHAR(30)
		,@Channel VARCHAR(30)

	SELECT @Min = Min(Id)
		,@Max = Max(Id)
	FROM #AutoUpdate

	WHILE @Min <= @Max
	BEGIN
		SELECT @Idcontact = IdContact
			,@IdListing = CallString
			,@Channel = Channel
		FROM #AutoUpdate
		WHERE Id = @Min

		EXEC [AutoImportContactProfiles] @Idcontact = @Idcontact
			,@IdListing = @IdListing

		IF @Channel = 'Sales'
			UPDATE BuyerPreference
			SET AutoUpdateProfileDateTime = Getdate()
			WHERE Idcontact = @Idcontact

		--IF @Channel='rentals'
		--Update RenterPreference set AutoUpdateProfileDateTime=Getdate() Where Idcontact=@Idcontact
		SET @Min = @Min + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AutoUpdate_MyPortfolioUsers_LeadProfile
	TO [crm]