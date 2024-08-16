SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_PropertyWebsite_GenerateSubdomainURL] @IdWebsite INT
	,@Address NVARCHAR(500) = ''
	,@City NVARCHAR(500) = ''
	,@State NVARCHAR(500) = ''
	,@Zip NVARCHAR(100) = ''
	,@IdListing NVARCHAR(300) = NULL
AS
BEGIN
	DECLARE @DomainName NVARCHAR(500)
		,@SubDomainName NVARCHAR(500)

	SET @IdWebsite = (
			SELECT TOP 1 IdWebsite
			FROM Cache_ParentAccounts
			WHERE ClientIdWebSite = @IdWebsite
			)

	SELECT @DomainName = DomainName
	FROM Configuration_PropertyWebsite_Subdomains
	WHERE IdWebsite = @IdWebsite

	SET @SubDomainName = [dbo].[fn_GenerateSlug](@Address) + @DomainName

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Listing_PropertyWebsite
			WHERE IdListing = @IdListing
				AND ISNULL(WebsiteUrl, '') <> ''
			)
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Listing_PropertyWebsite
				WHERE WebsiteUrl = @SubDomainName
				)
		BEGIN
			SET @SubDomainName = [dbo].[fn_GenerateSlug](@Address + ' ' + @City) + @DomainName

			IF EXISTS (
					SELECT TOP 1 1
					FROM dbo.Listing_PropertyWebsite
					WHERE WebsiteUrl = @SubDomainName
					)
			BEGIN
				SET @SubDomainName = [dbo].[fn_GenerateSlug](@Address + ' ' + @City + ' ' + @State) + @DomainName

				IF EXISTS (
						SELECT TOP 1 1
						FROM dbo.Listing_PropertyWebsite
						WHERE WebsiteUrl = @SubDomainName
						)
				BEGIN
					SET @SubDomainName = [dbo].[fn_GenerateSlug](@Address + ' ' + @City + ' ' + @State + ' ' + @Zip) + @DomainName

					IF EXISTS (
							SELECT TOP 1 1
							FROM dbo.Listing_PropertyWebsite
							WHERE WebsiteUrl = @SubDomainName
							)
					BEGIN
						SELECT '' AS SubDomainName
					END
					ELSE
					BEGIN
						SELECT @SubDomainName AS SubDomainName
					END
				END
				ELSE
				BEGIN
					SELECT @SubDomainName AS SubDomainName
				END
			END
			ELSE
			BEGIN
				SELECT @SubDomainName AS SubDomainName
			END
		END
		ELSE
		BEGIN
			SELECT @SubDomainName AS SubDomainName
		END
	END
	ELSE
	BEGIN
		SELECT WebsiteUrl AS SubDomainName
		FROM dbo.Listing_PropertyWebsite
		WHERE IdListing = @IdListing
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_PropertyWebsite_GenerateSubdomainURL
	TO [crm]