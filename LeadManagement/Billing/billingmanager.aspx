<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="billingmanager.aspx.cs" Inherits="LeadManagement.Billing.BillingManager" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html class="no-js" lang="en">
  <head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>GTS REAL ESTATE PLATFORM & GTS CRM SERVICES PRICE STRUCTURE </title>
    <link rel="stylesheet" href="css/foundation.css" />
    <link rel="stylesheet" href="css/custom.css" />
    <script src="js/vendor/modernizr.js"></script>
  </head>
  <body>
   
    <div class="off-canvas-wrap global-wrapper" data-offcanvas>
      <div class="inner-wrap">   

        <nav class="top-bar hide-for-small global-header" data-topbar>
          <ul class="title-area">
            <li class="name"><h1><a href="#">GTS Service Price</a></h1></li>
          </ul>
          <section class="top-bar-section">
            <ul class="right">
              <li><a href="#">My Account</a></li>
              <li class="has-form"><a class="small radius button btn-save">SAVE</a></li>
            </ul>
          </section>
        </nav>

        <nav class="tab-bar show-for-small global-header">
          <a class="left-off-canvas-toggle menu-icon">
            <span>GTS Services Price</span>
          </a>
        </nav>
    
        <aside class="left-off-canvas-menu">
          <div class="order-block">
            <div class="order-num">$<span>0</span></div>
            <div class="order-label">Order Total</div>
          </div>
          <ul class="off-canvas-list size-nav">
            <li>Brokerage Website
              <ul>
                <li><a>Website Implementation</a></li>
                <li><a>Primary Modules</a></li>
                <li><a>Data Management</a></li>
                <li><a>Premium Modules & Services</a></li>
              </ul>
            </li>
            <li><a>Agent Websites</a></li>
            <li><a>CRM Services</a></li>
            <li class="divider"></li>
            <li><a href="#">My Account</a></li>
            <li><a href="#">Sign Out</a></li>
          </ul>
        </aside>

        <a class="exit-off-canvas" href="#"></a>

        <section role="main" class="scroll-container">
          <div class="row global-content">
       
            <!-- Side Bar Background -->
            <div id="sidebarBg" class="large-3 medium-4 columns">
              <div class="hide-for-small"></div>
            </div>
            <!-- End Side Bar Background -->

            <!-- Side Bar -->              
            <div id="sideBar" class="large-3 medium-4 columns">
              <div class="hide-for-small">
                <div class="order-block">
                  <div id="lbl_totalSetup" class="order-num-total">$<span>0</span></div>
                  <div class="order-label">Setup Total</div>
                  <br/>
                  <div id="lbl_totalMonthly" class="order-num-monthly">$<span>0</span></div>
                  <div class="order-label">Monthly Maintenance</div>
                </div>
                <nav>
                  <ul class="tabs vertical side-bar" data-tab>
                    <li class="dropdown">
                      <a href="">Brokerage Website</a>
                      <ul class="tabs vertical" data-tab>
                        <li class="tab-title active"><a href="#webImple" data-tab-order="1">Website Implementation</a></li>
                        <li class="tab-title"><a href="#primaryModules" data-tab-order="2">Primary Modules</a></li>
                        <li class="tab-title"><a href="#dataManage" data-tab-order="3">Data Management</a></li>
                        <li class="tab-title"><a href="#premiumModules" data-tab-order="4">Premium Modules & Services</a></li>
                      </ul>
                    </li>
                    <li class="tab-title"><a href="#agentWebsites" data-tab-order="5">Agent Websites</a></li>
                    <li class="dropdown">
                      <a href="">CRM Services</a>
                      <ul class="tabs vertical" data-tab>
                        <li class="tab-title"><a href="#crmPrimary" data-tab-order="6">Primary Modules</a></li>
                        <li class="tab-title"><a href="#crmPremium" data-tab-order="7">Premium Modules & Services</a></li>
                      </ul>
                    </li>
                  </ul>
                </nav>
              </div>
            </div>               
            <!-- End Side Bar -->         

            <!-- Main Content -->          
            <div class="large-9 medium-8 columns">
              <div class="main-content">
                  <div id="promptArea"></div>
               <%--   <div data-alert class="prompt" >
                      <div id="message"></div>
                      <a href="#" class="close">&times;</a>
                  </div>--%>
                <form autocomplete="off" id="myForm" method="POST">
                  <div class="tabs-content vertical">

                    <div class="content active" id="webImple">
                      <h2><%=CustomerName %> - Real Estate Brokerage Website</h2>
                      
                      <div class="inner-content">

                        <h3>Website Implementation</h3>

                        <div class="servie-package">
                          <h4><span>1</span>Home Page Implementation</h4>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>Home Page Template</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$4,500</strong></label>
                            </div>
                            <div class="small-3 columns">
                                <input type="radio" name="rdo_homeimple" value="hometemplate"  data-label="Home Page Implementation - Home Page Template" data-type="fixed" data-price-setup="4500"  data-price-monthly="0" />
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>Custom Design Using Existing Functionality</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$9,500</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_homeimple" value="customdesign"  data-label="Home Page Implementation - Custom Design Using Existing Functionality" data-type="fixed" data-price-setup="9500" data-price-monthly="0">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>New Functionality</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$150/Hour</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="text" name="txt_newfunction" data-label="Home Page Implementation - New Functionality" data-type="unit"  data-price-setup="0" data-price-monthly="0" data-unit-price="150" data-unit="" value="">
                            </div>
                          </div>
                        </div>

                        <div class="servie-package">
                          <h4><span>2</span>Content Migration of Static Web Pages</h4>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>No Content Migration</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>N/A</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_contentmigrate" value="nomigrate" data-label="Content Migration of Static Web Pages - No Content Migration" data-type="none" data-price-setup="0" data-price-monthly="0" data-unit-price="" data-unit="">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>Up to 10 Pages of Content Migration</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$1,500</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_contentmigrate" value="10migrate" data-label="Content Migration of Static Web Pages - Up to 10 Pages of Content Migration" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="1500" data-price-monthly="0">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>11 to 15 Pages of Content Migration</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$2,250</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_contentmigrate" value="15migrate" data-label="Content Migration of Static Web Pages - 11 to 15 Pages of Content Migration" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="2250" data-price-monthly="0">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>16 to 20 Pages of Content Migration</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$2,750</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_contentmigrate" value="20migrate" data-label="Content Migration of Static Web Pages - 16 to 20 Pages of Content Migration" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="2750" data-price-monthly="0">
                            </div>
                          </div>
                        </div>

                        <div class="servie-package">
                          <h4><span>3</span>Blog Implementation</h4>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>No Current Blog</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$250</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_blogimple" value="noblog" data-label="Blog Implementation - No Current Blog" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="250" data-price-monthly="0">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>Migrate Existing to GTS</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$1,000</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="rdo_blogimple" value="migrateexsit" data-type="fixed" data_label="Blog Implementation - Migrate Existing to GTS" data-unit-price="" data-unit=""data-price-setup="1000" data-price-monthly="0">
                            </div>
                          </div>

                          <!--<div class="row">
                            <div class="small-6 columns">
                              <label>Link to Existing Blog</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$750</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="radio" name="blogimple" value="linkexsit" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="750" data-price-monthly="0">
                            </div>
                          </div>-->
                        </div>

                        <div class="servie-package">
                          <h4><span>4</span>SEO Site Implementation Package</h4>

                          <div class="row">
                            <div class="small-6 columns">
                              <label>Kick Start</label>
                            </div>
                            <div class="small-3 columns">
                              <label><strong>$1,750</strong></label>
                            </div>
                            <div class="small-3 columns">
                              <input type="checkbox" name="chk_seostart" value="seostart" data-type="fixed" data-label="SEO Site Implementation Package - Kick Start" data-unit-price="" data-unit="" data-price-setup="1750" data-price-monthly="0">
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>

                    <div class="content" id="primaryModules">
                      <h2>Real Estate Brokerage Website</h2>

                      <div class="inner-content">

                        <h3>Primary Modules</h3>

                        <div class="servie-package">
                          <div class="row">
                            <div class="small-4 columns">
                              <label>Agents</label>
                            </div>
                            <div class="small-4 columns">
                              <label>1st or Largest Website</label>
                            </div>
                            <div class="small-4 columns">
                              <label>Additional Websites</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_agentnum"     data-type="fixed"   class="select-service">
                                <option value="0|0|0"       data-price-setup="0" data-price-monthly="0"  data-label="Primary Modules - N/A"     >N/A</option>
                                <option value="1|500|425"       data-price-setup="500" data-price-monthly="0"  data-label="Primary Modules - Up to 5"     >Up to 5</option>
                                <option value="2|750|650"       data-price-setup="750"     data-price-monthly="0" data-label="Primary Modules - 6 to 15"     >6 to 15</option>
                                <option value="3|1000|850"      data-price-setup="1000"   data-price-monthly="0" data-label="Primary Modules - 16 to 25"    >16 to 25</option>
                                <option value="4|1250|1050"     data-price-setup="1250"  data-price-monthly="0"  data-label="Primary Modules - 25 to 34"    >25 to 34</option>
                                <option value="5|1500|1275"     data-price-setup="1500"  data-price-monthly="0"  data-label="Primary Modules - 35 to 50"    >35 to 50</option>
                                <option value="6|2000|1700"     data-price-setup="2000"   data-price-monthly="0" data-label="Primary Modules - 51 to 100"   >51 to 100</option>
                                <option value="7|2500|2125"     data-price-setup="2500"   data-price-monthly="0" data-label="Primary Modules - 101 to 150"  >101 to 150</option>
                                <option value="8|3000|2550"     data-price-setup="3000"   data-price-monthly="0" data-label="Primary Modules - 151 to 200"  >151 to 200</option>
                                <option value="9|3500|2975"     data-price-setup="3500"   data-price-monthly="0" data-label="Primary Modules - 201 to 300"  >201 to 300</option>
                                <option value="10|4000|3400"    data-price-setup="4000"  data-price-monthly="0"  data-label="Primary Modules - 301 to 500"  >301 to 500</option>
                                <option value="11|4500|3825"    data-price-setup="4500"  data-price-monthly="0"  data-label="Primary Modules - 501 to 750"  >501 to 750</option>
                                <option value="12|5000|4250"    data-price-setup="5000"  data-price-monthly="0"  data-label="Primary Modules - 751 to 1000" >751 to 1000</option>
                              </select> 
                            </div>
                            <div class="small-4 columns">
                              <label class="show-service"><strong>$500</strong></label>
                            </div>
                            <div class="small-4 columns">
                              <label class="show-service"><strong>$425</strong></label>
                            </div>
                          </div>

                          <div class="row">
                            <span style="padding-left:17px;">* Only 1st website is calculated towards setup total.</span>
                          </div>

                        </div>

                      </div>
                    </div>

                    <div class="content" id="dataManage">
                      <h2>Real Estate Brokerage Website</h2>

                      <div class="inner-content">

                        <h3>Data Management</h3>

                        <div class="servie-package">
                          <h4><span>1</span>MLS Data Loading</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Data from 1st MLS or Source</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up Included + Monthly Fees Included</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="radio" name="rdo_mlsdata" value="firstmls" data-label="MLS Data Loading - Data from 1st MLS or Source" data-type="none" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="0">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Additional MLS's or Sources</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up Included + $200 per Source per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="radio" name="rdo_mlsdata" value="addmls" data-label="MLS Data Loading - Additional MLS's or Sources" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="200">
                            </div>
                          </div>
                        </div>

                        <div class="servie-package">
                          <h4><span>2</span>Listing Syndication</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>To GTS Destination Sites</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up $250 + Monthly Fees Included</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_listingsyndication_gts" value="listingsyndication_gts" data-label="Listing Syndication - To GTS Destination Sites" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="250" data-price-monthly="0" >
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>To Additional Destination Sites</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up $500 per Site + $50 per month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_listingsyndication_additional" value="listingsyndication_additional" data-label="Listing Syndication - To Additional Destination Sites" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="500" data-price-monthly="50">
                            </div>
                          </div>
                        </div>

                      </div>
                    </div>

                    <div class="content" id="premiumModules">
                      <h2>Real Estate Brokerage Website</h2>

                      <div class="inner-content">
                        <h3>Premium Modules & Services</h3>

                        <div class="servie-package">
                          <h4><span>1</span>Premium Module Suite</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Agents</label>
                            </div>
                            <div class="small-4 columns">
                              <label>Set-up</label>
                            </div>
                            <div class="small-4 columns">
                              <label>Monthly Fee</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_agentsuite" data-type="fixed" class="select-service">
                                <option value="0|0|0"       data-price-monthly="0"    data-price-setup="0"      data-label=""   >0</option>
                                <option value="1|250|100"   data-price-monthly="100"  data-price-setup="250"    data-label="Premium Module Suite - Up to 50">Up to 50</option>
                                <option value="2|250|200"   data-price-monthly="200"  data-price-setup="250"    data-label="Premium Module Suite - 51 to 100">51 to 100</option>
                                <option value="3|250|300"   data-price-monthly="300"  data-price-setup="250"    data-label="Premium Module Suite - 101 to 300">101 to 300</option>
                                <option value="4|250|400"   data-price-monthly="400"  data-price-setup="250"    data-label="Premium Module Suite - 301 to 499">301 to 499</option>
                                <option value="5|250|500"   data-price-monthly="500"  data-price-setup="250"    data-label="Premium Module Suite - 500 to 1000">500 to 1000</option>
                              </select>
                            </div>
                            <div class="small-4 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                            <div class="small-4 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>2</span>Mobile Applications</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>iPhone & Android</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up $500 + $100 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_mobileapp" value="mobileapp" data-type="fixed" data-label="Mobile Applications - iPhone & Android" data-unit-price="" data-unit=""data-price-setup="500" data-price-monthly="100">
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>3</span>Blog Services (GTS Hosted)</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Automated Listing Posts</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up $250 + $50 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_listingpost" value="listingpost"  data-label="Blog Services (GTS Hosted) - Automated Listing Posts"  data-type="fixed" data-unit-price="" data-unit="" data-price-setup="250" data-price-monthly="50">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Enable Featured Widgets</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>Set-up $250 + $50 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_featuredwidget" value="featuredwidget" data-type="fixed"   data-label="Blog Services (GTS Hosted) - Enable Featured Widgets" data-unit-price="" data-unit=""data-price-setup="250" data-price-monthly="50">
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>4</span>Services Requests</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Home Page Template Change</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>$250 per Page</strong></label>
                            </div>
                           
                            <div class="small-2 columns">
                               <!--
                               <input type="checkbox" name="homepage" value="homepage" data-type="none"  data-price-unit="250" data-unit="1" data-price-setup="0" data-price-monthly="0" >
                               -->
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Interior Page Template Change</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>$250 per Page</strong></label>
                            </div>
                           
                            <div class="small-2 columns">
                               <!--<input type="checkbox" name="interiorpage" value="interiorpage" data-type="none"  data-price-unit="250" data-unit="1" data-price-setup="0" data-price-monthly="0">
                                -->
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Widget Change</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>$50 per Widget</strong></label>
                            </div>
                            
                            <div class="small-2 columns">
                              <!--<input type="checkbox" name="widgetchange"  value="widgetchange" data-type="none"  data-price-unit="50" data-unit="1" data-price-setup="0" data-price-monthly="0">
                            --></div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Custom Location Taxonomy</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>$150 per Hour</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <!--
                              <input type="checkbox" name="customlocation" value="customlocation" data-type="none"  data-price-unit="150" data-unit="1"  data-price-setup="0" data-price-monthly="0" >
                              -->
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Custom Development</label>
                            </div>
                            <div class="small-6 columns">
                              <label><strong>$150 per Hour</strong></label>
                            </div>
                            <div class="small-2 columns">
                                 <!--
                              <input type="checkbox" name="customdevelop" value="customdevelop" data-type="none"  data-price-unit="150" data-unit="1"  data-price-setup="0" data-price-monthly="0">
                                -->
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>5</span>Site Content</h4>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Static Page Production (Client Provided)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$125 per Page</strong></label>
                            </div>
                            <div class="small-2 columns">
                                <!--
                              <input type="checkbox" name="staticpage" value="staticpage" data-type="none"  data-price-unit="125" data-unit="1"  data-price-setup="0" data-price-monthly="0">
                            
                            --></div>
                          </div>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Content Implementation (Client Provided)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$50 per Page</strong></label>
                            </div>
                            <div class="small-2 columns">
                                <!--
                              <input type="checkbox" name="contentImple" value="contentImple" data-type="none"  data-price-unit="150" data-unit="1"  data-price-setup="0" data-price-monthly="0">
                            -->
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Writing (5 Articles / Month Minimum)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$275 per Article (1 Year)</strong></label>
                            </div>
                            <div class="small-2 columns">
                                <!--
                               <input type="checkbox" name="writingyear" value="writingyear" data-type="fixed" data-price-setup="1375" data-price-monthly="0"  data-price-unit="" data-unit="">
                               -->
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Writing (5 Articles / Month Minimum)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$375 per Article (3 Months)</strong></label>
                            </div>
                            <div class="small-2 columns">
                                <!--
                              <input type="checkbox" name="writingmonth" value="writingmonth" data-type="fixed"  data-price-setup="1125" data-price-monthly="0" data-price-unit="" data-unit="">
                              -->
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>6</span>Search Engine Optimization (SEO)</h4>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Website Audit (3 Month Minimum)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$1,750 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_websiteaudit" value="websiteaudit" data-type="fixed" data-label="Search Engine Optimization (SEO) - Website Audit (3 Month Minimum)" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1750" >
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Support Retainer (3 Month Minimum)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$1,000 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_supportretainer" value="supportretainer" data-type="fixed" data-label="Search Engine Optimization (SEO) - Support Retainer (3 Month Minimum)" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1000">
                            </div>
                          </div>                          

                        </div>

                        <div class="servie-package">
                          <h4><span>7</span>Social Media</h4>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Strategy Consulting (3 Month Minimum)</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$1,250 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_strategyconsult" value="strategyconsult" data-label="Social Media - Strategy Consulting (3 Month Minimum)" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1250">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-5 columns">
                              <label>Co-Management</label>
                            </div>
                            <div class="small-5 columns">
                              <label><strong>$1,050 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_supportretainer" value="supportretainer" data-label="Social Media - Co-Management" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1050">
                            </div>
                          </div>                          

                        </div>

                      </div>
                    </div>

                    <div class="content" id="agentWebsites">
                      <h2>Real Estate Agent Websites </h2>

                      <div class="inner-content">
                        <h3>Agent Website Packages</h3>

                        <div class="servie-package">
                          <h4><span>1</span>Basic Agent Websites</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>All Agents</label>
                            </div>
                            <div class="small-4 columns">
                              <label><strong>Included Primary Module</strong></label>
                            </div>
                            <div class="small-4 columns">
                              <input type="checkbox" name="chk_basicagent" value="basicagent"  data-label="Basic Agent Websites - All Agents - Included Primary Module" data-type="none" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="0">
                            </div>
                          </div>
                        </div>

                        <div class="servie-package">
                          <h4><span>2</span>Advanced Agent Websites</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Agents</label>
                            </div>
                            <div class="small-8 columns">
                              <label>Monthly Fee</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_agentwebsite" data-type="fixed" class="select-service">
                                <option value="0|0"     data-label="Advanced Agent Websites - None"         data-price-monthly="0"      data-price-setup="0">0</option>
                                <option value="1|150"   data-label="Advanced Agent Websites - Up to 5"      data-price-monthly="150"    data-price-setup="0">Up to 5</option>
                                <option value="2|200"   data-label="Advanced Agent Websites - 6 to 15"      data-price-monthly="200"    data-price-setup="0">6 to 15</option>
                                <option value="3|250"   data-label="Advanced Agent Websites - 16 to 25"     data-price-monthly="250"    data-price-setup="0" >16 to 25</option>
                                <option value="4|300"   data-label="Advanced Agent Websites - 25 to 34"     data-price-monthly="300"    data-price-setup="0" >25 to 34</option>
                                <option value="5|350"   data-label="Advanced Agent Websites - 35 to 50"     data-price-monthly="350"    data-price-setup="0">35 to 50</option>
                                <option value="5|500"   data-label="Advanced Agent Websites - 51 to 100"    data-price-monthly="500"    data-price-setup="0">51 to 100</option>
                                <option value="5|750"   data-label="Advanced Agent Websites - 101 to 150"   data-price-monthly="750"    data-price-setup="0" >101 to 150</option>
                                <option value="5|1000"  data-label="Advanced Agent Websites - 151 to 200"   data-price-monthly="1000"   data-price-setup="0">151 to 200</option>
                                <option value="5|1250"  data-label="Advanced Agent Websites - 201 to 300"   data-price-monthly="1250"   data-price-setup="0">201 to 300</option>
                                <option value="5|1500"  data-label="Advanced Agent Websites - 301 to 500"   data-price-monthly="1500"   data-price-setup="0" >301 to 500</option>
                                <option value="5|1750"  data-label="Advanced Agent Websites - 501 to 750"   data-price-monthly="1750"   data-price-setup="0">501 to 750</option>
                                <option value="5|2000"  data-label="Advanced Agent Websites - 751 to 1000"  data-price-monthly="2000"   data-price-setup="0">751 to 1000</option>
                              </select>
                            </div>
                            <div class="small-8 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                          </div>

                        </div>

                        <div class="servie-package">
                          <h4><span>3</span>Premium Agent Websites</h4>

                          <div class="row">
                            <div class="small-3 columns">
                              <label>With Advanced Active</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>GTS Set-up $50 per Site + $15 per Site per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_advancedactive" value="advancedactive" data-label="Premium Agent Websites - With Advanced Active" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="50" data-price-monthly="15">
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-3 columns">
                              <label>Without Advanced Active</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>GTS Set-up $50 per Site + $25 per Site per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_noadvancedactive" value="noadvancedactive"  data-label="Premium Agent Websites - Without Advanced Active" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="50" data-price-monthly="25">
                            </div>
                          </div>

                        </div>
                      </div>
                    </div>

                    <div class="content" id="crmPrimary">
                      <h2>CRM Services</h2>

                      <div class="inner-content">
                        <h3>Primary Modules</h3>

                        <div class="servie-package">
                          <div class="row"> 
                            <div class="small-4 columns">
                              <label>Active User Accounts</label>
                            </div>
                            <div class="small-8 columns">
                              <label>Monthly Fees Per User Account</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_crmprimary" data-type="none" class="select-service">
                                <option value="0|0"         data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - ">0</option>
                                <option value="1|13.99"             data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - Up to 50">Up to 50</option>
                                <option value="2|12.99"             data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - 51 to 100">51 to 100</option>
                                <option value="3|11.99"             data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - 101 to 300">101 to 300</option>
                                <option value="4|10.99"             data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - 301 to 499">301 to 499</option>
                                <option value="5|Call for Pricing"  data-price-monthly="0" data-price-setup="0" data-label="CRM Primary Modules - 500 or More" >500 or More</option>
                              </select>
                            </div>
                            <div class="small-8 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>

                    <div class="content" id="crmPremium">
                      <h2>CRM Services</h2>

                      <div class="inner-content">
                        <h3>Premium Modules & Services</h3>

                        <div class="servie-package">
                          <h4><span>1</span>Premium Module Suite</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Active Users</label>
                            </div>
                            <div class="small-8 columns">
                              <label>Monthly Fees</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_crmprimary" data-type="fixed" class="select-service">
                                <option value="0|0" data-price-monthly="0" data-price-setup="0" data-label="CRM Premium Module Suite - None">0</option>
                                <option value="1|100"  data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - Up to 50 Active Users">Up to 50</option>
                                <option value="2|200" data-price-monthly="200" data-price-setup="0" data-label="CRM Premium Module Suite - 51 to 100 Active Users">51 to 100</option>
                                <option value="3|300" data-price-monthly="300" data-price-setup="0" data-label="CRM Premium Module Suite - 101 to 300 Active Users">101 to 300</option>
                                <option value="4|400" data-price-monthly="400" data-price-setup="0" data-label="CRM Premium Module Suite - 301 to 499 Active Users">301 to 499</option>
                                <option value="5|500" data-price-monthly="500" data-price-setup="0" data-label="CRM Premium Module Suite - 500 to 1,000 Active Users">500 to 1,000</option>
                              </select>
                            </div>
                            <div class="small-8 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                          </div>
                        </div>

                        <div class="servie-package">
                          <h4><span>2</span>Additional Options</h4>
                          <!--
                          <div class="row">
                            <div class="small-3 columns">
                              <label>Lead Aggregation</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>Set-up $500 per Portal + $100 per Portal per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="leadaggre" value="leadaggre" data-type="fixed" data-unit-price="" data-unit=""  data-price-setup="500" data-price-monthly="100" >
                            </div>
                          </div>
                          -->
                          <div class="row">
                            <div class="small-3 columns">
                              <label>Showing Scheduler</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>Set-up $500 + $100 per Month</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="chk_showschedule" value="showschedule" data-label="CRM Premium Modules Additional Options- Showing Scheduler"  data-type="fixed" data-unit-price="" data-unit=""  data-price-setup="500" data-price-monthly="100">
                            </div>
                          </div>
                          <!--
                          <div class="row">
                            <div class="small-3 columns">
                              <label>Mass Email Integration</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>Set-up $250 per Provider + $50 per Provider</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="emailinte" value="emailinte" data-type="fixed" data-unit-price="" data-unit=""  data-price-setup="250" data-price-monthly="50">
                            </div>
                          </div>                          
                          <div class="row">
                            <div class="small-3 columns">
                              <label>SMS Lead Notification</label>
                            </div>
                            <div class="small-7 columns">
                              <label><strong>$.01 per Sent/Received</strong></label>
                            </div>
                            <div class="small-2 columns">
                              <input type="checkbox" name="leadnotify" value="leadnotify" data-type="none"   data-unit-price="0.01" data-unit="1" data-price-setup="" data-price-monthly="">
                            </div>
                          </div>                          
                          -->
                        </div>

                        <div class="servie-package">
                          <h4><span>3</span>Total Email Contacts</h4>

                          <div class="row">
                            <div class="small-4 columns">
                              <label>Email Contacts</label>
                            </div>
                            <div class="small-8 columns">
                              <label>Monthly Fees</label>
                            </div>
                          </div>

                          <div class="row">
                            <div class="small-4 columns">
                              <select name="lst_crmprimary" data-type="fixed" class="select-service">
                                <option value="0|0" data-price-monthly="0" data-price-setup="0" data-label="CRM Total Email Contacts - None">0</option>
                                <option value="1|Included" data-price-monthly="100" data-price-setup="0" data-label="CRM Total Email Contacts - Up to 1,000 Email Contacts">Up to 1,000</option>
                                <option value="2|50" data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - Up to 5,000 Email Contacts">Up to 5,000</option>
                                <option value="3|75" data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - Up to 10,000 Email Contacts">Up to 10,000</option>
                                <option value="4|125" data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - Up to 25,000 Email Contacts">Up to 25,000</option>
                                <option value="5|200" data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - Up to 40,000 Email Contacts">Up to 40,000</option>
                                <option value="6|Call for Pricing" data-price-monthly="100" data-price-setup="0" data-label="CRM Premium Module Suite - 40,001 or More Active Users">40,001 or More</option>
                              </select>
                            </div>
                            <div class="small-8 columns">
                              <label class="show-service"><strong>$0</strong></label>
                            </div>
                          </div>
                        </div>

                      </div>
                    </div>

                  </div>      

                  <div class="form-actions">
                    <div class="row">
                      <div class="small-3 large-2 columns">
                        <a id="btnPre" class="small radius secondary button">Back</a>
                      </div>
                      <div class="small-3 large-2 columns">
                        <a id="btnNext" class="small radius button">Continue</a>
                      </div>
                      <div class="small-3 large-2 columns">
                        <a id="btnSubmit" class="small radius button">Submit</a>
                      </div>
                    </div>
                  </div>

                </form>

                <footer>
                  <div class="links">
                    <a id="license_agreement" href="javascript:;">License Agreement</a>
                    | <a id="privacy" href="javascript:;">Privacy</a>
                    | <a id="security" href="javascript:;">Security</a>
                    | <a id="support" href="javascript:;">Support</a>
                    
                    <br>&copy; 2014 GTS All rights reserved.
                  </div>
                </footer>

              </div>
            </div>          
            <!-- End Main Content -->
                      
          </div>        
        </section>

      </div>
    </div>
    
    <script src="js/vendor/jquery.js"></script>
    <script src="js/foundation.min.js"></script>
    <script>
        $(document).foundation();
