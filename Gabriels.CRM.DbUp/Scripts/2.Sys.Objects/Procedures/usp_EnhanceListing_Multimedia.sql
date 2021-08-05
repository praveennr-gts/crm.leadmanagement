SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--declare @p7 dbo.typ_Multimedia
--insert into @p7 values(N'http://RealEstateAdminImages.gabriels.net/493/65ff6b64-19ef-4773-8a45-524787f4aea8.jpg',1,NULL,1,195,'image11.jpg','2021-07-30 01:38:24.297')
--insert into @p7 values(N'http://RealEstateAdminImages.gabriels.net/493/9be5a612-2538-49ae-a1b2-7d8563acbb73.jpg',2,NULL,1,195,NULL,NULL)
--insert into @p7 values(N'http://RealEstateAdminImages.gabriels.net/493/379f469d-1f3e-47f2-bde7-0ed17038ff85.jpg',3,NULL,1,195,NULL,NULL)
--insert into @p7 values(N'http://RealEstateAdminImages.gabriels.net/493/831e024a-63a7-4899-bd7c-9a53c031a559.jpg',4,NULL,1,195,NULL,NULL)
--insert into @p7 values(N'http://RealEstateAdminImages.gabriels.net/493/831e024a-63a7-4899-bd7c-9a53c031a559.jpg',5,NULL,1,0,NULL,NULL)
--exec usp_EnhanceListing_Multimedia @IdAppUser=196,@IpAddress=N'172.22.2.214',@IdAccountgroup=493,@IdAccount=495,
--@IdListing=N'495-160804170209110228888',@CommentsLong=N'Comments.',@LM=@p7

