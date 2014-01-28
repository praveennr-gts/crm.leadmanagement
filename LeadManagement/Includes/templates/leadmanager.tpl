<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-user"></i>Leads</h3>
                <h5><span>Welcome <b>{{LoginUser}}</b><br/></span></h5>
            </div>

            <ul class="list-inline pull-right sparkline-box">
                <li class="sparkline-row">
                    <h4 class="blue"><span>Total Leads</span>&nbsp;</h4>
                    <div class="sparkline"></div>
                </li>
            </ul>
        </div>
    </div>
</div>

<div class="container">
    <div class="row">
        <div id="toolBar" class="col-md-6 action-nav-normal action-nav-line">
            <div class="row action-nav-row">
                <div class="col-sm-3 action-nav-button">
                    <a href="javascript:void(0);" id="btnAdd">                      
                        <span>Add Lead</span>
                    </a>
                    <span class="triangle-button red"><i class="icon-pencil"></i></span>
                </div>
            </div>
        </div>
    </div>
</div>

<div class="container padded">
    <div class="row">

        <!-- Breadcrumb line -->
        <div id="breadcrumbs">
            <div class="breadcrumb-button blue">
                <span class="breadcrumb-label">
                    <i class="icon-inbox"></i> Home
                </span>
                <span class="breadcrumb-arrow">
                    <span></span>
                </span>
            </div>

            <div class="breadcrumb-button">
                <span class="breadcrumb-label">
                    <i class="icon-user"></i> Leads
                </span>
                <span class="breadcrumb-arrow">
                    <span></span>
                </span>
            </div>
        </div>
    </div>
</div>

<div class="container">
    <div class="box">
        <div class="box-header">
            <span class="title">Web Leads</span>
        </div>

        <div class="box-content">
            <div id="myLeads">
                <table cellpadding="0" cellspacing="0" border="0">
                    <thead>
                        <tr>
                            <th>
                                <div>Name</div>
                            </th>
                            <th>
                                <div>Phone</div>
                            </th>
                            <th>
                                <div>Status</div>
                            </th>
                            <th>
                                <div>Last Active</div>
                            </th>
                            <th>
                                <div>Agent Name</div>
                            </th>
                            <th>
                                <div>My Portfolio</div>
                            </th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>
    </div>
</div>




