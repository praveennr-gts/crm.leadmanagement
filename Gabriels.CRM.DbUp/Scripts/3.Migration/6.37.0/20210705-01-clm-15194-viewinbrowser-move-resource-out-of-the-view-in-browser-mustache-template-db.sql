UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'hasViewInBrowserResourceOverride', 'false')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'hasViewInBrowserResourceOverride', 'true')
FROM Configuration_Feature A
WHERE IdAccountgroup = 170 AND IdAccount = 0
GO

IF EXISTS (
		SELECT *
		FROM sysobjects
		WHERE type = 'P'
			AND name = 'usp_Utility_GetPreviewCampaignTemplates'
		)
BEGIN
	EXEC sp_rename 'usp_Utility_GetPreviewCampaignTemplates'
		,'usp_Utility_GetViewInBrowserTemplates'
END
GO

UPDATE Configuration_PreviewCampaignTemplate SET Template =
'<!DOCTYPE html>  
<html>
	<head>
		<meta charset="utf-8">
		<title>{{subject}}</title>
		<meta name="description" content="{{{subject}}}">
		<script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
		<script src="{{domain}}/includes/js/mailer/social-share.js"></script>
        <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Open+Sans:400,600,800"> 
		<link rel="stylesheet" href="{{domain}}/includes/css/themes/{{theme}}/social-share.css" media="screen" type="text/css">
       
        <!-- Open Graph data -->    
		<meta property="og:title" content="{{{subject}}}">
		<meta property="og:type" content="article">
		<meta property="og:url" content="{{{shareurl}}}">
		<meta property="og:image" content="{{{shareimage}}}">
		<meta property="og:description" content="{{{description}}}">
		<meta property="og:image:height" content="{{imageheight}}">
		<meta property="og:image:width" content="{{imagewidth}}">
		<!-- Twitter Card data -->    
		<meta name="twitter:card" content="summary">
		<!-- LinkedIn-->    
		<meta property="og:submitted-image-url" content="{{{shareimage}}}">
	</head>
	<body>
		<nav>
			<ul class="buttons">
				<li class="twitter icon">
					<a id="js-twitter"></a>
				</li>
				<li class="facebook icon">
					<a id="js-facebook"></a>
				</li>
				<li class="linkedin icon">
					<a id="js-linkedin"></a>
				</li>
				<li class="bar"></li>
				<li class="print icon">
					<a id="js-print"></a>
				</li>
				<li class="bar"></li>
				<li class="zoom-in icon">
					<a id="js-zoom-in"></a>
				</li>
				<li class="zoom-out icon">
					<a id="js-zoom-out"></a>
				</li>
			</ul>
		</nav>
		<div class="zoomcontent">
			<section>
				<div class="wrapper">
					<h1>{{subject}}</h1>
					<div class="content">
						<iframe class="js-iframe" srcdoc="{{body}}" scrolling="no" height="800"></iframe>
					</div>
				</div>
			</section>
			<footer>
				<div class="footer-text">{{{disclaimer}}}</div>
			</footer>
		</div>

		<script type="text/javascript">
			var subject = "{{subject}}",
				accesstoken = "{{accesstoken}}";
		</script> 
	</body>
</html>'