var template = {                   //Warburg Listing Announcement
  "version": 1.3,
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,                   
    "text": 0                      
  },
  "imageasbackground": false,
  "multipleagents": true, 
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},{name: 'FreigSanMedSC', file: 'FreigSanMedSC.otf'}],
  "menu": {
    "header":{
      "active":true,
      "layouts":[
        {"id":0, "active":true , "name":"New Listing Eblast"},
        {"id":1, "active":false, "name":"Open House"}
      ]
    },
    "image":false,
    "text":false,
    "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"one agent"},
            {"id":1, "active":false, "name":"two agents"},
            {"id":2, "active":false, "name":"three agents"}
          ]
        },
        "content":false,
        "source":false
      },
    "theme":false,
    "page":false
  },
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

    addData : function(me, data){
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

        el = main.find(".js-property-cc");
        el.empty();
        (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text( listingData.MonthlyCCMaintainence) : el.text('$ 0');

         el = main.find(".js-property-ccText").text( (listingData.DecodePropertyType == "Condominium" || listingData.DecodePropertyType == "Condo") ? 'Common Charge' : ((listingData.DecodePropertyType == "Coop" || listingData.DecodePropertyType == "Cooperative" || listingData.DecodePropertyType == "Co-op") ? 'Maintenance' : main.find(".js-property-ccRow").remove() ));
         el = main.find(".js-roomText").text( (totalRooms > 1) ? 'Rooms' : 'Room');
         el = main.find(".js-bedroomText").text((listingData.Bedroom > 1) ? 'Beds' : 'Bed');
         el = main.find(".js-bathText").text((listingData.BathsFull > 1) ? 'Baths' : 'Bath');

         el = main.find(".js-property-amenities");
         el.empty();
         (listingData.Inclusions != '' && listingData.Inclusions != null) ? el.text( listingData.Inclusions.split(",").join(";\n")) : el.empty();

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

         me.template.addAgentData(me);
       },
       addAgentData : function (me) {
      var section = me.modal.find(".js-agent:visible"),
          agentData = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : [me.agentData], //use as default the listing agent data (if that is available)
          options = { 
            "Agent1": me.template.agentOptions(me, agentData[0], true, 130, 145, 0, 400) 
          };

      me.renderSection(section, "#agentlayout1", options, "agent");
    },
   changeAgentLayout : function (layout, documentType, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
      var section = me.modal.find(".js-agent:visible"), options,
          agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
          layout = parseInt(layout);

      var showingAgent = function(){
        showShowingAgentText ? 
            $.extend(agentData[id], {'ShowingAgent': true}) :
            $.extend(agentData[id], {'ShowingAgent': false});
      };

      if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
      if (action=="content") me.selectedAgentContent = layout;

      if (id != undefined){
        if (selectedAgentData != undefined) {
          $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
          agentData[id] = selectedAgentData;
        };
        showingAgent();
      };

      var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
      switch (parseInt(me.selectedAgentLayout)) {
          case 0:
            options = { 
              "Agent1": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, 400) 
            };
            console.log("options1.."+JSON.stringify(options));
            me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case 1:
            options = {
                  "Agent1": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, 537), 
                  "Agent2": me.template.agentOptions(me, agentData[1], showImage, 130, 145, 1, 537) 
            }; 
            console.log("options2.."+JSON.stringify(options));
            me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case 2:
            options = {
                "Agent1": me.template.agentOptions(me, agentData[0], showImage, 115, 135, 0, 355),
                "Agent2": me.template.agentOptions(me, agentData[1], showImage, 115, 135, 1, 354),
                "Agent3": me.template.agentOptions(me, agentData[2], showImage, 115, 135, 2, 355)
            }; 
            console.log("options3.."+JSON.stringify(options));
            me.renderSection(section, "#agentlayout3", options, "agent");
          break;
      }
      me.addAgentEditButtons();
    },
    agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
      modifier = function(agent){
        return (agent == false) ? false : {
          'AgentName' : agent.AgentName, 
          'AgentPhonePrimary': agent.AgentPhonePrimary.replace(/\+1/g,""), 
          'AgentTitle': agent.AgentTitle, 
          'AgentEmail': agent.AgentEmail, 
          'AgentPhoto': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
          'imageHeight': imageHeight,
          'imageWidth': imageWidth
        }
      };
      return modifier(agent);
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
                              '<td class = "js-roomText" style="color: #fff; border-right: 1px solid #fff;text-align: center;" width="75">Rooms'+
                              '</td>'+
                              '<td class = "js-bedroomText" style="color: #fff; border-right: 1px solid #fff;text-align: center;">Beds'+
                              '</td>'+
                              '<td  class = "js-bathText" style="color: #fff; border-right: 1px solid #fff;text-align: center;">Baths'+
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
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;">Price</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;" class="js-property-price"></td>'+
                            '</tr>'+
                            '<tr class="js-property-ccRow" height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;border-bottom: 1px solid #fff;" class="js-property-ccText">Maint/CC</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;" class="js-property-cc"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;">R.E. Tax</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;" class="js-property-retax"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;">Type</td>'+
                              '<td bgcolor="#958A88" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;  border-bottom: 1px solid #fff;" class="js-property-propertyType"></td>'+
                            '</tr>'+
                            '<tr height="30" style="border-bottom: thin solid #fff;">'+
                              '<td bgcolor="#796F6E" style="padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left; border-bottom: 1px solid #fff;">Amenities</td>'+
                              '<td bgcolor="#958A88" style="padding-top: 2px; padding-bottom: 2px; padding-left: 5px;color: #fff; border-right: 1px solid #fff;text-align: left;  border-bottom: 1px solid #fff;" class="js-property-amenities"></td>'+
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
                                  
                                  '<tr class="js-agent"><td>&nbsp;&nbsp;&nbsp;sad</td></tr>'+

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