SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('fn_RemoveInvalidChars') IS NOT NULL
	DROP FUNCTION fn_RemoveInvalidChars
GO

-- =============================================
CREATE FUNCTION [dbo].[fn_RemoveInvalidChars] (@pData VARCHAR(8000))
RETURNS VARCHAR(8000)
AS
BEGIN
	DECLARE @Ret_Val VARCHAR(8000)
	DECLARE @l INT

	SET @Ret_Val = @pData
	SET @l = (
			SELECT LEN(@Ret_Val)
			)

	IF CHARINDEX(' ', @pData) > 0
		SET @Ret_Val = REPLACE(@Ret_Val, ' ', '-')

	WHILE @l > 0
	BEGIN
		--SELECT SUBSTRING(@Ret_Val,@l,1)
		IF (
				ASCII(SUBSTRING(@Ret_Val, @l, 1)) < 48
				AND ASCII(SUBSTRING(@Ret_Val, @l, 1)) <> 45
				)
			OR ASCII(SUBSTRING(@Ret_Val, @l, 1)) BETWEEN 58
				AND 64
			OR ASCII(SUBSTRING(@Ret_Val, @l, 1)) BETWEEN 91
				AND 96
			OR ASCII(SUBSTRING(@Ret_Val, @l, 1)) > 122
			SET @Ret_Val = REPLACE(@Ret_Val, SUBSTRING(@Ret_Val, @l, 1), '-')
		SET @Ret_Val = REPLACE(@Ret_Val, '--', '-')
		SET @Ret_Val = REPLACE(@Ret_Val, '--', '-')

		IF RIGHT(@Ret_Val, 1) = '-'
			SET @Ret_Val = Substring(@Ret_Val, 0, LEN(@Ret_Val) - 1)
		SET @l = @l - 1
	END

	RETURN @Ret_Val
END
GO

GRANT EXEC
	ON [dbo].fn_RemoveInvalidChars
	TO [crm]