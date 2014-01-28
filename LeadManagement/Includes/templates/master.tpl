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
  <link href="/Includes/stylesheets/application.css" media="screen" rel="stylesheet" type="text/css" />
  <link href="/Includes/stylesheets/crm.css" media="screen" rel="stylesheet" type="text/css" />
  <script src="/Includes/javascripts/application.js" type="text/javascript"></script> 
  <script src="/Includes/javascripts/mustache.js" type="text/javascript"></script> 
  <script src="/Includes/javascripts/crm.js" type="text/javascript"></script>
  <script src="/Includes/javascripts/backbone-min.js" type="text/javascript"></script>  
  <script src="/Includes/views/view.js" type="text/javascript"></script>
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

<script type="text/javascript">
    $(document).ready(function () {
        $("#Logout").on("click", function () {

            api.logoutUser(function (result) {
                if (result.success) {
                    window.location = "/home.aspx";
                } else {
                    Growl.error({
                        title: "Logot Error",
                        text: "User Logout failed. Please retry."
                    });
                }
            });
        });

        //highlight the current page on side navigation
        var activeOpt = $.trim($("#breadcrumbs > div:eq(1)").text());
        $(".primary-sidebar ul li").each(function () {
            var a = $.trim($(this).text());
            if (a == activeOpt) { $(this).addClass("active"); }
        });

        $(".primary-sidebar li a").click(function () {
            var view = $(this).data("ref");
            NavigationManager.navigateTo(view);
        });
    });
</script>
{{/LoginUser}}

{{^LoginUser}}
<div class="container" id="mainContentView">
    
</div>
{{/LoginUser}}

    <script type="text/javascript">
      var app = app || { };

      app.curUserDisplayName = "{{LoginUser}}";
      
      $(document).ready(function () {
      var view = new app["{{View}}"]({{{Option}}});
      view.render();
      });
    </script>

</body>
</html>