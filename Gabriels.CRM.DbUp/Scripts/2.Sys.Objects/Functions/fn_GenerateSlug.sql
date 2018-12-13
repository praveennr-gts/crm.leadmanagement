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
