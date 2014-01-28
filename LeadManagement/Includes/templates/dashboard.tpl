<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-dashboard"></i>Dashboard</h3>
                <h5><span>Welcome <b>{{LoginUser}}</b><br/></span></h5>
            </div>
        </div>
    </div>
</div>

<div class="container padded">
    <div class="row">

        <!-- Breadcrumb line -->
        <div id="breadcrumbs">
            <div class="breadcrumb-button blue">
                <span class="breadcrumb-label"><i class="icon-inbox"></i> Home</span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>      

            <div class="breadcrumb-button">
                <span class="breadcrumb-label">
                <i class="icon-dashboard"></i> Dashboard
                </span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>
        </div>
    </div>
</div>

<div class="container">
    <div class="row">
        <div class="col-md-6">
            <div class="box">
                <div class="box-header">
                <div class="title">Calendar</div>
                </div>

                <div class="box-content">
                <div id="myCalendar"></div>
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="box">
                <div class="box-header">
                    <span class="title">Recent Messages</span>
                    <ul class="box-toolbar">
                        <li><span class="label label-green" id="mesNum"></span></li>
                    </ul>
                </div>
                <div id="latestMessages" class="box-content scrollable" style="height: 400px; overflow-y: auto"></div>
            </div>
        </div>
    </div>

</div>

<!--<script id="latest-messages-template" type="text/template">
    {{#message}}
    <div class="box-section news with-icons">
      <div class="avatar blue"><i class="icon-user"></i></div>
      <div class="news-time">{{Date}}</div>
      <div class="news-content">
        <div class="news-title"><a href="/LeadDetail.aspx?id={{IdLead}}">{{Name}}</a></div>
        <div class="news-text">
          {{{Message}}}
        </div>
      </div>
    </div>
    {{/message}}
</script>-->