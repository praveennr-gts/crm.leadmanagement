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

<body>
<nav class="navbar navbar-default navbar-inverse navbar-static-top" role="navigation">
    <!-- Brand and toggle get grouped for better mobile display -->
    <div class="navbar-header">
        <a class="navbar-brand" href="#">Lead Management</a> 
    
        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse-primary">
          <span class="sr-only">Toggle Side Navigation</span>
          <i class="icon-th-list"></i>
        </button>

        <button type="button" class="navbar-toggle" data-toggle="collapse" data-target=".navbar-collapse-top">
            <span class="sr-only">Toggle Top Navigation</span>
            <i class="icon-align-justify"></i>
        </button>   
    </div>

    <!-- Collect the nav links, forms, and other content for toggling -->
    <div class="collapse navbar-collapse navbar-collapse-top">
        <div class="navbar-right">
            <ul class="nav navbar-nav navbar-left">
                <li class="dropdown">
                    <a href="javascript:void(0);" id="Logout"><i class="icon-off"></i> <span>Logout</span></a>
                </li>
            </ul>
        </div>
    </div><!-- /.navbar-collapse -->
</nav>

{{#LoginUser}}
<div class="sidebar-background">
  <div class="primary-sidebar-background"></div>
</div>

<div class="primary-sidebar">

    <!-- Main nav -->
    <ul class="nav navbar-collapse collapse navbar-collapse-primary">
        <li>
            <span class="glow"></span>
            <a data-ref="Dashboard">
                <i class="icon-dashboard icon-2x"></i>
                <span>Dashboard</span>
            </a>
        </li>
        <li>
            <span class="glow"></span>
            <a data-ref="LeadManager">
                <i class="icon-user icon-2x"></i>
                <span>Leads</span>
            </a>
        </li>
        <li>
            <span class="glow"></span>
            <a data-ref="ListingManager">
                <i class="icon-home icon-2x"></i>
                <span>Listings</span>
            </a>
        </li>
    </ul>
</div>

<div class="main-content" id="mainContentView">
    
</div>
{{/LoginUser}}

{{^LoginUser}}
<div class="container" id="mainContentView">
    
</div>
{{/LoginUser}}

<script>
  var require = {
    baseUrl: "/Includes/js",

    paths: {
      'backbone' : 'libs/backbone',
      'mustache' : 'libs/mustache',
      'uimanager' : 'custom/uimanager',
      'api' : 'remote/api'
    },

    shim: {
      'backbone' : {
        exports: 'Backbone'
      }
    },

    callback: function()
    {
      $(document).ready(function () {
        require(["views/{{view}}", "uimanager"], function(View, UIManager)
        {
            var view = new View({{{options}}});
            UIManager.setupNavbar();
        });
      });
    }
  };
</script>
<script src="/includes/js/libs/require.js"></script>
</body>
</html>