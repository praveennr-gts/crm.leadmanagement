<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-home"></i>Listings</h3>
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
                <i class="icon-home"></i> Listings
                </span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>
        </div>
    </div>
</div>

<div class="container">
    
    <div class="box">
        <div class="box-header">
            <span class="title">Active Listings</span>
        </div>

        <div class="box-content">
            <div id="myListings">
                <table cellpadding="0" cellspacing="0" border="0">
                    <thead>
                        <tr>
                            <th></th>
                            <th><div>Listing Id</div></th>
                            <th><div>Thumbnail</div></th>
                            <th><div>Address</div></th>
                            <th><div>Zip Code</div></th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>   
    </div>

</div>