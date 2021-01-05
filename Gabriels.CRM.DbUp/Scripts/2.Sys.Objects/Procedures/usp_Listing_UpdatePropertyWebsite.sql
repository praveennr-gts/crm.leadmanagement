SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER  PROCEDURE [dbo].[usp_Listing_UpdatePropertyWebsite]
	@IdPropertyWebsite INT,
	@ProcessStatus INT,
	@WebsiteUrl varchar(500) = NULL,
	@Username varchar(500) = NULL,
	@Password varchar(500) = NULL,
	@ResponseLog varchar(MAX) = '',
	@DedicatedDomain VARCHAR(500) = NULL
	
AS
BEGIN

IF(@ProcessStatus = -1) --CLM-7432
BEGIN

	INSERT INTO Listing_PropertyWebsite_Log(Idlisting,ProcessStatus,Websiteurl,Username,Password,Responselog,DedicatedDomain)
	SELECT IdListing,@ProcessStatus,@WebsiteUrl,@Username,@Password,@ResponseLog,@DedicatedDomain
	FROM Listing_PropertyWebsite WHERE IdPropertyWebsite = @IdPropertyWebsite

	--Remove invalid entry for newly created property website
	DELETE FROM Listing_PropertyWebsite WHERE IdPropertyWebsite = @IdPropertyWebsite AND ProcessStatus=0 AND ISNULL(WebsiteUrl,'')='' AND ISNULL(DedicatedDomain,'')=''
	
END

ELSE
BEGIN	

DECLARE @DateCreated Datetime,
@ExistingDomain VARCHAR(500),
@IdListing VARCHAR(30),
@CurrentMonth INT,
@CurrentYear INT,
@CreatedMonth INT,
@CreatedYear INT



SELECT @DateCreated=DateCreated,@ExistingDomain=DedicatedDomain, @IdListing=IdListing
FROM Listing_PropertyWebsite WHERE IdPropertyWebsite = @IdPropertyWebsite

SET @CreatedMonth = (SELECT DATEPART(MM, @DateCreated))

SET @CreatedYear = (SELECT DATEPART(yy, @DateCreated))

SET @CurrentMonth = (SELECT DATEPART(MM, CONVERT(DATE,GETDATE(),120)))

SET @CurrentYear = (SELECT DATEPART(YY, CONVERT(DATE,GETDATE(),120))) 

----Recreate
IF ISNULL(@ExistingDomain,'')= ISNULL(@DedicatedDomain,'') OR ISNULL(@DedicatedDomain,'')=''
BEGIN



	UPDATE dbo.Listing_PropertyWebsite
	SET
      ProcessStatus = @ProcessStatus,
      WebsiteUrl = ISNULL(@WebsiteUrl,WebsiteUrl),
      Username = ISNULL(@Username,Username),
      Password = ISNULL(@Password,Password),
      ResponseLog = ISNULL(@ResponseLog,ResponseLog),
      DedicatedDomain= ISNULL(@DedicatedDomain,DedicatedDomain)
	WHERE IdPropertyWebsite = @IdPropertyWebsite

END


----New and update on same month of creation
ELSE
IF (ISNULL(@ExistingDomain,'')='' AND ISNULL(@DedicatedDomain,'')<>'' AND @CurrentMonth=@CreatedMonth  AND @CurrentYear=@CreatedYear)
BEGIN


	UPDATE dbo.Listing_PropertyWebsite
	SET
      ProcessStatus = @ProcessStatus,
      WebsiteUrl = ISNULL(@WebsiteUrl,WebsiteUrl),
      Username = ISNULL(@Username,Username),
      Password = ISNULL(@Password,Password),
      ResponseLog = ISNULL(@ResponseLog,ResponseLog),
      DedicatedDomain= ISNULL(@DedicatedDomain,DedicatedDomain),
	  InitialDedicatedDomain=ISNULL(@DedicatedDomain,DedicatedDomain)
	WHERE IdPropertyWebsite = @IdPropertyWebsite

END

----update existing domain on same month
ELSE
IF (ISNULL(@ExistingDomain,'')<>'' AND ISNULL(@DedicatedDomain,'')<>'' AND @ExistingDomain<>@DedicatedDomain AND @CurrentMonth=@CreatedMonth  AND @CurrentYear=@CreatedYear)
BEGIN

INSERT INTO Listing_PropertyWebsite_AdditionalDomain(IdWebsite,IdListing,DomainName,DateCreated)
SELECT LEFT(@IdListing,3),@IdListing,@DedicatedDomain,GETDATE()


	UPDATE dbo.Listing_PropertyWebsite
	SET
      ProcessStatus = @ProcessStatus,
      WebsiteUrl = ISNULL(@WebsiteUrl,WebsiteUrl),
      Username = ISNULL(@Username,Username),
      Password = ISNULL(@Password,Password),
      ResponseLog = ISNULL(@ResponseLog,ResponseLog),
      DedicatedDomain= ISNULL(@DedicatedDomain,DedicatedDomain)
	WHERE IdPropertyWebsite = @IdPropertyWebsite

END

ELSE
IF ((ISNULL(@DedicatedDomain,'')<>ISNULL(@ExistingDomain,'')) AND (@CurrentMonth<>@CreatedMonth  OR @CurrentYear<>@CreatedYear))
BEGIN

INSERT INTO Listing_PropertyWebsite_AdditionalDomain(IdWebsite,IdListing,DomainName,DateCreated)
SELECT LEFT(@IdListing,3),@IdListing,@DedicatedDomain,GETDATE()


UPDATE dbo.Listing_PropertyWebsite
	SET
      ProcessStatus = @ProcessStatus,
      WebsiteUrl = ISNULL(@WebsiteUrl,WebsiteUrl),
      Username = ISNULL(@Username,Username),
      Password = ISNULL(@Password,Password),
      ResponseLog = ISNULL(@ResponseLog,ResponseLog),
      DedicatedDomain= ISNULL(@DedicatedDomain,DedicatedDomain)
	WHERE IdPropertyWebsite = @IdPropertyWebsite

END

END

END
GO

GRANT EXEC
	ON [dbo].usp_Listing_UpdatePropertyWebsite
	TO [crm]
