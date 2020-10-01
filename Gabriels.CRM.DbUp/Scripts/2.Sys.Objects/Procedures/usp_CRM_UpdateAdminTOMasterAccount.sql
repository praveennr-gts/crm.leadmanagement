SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateAdminTOMasterAccount') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateAdminTOMasterAccount
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateAdminTOMasterAccount]
AS
BEGIN
	--Master Admin account
	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3362

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3365

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 6069

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 205

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 6051

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 201

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 202

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3361

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3364

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3394

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 6696

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 7391

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 6052

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 3360

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 4765

	UPDATE AppUser
	SET RecordType = 4
	WHERE IdAppUser = 4853

	---Update Appuser Context
	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3362

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3365

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 6069

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 205

	--UPDATE AppUser_Contexts SET IdAccount = 0, Idagent = NULL, Name = 'Master Admin' WHERE IdAppUser = 6051
	--UPDATE AppUser_Contexts SET IdAccount = 0, Idagent = NULL, Name = 'Master Admin' WHERE IdAppUser = 201
	--UPDATE AppUser_Contexts SET IdAccount = 0, Idagent = NULL, Name = 'Master Admin' WHERE IdAppUser = 202
	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3361

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3364

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3394

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 6696

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 7391

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 6052

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 3360

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 4765

	UPDATE AppUser_Contexts
	SET IdAccount = 0
		,Idagent = NULL
		,Name = 'Master Admin'
	WHERE IdAppUser = 4853

	--Office Admin Account
	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 3449

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6062

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6018

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6254

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 203

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 3774

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6136

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 3395

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 3396

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6054

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 3853

	UPDATE AppUser
	SET RecordType = 3
	WHERE IdAppUser = 6708

	-- Remove User's from the System:
	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 226

	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 4757

	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 207

	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 3783

	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 3775

	UPDATE AppUser
	SET Active = 'N'
	WHERE IdAppUser = 209
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_UpdateAdminTOMasterAccount]
	TO [crm]