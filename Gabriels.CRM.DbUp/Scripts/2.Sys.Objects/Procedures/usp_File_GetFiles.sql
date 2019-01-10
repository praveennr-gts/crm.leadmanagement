SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_GetFiles') IS NOT NULL
	DROP PROCEDURE usp_File_GetFiles
GO

CREATE PROCEDURE [dbo].[usp_File_GetFiles] @IdFileType INT
	,@IdAccount INT
	,@IdAccountGroup INT
	,@IdAgent VARCHAR(50) = NULL
	,@Tag VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--08/31/15: Adjust dates with UTC offset for display
	IF @IdFileType = 10
	BEGIN
		---Decker Bullock Special logic, for media file type (10) and tag other than 'company' we only return files uploaded by agent if agent id is passed.
		IF (
				@IdWebsite = 288
				OR @IdWebsite = 398
				OR @IdWebsite = 395
				OR @IdWebsite = 561
				)
			AND ISNULL(@Tag, '') <> 'company'
			AND ISNULL(@IdAgent, '') <> ''
		BEGIN
			SELECT IdFile
				,IdFileType
				,IdParentFile
				,IdAgent
				,IdAccount
				,IdAccountGroup
				,FileName
				,Url
				,DateCreated = DateCreated
				,Tag
			FROM dbo.File_Public WITH (NOLOCK)
			WHERE IdAccount = @IdAccount
				AND IdAccountGroup = @IdAccountGroup
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
				AND IdFileType = @IdFileType
				AND Active = 'Y'
				AND Tag = ISNULL(@Tag, Tag)
				AND Tag <> 'company'
				AND 1 = CASE 
					WHEN ISNULL(@Tag, '') = 'Charts'
						AND IdAgent = ISNULL(@IdAgent, IdAgent)
						THEN 1
					WHEN ISNULL(@Tag, '') <> 'Charts'
						THEN 1
					END
			ORDER BY DateCreated DESC

			/*
				ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
				CASE WHEN Url <> ''---this case sort the files in Alphabetical order
				THEN FileName ELSE '' END asc,
				CASE WHEN Url = ''---this case sort the folder in Alphabetical order
				THEN FileName ELSE '' END asc	
				*/
			RETURN
		END
	END

	IF @IdFileType = 11
	BEGIN
		DECLARE @GGSIR_IdPrimaryAccount INT

		SELECT @GGSIR_IdPrimaryAccount = IdAccountPrimary
		FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
		WHERE IdWebsite = 561 --GGSIR

		IF (
				@IdWebsite = 288
				OR @IdWebsite = 398
				OR @IdWebsite = 395
				)
		BEGIN
			SELECT IdFile
				,IdFileType
				,CASE 
					WHEN IdAccount = @GGSIR_IdPrimaryAccount
						AND IdParentFile = 20
						THEN 10 -- GGSIR Documents showing as Company Documents
					ELSE IdParentFile
					END AS IdParentFile
				,IdAgent
				,@IdAccount
				,IdAccountGroup
				,FileName
				,Url
				,DateCreated = DateCreated
				,Tag
			FROM dbo.File_Public WITH (NOLOCK)
			WHERE (
					IdAccount = @IdAccount
					OR IdAccount = @GGSIR_IdPrimaryAccount
					)
				AND IdAccountGroup = @IdAccountGroup
				AND IdAgent = ISNULL(@IdAgent, '')
				AND IdFileType = @IdFileType
				AND Active = 'Y'
				AND Tag = ISNULL(@Tag, Tag)
			ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
				CASE 
					WHEN Url <> '' ---this case sort the files in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
				,CASE 
					WHEN Url = '' ---this case sort the folder in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
		END

		IF (@IdWebsite = 561)
		BEGIN
			SELECT IdFile
				,IdFileType
				,IdParentFile
				,IdAgent
				,@IdAccount
				,IdAccountGroup
				,FileName
				,Url
				,DateCreated = DateCreated
				,Tag
			FROM dbo.File_Public WITH (NOLOCK)
			WHERE IdAccount = @GGSIR_IdPrimaryAccount
				AND IdAccountGroup = @IdAccountGroup
				AND (
					ISNULL(IdAgent, '') = ''
					OR IdAgent = @IdAgent
					)
				AND IdFileType = @IdFileType
				AND IdParentFile <> 10 --limit to company folder only as FE disables vitual layer folder
				AND Active = 'Y'
				AND Tag = ISNULL(@Tag, Tag)
			ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
				CASE 
					WHEN Url <> '' ---this case sort the files in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
				,CASE 
					WHEN Url = '' ---this case sort the folder in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
		END
	END

	-- All Default Fallback
	SELECT IdFile
		,IdFileType
		,IdParentFile
		,IdAgent
		,IdAccount
		,IdAccountGroup
		,FileName
		,Url
		,DateCreated = DateCreated
		,Tag
	FROM dbo.File_Public WITH (NOLOCK)
	WHERE (
			IdAccount = @IdAccount
			OR IdAccount = 0
			OR @IdAccount = 0
			)
		AND IdAccountGroup = @IdAccountGroup
		AND (
			(
				IdAgent = ''
				AND IdParentFile <> 15
				) -- https://workflow.gabriels.net/browse/CLM-2316 Manager Folder Access - Requested by BHHSNJ // Deprecated
			OR IdAgent = ISNULL(@IdAgent, '')
			OR Tag = 'agent_headshot'
			) --https://workflow.gabriels.net/browse/CLM-2316 to restrict manager folder access to agents
		AND IdFileType = @IdFileType
		AND Active = 'Y'
		AND Tag = ISNULL(@Tag, Tag)
	ORDER BY DateCreated DESC
		/*
		ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
		CASE WHEN Url <> ''---this case sort the files in Alphabetical order
		THEN FileName ELSE '' END asc,
		CASE WHEN Url = ''---this case sort the folder in Alphabetical order
		THEN FileName ELSE '' END asc
		*/
END
GO

GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]