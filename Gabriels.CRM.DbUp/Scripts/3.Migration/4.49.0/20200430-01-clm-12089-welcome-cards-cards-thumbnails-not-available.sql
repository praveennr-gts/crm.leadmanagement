UPDATE Templates
SET ShouldGeneratePreviewImage = 1
WHERE ISNULL(ShouldGeneratePreviewImage, '') = ''
GO
