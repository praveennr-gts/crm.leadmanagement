
IF OBJECT_ID('fn_UpdateConfiguration') IS NOT NULL
	DROP FUNCTION fn_UpdateConfiguration
GO


CREATE FUNCTION [dbo].[fn_UpdateConfiguration](@Configuration VARCHAR(Max), 
						@FeatureFlagName VARCHAR(500),@FeatureFlagValue VARCHAR(500))

RETURNS VARCHAR(MAX)
AS
BEGIN

-- normalize configuration
		SET @Configuration = REPLACE(@Configuration, ' :', ':')
		SET @Configuration = REPLACE(@Configuration, ': ', ':')
		SET @Configuration = REPLACE(@Configuration, ' : ', ':')
		SET @Configuration = REPLACE(@Configuration, ' ,', ',')
		SET @Configuration = REPLACE(@Configuration, ', ', ',')

-- remove existing settings for this feature flag
		SET @Configuration = REPLACE(@Configuration, '"' + @FeatureFlagName + '":false', '')
		SET @Configuration = REPLACE(@Configuration, '"' + @FeatureFlagName + '":true', '')

-- add the current setting at the end of the existing configuration
		SET @Configuration = REPLACE(@Configuration, '}', ',"' + @FeatureFlagName + '":' + @FeatureFlagValue + '}')

-- normalize
SET @Configuration =  REPLACE(@Configuration, ',,', ',')

RETURN @Configuration

END


GO

GRANT EXEC
	ON [dbo].fn_UpdateConfiguration
	TO [crm]

