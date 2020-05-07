UPDATE Templates
SET ShouldGeneratePreviewImage = 1
WHERE ISNULL(ShouldGeneratePreviewImage, '') = '' AND ISNULL(Content, '') <> ''
GO
