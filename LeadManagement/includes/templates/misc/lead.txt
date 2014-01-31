<!--User Info -->
        <div class="box">
            <div class="box-header">
            <span class="title">User Details</span>
            </div>
            <div class="box-content">
                <div id="detailLead">
                <table cellpadding="0" cellspacing="0" border="0" class="dataTable">
                    <tbody>
                        <tr>
                            <td><div>Name</div></td>
                            <td><div>{{Name}}</div></td>
                        </tr>
                        <tr>
                            <td><div>Email</div></td>
                            <td><div>{{Email}}</div></td>
                        </tr>
                        <tr>
                            <td><div>Phone</div></td>
                            <td><div>{{Phone}}</div></td>
                        </tr>
                        <tr>
                            <td><div>Last Active</div></td>
                            <td><div>{{LastActive}}</div></td>
                        </tr>
                        <tr>
                            <td><div>Status</div></td>
                            <td><div>{{LeadStatus}}</div></td>
                        </tr>
                        <tr>
                            <td><div>Lead Type</div></td>
                            <td><div>{{LeadType}}</div></td>
                        </tr>
                    </tbody>
                </table>
            </div>
            </div>
    </div>
  
        <!--Activity History -->
        <div class="box">
            <div class="box-header">
            <span class="title">Activity History</span>
            </div>
            <div class="box-content">
                <div id="activityHistory">
                    <table class="dataTable table-normal">
                        <thead>
                            <tr>
                                <th><div>Activity Type</div></th>                                           
                                <th><div>Id Record</div></th>
                                <th><div>Date Created</div></th>
                                <th><div>Comments</div></th>
                            </tr>
                            </thead>
                            <tbody>
                            {{#Activities}}
                                <tr>
                                    <td><div>{{DisplayType}}</div></td>                                           
                                    <td><div>{{IdRecord}}</div></td>
                                    <td><div>{{DateCreated}}</div></td>
                                    <td><div>{{Comments}}</div></td>
                                </tr>
                              {{/Activities}}
                            </tbody>
                    </table>    
                    </div>
            </div>  
        </div>

        <!--Contacted listings -->
        <div class="box">
            <div class="box-header">
            <span class="title">User Contacted Listings</span>
            <ul class="box-toolbar">
                <li><span class="label label-green">{{ContactListingsCount}}</span></li>
            </ul>
            </div>
            <div class="box-content">
                <div id="contactListings">
                    <table class="dataTable table-normal">
                        <thead>
                            <tr>
                                <th style="width:84px;"><div></div></th>
                                <th><div>Address</div></th>
                                <th><div>Message</div></th>
                            </tr>
                            </thead>
                            <tbody>
                                {{#ContactListings}}
                                    <tr>
                                        <td style="width:84px; text-align:center;">
                                            {{#PropertyThumbnail}}
                                            <img src="{{PropertyThumbnail}}" class="thumb" />
                                          {{/PropertyThumbnail}}
                                          {{^PropertyThumbnail}}
                                          <div class="no-image"><i class="icon-picture icon-4x"></i></div>
                                          {{/PropertyThumbnail}}
                                        </td>
                                        <td><div><a href="{{SEOUrl}}" target="_blank" style="color:#1c66c7; text-decoration:underline;">{{Title}}</a></div></td>
                                        <td><div>{{Message}}</div></td>
                                    </tr>
                              {{/ContactListings}}
                            </tbody>
                    </table>    
                    </div>
            </div>  
        </div>
      
        <!--Saved listings -->
        <div class="box">
        <div class="box-header">
        <span class="title">User Saved Listings</span>
        <ul class="box-toolbar">
            <li><span class="label label-green">{{SavedListingsCount}}</span></li>
        </ul>
        </div>
        <div class="box-content">
            <div id="savedListings">
                <table class="dataTable table-normal">
                    <thead>
                        <tr>
                            <th><div>Section</div></th>
                            <th><div>Listing Info</div></th>
                            <th><div>Listing URL</div></th>
                            <th><div>Searched Location</div></th>
                            <th><div>Date Saved</div></th>
                            <th><div>Alert</div></th>
                        </tr>
                        </thead>
                        <tbody>
                        {{#SavedListings}}
                            <tr>
                                <td><div>{{Channel}}</div></td>
                                <td><div>{{Title}}</div></td>
                                <td><div>{{SeoURL}}</div></td>
                                <td><div>{{SearchLocation}}</div></td>
                                <td><div>{{DateCreated}}</div></td>
                                <td><div>{{IsAlert}}</div></td>
                            </tr>
                          {{/SavedListings}}
                        </tbody>
                </table>    
                </div>
        </div>
    </div>

        <!--Saved Searches -->
        <div class="box">
        <div class="box-header">
        <span class="title">User Saved Searches</span>
        <ul class="box-toolbar">
            <li><span class="label label-green">{{SavedSearchesCount}}</span></li>
        </ul>
        </div>
        <div class="box-content">
            <div id="savedSearches">
                <table class="dataTable table-normal">
                    <thead>
                        <tr>
                            <th><div>Section</div></th>
                            <th><div>Search Title</div></th>
                            <th><div>Search URL</div></th>
                            <th><div>Search Location</div></th>
                            <th><div>Date Saved</div></th>
                            <th><div>Alert</div></th>
                        </tr>
                        </thead>
                        <tbody>
                        {{#SavedSearches}}
                            <tr>
                                <th><div>{{Channel}}</div></th>
                                <th><div>{{Title}}</div></th>
                                <th><div>{{SeoURL}}</div></th>
                                <th><div>{{DateCreated}}</div></th>
                                <th><div>{{IsAlert}}</div></th>
                            </tr>
                          {{/SavedSearches}}
                        </tbody>
                </table>    
                </div>
        </div>
    </div>