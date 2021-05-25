

DECLARE  @IdAppuser INT

SET @IdAppuser = (SELECT IdAppuser FROM Appuser WHERE Email = 'zwright@christies.com')

BEGIN
UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableRecentInquiriesWidget', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser

UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableListingMoreButton', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableListingMatchingBuyer', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactLogActivityButton', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactNotesSection', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactInquiriesSection', 'false')
FROM AppUser_Features A
WHERE IdAppuser = @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableRecentInquiriesWidget', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableListingMoreButton', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableListingMatchingBuyer', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactLogActivityButton', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactNotesSection', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser


UPDATE A
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableContactInquiriesSection', 'true')
FROM AppUser_Features A
WHERE IdAppuser <> @IdAppuser

END