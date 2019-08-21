IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_RecommendedLeadTokens'
		)
	DROP TABLE Archive_RecommendedLeadTokens

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_RecommendedListings'
		)
	DROP TABLE Archive_RecommendedListings

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RecommendedLeadTokens'
		)
	DROP TABLE RecommendedLeadTokens

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RecommendedListings'
		)
	DROP TABLE RecommendedListings

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RecommendedListingsComments'
		)
	DROP TABLE RecommendedListingsComments

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RecommendedStatus'
		)
	DROP TABLE RecommendedStatus
	

