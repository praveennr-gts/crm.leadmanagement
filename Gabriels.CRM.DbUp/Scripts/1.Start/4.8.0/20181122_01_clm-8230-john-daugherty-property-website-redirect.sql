IF EXISTS (
		SELECT *
		FROM Listing_PropertyWebsite
		WHERE IdListing = '536-l-538-8571779'
		)
BEGIN
	UPDATE Listing_PropertyWebsite
	SET Idlisting = '536-l-538-51621092'
	WHERE Idlisting = '536-l-538-8571779'
END

IF EXISTS (
		SELECT *
		FROM Listing_PropertyWebsite
		WHERE IdListing = '536-l-538-40258311'
		)
BEGIN
	UPDATE Listing_PropertyWebsite
	SET Idlisting = '536-l-538-4134102'
	WHERE Idlisting = '536-l-538-40258311'
END

IF EXISTS (
		SELECT *
		FROM Listing_PropertyWebsite
		WHERE IdListing = '536-l-538-93345883'
		)
BEGIN
	UPDATE Listing_PropertyWebsite
	SET Idlisting = '536-l-538-37444696'
	WHERE Idlisting = '536-l-538-93345883'
END