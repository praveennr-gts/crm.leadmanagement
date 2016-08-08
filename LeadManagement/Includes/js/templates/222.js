var template = {                   //Warburg Listing Announcement
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": false, 
  "hasLayoutsInComponentsFolder": false,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},{name: 'FreigSanMedSC', file: 'FreigSanMedSC.otf'}],        // for layouts with multiple agents (value: true or false)
  "sections":[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"New Listing Eblast"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Open House"}
            ]
         }
      ]
   },
   {//image
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//text
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//agent
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//footer
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//themes
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//page
      "active":false,
      "subsections":[
         {
            "title":"floorplan",
            "layouts":false
         }
      ],
      "name": "page"
    }
  ],
    changeHeaderLayout : function(layout, documentType) {
      var main = $(".js-main-table:visible");
      var openHouse = main.find(".js-property-openhouse"),
        newListingText = main.find(".newListing");
      var type = "text";
      switch (layout) {
        case "0":
          openHouse.css("display", "none");
          newListingText.text("New Listing.");
          break;
        case "1":
          openHouse.css("display", "block");
          newListingText.text("Open House.");
          break;
        }
      },

    addData: function(generateBrochure, data) {
        var me = generateBrochure;
        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;

        el = main.find(".js-property-address1");
        if (listingData.Neighborhood != '' && listingData.Neighborhood != null) el.text(listingData.Neighborhood);
        el = main.find(".js-property-address2");
        if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);

        $(".two-column").before("<!--[if !mso]><!-->");
        $(".two-column").after("<!--<![endif]-->");

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
          var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
          main.find($(".js-property-description")).text(data);
        };

        el = main.find(".js-property-addressdisp");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text( listingData.AddrDisplay) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
        
        el = main.find(".js-property-mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text(listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
        
        var totalRooms = parseInt(listingData.BathsFull) + parseInt( listingData.Bedroom);
        el = main.find(".js-property-rooms");
        el.empty();
        (listingData.BathsFull != '' && listingData.BathsFull != null && listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text(parseInt(listingData.BathsFull) + parseInt( listingData.Bedroom)) : el.empty();

        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.text("0"); 

        el = main.find(".js-property-cc");
        el.empty();
        (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text( listingData.MonthlyCCMaintainence) : el.text('$ 0');

        el = main.find(".js-property-seourl");
        el.empty();
        el.append('<a href="' +  listingData.SeoURL + '" target="_blank">WEBSITE</a>');
        // (listingData.SeoURLSeoURL != '' && listingData.SeoURL != null) ? el.text( '<a href="' + 'http://' + listingData.SeoURL + '" target="_blank">WEBSITE</a>') : el.text('WEBSITE');
        el = main.find(".js-property-floor");
        el.empty();
        el.append('<a href="' +  listingData.SeoURL + '" target="_blank">FLOOR PLAN</a>');
 
        el = main.find(".js-property-retax");
        el.empty();
        (listingData.RealEstateTaxAnnual != '' && listingData.RealEstateTaxAnnual != null) ? el.text( listingData.RealEstateTaxAnnual) : el.text('$ 0');

        el = main.find(".js-property-propertyType");
        el.empty();
        (listingData.DecodePropertyType != '' && listingData.DecodePropertyType != null) ? el.text( listingData.DecodePropertyType) : el.empty();

        el = main.find(".js-property-openhouse");
        el.empty();
        var date1="",date2="",time1="";
       
        if(listingData.OpenHouseTime != '' && listingData.OpenHouseTime != null)
        {
          time1 = ""+listingData.OpenHouseTime;
        }
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null)
          {
            date1 = listingData.OpenHouseDate;
            var date1_split = date1.split("/");
            date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+", "+date1_split[2];
          }
        if(date1 != '' && time1 != '')   
        el.text(date1 +', '+ time1);

        me.companyLogo(me.agentData, ".js-header-logo", "black", "500");
        // me.companyLogo(me.agentData, ".js-second-logo", "black", "500");

        //this was moved from the generate-brochure file
        el = main.find($(".js-agent-description"));
        el.empty();
        if (agentData.AgentProfile != '' && el != undefined && agentData.AgentProfile != null) {
            var data = agentData.AgentProfile.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.agentDetail = data;
            if (me.StepOne.currentDocument == 0 && me.template.layouts[3].layouts != '') {
                el.append('<div class="js-edit-text edit-text" data-type="agent">' + me.limitWords(data, me.template.layouts[3].layouts[me.template.templayouts.agent].wordsnumber) + '</div>');
            } else {
                el.append(data);
            };
        };

        //add agent details
       me.addAgentData(agentData);
       //me.template.addAgentData(me, 0);
      
    }, 
    

   "html":'<table class="main-table js-main-table" style="background-color:#FFFFFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td width="100%" >'+
            '<table bgcolor="#F9F8F6" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#7B716F">'+
                    '<td valign="middle" style="padding:20px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr style="font-size:15px;">'+
                              '<td valign="middle" width="50%" align="left" style="border:none;color:#FFFFFF;font-size:40px;font-family:Georgia, serif;" class="newListing">New Listing.'+
                              '</td>'+
                              
                              '<td align="right"  width="50%">'+
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                  '<tr>'+
                                    '<td class="js-property-address1" valign="middle" width="100%" align="left" style="font-family:Georgia, serif;font-size:14px;border:none;color:#bebcb3;"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                    '<td class="js-property-address2" valign="middle" width="100%" align="left" style="font-family:Georgia, serif;font-size:20px;border:none;color:#FFFFFF;"></td>'+
                                 '</tr>'+
                                 '<tr>'+
                                    '<td class="js-property-openhouse" valign="middle" width="100%" align="left" style="font-family:Georgia, serif;font-size:18px;border:none;color:#FFFFFF;display:none"></td>'+
                                 '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-images">'+
                    '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                    'Drop image here'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr  bgcolor="#F9F8F6">'+
                  '<td valign="middle" style="padding:20px;" >'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                      '<tr>'+
                        '<td width="400">'+
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr bgcolor="#796F6E" height="40">'+
                              '<td style="color: #fff; border-right: 1px solid #fff;text-align: center;" width="75">Rooms'+
                              '</td>'+
                              '<td style="color: #fff; border-right: 1px solid #fff;text-align: center;">Beds'+
                              '</td>'+
                              '<td style="color: #fff; border-right: 1px solid #fff;text-align: center;">Baths'+
                              '</td>'+
                              '<td style="color: #fff; border-right: 1px solid #fff;text-align: center;" width="100">Sq. Ft.'+
                              '</td>'+
                            '</tr>'+
                            '<tr bgcolor="#958A88" height="80" style="font-size:25px">'+
                              '<td style=" border-right: 1px solid #fff;font-family:Georgia, serif;color:#fff;padding: 10px;text-align:center;" class="js-property-rooms">Rooms'+
                              '</td>'+
                              '<td style=" border-right: 1px solid #fff;font-family:Georgia, serif;color:#fff;padding: 10px;text-align:center;" class="js-property-bedroom">Beds'+
                              '</td>'+
                              '<td style=" border-right: 1px solid #fff;font-family:Georgia, serif;color:#fff;padding: 10px;text-align:center;" class="js-property-bathroom"></td>'+
                              '<td style=" border-right: 1px solid #fff;font-family:Georgia, serif;color:#fff;padding: 10px;text-align:center;" class="js-property-sqft"></td>'+
                            '</tr>'+
                          '</table>'+
                        '</td>'+
                        '<td width="50"></td>'+
                        '<td width="200" valign="top" style="font-family:Georgia, serif;">'+
                          '<table width="100%" border="0" cellpadding="10" cellspacing="0">'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;">Price</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;" class="js-property-price"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;">Maint/CC</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;" class="js-property-cc"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;">R.E. Tax</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;" class="js-property-retax"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;">Type</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;    border-bottom: 1px solid #fff;" class="js-property-propertyType"></td>'+
                            '</tr>'+
                          '</table>'+
                        '</td>'+
                      '</tr>'+
                    '</table>'+
                  '</td>'+
                  
                '</tr>'+

                '<tr bgcolor="#F9F8F6">'+ 
                 
                    '<td style="vertical-align:top; padding: 10px 20px 0 20px;font-family:Georgia, serif;">'+
                      '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td width="400" class="js-property-addressdisp" valign="top"  style="text-align: left; color: #BEBCB3; font-weight:600; font-size: 26px;"></td>'+ 
                          '<td width="200" valign="top" style="color: #BEBCB3; font-size: 18px;">'+
                            '<table width="100%" border="0" cellpadding="10" cellspacing="0">'+
                              '<tr height="30" style="border-bottom: thin solid #fff;">'+
                                '<td style="font-size:14px;padding-left: 5px;color: #796F6E; border: 1px solid #796F6E;text-align: center;" class="js-property-seourl">WEBSITE</td>'+
                              '</tr>'+
                              '<tr height="5"></tr>'+
                              '<tr height="30" style="border-bottom: thin solid #fff;">'+
                                '<td style="font-size:14px;padding-left: 5px;color: #796F6E; border: 1px solid #796F6E;text-align: center;" class="js-property-floor">FLOOR PLAN</td>'+
                              '</tr>'+
                            '</table>'+
                          '</td>'+
                        '</tr>'+
                        '<tr>'+ 
                          '<td width="400" class="js-property-description" valign="top"  style="text-align: left; color: #796F6E; font-size: 14px;"></td>'+ 
                        '</tr>'+
                        '<tr>'+ 
                          '<td valign="top" width="400" style="padding:20px 0">'+
                              '<table border="0" cellpadding="0" cellspacing="0">'+
                                  
                                  '<tr>' +
                                    '<td>' +
                                      '<table class="js-agent-layout" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>'+
                                          '<td class="js-agent-photo" width="100" style="padding:0 10px 0 0" valign="top"></td>' +
                                        '</tr>'+
                                          '<tr>' +
                                              '<td class="js-agent-details" valign="top" align="left" style="font-size:14px;">' +
                                                  '<table border="0" cellpadding="0" cellspacing="0">' +
                                                      '<tr>' +
                                                        '<td style="padding-top:5px; padding-left:3px; color:#DF5759;">' +
                                                          '<a style="color:#DF5759; font-weight:bold; text-decoration:none;" class="js-agent-name" target="_blank"></a></td>' +
                                                      '</tr>' +
                                                      
                                                      '<tr>'+
                                                          '<td class="js-agent-title js-hidden-empty" style="padding-top:3px; padding-left:3px; color:#796F6E796F6E; display: none;"></td>' +
                                                      '</tr>'+

                                                      '<tr>'+
                                                          '<td style="padding-top:3px; padding-left:3px; color:#796F6E;" class="js-agent-phoneM"></td>' +
                                                      '</tr>'+
                                                      '<tr>'+
                                                          '<td style="padding-top:2px; padding-left:3px; color:#796F6E;" class="js-agent-email"></td>' +
                                                      '</tr>'+
                                                  '</table>'+
                                              '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                    '</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>' + 
                          '<td class="js-header-logo" valign="bottom" width="200" align="middle" style="border:none;color:#FFFFFF;padding:20px 0;"></td>'+ 
                        '</tr>'+
                        
                      '</table>' +
                    '</td>'+ 
                '</tr>'+
                
                '<tr bgcolor="#F9F8F6">'+
                          '<td width="100%" valign="top"  style="font-family:Georgia, serif;font-size:8px;color:#796F6E">Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity</td>'+
                        '</tr>'+
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}