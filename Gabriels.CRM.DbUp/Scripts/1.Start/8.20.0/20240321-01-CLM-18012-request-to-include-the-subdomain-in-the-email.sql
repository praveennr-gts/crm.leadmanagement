IF OBJECT_ID('PropertyWebsitePurchasedEmail') IS NULL
BEGIN
	CREATE TABLE PropertyWebsitePurchasedEmail (
		IdPropertyWebsite INT
		,Body VARCHAR(MAX)
		,ProcessStatus INT
		)
END