IF OBJECT_ID('BuyerPreference') IS NULL
BEGIN

CREATE TABLE ContactChangeLogs_ProcessingCheck (
	IdLog INT Identity(1, 1)
	,IdContactChangeLog INT
	,DateAdded DATETIME DEFAULT(GetDate())
	)
	
END