CREATE OR ALTER PROCEDURE [dbo].[usp_EnhanceListing_Multimedia] @IdAppUser BIGINT
	,@IpAddress VARCHAR(100)
	,@IdAccountgroup INT
	,@IdAccount INT
	,@IdListing NVARCHAR(100)
	,@LM [typ_Multimedia] READONLY
	,@CommentsLong NVARCHAR(max) = NULL
	,@OpenHouse SMALLINT = NULL
	,@OpenHouse1Date DATETIME = NULL
	,@OpenHouse1Time NVARCHAR(50) = NULL
	,@OpenHouse2Date DATETIME = NULL
	,@OpenHouse2Time NVARCHAR(50) = NULL
	,@OpenHouse3Date DATETIME = NULL
	,@OpenHouse3Time NVARCHAR(50) = NULL
	,@OpenHouse4Date DATETIME = NULL
	,@OpenHouse4Time NVARCHAR(50) = NULL
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @EnhanceListing_Multimedia_IdLog INT

	INSERT INTO EnhanceListing_Multimedia_Log (
		IdAppUser
		,IpAddress
		,IdAccountgroup
		,IdAccount
		,IdListing
		,CommentsLong
		,OpenHouse
		,OpenHouse1Date
		,OpenHouse1Time
		,OpenHouse2Date
		,OpenHouse2Time
		,OpenHouse3Date
		,OpenHouse3Time
		,OpenHouse4Date
		,OpenHouse4Time
		,Datecreated
		)
	SELECT @IdAppUser
		,@IpAddress
		,@IdAccountgroup
		,@IdAccount
		,@IdListing
		,@CommentsLong
		,@OpenHouse
		,@OpenHouse1Date
		,@OpenHouse1Time
		,@OpenHouse2Date
		,@OpenHouse2Time
		,@OpenHouse3Date
		,@OpenHouse3Time
		,@OpenHouse4Date
		,@OpenHouse4Time
		,GETDATE()

	SET @EnhanceListing_Multimedia_IdLog = SCOPE_IDENTITY()

	INSERT INTO EnhanceListing_Multimedia_Log_Photos (
		IdLog
		,[Path]
		,[OrderNo]
		,[Caption]
		,[Type]
		,[Datecreated]
		,[UploaderAppUserId]
		,[Title]
		)
	SELECT @EnhanceListing_Multimedia_IdLog
		,[Path]
		,[OrderNo]
		,[Caption]
		,[Type]
		,ISNULL(UploadedDate, GETDATE())
		,[UploaderAppUserId]
		,[Title]
	FROM @LM

	BEGIN TRY
		BEGIN TRANSACTION Multimedia_Trans

		DECLARE @BFC NVARCHAR(MAX) = ''
			,@AFC NVARCHAR(MAX) = ''
			,@Result INT

		SELECT @BFC = (
				SELECT STUFF((
							SELECT ',"' + CAST([Type] AS VARCHAR(4)) + ',"' + [Path] + '"'
							FROM dbo.vw_Multimedia
							WHERE IdAccountgroup = @IdAccountgroup
								AND IdAccount = @IdAccount
								AND Idlisting = @IdListing
								AND [type] IN (
									1
									,16
									,32
									)
							FOR XML PATH('')
								,TYPE
							).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
				)

		SELECT @BFC = @BFC + ',"CommentsLong=' + ISNULL(CommentsLong, '') + '","CommentsShort=' + ISNULL(CommentsShort, '') + '","OpenHouse=' + ISNULL(CAST(OpenHouse AS VARCHAR(1)), '') + '","OpenHouse1Date=' + ISNULL(CAST(OpenHouse1Date AS VARCHAR(25)), '') + '","OpenHouse1Time=' + ISNULL(CAST(OpenHouse1Time AS VARCHAR(25)), '') + '","OpenHouse2Date=' + ISNULL(CAST(OpenHouse2Date AS VARCHAR(25)), '') + '","OpenHouse2Time =' + ISNULL(CAST(OpenHouse2Time AS VARCHAR(25)), '') + '","OpenHouse3Date=' + ISNULL(CAST(OpenHouse3Date AS VARCHAR(25)), '') + '","OpenHouse3Time =' + ISNULL(CAST(OpenHouse3Time AS VARCHAR(25)), '') + '","OpenHouse4Date=' + ISNULL(CAST(OpenHouse4Date AS VARCHAR(25)), '') + '","OpenHouse4Time =' + ISNULL(CAST(OpenHouse4Time AS VARCHAR(25)), '')
		FROM dbo.vw_Listing
		WHERE IdAccountgroup = @IdAccountgroup
			AND IdAccount = @IdAccount
			AND Idlisting = @IdListing

		DELETE A
		FROM Enhanced_ListingsMultimedia A
		WHERE Idaccountgroup = @IdAccountgroup
			AND Idlisting = @IdListing

		DELETE A
		FROM Enhanced_Listings A
		WHERE Idaccountgroup = @IdAccountgroup
			AND Idlisting = @IdListing

		INSERT INTO Enhanced_ListingsMultimedia (
			IdAccountgroup
			,IdAccount
			,Idlisting
			,[Path]
			,OrderNo
			,Caption
			,[Type]
			,[UploaderAppUserId]
			,[Title]
			,[UploadedDate]
			)
		SELECT @IdAccountgroup
			,@IdAccount
			,@IdListing
			,[Path]
			,OrderNo
			,Caption
			,[Type]
			,CASE WHEN [UploaderAppUserId]=0
					THEN @IdAppUser
				ELSE [UploaderAppUserId] END
			,CASE 
				WHEN ISNULL([Title], '') <> ''
					THEN [Title]
				ELSE RIGHT([Path], CHARINDEX('/', REVERSE([Path])) - 1)
				END
			,ISNULL([UploadedDate], GETDATE())
		FROM @LM

		INSERT INTO Enhanced_Listings (
			IdAccountGroup
			,IdAccount
			,IdListing
			,SearchLastUpdate
			,CommentsLong
			,CommentsShort
			,OpenHouse
			,OpenHouse1Date
			,OpenHouse1Time
			,OpenHouse2Date
			,OpenHouse2Time
			,OpenHouse3Date
			,OpenHouse4Date
			,OpenHouse3Time
			,OpenHouse4Time
			)
		SELECT @IdAccountgroup
			,@IdAccount
			,@IdListing
			,GETDATE()
			,@CommentsLong
			,LEFT(ISNULL(@CommentsLong, ''), 250)
			,@OpenHouse
			,@OpenHouse1Date
			,@OpenHouse1Time
			,@OpenHouse2Date
			,@OpenHouse2Time
			,@OpenHouse3Date
			,@OpenHouse4Date
			,@OpenHouse3Time
			,@OpenHouse4Time

		SELECT @AFC = (
				SELECT STUFF((
							SELECT ',"' + CAST([Type] AS VARCHAR(4)) + ',"' + [Path] + '"'
							FROM @LM
							FOR XML PATH('')
								,TYPE
							).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
				)

		SELECT @AFC = @AFC + ',"CommentsLong=' + ISNULL(@CommentsLong, '') + '","CommentsShort=' + ISNULL(LEFT(@CommentsLong, 250), '') + '","OpenHouse=' + ISNULL(CAST(@OpenHouse AS VARCHAR(1)), '') + '","OpenHouse1Date=' + ISNULL(CAST(@OpenHouse1Date AS VARCHAR(25)), '') + '","OpenHouse1Time=' + ISNULL(CAST(@OpenHouse1Time AS VARCHAR(25)), '') + '","OpenHouse2Date=' + ISNULL(CAST(@OpenHouse2Date AS VARCHAR(25)), '') + '","OpenHouse2Time =' + ISNULL(cast(@OpenHouse2Time AS VARCHAR(25)), '') + '","OpenHouse3Date=' + ISNULL(cast(@OpenHouse3Date AS VARCHAR(25)), '') + '","OpenHouse3Time =' + ISNULL(CAST(@OpenHouse3Time AS VARCHAR(25)), '') + '","OpenHouse4Date=' + ISNULL(CAST(@OpenHouse4Date AS VARCHAR(25)), '') + '","OpenHouse4Time =' + ISNULL(CAST(@OpenHouse4Time AS VARCHAR(25)), '')

		INSERT INTO Queue_SyncListingsToAdmin (
			IdAppUser
			,Idaccountgroup
			,Idaccount
			,IpAddress
			,Idlisting
			,BeforeLogQueryString
			,AfterLogQueryString
			)
		SELECT @IdAppUser
			,@IdAccountgroup
			,@IdAccount
			,@IpAddress
			,@IdListing
			,@BFC
			,@AFC

		UPDATE a
		SET a.AllowUpdate = b.AllowUpdate
		FROM Queue_SyncListingsToAdmin a
		INNER JOIN crm_DEV.dbo.[vw_CRM_ListingEnhancementConfig] b ON a.Idaccountgroup = b.IdAccountGroup
			AND (
				b.IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountgroup, a.IdAccount)
				OR b.IdAccount = 0
				)
		WHERE a.Idlisting = @IdListing

		COMMIT TRANSACTION Multimedia_Trans

		SELECT @Result = 1
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION Multimedia_Trans

		UPDATE EnhanceListing_Multimedia_Log
		SET ErrorMessage = ERROR_MESSAGE()
		WHERE Id = @EnhanceListing_Multimedia_IdLog

		--Raise Error  
		RAISERROR (
				'Editing 

Multimedia Failed'
				,16
				,- 1
				);

		SELECT @Result = - 1
	END CATCH

	SET NOCOUNT OFF;

	SELECT @Result
END

GO

GRANT EXEC
	ON [dbo].usp_EnhanceListing_Multimedia
	TO [crm]