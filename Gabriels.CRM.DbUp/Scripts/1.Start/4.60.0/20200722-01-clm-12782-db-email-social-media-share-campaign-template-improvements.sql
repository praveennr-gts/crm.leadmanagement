IF OBJECT_ID('Configuration_Website_EmailSocialMediaShare') IS NULL
BEGIN

CREATE TABLE Configuration_Website_EmailSocialMediaShare (
	IdWebsite INT PRIMARY KEY
	,ImageHeight INT
	,ImageWidth INT
	,AccessToken NVARCHAR(500)
	)
	
END