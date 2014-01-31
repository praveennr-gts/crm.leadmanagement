<!doctype html>
<html>
<head>
  <meta name="viewport" content="width=device-width, maximum-scale=1, initial-scale=1, user-scalable=0">
  <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Open+Sans:400,600,800">
  <meta charset="utf-8">
  <!-- Always force latest IE rendering engine or request Chrome Frame -->
  <meta content="IE=edge,chrome=1" http-equiv="X-UA-Compatible">
  <!-- Use title if it's in the page YAML frontmatter -->
  <title>Gabriels Lead Management System</title>
  <link href="/includes/css/application.css" media="screen" rel="stylesheet" type="text/css" />
  <link href="/includes/css/crm.css" media="screen" rel="stylesheet" type="text/css" />
  
  <script src="/includes/js/libs/application.js" type="text/javascript"></script>
  <script src="/includes/js/custom/extension.js" type="text/javascript"></script>
</head>

<body id="pageContent">
 
    <script type="text/javascript">
        //this code can be packed in some global MasterManager maybe? lets review

        var require = {
            baseUrl: "/Includes/js",

            paths: {
                'backbone': 'libs/backbone',
                'mustache': 'libs/mustache',
                'uimanager': 'custom/uimanager',
                'api': 'remote/api'
            },

            shim: {
                'backbone': {
                    exports: 'Backbone'
                }
            },            

            callback: function () {
                $(document).ready(function () {
                    require(["uimanager"], function (UIManager) {                        
                        UIManager.navigateTo('Home');
                    });
   
                });
            }
        };
    </script>

<script src="/includes/js/libs/require.js"></script>


</body>
</html>
