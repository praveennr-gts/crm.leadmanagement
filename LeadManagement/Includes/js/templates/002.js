//Fact Sheet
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
      "page-count" : 1
   },
   "wordsnumber": 130, 
   sections:[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo left"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo right"}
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
              "layouts":[                 
                 { "id":1, "active":true, "class":"js-activate-suboption", "type":"agent", "name":"one agent"},
                 { "id":0, "active": false, "class":"js-activate-suboption", "type":"agent", "name":"two agents"}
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
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"footer", "name":"centered"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"footer", "name":"left aligned"}
              ]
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
   changeHeaderLayout : function (layout, documentType) {
        var logo = $(".js-header-logo:visible");

        switch (layout) {
            case "0":
              logo.attr("align", "left");
              break;
            case "1":
              logo.attr("align", "right");
              break;
        }
   },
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
        main.find($(".js-disclaimer-text")).text("Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity");
        main.find($(".js-disclaimer-text")).css("font-size","9px");
      }
      else if (agentData.IdWebsite == 514) {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
        main.find($(".js-disclaimer-text")).html("<div style='margin:0;padding:0;width:100%!important;line-height:100%!important;''><table border='0' cellspacing='0' cellpadding='0' align='center' width='100%'><tbody><tr><td style='color:#ffffff; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;'>&copy;2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.<img style='height:7px; vertical-align:top; display:inline;padding-right: 5px;'' idfile='4191' src='https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif' title='equalHousing.gif' height='7'/><img style='height:7px; vertical-align:top; display:inline;' idfile='4192' src='https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png' title='Realtor_logo.png' height='7'/></td></tr></tbody></table></div>");
      }
      else {
        main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
        main.find($(".js-broker-website")).css("color","#FFF");
        main.find($(".js-footer")).css("color","#FFFFFF");
      }
   },
   textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '',
            listingData = me.listingData;
        var x = [], y = [], i;

        $.each($(".js-property-details tr"), function(index, value ) {
          x[index] = $(value).find("td:first-child").text();
          y[index] = $(value).find("td:last-child").text();
        });

        for ( i=0; i < x.length; i++) {
          content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
        };

        var html = '' +
            '<div class="js-edit-box edit-box small" style="min-height: 120px;"">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
                '<div class="js-add-info add-info">Add new</div>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                    '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
                '</div>' +
                '<div class="js-info-overlay info-overlay">'+
                  '<div><input name="name" type="text" placeholder="Name"></div>' +
                  '<div><input name="value" type="text" placeholder="Value"></div>' +
                  '<div>' +
                    '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
                    '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
                  '</div>' +
                '</div>'
            '</div>';

        //avoid having multiple boxes opened
        if (typeof $(".js-edit-box") != undefined) {
            $(".js-edit-box").remove();
        };

        //generate box content
        $(".js-preview-area:visible").append(html);

        //make it sortable
        $(".js-editing-textarea").sortable();

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        //remove item
        $('.js-editing-textarea').on('click', '.js-remove-item', function () {
            $(this).parent().remove();
        });

        $('.js-done-editing').on('click', function () {
              var content = '';
              var i = 0;
              var j = 0;
              var x = [];
              var y = [];
            $.each($(".js-editing-textarea > div"), function(index, value ) {
              if ($(value).find('input').val() != ''){
                x[index] = $(value).find('input').val();
                y[index] = $(value).find('label').text().toUpperCase();
              };
            });
            $(".js-edit-box").remove();
            for ( i=0; i < x.length; i++) {
              content += (x[i] != '' && x[i] != null) ? '<tr><td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="50%">'+ y[i] +'</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;" width="48%">'+ x[i] + '</td></tr>' : '';
            };
            $(".js-property-details tbody").empty().html(content);
        });

        $('.js-add-info').on('click', function () {
          if ($(".js-editing-textarea input").length < 10){
            $(".js-info-overlay").show();
          }
        });

        $('.js-add-input').on('click', function () {
          var overlay = $(".js-info-overlay");
          var name = overlay.find("input[name='name']").val();
          var value = overlay.find("input[name='value']").val();
          if (name != '') {
            $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +' :</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
          };
          overlay.find("input").val('');
          overlay.hide();
        });

        $('.js-cancel-adding').on('click', function () {
          $(".js-info-overlay").hide();
        });
        
   },
   addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");
      console.log(me.agentDataCustom);
      //TODO: rdumitrescu review and refactor
      if (me.agentDataCustom.length > 1 && layout == 0){
        generateAgentData(main.find(".js-left-agent"), me.agentDataCustom[0]);
        generateAgentData(main.find(".js-right-agent"), me.agentDataCustom[1]);
        if ($(".js-activate-suboption[layout='0'][element='agent']").attr("active") != undefined){
          main.find(".js-right-agent").css("visibility", "hidden").removeClass("js-hidden-empty");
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
        (data.AgentPhoto != '' && data.AgentPhoto != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-title");
        (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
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
            '<table bgcolor="#FFF" class="js-main-container" width="1124" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr class="js-content-section js-theme-modifier" height="135" modifier-type="background" bgcolor="#002B5E">'+
                    '<td valign="middle" style="padding: 30px 55px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr style="font-size:14px;">'+
                                '<td class="js-header-logo" valign="middle" width="50%" height="100" align="left" style="border:none;color:#FFFFFF;"></td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-content-section js-content-body" height="1205">' +
                  '<td style="padding: 2% 4%; vertical-align: top;">' +
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                      '<tr>' + 

                        //left column
                        '<td width="65%" style="vertical-align:top;">' +
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                            '<tr>' +
                              '<td class="js-drop-zone js-big-image" height="414" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">' +
                                'Drop image here' +
                              '</td>' +
                            '</tr>' +
                            '<tr>' +
                              '<td style="text-align:center; padding: 5px 0;">' +
                                '<span class="js-property-address" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 23px; font-weight: bold; color: #000;"></span>' + 
                                '<span class="js-property-price" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 23px; font-weight: bold; color: #000;"></span>' +
                              '</td>' +
                            '</tr>' +
                            '<tr>' +
                             '<td class="js-property-description" style="text-align:justify; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;">' +
                             '</td>' +
                            '</tr>' +
                            '<tr>' +
                              '<td style="padding-top:10px">' +
                                '<table class="js-property-details js-edit-text edit-text" type="custom" width="100%" border="0" cellpadding="0" cellspacing="0" style="word-break: break-all">' +
                                  //content goes here
                                '</table>' +
                              '</td>' +
                            '</tr>' +
                            //agent details
                            '<tr>' +
                              '<td valign="top"  style="padding:10px 0px;">'+
                                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                  '<tr>' +
                                    // Left agent
                                    '<td valign="top"  class="js-left-agent" width="50%" style="padding-left:10px">' +
                                      '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                        '<tr>' +
                                          '<td align="left" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                          '<td class="left" align="left" valign="top" width="auto" style="padding-left:6px">' +
                                            '<div style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 17px; color:#000;">LISTED BY</div>' +
                                            '<div class="js-agent-name" style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color:#000;"></div>' +
                                            '<div class="js-agent-title" style="font-size: 14px; color: #000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; "></div>' +                                       
                                            '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;"></div>' +
                                            '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 14px; color: #000; word-break: break-word;"></div>'+
                                          '</td>' +
                                        '</tr>' +
                                      '</table>' + 
                                    '</td>' + 
                                    //right-agent
                                    '<td valign="top"  class="js-right-agent" width="50%" style="text-align:right; padding-right:125px" width="290">'+
                                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                              '<tr>' +
                                                '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                                 '<div style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 17px; color:#000;">LISTED BY</div>' +
                                                  '<div class="js-agent-name" style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color:#000;"></div>' +

                                                  '<div class="js-agent-title" style="font-size: 14px; color: #000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; "></div>' +                                       
                                                  '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;"></div>' +
                                                  '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 14px; color: #000; word-break: break-word;"></div>' +
                                                '</td>' +
                                                '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:40px;position:absolute"></td>' +
                                              '</tr>' +
                                            '</table>' + 
                                    '</td>' +
                                  '</tr>' +
                                '</table>' +
                              '</td>' + 
                            '</tr>' +
                          '</table>' +
                        '</td>' +

                        //right column
                        '<td width="33.5%" style="padding-left:1.5%; vertical-align:top;">' +
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                            '<tr>' +
                              '<td class="js-small-image" height="217" style="padding-bottom: 6%">'+
                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                    '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                    '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>' +
                            '<tr>' +
                              '<td class="js-small-image" height="217" style="padding-bottom: 6%">'+
                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                    '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                    '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>' +
                            '<tr>' +
                              '<td class="js-small-image" height="217" style="padding-bottom: 6%">'+
                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                    '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                    '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>' +
                            '<tr>' +
                              '<td class="js-small-image" height="217" style="padding-bottom: 6%">'+
                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                    '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                    '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>' +
                            '<tr>' +
                              '<td class="js-small-image" height="217">'+
                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                    '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                    '</tr>'+
                                '</table>'+
                              '</td>'+
                            '</tr>' +
                          '</table>' +
                        '</td>' +
                      '</tr>' +
                    '</table>' +
                  '</td>' +
                '</tr>' +

                '<tr class="js-content-section js-content-footer js-theme-modifier" height="109" bgcolor="#002B5E" modifier-type="background" style="">'+
                    '<td class="js-footer js-font-bottom" valign="top" style="padding: 20px 20px 25px; font-size:15px; text-align:center">' +
                      // '<div style="padding-bottom:5px">' +
                      // '<span style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;">WEBSITE: </span>' +
                      // '<span class="js-broker-website" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;"><a target="_blank" style="text-decoration:none;" href=""></a></span>' +
                      // /*'<span style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;"> | Each Office is Independently Owned and Operated.</span>*/'</div>' +
                      '<div class="js-font-small js-disclaimer-text" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 13px; font-style: italic;">The above information was gathered from sources deemed reliable but is not guaranteed by ' +
                        '<span class="js-broker-name"></span>' + 
                      ' or its agents. All square footage is approximate and may not match tax office records. </div>' + 
                    '</td>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
    '</tr>'+
'</table>'
}