SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_Refresh_ProcessListingInquiries]
AS
BEGIN
	CREATE TABLE #TEMP (
		Id INT Identity(1, 1)
		,IdLeadRecordAssociation INT
		,IdMLS INT
		,ClientIdWebsite INT
		)

	INSERT INTO #TEMP (
		IdLeadRecordAssociation
		,IdMLS
		,ClientIdWebsite
		)
	SELECT a.IdLeadRecordAssociation
		,REPLACE(LEFT(a.IdMLS, CHARINDEX('^', a.IdMLS)), '^', '')
		,REPLACE(SUBSTRING(a.IdMLS, CHARINDEX('^', a.IdMLS), LEN(a.IdMLS)), '^', '')
	FROM LeadRecordAssociation a WITH (NOLOCK)
	LEFT JOIN ProcessListingInquiries b WITH (NOLOCK) ON a.IdLeadRecordAssociation = b.IdLeadRecordAssociation
	WHERE ISNULL(a.IdMLS, '') <> ''
		AND b.IdLeadRecordAssociation IS NULL

	DECLARE @MinId INT
		,@MaxId INT
		,@IdListing_ThirdParty NVARCHAR(50)
		,@IdMLS INT
		,@IdWebsite INT
		,@IdLeadRecordAssociation INT

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM #TEMP
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @IdMLS = (
				SELECT IdMLS
				FROM #TEMP
				WHERE Id = @MinId
				)
		SET @IdWebsite = (
				SELECT ClientIdWebsite
				FROM #TEMP
				WHERE Id = @MinId
				)
		SET @IdLeadRecordAssociation = (
				SELECT IdLeadRecordAssociation
				FROM #TEMP
				WHERE Id = @MinId
				)
		SET @IdListing_ThirdParty = (
				SELECT TOP 1 CAST(IdWebsite AS VARCHAR) + '-' + REPLACE(Substring(IdListing, charindex('-l-', IdListing), LEN(IdListing)), '-l-', '')
				FROM [vw_ALL_Endeca_Listings] WITH (NOLOCK)
				WHERE IdMLS = @IdMLS
					AND IdWebsite = @IdWebsite
				)

		IF (ISNULL(@IdListing_ThirdParty, '') <> '')
		BEGIN
			UPDATE LeadRecordAssociation
			SET IdRecord = @IdListing_ThirdParty
			WHERE IdLeadRecordAssociation = @IdLeadRecordAssociation
				AND IdMLS = @IdMLS

			INSERT INTO ProcessListingInquiries (
				IdLeadRecordAssociation
				,IdMLS
				,IdListing
				,Datecreated
				,IsProcessed
				)
			SELECT @IdLeadRecordAssociation
				,@IdMLS
				,@IdListing_ThirdParty
				,GETDATE()
				,1
		END

		SET @MinId = @MinId + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_ProcessListingInquiries
	TO [crm]