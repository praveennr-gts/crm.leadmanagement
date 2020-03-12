IF OBJECT_ID('Configuration_LeadRouting_Template') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_LeadRouting_Template] (
		[IdWebsite] INT NOT NULL
		,[Template] NVARCHAR(MAX) NULL CONSTRAINT [PK_Configuration_LeadRouting_Template] PRIMARY KEY CLUSTERED ([IdWebsite] ASC)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Configuration_LeadRouting_Template]
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO dbo.[Configuration_LeadRouting_Template] (
		[IdWebsite]
		,[Template]
		)
	SELECT 0
		,
		'<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8">
  <title>Velocity - Lead Routing Confirmation</title>
  <meta name="viewport" content="width=520; initial-scale = 1.0; maximum-scale=1.0;">
  <link rel="stylesheet" type="text/css" href="http://fonts.googleapis.com/css?family=Open+Sans">
    <style>
     @import url(''http://fonts.googleapis.com/css?family=Open+Sans'');
  
  /*resets*/
    html, body, div, span{
        margin: 0;
        padding: 0;
        border: 0;
        font-size: 100%;
        font: inherit;
        vertical-align: baseline;
    }
    html { height:100%; }
    body {
        line-height: 1;
        height:100%;
        background:rgba(239, 240, 240, 1);
        text-align:center;
        color:#999;
        font-family:Open Sans,HelveticaNeue,Helvetica,Arial;
        position:relative;
    }   
    .wrapper { display:inline-block; width:500px; height:340px; background-color:#FFF; position:absolute; top:50%; left:50%; margin-left: -250px; margin-top:-170px; -webkit-border-radius: 10px; -moz-border-radius: 10px; border-radius: 10px; -webkit-box-shadow: 0 2px 4px #ccc; -moz-box-shadow: 0 2px 4px #ccc; box-shadow: 0 2px 4px #ccc; }
        .hole { background-color: rgba(239, 240, 240, 1); -webkit-border-radius: 10px; -moz-border-radius: 10px; border-radius: 10px; box-shadow: 1px 2px 3px #bbb inset; -webkit-box-shadow: 1px 2px 3px #bbb inset; -moz-box-shadow: 1px 2px 3px #bbb inset; display: inline-block;  height: 12px;  position: absolute; top: 10px; width: 12px; }
        .left { left: 10px; } 
        .right { right: 10px; }   
        .content-1 { font-size: 60px; padding: 25px 0; } 
        .content-2 { font-size: 21px; padding: 15px 25px; line-height: 1.4em; color: #202020;}
        .content-2 p { font-size: 14px; line-height: 1.2em; color: #666;}
        .content-3 { bottom: 0; position: absolute; font-size: 12px; padding: 15px;  width: 470px; } 
        .content-3 a { color:#999; text-decoration: none;} 
    </style>
</head>

<body>

    <div class="wrapper">
        <span class="left hole"></span>
        <span class="right hole"></span>

        {{#IdContact}}
        <script type="text/javascript">
          (function (){
            window.setTimeout(function(){
                window.location = "http://{{Host}}/ContactDetail/{{IdContact}}";
            }, 5000);
          })();
        </script>
          <div class="content-1" style="color:#8fae53;" >Woo-hoo</div>
          <div class="content-2">
            Congratulations!
            <p>Your acceptance of this lead has been acknowledged.
            <br/> Let''s keep the ball rolling.</p>
            <p>You will be automatically redirected in 5 seconds.</p>
          </div>
        {{/IdContact}}
        {{^IdContact}}
            <div class="content-1" style="color:#aa433a;" >Oops</div>
            <div class="content-2">
              Sorry.
              <p>This lead is no longer available.</p>
              <p>New leads are being routed throughout the
              <br/>day so your next potential customer could be 
              <br/>just around the corner.</p>             
            </div>          
        {{/IdContact}} 
        
        <div class="content-3">Powered by <a href = "http://{{Host}}/Home">Velocity CRM</a></div>        
    </div>
</body>
</html>'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Configuration_LeadRouting_Template]
		WHERE IdWebsite = 616
		)
BEGIN
	INSERT INTO dbo.[Configuration_LeadRouting_Template] (
		[IdWebsite]
		,[Template]
		)
	SELECT 616
		,
		'<!DOCTYPE html>
<html>
<head>
  <meta charset="utf-8">
  <title>Velocity - Lead Routing Confirmation</title>
  <meta name="viewport" content="width=520; initial-scale = 1.0; maximum-scale=1.0;">
  <link rel="stylesheet" type="text/css" href="http://fonts.googleapis.com/css?family=Open+Sans">
    <style>
     @import url(''http://fonts.googleapis.com/css?family=Open+Sans'');
  
  /*resets*/
    html, body, div, span{
        margin: 0;
        padding: 0;
        border: 0;
        font-size: 100%;
        font: inherit;
        vertical-align: baseline;
    }
    html { height:100%; }
    body {
        line-height: 1;
        height:100%;
        background:rgba(239, 240, 240, 1);
        text-align:center;
        color:#999;
        font-family:Open Sans,HelveticaNeue,Helvetica,Arial;
        position:relative;
    }   
    .wrapper { display:inline-block; width:500px; height:340px; background-color:#FFF; position:absolute; top:50%; left:50%; margin-left: -250px; margin-top:-170px; -webkit-border-radius: 10px; -moz-border-radius: 10px; border-radius: 10px; -webkit-box-shadow: 0 2px 4px #ccc; -moz-box-shadow: 0 2px 4px #ccc; box-shadow: 0 2px 4px #ccc; }
        .hole { background-color: rgba(239, 240, 240, 1); -webkit-border-radius: 10px; -moz-border-radius: 10px; border-radius: 10px; box-shadow: 1px 2px 3px #bbb inset; -webkit-box-shadow: 1px 2px 3px #bbb inset; -moz-box-shadow: 1px 2px 3px #bbb inset; display: inline-block;  height: 12px;  position: absolute; top: 10px; width: 12px; }
        .left { left: 10px; } 
        .right { right: 10px; }   
        .content-1 { font-size: 60px; padding: 25px 0; } 
        .content-2 { font-size: 21px; padding: 15px 25px; line-height: 1.4em; color: #202020;}
        .content-2 p { font-size: 14px; line-height: 1.2em; color: #666;}
        .content-3 { bottom: 0; position: absolute; font-size: 12px; padding: 15px;  width: 470px; } 
        .content-3 a { color:#999; text-decoration: none;} 
    </style>
</head>

<body>

    <div class="wrapper">
        <span class="left hole"></span>
        <span class="right hole"></span>

        {{#IdContact}}
        <script type="text/javascript">
          (function (){
            window.setTimeout(function(){
                window.location = "http://{{Host}}/ContactDetail/{{IdContact}}";
            }, 5000);
          })();
        </script>
          <div class="content-1" style="color:#8fae53;" >Woo-hoo</div>
          <div class="content-2">
            Congratulations!
            <p>Your acceptance of this lead has been acknowledged.
            <br/> Let''s keep the ball rolling.</p>
            <p>You will be automatically redirected in 5 seconds.</p>
          </div>
        {{/IdContact}}
        {{^IdContact}}
            <div class="content-2">
              <p>Unfortunately it’s possible that you did not click 
              <br/>“Confirm Lead” in the allotted time.</p>
              <p>Remember that your listing leads need to be “Confirmed”
              <br/>within 60 mins and Floor-Time leads need to be confirmed within 15 mins.</p>
              <p>Worry not as your office admin will be able to assist you.</p>
              <p>Thank you for your understanding as we will look to provide the best service possible for our customers.</p>
            </div>          
        {{/IdContact}} 
        
        <div class="content-3">Powered by <a href = "http://{{Host}}/Home">Velocity CRM</a></div>        
    </div>
</body>
</html>'
END
GO
