INSERT INTO Archive_Saved_Searches_Listings (
	Id
	,IdClient
	,EntryType
	,Channel
	,IdUser
	,CallString
	,Title
	,IdWebsite
	)
SELECT A.Id
	,A.IdClient
	,A.EntryType
	,A.Channel
	,A.IdUser
	,A.CallString
	,A.Title
	,A.IdWebsite
FROM [vw_Personalization_Saved_Searches_Listings] A
LEFT JOIN Archive_Saved_Searches_Listings B ON A.Id = B.Id
WHERE B.Id IS NULL
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_SavedSearchesListings_Notifications
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_SavedSearchesListings_Notifications (
		IdWebsite
		,IsEnabled
		)
	VALUES (
		526
		,1
		)
END
GO