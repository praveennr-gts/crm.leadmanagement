IF EXISTS (
		SELECT 1
		FROM sys.types
		WHERE name = 'ContactEmailTVP'
			AND is_table_type = 1
			AND SCHEMA_ID('dbo') = schema_id
		)
BEGIN
	IF (OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL)
		DROP PROCEDURE usp_CRM_CreateContact

	IF (OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL)
		DROP PROCEDURE usp_CRM_UpdateContact

	DROP TYPE dbo.[ContactEmailTVP]

	CREATE TYPE dbo.[ContactEmailTVP] AS TABLE (
		[IdContactEmail] [int] NULL
		,[Email] [varchar](100) NOT NULL
		,[Verified] [bit] NULL
		,[Primary] [bit] NULL
		,[Action] [varchar](20) NULL
		);
END
GO