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

