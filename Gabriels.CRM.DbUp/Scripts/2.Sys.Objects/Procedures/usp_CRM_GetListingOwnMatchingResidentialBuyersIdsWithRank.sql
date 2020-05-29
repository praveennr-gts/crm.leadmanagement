SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingOwnMatchingResidentialBuyersIdsWithRank') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingOwnMatchingResidentialBuyersIdsWithRank
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingOwnMatchingResidentialBuyersIdsWithRank] 
	 @IdAppUserContext INT
	,@Country NVARCHAR(30)
	,@State NVARCHAR(50)
	,@City NVARCHAR(50)
	,@Zip NVARCHAR(20)
	,@Address1 NVARCHAR(150)
AS
BEGIN
	DECLARE	@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser IN (
			SELECT IdAppUser
			FROM AppUser_Contexts WITH (NOLOCK)
			WHERE IdAppUserContext = @IdAppUserContext
			)

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


	SELECT a.IdContact
		,(
			CASE 
				WHEN CHARINDEX(ISNULL(@Address1, ''), ISNULL(f.Address1, '')) > 0
					THEN 1
				ELSE 0
				END
			) AS MatchType
		,dbo.udf_CRM_GetContactBuyersRank(a.IdContact, NULL) AS 'Rank'
	FROM contact a WITH (NOLOCK)
	INNER JOIN [Lead] g WITH (NOLOCK) ON a.idcontact = g.IdContact
	LEFT JOIN LeadRecordAssociation f WITH (NOLOCK) ON g.IdLead = f.IdLead
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND 1 = CASE 
			WHEN ISNULL(@Country, '') = ''
				THEN 1
			WHEN ISNULL(f.Country, '') = @Country
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@State, '') = ''
				THEN 1
			WHEN ISNULL(f.STATE, '') = @State
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@City, '') = ''
				THEN 1
			WHEN ISNULL(f.City, '') = @City
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@Zip, '') = ''
				THEN 1
			WHEN ISNULL(f.Zip, '') = @Zip
				THEN 1
			ELSE 0
			END
	ORDER BY [Rank]
		,MatchType DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingOwnMatchingResidentialBuyersIdsWithRank
	TO [crm]