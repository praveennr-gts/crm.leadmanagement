//Show Sheet
var template = {
   "documenttype":"flyer",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": true,
   "multipleagents": false,
   "pdfsettings": {
      "page-height" : "5.63in",
      "page-width" : "8.63in",
      "page-count" : 2
   },
   "hasLayoutsInComponentsFolder": false,
   "wordsnumber": 235, 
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
              "layouts":false
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"all"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"listing price only"}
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
    changeTextLayout : function(layout, documentType) {
      var price = $(".js-property-price");
      var tax = $(".js-property-taxes");
      var commonCharges = $(".js-property-commonCharges");
      var type = "text";

      switch (layout) {
        case "0":
          tax.css("display", "block");
          price.css("width", "33.33%");
          commonCharges.css("display", "block");
          this.informer(type, layout);
          break;
        case "1":
          tax.css("display", "none");
          price.css("width", "100%");
          commonCharges.css("display", "none");
          this.informer(type, layout);
          break;
        }
      },
    addData : function (generateBrochure, data) {
      var listingData = generateBrochure.listingData;
      var agentData = (data != undefined) ? data : generateBrochure.agentData;
      var main = $(".js-main-table:visible");
      var el = undefined;
      var me = generateBrochure;

      var tmk = listingData.RealEstateTaxMonthly;
      var tmk_data="";
      if(tmk == 0)
        tmk_data="";
      else
        tmk_data=tmk+"/month";

      me.addAgentData(agentData);
      me.addCustomDetails(listingData);

      // main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

      el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);

      el = main.find(".js-property-price");
      if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);
         
         el = main.find(".js-property-taxes");
       (tmk_data != '' && tmk_data != null)? el.text('TAXES : ' + tmk_data) : el.remove();
      el = main.find(".js-property-commonCharges");
       (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text('Common Charges : ' + listingData.MonthlyCCMaintainence) : el.remove();

   
      el = main.find(".js-property-addressTitle");
       (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay): el.remove();  
      //listingData.AddrCountry+' '+
      el = main.find(".js-property-addresszip");
         var AddrCity = "",AddrStateAbbr="";
        if(listingData.AddrZip != '' && listingData.AddrZip != null){
          if(listingData.AddrCity != '' && listingData.AddrCity != null)
            AddrCity = listingData.AddrCity ;
          if(listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null)
            AddrStateAbbr = listingData.AddrStateAbbr ;
           el.text( AddrCity +","+AddrStateAbbr+", "+listingData.AddrZip);
        }

      el = main.find(".js-property-neighborhood");
         (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text(listingData.Neighborhood) : el.remove();

      

        //add property description
        // var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
        //     me.flyerContent.propertyDetail = data;

        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };

        //add property details
      var content = '',x=[],y=[];
       x = ['Price', 'Common Charges', 'Taxes'];
       y = [listingData.Price, listingData.MonthlyCCMaintainence,tmk_data];

      for ( i=0; i < x.length; i++) {
       content += (y[i] != '' && y[i] != null) ? '<td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#000000;font-size: 17px;">'+ x[i] +':</td><td style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 17px;font-weight:bold;color:#000000; padding-left:2px;word-break: break-word;">'+ y[i] +'</td>' : '';   

      };

      main.find(".js-property-details").empty().html(content);

        /*if (me.StepOne.currentDocument == 0 && me.template.wordsnumber != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        } else {*/
            // main.find($(".js-property-description")).html(data);
        //};   
  
       var divheight = $(".js-property-description").height(); 
       var lineheight = $(".js-property-description").css('line-height').replace("px","");
      // alert(Math.round(divheight/parseInt(lineheight)));
      if(Math.round(divheight/parseInt(lineheight)) > 9) {
        var desctextarr = $(".js-property-description").html().split('<br>');
        var desctext = "";
        for (var i = 0; i <= 9; i++)
        {
          desctext = desctext+" "+desctextarr[i];
        }
        main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+desctext+'</div>');
      } else {
          main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+data+'</div>');
        }

        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
          main.find(".js-property-addressdisp").html('<div>' + listingData.AddrDisplay + '</div>');
        }

      if (agentData.IdWebsite == 529 || agentData.IdWebsite == 533) 
        me.companyLogo(me.agentData, ".js-header-logo", "white",400);
      else
        me.companyLogo(me.agentData, ".js-header-logo", "black",400);

         main.find($(".js-header-logo img").attr("height", "120px"));
       // main.find($(".js-second-logo img").attr("height", "120px"));

     me.template.addAgentData(me, 0);
    
   },
   changeThemeLayout: function (layout,me) {
       
        var main = $(".js-main-table:visible");
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue      = '#002B5E',
            burgundy  = '#791029',
            wineberry = '#4F1E42';

        switch (layout) {
            //marine blue
            case "0":
                backgroundModifier.attr("bgcolor", blue).css("background-color", blue);
                textModifier.css("color", blue);
                borderModifier.css("border-color", blue);
               me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                main.find($(".js-header-logo img").attr("height", "120px"));
                break;
            //burgundy
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                 main.find($(".js-header-logo img").attr("height", "120px"));
                break;
            //wine berry
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                me.companyLogo(me.agentData, ".js-header-logo", "white"); 
                 main.find($(".js-header-logo img").attr("height", "120px"));
                break;

        }
    },
    textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '',
            listingData = me.listingData;
        var x = [], y = [], i = 0, j = 0;

        $.each($(".js-property-details td:visible"), function(index, value ) {
          if(index%2 == 0)
          {
            x[j] = $(this).text();
          }
         else
          {
            y[j] = $(this).text();
            j++;
          }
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
               // console.log($(value).find('input').val());
                x[index] = $(value).find('input').val();
                y[index] = $(value).find('label').text();
              };
            });
            $(".js-edit-box").remove();
              for ( i=0; i < x.length; i++) {
              content += (x[i] != '' && x[i] != null) ? '<td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#000000;font-size: 17px;">'+ y[i] +'</td><td style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 17px;font-weight:bold;color:#000000; padding-left:2px;word-break: break-word;">'+ x[i] +'</td>' : '';   
            }
            $(".js-property-details").empty().html(content);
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
     addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");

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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
        '<tr>'+
          '<td>' +
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
                  '<tr>' +
                    '<td valign="top">' +
                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                           '<tr class="js-theme-modifier" modifier-type="background"> <td valign="middle" style="padding: 20px;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:15px;"> <td class="js-header-logo" valign="middle" width="100%" align="center" style="border:none;"></td></tr>'+
                         '</table>' + 
                      '</td>' + 
                    '</tr>' + 
               '</table>' +
               '<table align="right" border="0" cellpadding="0" cellspacing="0" width="1124">' +
                   '<tr>'+
                      '<td align="right" class="js-big-image" width="48%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 4px 2px 0 10%;">'+
                          '<table align="right"  border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="410" width="100%">'+
                              '<tr>'+
                                  '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
                             '</tr>'+
                          '</table>'+
                        '</td>'+
                        '<td align="left" class="js-big-image" width="48%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 4px 10% 0 2px;">'+
                            '<table align="left" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="410" width="100%">'+
                                '<tr>'+
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
                                '</tr>'+
                            '</table>'+
                        '</td>'+     
                      '</tr>' +
                  '</table>' +
                 '<table valign="middle" align="center" border="0" cellpadding="0" cellspacing="0" width="100%" style="padding:0;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #142EA2; font-size: 28px;">' +
                   '<tr>'+
                     '<td><div width="100%" class="js-property-addressTitle" modifier-type="text" style="padding:0; color: #000000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 33px;line-height:35px; font-weight:400;" valign="middle" align="center"></div>'+
                     '<div width="100%" class="js-property-address" modifier-type="text" style="padding-top: 3px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #002B5E; font-size: 24px;line-height:25px;" valign="middle" align="center"></div>'+
                     '<div width="100%" class="js-property-addresszip" modifier-type="text" style="padding-top: 3px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #002B5E; font-size: 22px;line-height:23px;" valign="middle" align="center"></div></td>'+
                   '</tr>' +
               '</table>' +
            '</td>' +
        '</tr>' +
     '</table>' +
        
    '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
        '<tr>' +
          '<td valign="top">' +
            '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
              '<tr class="js-theme-modifier" modifier-type="background"> <td valign="middle" style="padding: 5px; 20px; 5px; 20px"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-size:15px;"> <td class="js-header-logo" valign="middle" width="100%" align="center" style="border:none;color:#FFFFFF;"></td></tr></table> </td></tr>' + 
               '</table>' +
                  '<table align="center" width="1124" border="0" cellspacing="0" cellpadding="0">'+
                      '<tr>'+
                        '<td align="center" class="js-small-image" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 5px 20px 0 30px;">'+
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                '<tr>'+
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                '</tr>'+
                            '</table>'+
                          '</td>'+
                          '<td align="center" class="js-small-image" width="33.3%" style="padding: 5px 20px 0 10px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>'+
                          '<td align="center" class="js-small-image" width="33.3%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 5px 30px 0 10px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                          '</td>'+
                      '</tr>'+
                  '</table>'+
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr>'+ 
                      '<td>'+ 
                        '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                          '<tr>'+ 
                            '<td width="50%" style="padding: 5px 0; vertical-align:top">'+
                              '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                    '<td width="100%" class="js-property-addressdisp" style="padding:0px 10px 0 10px; color: #002B5E; font-weight:500; font-size: 20px;" valign="middle" align="center"></td>'+ 
                                  '</tr>'+
                                  '<tr>'+ 
                                    '<td width="100%" style="padding:5px 10px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;line-height:16px;font-size: 15px;text-align:center;"> <div class="js-property-description"></div></td>'+ 
                                  '</tr>' + 
                                '</table>' +
                           '</td>'+ 
                        '</tr>'+
                        '<tr>'+
                          '<td width="100%" style="padding: 5px 0; vertical-align:top">'+
                            '<table class="js-edit-text edit-text" type="custom" valign="top" width="100%" border="0" cellpadding="0" cellspacing="0" style="line-height:1;font-size:12px">' +
                              '<tr class="js-property-details">'+
                              '</tr>'+
                            ' </table>'+
                          '</td>'+ 
                        '</tr>'+
                        //agent-detail
                       '<tr>' +
                          '<td valign="top" style="padding:5px 30px;">'+
                              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                                '<tr>' +
                                  '<td valign="top" class="js-left-agent" width="50%" style="padding-left:10px;">' +
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                      '<td valign="top">' +
                                      '<table border="0" cellspacing="0" cellspacing="0" width="20%">' +
                                      '<tr>' +
                                        '<td valign="top" align="left" class="photo" width="80" height="82" style="padding-right:10px;position:absolute"></td>' +
                                        '</tr>' +
                                        '</table>' +
                                        '</td>' +
                                        '<td class="left" align="left" valign="top" width="auto" style="padding-left:26px;">' +
                                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                        '<tr>' +
                                        '<td>' +
                                          '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-left:80px"></div>' +
                                           '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-left:80px"></div>' +
                                          '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-left:80px"></div>' +
                                          '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-left:80px"></div>' +
                                          '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-left:80px"></div>' +
                                        '</td>' +
                                        '</tr>' +
                                        '</table>' +
                                        '</td>' +
                                      '</tr>' +
                                    '</table>' + 
                                  '</td>' + 
                                  '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:10px" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                                          '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-right:0px"></div>' +
                                           '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                        '<td align="left" valign="top" style="padding-right:60px">' +
                                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                              '<tr>' +
                                                                  '<td valign="top" class="photo" width="80" height="102" align="right" style="position:absolute;"></td>' +
                                                              '</tr>' +
                                                          '</table>' +
                                                      '</td>' +
                                      '</tr>' +
                                    '</table>' + 
                                  '</td>' +
                                '</tr>' +
                              '</table>' +
                            '</td>' +
                        // '<td width="100%" style="padding:20px 0px 0 10px; word-break: break-all;">' +
                        //     '<table class="js-left-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                        //         '<tr>' +
                        //             '<td align="left" valign="middle">' +
                        //                 '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                        //                     '<tr>' +
                        //                         '<td class="photo" align="left" valign="middle" style="padding:0;"></td>' +
                        //                     '</tr>' +
                        //                 '</table>' +
                        //             '</td>' +
                        //             '<td class="js-font" align="left" style="text-align:left; padding:0 10px;" valign="middle">' +
                        //                 '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000;"></div>' +

                        //                  '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000; display: none;"></div>' +

                        //                 '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color: #000;"></div>' +
                        //                 '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000; word-break: normal;"></div>' +
                        //             '</td>' +
                        //         '</tr>' +
                        //     '</table>' +

                        //     // '<table class="js-right-agent" style="padding-left:5px;" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                        //     //     '<tr>' +
                        //     //         '<td align="left" valign="middle">' +
                        //     //             '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                        //     //                 '<tr>' +
                        //     //                     '<td class="photo" align="left" valign="middle" style="padding:0;"></td>' +
                        //     //                 '</tr>' +
                        //     //             '</table>' +
                        //     //         '</td>' +
                        //     //         '<td class="js-font" align="left" style="text-align:left; padding:0 10px;" valign="middle">' +
                        //     //             '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000;"></div>' +

                        //     //              '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000; display: none;"></div>' +
                                         
                        //     //             '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color: #000;"></div>' +
                        //     //             '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000; word-break: normal;"></div>' +
                        //     //         '</td>' +
                        //     //     '</tr>' +
                        //     // '</table>' +
                        //     '<td class="js-right-agent" width="50%" style="text-align:right; padding-right:10px" width="290">'+
                        //             '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                        //               '<tr>' +
                        //                 '<td align="right" valign="top" width="auto" style="padding-right:6px">' +
                        //                   '<div class="js-agent-name" style="color:#002B5E; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                        //                    '<div class="js-agent-title js-hidden-empty" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                        //                   '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                        //                   '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                        //                   '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                        //                 '</td>' +
                        //                 '<td align="right" class="photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                        //               '</tr>' +
                        //             '</table>' + 
                        //           '</td>' +
                        // '</td>' +
                    '</tr>' +
                  '</table>' +
              '</td>' +
            '</tr>' +
          '</table>' + 
         
         
             
        '</td>' +
      '</tr>' +
        '</table>' +
        '</td>' +
        '</tr>' +
   '</table>'
}