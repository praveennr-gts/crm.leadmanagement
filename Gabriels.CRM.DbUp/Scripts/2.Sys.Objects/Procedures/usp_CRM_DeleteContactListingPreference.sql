SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE usp_CRM_DeleteContactListingPreference (
	@PreferenceType NVARCHAR(40)
	,@IdListingPreference INT
	)
AS
BEGIN
	IF (@PreferenceType = 'Landlord')
		DELETE
		FROM LandlordListingPreference
		WHERE IdListingPreference = @IdListingPreference

	IF (@PreferenceType = 'Seller')
		DELETE
		FROM SellerListingPreference
		WHERE IdListingPreference = @IdListingPreference

	IF (@PreferenceType = 'Renter')
		DELETE
		FROM RenterListingPreference
		WHERE IdListingPreference = @IdListingPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteContactListingPreference
	TO [crm]