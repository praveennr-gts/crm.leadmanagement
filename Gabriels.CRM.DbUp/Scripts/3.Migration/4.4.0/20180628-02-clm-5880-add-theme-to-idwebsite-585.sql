
Declare
@IdWebsite INT=585,
@Title VARCHAR(256)=NULL,
@ThemeName VARCHAR(256)='bahamas',
@LogoUrl VARCHAR(256)=NULL,
@LoginBackgroundImageUrl VARCHAR(256)=NULL,
@LoginPageLayout VARCHAR(256)=NULL,
@FavIconURL VARCHAR(256)=NULL


IF NOT Exists(Select 1 From Configuration_Website_Settings Where IdWebsite=@IdWebsite)
Begin

Declare @WebsiteName Varchar(200),@IdAccountGroup INT,@IdAccount INT

select @WebsiteName=WebsiteName 
	From vw_Admin_Website
	Where IdWebsite=@IdWebsite


Select @IdAccountGroup=a.IdAccountGroup,@IdAccount=a.IdAccount
	From Configuration_Feature a
		Inner Join Cache_ParentAccounts b
			ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
	Where b.IdWebsite=@IdWebsite


Insert Into Configuration_Website_Settings(
IdWebsite,Name,IdAccountGroup,IdAccount,Title,ThemeName,LogoUrl,LoginBackgroundImageUrl,LoginPageLayout,FavIconURL)

Select @IdWebsite,@WebsiteName,@IdAccountGroup,@IdAccount,@Title,@ThemeName,@LogoUrl,@LoginBackgroundImageUrl,@LoginPageLayout,@FavIconURL


Insert Into Configuration_Website_Domains(IdWebsite,WebsiteUrl)
Select @IdWebsite,'mcrbahamas.crm.gabriels.net'

End


UPDATE Configuration_Feature
SET TemplateHeaderLogo = 'http://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/MCRBahamas.png'
where IdAccountGroup = 585 and IdAccount = 586
