IF NOT EXISTS (
		SELECT 1
		FROM Configuration_PreviewCampaignTemplate
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_PreviewCampaignTemplate (
		IdWebsite
		,Template
		)
	VALUES (
		0
		,'<!DOCTYPE html>
<html>
	<head>
		<meta charset="utf-8">
		<!-- Place this data between the <head> tags of your website -->
		<title>{{subject}}</title>
		<meta name="description" content="{{{subject}}}" />
		<!-- Open Graph data -->
		<meta property="og:title" content="{{{subject}}}" />
		<meta property="og:type" content="article" />
		<meta property="og:url" content="{{{shareurl}}}" />
		<meta property="og:image" content="{{{shareimage}}}" />
		<meta property="og:description" content="{{{description}}}" />
		<meta property="og:image:height" content="{{imageheight}}" />
		<meta property="og:image:width" content="{{imagewidth}}" />
		<!-- Twitter Card data -->
		<meta name="twitter:card" content="summary" />
		<!-- LinkedIn-->
		<meta property="og:submitted-image-url" content="{{{shareimage}}}" />

		<script src="https://ajax.googleapis.com/ajax/libs/jquery/1.12.4/jquery.min.js"></script>
		<style>
			@import url("http://fonts.googleapis.com/css?family=Open+Sans");
			/*resets*/
			html,
			body,
			div,
			span,
			h1,
			a,
			ul,
			li,
			footer,
			nav,
			section {
				margin: 0;
				padding: 0;
				border: 0;
				font-size: 100%;
				font: inherit;
				vertical-align: baseline;
			}
			footer,
			nav,
			section {
				display: block;
				font-size: 14px;
				text-align: center;
			}
			body {
				line-height: 1;
			}
			ul {
				list-style: none;
			}
			/*resets*/
			body {
				background-color: #FFF;
				min-height: 100%;
			}
			nav {
				background: -webkit-gradient(linear, 50% 0%, 50% 100%, color-stop(23%, #004587), color-stop(100%, #002c61));
				background: -moz-linear-gradient(#004587 23%, #002c61);
				background: -webkit-linear-gradient(#004587 23%, #002c61);
				background: linear-gradient(#004587 23%, #002c61);
				height: 53px;
				text-align: right;
			}
			.logo {
				display: inline-block;
			}
			.logo img {
				width: 196px;
				height: 35px;
				padding: 8px 15px;
			}
			.buttons {
				line-height: 53px;
				margin-right: 30px;
				width: 960px;
				margin: 0 auto;
			}
			.buttons li {
				display: inline-block;
				height: 23px;
				vertical-align: middle;
			}
			.buttons li a {
				float: left;
				height: 23px;
				width: 22px;
			}
			.buttons .icon {
				background-image: url(https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/smtpservice/icons.png);
				width: 22px;
				margin: 0 2px;
			}
			.buttons .bar {
				width: 1px;
				background-color: #FFF;
				margin: 0 4px;
			}
			.buttons .twitter {
				background-position: 0px 0px;
			}
			.buttons .facebook {
				background-position: -22px 0px;
			}
			.buttons .linkedin {
				background-position: -44px 0px;
			}
			.buttons .print {
				background-position: -66px 0px;
			}
			.buttons .zoom-in {
				background-position: -112px 0px;
			}
			.buttons .zoom-out {
				background-position: -88px 0px;
			}
			section {
				margin: 30px auto;
				text-align: center;
			}
			.zoomcontent {
				height: 50px;
			}
			.wrapper {
				display: inline-block;
				overflow-y: hidden;
				overflow-x: visible;
				width: 100%;
			}
			h1 {
				color: #004587;
				padding: 20px 0;
				font: bold 30px "Open Sans", HelveticaNeue, Helvetica, Arial;
				text-align: center;
			}
			.content {
				display: inline-block;
				background-color: #FFF;
			}
			footer {
				font: 12px "Open Sans", HelveticaNeue, Helvetica, Arial;
				margin: 10px auto;
				max-width: 940px;
				padding: 10px;
			}
			.copyright {
				text-align: center;
				margin: 5px 0 10px;
			}
		</style>
	</head>
	<body>
		<nav>
			<ul class="buttons">
				<li class="twitter icon"><a id="js-twitter"></a></li>
				<li class="facebook icon"><a id="js-facebook"></a></li>
				<li class="linkedin icon"><a id="js-linkedin"></a></li>
				<li class="bar"></li>
				<li class="print icon"><a href="javascript:void(0)" onClick="window.print()" ></a></li>
				<li class="bar"></li>
				<li class="zoom-in icon"><a href="javascript:void(0)" id="js-zoom-in" ></a></li>
				<li class="zoom-out icon"><a href="javascript:void(0)" id="js-zoom-out" ></a></li>
			</ul>
		</nav>

		<div class="zoomcontent">
			<section>
				<div class="wrapper">
					<h1>{{subject}}</h1>
					<div class="content">
						<iframe class="js-iframe" srcdoc="{{body}}" scrolling="no" height="800" style="border: none; min-width: 600px;"></iframe>
					</div>
				</div>
			</section>
			<footer>
				<div class="footer-text">
					{{{disclaimer}}}
				</div>
			</footer>
		</div>

		<script type="text/javascript">
			// calculate height and width of the iframe and reset style of the body
			const $iframe = $(".js-iframe");

			$iframe.on("load", () => {
				const $body = $iframe.contents().find("body"),
					$firstTable = $body.find("table")[0];

				$body.css({
					padding: 0,
					margin: 0
				});
				
				$iframe.attr({
					width: $firstTable.clientWidth,
					height: $firstTable.clientHeight
				});
			});

			//Facebook
			function facebookShare() {
				var FacebookCall = "https://www.facebook.com/sharer/sharer.php?u=" + encodeURIComponent(window.location.href) + "&p[title]=" + encodeURIComponent("{{subject}}"),
				facebook = document.getElementById("js-facebook");

				facebook.setAttribute("href", FacebookCall);
				facebook.onclick = function () {
					window.open(facebook.getAttribute("href"), "signin", "height=300,width=665");
					return false;
				};
			}

		    $.post("https://graph.facebook.com/?id="+window.location.href+"&scrape=true&access_token={{accesstoken}}", function(response){
				facebookShare();
			}).fail(function(){
				facebookShare();
			});

			// Twitter
			var TweetCall = "https://twitter.com/intent/tweet?text=" + encodeURIComponent("{{subject}}") + "&url=" + encodeURIComponent(" " + window.location.href),
				twitter =  document.getElementById("js-twitter");

			twitter.setAttribute("href", TweetCall);
			twitter.onclick = function () {
				window.open(twitter.getAttribute("href"), "signin", "height=410,width=665");
				return false;
			};
			
			// LinkedIn
			var LinkedinCall = "https://" + "www.linkedin.com/shareArticle?mini=true&title=" + encodeURIComponent("{{subject}}") + "&url=" + encodeURIComponent(window.location.href);
			var linkedin =  document.getElementById("js-linkedin");
			linkedin.setAttribute("href", LinkedinCall);
			linkedin.onclick = function () {
				window.open(linkedin.getAttribute("href"), "signin", "height=678,width=1008");
				return false;
			};			
			
			var zoomIn = document.getElementById("js-zoom-in");
			var zoomOut = document.getElementById("js-zoom-out");
			var screenwidth =  $(window).width() * 0.65;
			var defaultWidth = 650;
			var initialZoom = true;
			var content = document.getElementsByClassName("zoomcontent")[0];  
			var contentWidth = document.getElementsByClassName("content")[0].offsetWidth;  
			var contentHeight = content.offsetHeight;
			var scaleIntensity = 0.02;
			var scale = 1;
			var currentWidth = contentWidth*scale;
			
			zoomIn.onclick=function(e){
				ZoomInOut(true);
			};
			
			zoomOut.onclick=function(e){
				ZoomInOut(false);
			};
						
			function ZoomInOut (zoomIn){
			
				if(zoomIn){		 	
					if(currentWidth > screenwidth) {
						initialZoom = false;
						return;
					}
					scale += scaleIntensity;  		 
					currentWidth = contentWidth*scale;  
			
				}
				else{
					if((Math.round( scale * 100 ) / 100) <= 0.6) return;
					scale -= scaleIntensity;
					currentWidth = contentWidth*scale; 
				}
				
				var translateY =((contentHeight*(scale-1))/2) / scale + "px";   	
			
			  content.style.transform = "scale("+scale+") translateY("+translateY+")";
			  content.style.height = content.parentElement.style.maxHeight = contentHeight * scale + "px";
			}
			
			setTimeout(function() {
				if(contentHeight == 0)
					contentHeight = content.offsetHeight;
			}, 1500);
		</script>
	</body>
</html>'
		)
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_PreviewCampaignTemplate
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_PreviewCampaignTemplate (
		IdWebsite
		,Template
		)
	VALUES (
		170
		,'<!DOCTYPE html>
<html>
	<head>
		<meta charset="utf-8">
		<!-- Place this data between the <head> tags of your website -->
		<title>{{subject}}</title>
		<meta name="description" content="{{{subject}}}" />
		<!-- Open Graph data -->
		<meta property="og:title" content="{{{subject}}}" />
		<meta property="og:type" content="article" />
		<meta property="og:url" content="{{{shareurl}}}" />
		<meta property="og:image" content="{{{shareimage}}}" />
		<meta property="og:description" content="{{{description}}}" />
		<meta property="og:image:height" content="{{imageheight}}" />
		<meta property="og:image:width" content="{{imagewidth}}" />
		<!-- Twitter Card data -->
		<meta name="twitter:card" content="summary" />
		<!-- LinkedIn-->
		<meta property="og:submitted-image-url" content="{{{shareimage}}}" />

		<script src="https://ajax.googleapis.com/ajax/libs/jquery/1.12.4/jquery.min.js"></script>
		<style>
			@import url("http://fonts.googleapis.com/css?family=Open+Sans");
			/*resets*/
			html,
			body,
			div,
			span,
			h1,
			a,
			ul,
			li,
			footer,
			nav,
			section {
				margin: 0;
				padding: 0;
				border: 0;
				font-size: 100%;
				font: inherit;
				vertical-align: baseline;
			}
			footer,
			nav,
			section {
				display: block;
				font-size: 14px;
				text-align: center;
			}
			body {
				line-height: 1;
			}
			ul {
				list-style: none;
			}
			/*resets*/
			body {
				background-color: #FFF;
				min-height: 100%;
			}
			nav {
				background: -webkit-gradient(linear, 50% 0%, 50% 100%, color-stop(23%, #686868), color-stop(100%, #686868));
				background: -moz-linear-gradient(#686868 23%, #686868);
				background: -webkit-linear-gradient(#686868 23%, #686868);
				background: linear-gradient(#686868 23%, #686868);
				height: 53px;
				text-align: right;
			}
			.logo {
				display: inline-block;
			}
			.logo img {
				width: 196px;
				height: 35px;
				padding: 8px 15px;
			}
			.buttons {
				line-height: 53px;
				margin-right: 30px;
				width: 960px;
				margin: 0 auto;
			}
			.buttons li {
				display: inline-block;
				height: 23px;
				vertical-align: middle;
			}
			.buttons li a {
				float: left;
				height: 23px;
				width: 22px;
			}
			.buttons .icon {
				background-image: url(https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/smtpservice/icons.png);
				width: 22px;
				margin: 0 2px;
			}
			.buttons .bar {
				width: 1px;
				background-color: #FFF;
				margin: 0 4px;
			}
			.buttons .twitter {
				background-position: 0px 0px;
			}
			.buttons .facebook {
				background-position: -22px 0px;
			}
			.buttons .linkedin {
				background-position: -44px 0px;
			}
			.buttons .print {
				background-position: -66px 0px;
			}
			.buttons .zoom-in {
				background-position: -112px 0px;
			}
			.buttons .zoom-out {
				background-position: -88px 0px;
			}
			section {
				margin: 30px auto;
				text-align: center;
			}
			.zoomcontent {
				height: 50px;
			}
			.wrapper {
				display: inline-block;
				overflow-y: hidden;
				overflow-x: visible;
				width: 100%;
			}
			h1 {
				color: #686868;
				padding: 20px 0;
				font: bold 30px "Open Sans", HelveticaNeue, Helvetica, Arial;
				text-align: center;
			}
			.content {
				display: inline-block;
				background-color: #FFF;
			}
			footer {
				font: 12px "Open Sans", HelveticaNeue, Helvetica, Arial;
				margin: 10px auto;
				max-width: 940px;
				padding: 10px;
			}
			.copyright {
				text-align: center;
				margin: 5px 0 10px;
			}
		</style>
	</head>
	<body>
		<nav>
			<ul class="buttons">
				<li class="twitter icon"><a id="js-twitter"></a></li>
				<li class="facebook icon"><a id="js-facebook"></a></li>
				<li class="linkedin icon"><a id="js-linkedin"></a></li>
				<li class="bar"></li>
				<li class="print icon"><a href="javascript:void(0)" onClick="window.print()" ></a></li>
				<li class="bar"></li>
				<li class="zoom-in icon"><a href="javascript:void(0)" id="js-zoom-in" ></a></li>
				<li class="zoom-out icon"><a href="javascript:void(0)" id="js-zoom-out" ></a></li>
			</ul>
		</nav>

		<div class="zoomcontent">
			<section>
				<div class="wrapper">
					<h1>{{subject}}</h1>
					<div class="content">
						<iframe class="js-iframe" srcdoc="{{body}}" scrolling="no" height="800" style="border: none; min-width: 600px;"></iframe>
					</div>
				</div>
			</section>
			<footer>
				<div class="footer-text">
					{{{disclaimer}}}
				</div>
			</footer>
		</div>

		<script type="text/javascript">
			// calculate height and width of the iframe and reset style of the body
			const $iframe = $(".js-iframe");

			$iframe.on("load", () => {
				const $body = $iframe.contents().find("body"),
					$firstTable = $body.find("table")[0];

				$body.css({
					padding: 0,
					margin: 0
				});
				
				$iframe.attr({
					width: $firstTable.clientWidth,
					height: $firstTable.clientHeight
				});
			});

			//Facebook
			function facebookShare() {
				var FacebookCall = "https://www.facebook.com/sharer/sharer.php?u=" + encodeURIComponent(window.location.href) + "&p[title]=" + encodeURIComponent("{{subject}}"),
				facebook = document.getElementById("js-facebook");

				facebook.setAttribute("href", FacebookCall);
				facebook.onclick = function () {
					window.open(facebook.getAttribute("href"), "signin", "height=300,width=665");
					return false;
				};
			}

		    $.post("https://graph.facebook.com/?id="+window.location.href+"&scrape=true&access_token={{accesstoken}}", function(response){
				facebookShare();
			}).fail(function(){
				facebookShare();
			});

			// Twitter
			var TweetCall = "https://twitter.com/intent/tweet?text=" + encodeURIComponent("{{subject}}") + "&url=" + encodeURIComponent(" " + window.location.href),
				twitter =  document.getElementById("js-twitter");

			twitter.setAttribute("href", TweetCall);
			twitter.onclick = function () {
				window.open(twitter.getAttribute("href"), "signin", "height=410,width=665");
				return false;
			};
			
			// LinkedIn
			var LinkedinCall = "https://" + "www.linkedin.com/shareArticle?mini=true&title=" + encodeURIComponent("{{subject}}") + "&url=" + encodeURIComponent(window.location.href);
			var linkedin =  document.getElementById("js-linkedin");
			linkedin.setAttribute("href", LinkedinCall);
			linkedin.onclick = function () {
				window.open(linkedin.getAttribute("href"), "signin", "height=678,width=1008");
				return false;
			};			
			
			var zoomIn = document.getElementById("js-zoom-in");
			var zoomOut = document.getElementById("js-zoom-out");
			var screenwidth =  $(window).width() * 0.65;
			var defaultWidth = 650;
			var initialZoom = true;
			var content = document.getElementsByClassName("zoomcontent")[0];  
			var contentWidth = document.getElementsByClassName("content")[0].offsetWidth;  
			var contentHeight = content.offsetHeight;
			var scaleIntensity = 0.02;
			var scale = 1;
			var currentWidth = contentWidth*scale;
			
			zoomIn.onclick=function(e){
				ZoomInOut(true);
			};
			
			zoomOut.onclick=function(e){
				ZoomInOut(false);
			};
						
			function ZoomInOut (zoomIn){
			
				if(zoomIn){		 	
					if(currentWidth > screenwidth) {
						initialZoom = false;
						return;
					}
					scale += scaleIntensity;  		 
					currentWidth = contentWidth*scale;  
			
				}
				else{
					if((Math.round( scale * 100 ) / 100) <= 0.6) return;
					scale -= scaleIntensity;
					currentWidth = contentWidth*scale; 
				}
				
				var translateY =((contentHeight*(scale-1))/2) / scale + "px";   	
			
			  content.style.transform = "scale("+scale+") translateY("+translateY+")";
			  content.style.height = content.parentElement.style.maxHeight = contentHeight * scale + "px";
			}
			
			setTimeout(function() {
				if(contentHeight == 0)
					contentHeight = content.offsetHeight;
			}, 1500);
		</script>
	</body>
</html>')
END
GO