//        RemovePrompt();
//        function RemovePrompt() {
//            $(".prompt").hide();
//            $("#message").html("");
//        }
       
      $(function () {
            //Add billing item each time option/control is selected
            var params = [];
            function addBillingItem(name, type, value, label, pSetup, pMonthly, note) {
                var billingitem = { IdLead: <%=IdLead %> ,
                            FieldName  : name,
                            FieldType  : type,
                            FieldValue : value,
                            FieldLabel : label,
                            FeeSetup   : pSetup,
                            FeeMonthly : pMonthly,
                            Note       : note
                        };
                params.push(billingitem);
            }
            $('.prompt').foundation({alert: {speed: 6000}});
            var navTabPnt = 1;
            var totalTabCnt = $(".tab-title").length;

            function formatPrice(n) {
                return "$" + n.replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                //return "$" + parseFloat(n).toFixed(2).replace(/\d(?=(\d{3})+\.)/g, '$&,');
            }

            // Initialize side bar active state
            if ($(".side-bar").find(".tab-title").hasClass("active")) {
                if (!$(".active.tab-title").parent().hasClass("side-bar")) {
                    $(".active.tab-title").closest("ul").show();
                    $(".active.tab-title").closest(".dropdown").addClass("on");
                }
            }

            $(".side-bar").on("click", ".tab-title", function () {
                if ($(this).parent().hasClass("side-bar")) {
                    $(".dropdown").removeClass("on").find("ul").hide().find(".active").removeClass("active");
                }
            });

            $(".dropdown").on("click", function () {
                var ele = $(this);
                if (ele.hasClass("on")) return;
                else {
                    $(".dropdown").removeClass("on").find("ul").hide().find(".active").removeClass("active");
                    ele.addClass("on").find("ul").show().find(".tab-title:first-child").addClass("active").find("a").trigger("click");
                    $(".side-bar").children(".tab-title").removeClass("active");
                }
            });

            $(".select-service").on("change", function () {
                var valArr = $(this).val().split("|");
                var showArr = $(this).closest(".row").find(".show-service");

                showArr.each(function (ind, ele) {
                    if (isNaN(parseFloat(valArr[ind + 1]))) $(ele).find("strong").text(valArr[ind + 1]);
                    else $(ele).find("strong").text(formatPrice(valArr[ind + 1]));
                });

            });

            $("#btnNext").click(function () {
                if (navTabPnt < totalTabCnt) {
                    navTabPnt++;
                    $(".tab-title a[data-tab-order='" + navTabPnt + "']").click();
                }
            });
            
            
            $("#btnPre").click(function () {
                if (navTabPnt > 1) {
                    navTabPnt--;
                    $(".tab-title a[data-tab-order='" + navTabPnt + "']").click();
                }
            });

            $(".tabs").on("toggled", function (event, tab) {
                navTabPnt = $(".tab-title.active a").data("tab-order");

                if (navTabPnt >= totalTabCnt) {
                    $("#btnNext").hide();
                    $("#btnSubmit").show();
                }
                else {
                    $("#btnNext").show();
                    $("#btnSubmit").hide();
                }
                if (navTabPnt <= 1) $("#btnPre").hide();
                else $("#btnPre").show();
            });

            $(".tabs").trigger("toggled");

            
            $("input, select").on("change", function () {
                var total = 0;
                var monthly = 0;
                
                //Empty the global array each time we calculate total
                params = [];
                switch ($(this).data("type")) {
                    case "unit":
                        var unit = parseFloat($(this).val());
                        if(unit!=NaN) {
                            var unitPrice = parseFloat($(this).data("unit-price"));
                            $(this).data("unit", unit);
                            $(this).data("price-setup", unit * unitPrice);
                        }
                        break;
                    default:
                        break;
                }

                $("input[data-type='unit']").each(function () {
                   total += $(this).data("unit") * $(this).data('unit-price');
                   addBillingItem(this.name, this.type, this.value, $(this).data("label"), $(this).data("price-setup"), $(this).data("price-monthly"), "");
                });

                $("select").each(function () {
                    if ($(this).data("type") == "fixed") {
                        var selOpt = $(this).find('option:selected');
                        if(selOpt.get(0).index > 0) {
                            addBillingItem(this.name, this.type, this.value, selOpt.data("label"), selOpt.data("price-setup"), selOpt.data("price-monthly"), "");
                        }
                        total += selOpt.data("price-setup");
                        monthly += selOpt.data("price-monthly");
                    }
                });


                $("input:checked").each(function () {
                    if ($(this).data("type") == "fixed") {

                        total += $(this).data("price-setup");
                        monthly += $(this).data("price-monthly");
                        addBillingItem(this.name, this.type, this.value, $(this).data("label"), $(this).data("price-setup"), $(this).data("price-monthly"), "");
                      
                    }

                });
                
                $("#sideBar .order-num-total").html("$" + Number(total.toFixed(1)).toLocaleString());
                $("#sideBar .order-num-monthly").html("$" + Number(monthly.toFixed(1)).toLocaleString());
                
            });
            
            $("#btnSubmit,.btn-save").click(function () {
                console.log(params);
                $.ajax({
                    async: true,
                    url: "ajax/billing.aspx",
                    method: "POST",
                    dataType: "json",
                    data: { "params": JSON.stringify(params) }
                }).success(function(result) {
                    var alertBox = '<div data-alert class="alert-box success radius">Success Save Billing Items. <a href="#" class="close">&times;</a></div>';
                    $("#promptArea").html("");
                    $("#promptArea").append(alertBox).foundation("alert", // libraries -- if it's undefined or "reflow" it will loop on all libs
                                                                undefined, // method -- if it's undefined it will call init
                                                                {speed: "slow", animation: "slideUp", callback: function() {}}).show();
                    
                }).error(function(err, ajaxOptions, thrownError) {
//                     $("#message").html("Error.");
//                     $(".prompt").removeClass("alert-box success radius").addClass("alert-box alert round").show();
//                     setTimeout("RemovePrompt();", 3000);
                    var alertBox = '<div data-alert class="alert-box alert round">Error <a href="#" class="close">&times;</a></div>';
                    $("#promptArea").html("");
                    $("#promptArea").append(alertBox).foundation("alert", // libraries -- if it's undefined or "reflow" it will loop on all libs
                                                                undefined, // method -- if it's undefined it will call init
                                                                {speed: "slow", animation: "slideUp", callback: function() {}}).show();
                });
                //end of ajax call
            });

            $("form").get(0).reset();
            $("#btnSubmit").hide();
            
            
            //serializing form
            
            var initialized = <%=JSBillingItems %>;
            console.log(initialized);
            $.each(initialized, function(ind, ele) {
                var type = ele.FieldName.split('_')[0];
                switch(type) {
                case "chk":
                case "rdo":
                case "txt":
                    {
                        var input = $("form").find("input[name='" + ele.FieldName + "']");
                        $.each(input, function(ind, c) {
                            
                            $(c).data("label", ele.FieldLabel);
                            $(c).data("price-setup", ele.FieldSetup);
                            $(c).data("price-monthly", ele.FieldMonthly);
                            if(type !="txt") {
                                 if(ele.FieldValue==c.value) {
                                    $(c).prop("checked", true); 
                                 }
                            } else {
                                console.log(ele.FieldValue);
                                c.value = ele.FieldValue;
                            }
                            $(c).trigger("change");
                        });
                        
                    }
                    break;
                  case "lst":
                  var selOption = $("form").find("select[name='" + ele.FieldName + "'] option[value='" + ele.FieldValue + "']").get(0);
                            
                            $(selOption).data("label", ele.FieldLabel);
                            $(selOption).data("price-setup", ele.FieldSetup);
                            $(selOption).data("price-monthly", ele.FieldMonthly);
                            $(selOption).attr('selected', 'selected');
                            $(selOption).trigger("change");
                        
                         
                  break;
                }
            });
            
        });

    </script>

  </body>
</html>
