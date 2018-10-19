SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_GetExtraInfoKeyValue_Price') IS NOT NULL
	DROP FUNCTION udf_CRM_GetExtraInfoKeyValue_Price
GO

-- =============================================
CREATE FUNCTION [dbo].[udf_CRM_GetExtraInfoKeyValue_Price] (
	@ExtraInfo VARCHAR(MAX)
	,@Key VARCHAR(MAX)
	)
RETURNS VARCHAR(MAX)
AS
BEGIN
	--Purpose: Parse JSON string (Contact's ExtraInfo field) to get the value in a key-value pair, where the key is the name
	--		   of an "othervalue" field
	-----------------------------------------------------
	-- Temp Variables
	-----------------------------------------------------
	DECLARE @Value VARCHAR(MAX)

	-----------------------------------------------------
	-- Clean ExtraInfo
	-----------------------------------------------------
	--Trim starting & ending white spaces
	SET @ExtraInfo = LTRIM(RTRIM(@ExtraInfo))

	--Remove starting brackets
	IF LEFT(@ExtraInfo, 2) = '[{'
		AND RIGHT(@ExtraInfo, 2) = '}]'
	BEGIN
		SET @ExtraInfo = STUFF(LEFT(@ExtraInfo, LEN(@ExtraInfo) - 2), 1, 2, '')
	END

	--Remove starting curly brackets
	IF LEFT(@ExtraInfo, 1) = '{'
		AND RIGHT(@ExtraInfo, 1) = '}'
	BEGIN
		SET @ExtraInfo = STUFF(LEFT(@ExtraInfo, LEN(@ExtraInfo) - 1), 1, 1, '')
	END

	--Replace characters between each ExtraInfo token with better delimiters
	SET @ExtraInfo = REPLACE(@ExtraInfo, '},{', '|XOX|')
	--Replace characters between each token property with better delimiters
	SET @ExtraInfo = REPLACE(@ExtraInfo, '":"', '"~XOX~"')
	--Replace Double Quote with blank
	SET @ExtraInfo = REPLACE(@ExtraInfo, '"', '')

	-----------------------------------------------------
	-- Parse ExtraInfo
	-----------------------------------------------------
	SELECT @Value = --STUFF(LEFT(c.Value,LEN(c.Value)-1),1,1,''),
		CASE 
			WHEN c.value = ''
				THEN 0
			ELSE c.value
			END
	FROM dbo.Split(@ExtraInfo, '|XOX|') a
	CROSS APPLY dbo.Split(a.Value, ',') b
	CROSS APPLY dbo.Split(b.Value, '~XOX~') c
	WHERE a.Value LIKE '%price~XOX~%'
		AND b.Value LIKE '%price~XOX~%'
		AND c.Value <> 'price'

	-----------------------------------------------------
	-- Return Value
	-----------------------------------------------------
	RETURN @Value
END
GO

GRANT EXEC
	ON [dbo].udf_CRM_GetExtraInfoKeyValue_Price
	TO [crm]