UPDATE File_Protected
SET FileName = REPLACE(FileName, SUBSTRING(FileName, CHARINDEX('[', FileName), CHARINDEX(']', FileName)), '')
WHERE FileName = StorageAccessKey
	AND CHARINDEX('[', FileName) = 1	
GO
