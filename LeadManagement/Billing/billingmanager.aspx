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
              <li class="has-form"><a href="#" class="small radius button">Sign Out</a></li>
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
                <form>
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
                                <input type="radio" name="homeimple" value="hometemplate"  data-type="fixed" data-price-setup="4500"  data-price-monthly="0" />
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
                              <input type="radio" name="homeimple" value="customdesign" data-type="fixed" data-price-setup="9500" data-price-monthly="0">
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
                              <input type="text" name="newfunction"  data-type="none" data-price-setup="0" data-price-monthly="0" data-unit-price="150" data-unit="1">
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
                              <input type="radio" name="contentmigrate" value="nomigrate" data-type="none" data-price-setup="0" data-price-monthly="0" data-unit-price="" data-unit="">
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
                              <input type="radio" name="contentmigrate" value="10migrate" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="1500" data-price-monthly="0">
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
                              <input type="radio" name="contentmigrate" value="15migrate" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="2250" data-price-monthly="0">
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
                              <input type="radio" name="contentmigrate" value="20migrate" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="2750" data-price-monthly="0">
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
                              <input type="radio" name="blogimple" value="noblog" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="250" data-price-monthly="0">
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
                              <input type="radio" name="blogimple" value="migrateexsit" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="1000" data-price-monthly="0">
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
                              <input type="checkbox" name="seostart" value="seostart" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="1750" data-price-monthly="0">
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
                              <select name="lst_agentnum" data-label="" class="select-service">
                                <option value="1|500|425" >Up to 5</option>
                                <option value="2|750|650">6 to 15</option>
                                <option value="3|1000|850">16 to 25</option>
                                <option value="4|1250|1050">25 to 34</option>
                                <option value="5|1500|1275">35 to 50</option>
                                <option value="6|2000|1700">51 to 100</option>
                                <option value="7|2500|2125">101 to 150</option>
                                <option value="8|3000|2550">151 to 200</option>
                                <option value="9|3500|2975">201 to 300</option>
                                <option value="10|4000|3400">301 to 500</option>
                                <option value="11|4500|3825">501 to 750</option>
                                <option value="12|5000|4250">751 to 1000</option>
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
                              <input type="radio" name="mlsdata" value="firstmls" data-type="none" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="0">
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
                              <input type="radio" name="mlsdata" value="addmls" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="0" data-price-monthly="200">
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
                              <input type="checkbox" name="listingsyndication_gts" value="listingsyndication_gts" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="250" data-price-monthly="0" >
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
                              <input type="checkbox" name="listingsyndication_additional" value="listingsyndication_additional" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="500" data-price-monthly="50">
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
                              <select name="agentsuite" class="select-service">
                                <option value="0|0|0">0</option>
                                <option value="1|250|100">Up to 50</option>
                                <option value="2|250|200">51 to 100</option>
                                <option value="3|250|300">101 to 300</option>
                                <option value="4|250|400">301 to 499</option>
                                <option value="5|250|500">500 to 1000</option>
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
                              <input type="checkbox" name="mobileapp" value="mobileapp" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="500" data-price-monthly="100">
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
                              <input type="checkbox" name="listingpost" value="listingpost" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="250" data-price-monthly="50">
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
                              <input type="checkbox" name="featuredwidget" value="featuredwidget" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="250" data-price-monthly="50">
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
                              <input type="checkbox" name="websiteaudit" value="websiteaudit" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1750" >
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
                              <input type="checkbox" name="supportretainer" value="supportretainer" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1000">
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
                              <input type="checkbox" name="strategyconsult" value="strategyconsult" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1250">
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
                              <input type="checkbox" name="supportretainer" value="supportretainer" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="1050">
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
                              <input type="checkbox" name="basicagent" value="basicagent" data-type="none" data-unit-price="" data-unit="" data-price-setup="0" data-price-monthly="0">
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
                              <select name="agentwebsite" class="select-service">
                                <option value="0|0">0</option>
                                <option value="1|150" >Up to 5</option>
                                <option value="2|200">6 to 15</option>
                                <option value="3|250">16 to 25</option>
                                <option value="4|300">25 to 34</option>
                                <option value="5|350">35 to 50</option>
                                <option value="5|500">51 to 100</option>
                                <option value="5|750">101 to 150</option>
                                <option value="5|1000">151 to 200</option>
                                <option value="5|1250">201 to 300</option>
                                <option value="5|1500">301 to 500</option>
                                <option value="5|1750">501 to 750</option>
                                <option value="5|2000">751 to 1000</option>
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
                              <input type="checkbox" name="advancedactive" value="advancedactive" data-type="fixed" data-unit-price="" data-unit="" data-price-setup="50" data-price-monthly="15">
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
                              <input type="checkbox" name="noadvancedactive" value="noadvancedactive" data-type="fixed" data-unit-price="" data-unit=""data-price-setup="50" data-price-monthly="25">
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
                              <select name="crmprimary" class="select-service">
                                <option value="0|0">0</option>
                                <option value="1|13.99">Up to 50</option>
                                <option value="2|12.99">51 to 100</option>
                                <option value="3|11.99">101 to 300</option>
                                <option value="4|10.99">301 to 499</option>
                                <option value="5|Call for Pricing">500 or More</option>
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
                              <select name="crmprimary" class="select-service">
                                <option value="0|0">0</option>
                                <option value="1|100">Up to 50</option>
                                <option value="2|200">51 to 100</option>
                                <option value="3|300">101 to 300</option>
                                <option value="4|400">301 to 499</option>
                                <option value="5|500">500 to 1,000</option>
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
                              <input type="checkbox" name="showschedule" value="showschedule" data-type="fixed" data-unit-price="" data-unit=""  data-price-setup="500" data-price-monthly="100">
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
                              <select name="crmprimary" class="select-service">
                                <option value="0|0">0</option>
                                <option value="1|Included">Up to 1,000</option>
                                <option value="2|50">Up to 5,000</option>
                                <option value="3|75">Up to 10,000</option>
                                <option value="4|125">Up to 25,000</option>
                                <option value="5|200">Up to 40,000</option>
                                <option value="6|Call for Pricing">40,001 or More</option>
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

        $(function () {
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

                if (navTabPnt >= totalTabCnt) $("#btnNext").hide();
                else $("#btnNext").show();

                if (navTabPnt <= 1) $("#btnPre").hide();
                else $("#btnPre").show();
            });

            $(".tabs").trigger("toggled");

            $("input, select").on("change", function () {
                var total = 0;
                var monthly = 0;

                $("select").each(function () {
                    
                });
                $("input:checked").each(function () {
                    console.log(this.name);
                    console.log(this.value);
                    console.log(this.type);
                    console.log($(this).data("type"));
                    console.log($(this).data("unit-price"));
                    console.log($(this).data("unit"));
                    console.log($(this).data("price-setup"));
                    console.log($(this).data("price-monthly"));

                    if ($(this).data("type") == "fixed") {

                        total += $(this).data("price-setup");
                        monthly += $(this).data("price-monthly");
                    }

                });

                $("#sideBar .order-num-total").html("$" + Number(total.toFixed(1)).toLocaleString());
                $("#sideBar .order-num-monthly").html("$" + Number(monthly.toFixed(1)).toLocaleString());
            });

            $(".select-service").trigger("change");
        });
        
    </script>

  </body>
</html>
