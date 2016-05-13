// Property Flyer
var template = {
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,         // for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "wordsnumber":90,
  sections:[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"4 images"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 images"}
              ]
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"one column"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"two column"}
              ]
           }
        ]
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"two agents"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent"}
              ]
           },
           {
              "title":"content",
              "layouts":[
                 { "id":0, "active":true , "class":"js-agent-content", "type":"agent", "name":"standard a"},
                 { "id":1, "active":false, "class":"js-agent-content", "type":"agent", "name":"standard b"}
              ]
           },
           {
              "title":"source",
              "layouts":[
                 { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent"},
                 { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
              ]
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
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"theme", "name":"marine blue"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"burgundy"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"wine berry"}
              ]
           }
        ]
     }
  ],
   addData : function (generateBrochure, data) {
      var me = generateBrochure;

      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");
      var el = undefined;
      console.log(agentData);
      var tmk = listingData.RealEstateTaxMonthly;
      var tmk_data="";
      if(tmk == 0)
        tmk_data="";
      else
        tmk_data=tmk+"/month";

      //add logo
      me.companyLogo(me.agentData, ".js-header-logo", "white", "400px");

      //add title
      el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address + ' | ');
      el = main.find(".js-property-price");
      if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);

      //add property description
      if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
        me.flyerContent.propertyDetail = data;
        main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
      };

      //add property details
      var content = '';
      var x = ['TMK', 'MLS#', 'BEDROOM', 'BATH', 'INTERIOR AREA', 'OTHER AREA','GARBAGE AREA','LAND AREA', 'YEAR BUILT','TAXES','INCLUSIONS'];
      var y = [listingData.TaxRollNumber, listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, "","",listingData.LotSizeDisplay, listingData.BuiltYear,tmk_data,listingData.Inclusions];

      for ( i=0; i < x.length; i++) {
        switch(x[i]) {
          case 'INTERIOR AREA':
            units = 'SF';
          break;
          case 'LAND AREA':
            units = 'Acres';
          break;
          default:
            units = '';
        };

         content += (y[i] != '' && y[i] != null) ? '<tr><td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="50%">'+ x[i] +':</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;word-break: break-word;" width="48%">'+ y[i] + ' ' + units +'</td></tr>' : '';   

      };

      main.find(".js-property-details").html(content);

      //add agent details
      // me.addAgentData(agentData);
      me.template.addAgentData(me, 0);

      //footer information
      el = main.find(".js-broker-name");
      if (me.agentData.BrokerName != '' && me.agentData.BrokerName != null) el.text(me.agentData.BrokerName);
      el = main.find(".js-broker-website");
      (me.agentData.WebsiteURL != '' && me.agentData.WebsiteURL != null) ? el.find('a').attr("href", 'http://' + me.agentData.WebsiteURL).text(me.agentData.WebsiteURL) : el.empty();
      if (agentData.IdWebsite == 479) {
        html = '<td class="js-footer js-font-bottom" valign="top" style="padding: 20px 50px 25px; font-size:15px; text-align:center">' +
                '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 16px; font-weight:bold; padding-bottom:10px;">KAHALA OFFICE: 4211 Waialae Avenue, Suite 100 | Honolulu, HI 96816 | t 808.735.2411 | f 808.739.4411</div>' +
                '<div style="padding-bottom:10px">' +
                  '<span style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px; color: #FFFFFF;">WEBSITE/EMAIL: <a style="color: #FFFFFF; text-decoration:none;" href="mailto:info@listsothebysrealty.com">info@listsothebysrealty.com</a> | <a href="www.listsothebysrealty.com" style="color: #FFFFFF; text-decoration:none;">www.listsothebysrealty.com</a> | Each Office is Independently Owned and Operated.</span>' + 
                '</div>' +
                '<div class="js-font-small" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 13px; font-style: italic; color: #FFFFFF;">The above information was gathered from sources deemed reliable but is not guaranteed by LIST Sotheby&#39;s International Realty or its agents. All square footage is approximate and may not match tax office records</div>' + 
              '</td>';
        el = main.find(".js-footer");
        main.find(".js-content-footer").attr("height", "141px");
        main.find(".js-content-body").attr("height", "1173px");
        el.replaceWith(html);
      };
      if (agentData.IdWebsite == 525) {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#000");
        main.find($(".js-footer js-font-bottom")).css("color","#000");
        main.find($(".js-broker-website")).css("color","#000");
      }else if (agentData.IdWebsite == 533) {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
        main.find($(".js-broker-website")).css("color","#FFF");
        main.find($(".js-footer")).css("color","#FFFFFF");
        main.find($(".js-footer")).text("Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity");
        main.find($(".js-footer")).css("font-size","9px");
      }
      else if (agentData.IdWebsite == 514) {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
        main.find($(".js-footer")).html("<div style='margin:0;padding:0;width:100%!important;line-height:100%!important;''><table border='0' cellspacing='0' cellpadding='0' align='center' width='100%'><tbody><tr><td style='color:#ffffff; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;'>&copy;2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.<img style='height:7px; vertical-align:top; display:inline;padding-right: 5px;'' idfile='4191' src='https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif' title='equalHousing.gif' height='7'/><img style='height:7px; vertical-align:top; display:inline;' idfile='4192' src='https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png' title='Realtor_logo.png' height='7'/></td></tr></tbody></table></div>");
      }
      else {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
        main.find($(".js-broker-website")).css("color","#FFF");
        main.find($(".js-footer")).css("color","#FFFFFF");
      }
   },
  changeTextLayout : function(layout, documentType) {
      var oneColumn = $(".one-column");
      var towColumn = $(".two-column");
      switch (layout) {
        case "0":
          oneColumn.css("display", "block");
          towColumn.css("display", "none");
         
          main.replace("<!--[if !mso]><!-->","");
          main.replace("<!--<![endif]-->","");

          towColumn.before("<!--[if !mso]><!-->");
          towColumn.after("<!--<![endif]-->");

          this.informer(type, layout);
          break;
        case "1":
          oneColumn.css("display", "none");
          towColumn.css("display", "block");

          main.replace("<!--[if !mso]><!-->","");
          main.replace("<!--<![endif]-->","");

          oneColumn.before("<!--[if !mso]><!-->");
          oneColumn.after("<!--<![endif]-->");

           $(".edit-text").append('<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>');
          this.informer(type, layout);
          break;
      }
  },    
  addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");
      console.log(me.agentDataCustom.length);
      //TODO: rdumitrescu review and refactor
      if (me.agentDataCustom.length > 1 && layout == 0){
        generateAgentData(main.find(".js-left-agent"), me.agentDataCustom[0]);
        generateAgentData(main.find(".js-right-agent"), me.agentDataCustom[1]);
        if ($(".js-activate-suboption[layout='0'][element='agent']").attr("active") != undefined){
          main.find(".js-right-agent").css("visibility", "visible").removeClass("js-hidden-empty");
        };
        $(".js-activate-suboption[element='agent']").parent().show();
        $(".js-not-available").remove();
      } else {
        var agentData = (me.agentDataCustom != '' && layout == 0) ? me.agentDataCustom[0] : me.agentData;
        generateAgentData(main.find($(".js-left-agent")), agentData);
        main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
        $(".js-activate-suboption[element='agent']").parent().hide();
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
      };     
  },
  changeAgentLayout : function (layout, documentType) {
      var photo = $(".js-agent-photo:visible");
      var details = $(".js-agent-details:visible");
      var right = $(".js-right-agent");
      var left = $(".js-left-agent");

      switch (layout) {
          case "0":
              photo.before(details);
              right.css("visibility", "visible").removeClass("js-hidden-empty");
              break;
          case "1":
              details.before(photo);
              right.css("visibility", "hidden").addClass("js-hidden-empty");
              break;
      }
  },
  "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
              '<tr><td>' +
                  '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" border="0" cellpadding="0" cellspacing="0">' + 

                    '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                        '<td valign="middle" style="padding: 20px;">'+
                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                '<tr style="font-size:14px;">'+
                                  '<td align="left"  width="50%">'+
                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                      '<tr>'+
                                      '<td class="js-property-address1" valign="middle" width="100%" align="left" style="font-size:28px;border:none;color:#FFFFFF;"></td>'+
                                      '</tr>'+
                                      '<tr>'+
                                      '<td class="js-property-address2" valign="middle" width="100%" align="left" style="font-size:28px;border:none;color:#FFFFFF;"></td>'+
                                     '</tr>'+
                                     '</table>'+
                                  '</td>'+
                                    '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                    '</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>'+
                    '</tr>'+

                    '<tr class="js-images">'+
                        '<td valign="top">'+
                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                '<tr>'+
                                    '<td class="js-drop-zone js-big-image" height="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                        'Drop image here'+
                                    '</td>'+
                                '</tr>'+
                                '<tr>'+
                                    '<td valign="top">'+
                                        '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                            '<tr>'+
                                                '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                        '<tr>'+
                                                            '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                        '</tr>'+
                                                    '</table>'+
                                                '</td>'+
                                                '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                        '<tr>'+
                                                            '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                        '</tr>'+
                                                    '</table>'+
                                                '</td>'+
                                                '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                        '<tr>'+
                                                            '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                        '</tr>'+
                                                    '</table>'+
                                                '</td>'+
                                            '</tr>'+
                                        '</table>'+
                                    '</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>'+
                    '</tr>'+

                    '<tr><td>' +
                      '<table style="background-color:#FFF" width="100%" height="360" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' +
                        '<tr>'+ 
                            '<td width="100%" style="vertical-align:top; padding:0 30px;">'+
                              '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                '<tr>'+ 
                                  '<td class="js-short-address" valign="top" style="width:70%;  float: left; color: #002B5E; font-weight:500; font-size: 30px;padding: 10px 0 0 0;" valign="right"></td>'+ 
                                  '<td class="js-property-price" valign="top" style="float: right; width: 30%; color: #002B5E;  font-weight:500; font-size: 30px;padding: 10px 0 0 0;" valign="right" align="right"></td>'+
                                '</tr>'+
                              '</table>' +
                            '</td>'+ 
                        '</tr>'+

                        '<tr class="js-agent" height="0">'+
                            '<td class="two-column" height="309" width="100%" valign="top" style="padding:0 20px 20px; font-size:16px; color: #333;display:none">'+
                              '<table border="0" cellpadding="0" cellspacing="0">'+
                                '<tr>'+
                                  '<td valign="top" width="50%" style="padding:10px">'+
                                      '<table border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr>' +
                                            '<td>' +
                                              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                                '<tr>' +
                                                // Left agent
                                                  '<td class="js-left-agent" width="50%" style="padding-left:10px">' +
                                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                                      '<tr>' +
                                                        '<td align="left" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                                        '<td class="left" align="left" valign="top" width="auto" style="padding-left:6px">' +
                                                            '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                            '<div  class="js-agent-title js-hidden-empty"  style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                                            
                                                            '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                            '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                            '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '</td>' +
                                                      '</tr>' +
                                                    '</table>' + 
                                                  '</td>' + 
                                                // Right Agent
                                                  '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:10px" width="290">'+
                                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                                      '<tr>' +
                                                        '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                                            '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                             '<div  class="js-agent-title js-hidden-empty"  style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                                            '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                            '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                            '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                                        '</td>' +
                                                        '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                                      '</tr>' +
                                                    '</table>' + 
                                                  '</td>' +
                                                '</tr>' +
                                              '</table>' +
                                            '</td>'+
                                          '</tr>'+
                                      '</table>'+
                                  '</td>' +                              
                                  '<td valign="top" width="50%" style="padding:10px; font-size:16px; color: #333">'+
                                    '<table border="0" cellpadding="0" cellspacing="0">'+
                                      '<tr>'+
                                        '<td valign="top" style="padding:0px">' +
                                          '<table class="js-text"  align="right" border="0" cellpadding="0" cellspacing="0">' +
                                            '<tr>'+
                                              '<td align="right" class="js-property-description" style="font-size:16px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);text-align:justify"></td>' +
                                            '</tr>'+
                                          '</table>'+
                                        '</td>'+
                                      '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                              '</table>'+
                            '</td>'+
                        '</tr>'+

                        '<tr>'+
                          '<td class="one-column" width="100%" >'+
                            '<table border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+ 
                                '<td valign="top" width="100%" height="130" style="padding:10px 30px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: rgb(0, 43, 94);font-size: 16px;text-align:justify;"> <div class="js-property-description" style="vertical-align:top;overflow:hidden;"></div></td>'+
                              '</tr>' + 
                              '<tr>'+
                                '<td valign="top" height="179" style="padding:10px 30px;">'+
                                  '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                    '<tr>' +
                                      '<td class="js-left-agent" width="50%" style="padding-left:10px;">' +
                                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                          '<tr>' +
                                          '<td valign="top">' +
                                          '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                          '<tr>' +
                                            '<td align="left" class="photo" valign="top" width="80" height="102" style="padding-right:10px;position:absolute;"></td>' +
                                            '</tr>' +
                                            '</table>' +
                                            '</td>' +
                                            '<td>' +
                                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                            '<tr>' +
                                            '<td class="left" align="left" valign="top" width="auto" style="padding-left:105px">' +
                                              '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                               '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                            '</td>' +
                                            '</tr>' +
                                            '</table>' +
                                            '</td>' +
                                          '</tr>' +
                                        '</table>' + 
                                      '</td>' + 
                                      '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:125px" width="290">'+
                                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                          '<tr>' +
                                            '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                              '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                               '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                              '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                            '</td>' +
                                            '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:40px;position:absolute"></td>' +
                                          '</tr>' +
                                        '</table>' + 
                                      '</td>' +
                                    '</tr>' +
                                  '</table>' +
                                '</td>' +  
                              '</tr>'+
                            '</table>'+
                          '</td>'+
                        '</tr>'+
                      '</table>' +
                    '</tr></td>' +

                    '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF; height: 65px;">'+
                        '<td class="js-footer" valign="top" style="padding: 20px 20px 25px; font-size:15px; text-align:center"></td>' +
                    '</tr>'+
                    '</table>'+
                  '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" align="center" bgcolor="#FFF" width="100%" height="1449" border="0" cellpadding="0" cellspacing="0">' + 
                    '<tr>'+
                      '<td align="center" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                          '<table border="0" cellpadding="0" cellspacing="0" height="1449" width="1124">'+
                              '<tr>'+
                                  '<td valign="middle" class="js-big-image js-drop-zone js-floor-plan" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                              '</tr>'+
                          '</table>'+
                        '</td>'+
                     '</tr>' +
                  '</table>' + 
              '</td></tr>' +
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}