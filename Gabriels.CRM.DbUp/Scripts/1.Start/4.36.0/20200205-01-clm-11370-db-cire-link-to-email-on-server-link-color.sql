IF OBJECT_ID('Configuration_LinkToViewMailInBrowser') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_LinkToViewMailInBrowser] (
		[AccountHierarchy] NVARCHAR(400) NOT NULL
		,[HTML] VARCHAR(MAX) NULL CONSTRAINT [PK_Configuration_LinkToViewMailInBrowser] PRIMARY KEY CLUSTERED ([AccountHierarchy] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			,FILLFACTOR = 100
			) ON [PRIMARY]
		)
END
GO

INSERT INTO Configuration_LinkToViewMailInBrowser (
	[AccountHierarchy]
	,[HTML]	)
SELECT A.[AccountHierarchy]
	,A.[HTML]
FROM (
	SELECT '0' [AccountHierarchy]
		,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666">Having difficulty reading this e-mail? <a href="@ServiceUrl/viewInBrowser?accesstoken=@PublicAccessToken">View it in your Web Browser</a></span></p></td></tr></tbody></table></div><br /><br />' [HTML]
	
	UNION ALL
	
	SELECT '170/165/2/169/170' [AccountHierarchy]
		,'<div style="margin:0;padding:0;width:100%!important;line-height:100%!important;font-family:''Helvetica Neue'',Helvetica,Arial,sans-serif;"><table border="0" cellspacing="0" cellpadding="0" align="center" width="453"><tbody><td style="padding:0;"><p align="center" style="text-align:center;width:391px;text-decoration:none;"><span style="font-size:7.5pt; font-family:&quot;Arial&quot;,&quot;sans-serif&quot;; color:#666666">Having difficulty reading this e-mail? <a href="@ServiceUrl/viewInBrowser?accesstoken=@PublicAccessToken" style="color: #AAAAAA;">View it in your Web Browser</a></span></p></td></tr></tbody></table></div><br /><br />' [HTML]	
	
	) A
LEFT JOIN Configuration_LinkToViewMailInBrowser B ON A.[AccountHierarchy] = B.[AccountHierarchy]
WHERE B.[AccountHierarchy] IS NULL
GO
