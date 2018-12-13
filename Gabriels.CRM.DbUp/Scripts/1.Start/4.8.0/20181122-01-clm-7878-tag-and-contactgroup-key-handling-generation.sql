SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('fn_GenerateSlug') IS NOT NULL
	DROP FUNCTION fn_GenerateSlug
GO

-- =============================================
CREATE FUNCTION [dbo].[fn_GenerateSlug]
(
@str VARCHAR(100)
)
RETURNS VARCHAR(100)
AS
BEGIN
DECLARE @IncorrectCharLoc SMALLINT
SET @str = LOWER(@str)
SET @IncorrectCharLoc = PATINDEX('%[^0-9a-z-]%',@str)
WHILE @IncorrectCharLoc > 0
BEGIN
SET @str = STUFF(@str,@incorrectCharLoc,1,'-')
SET @IncorrectCharLoc = PATINDEX('%[^0-9a-z-]%',@str)
END
SET @str = REPLACE(REPLACE(REPLACE(@str,' ','<>'),'><',''),'<>',' ')
SET @str = REPLACE(REPLACE(REPLACE(@str,'-','<>'),'><',''),'<>','-')

SET @str = LTRIM(RTRIM(@str));

SET @str = REPLACE(@str,' ','-')

SET @str =CASE WHEN  LEFT(@str,1)='-' Then SUBSTRING(@str,2,len(@str)) ELSE @str END

SET @str =CASE WHEN  RIGHT(@str,1)='-' Then SUBSTRING(@str,1,len(@str)-1) ELSE @str END


RETURN @str
END

GO


GRANT EXEC
	ON [dbo].fn_GenerateSlug
	TO [crm]

GO


IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'configuration_tags'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE configuration_tags ADD [Key] VARCHAR(200)
GO

UPDATE configuration_tags
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactGroup'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactGroup ADD [Key] VARCHAR(200)
GO

UPDATE ContactGroup
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdContactGroup))