var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
   "multipleagents": false,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "11.13in",
      "page-width" : "8.63in",
      "page-count" : 1
   },
   "wordsnumber": 130, 
   "layouts":[
      {
         "name":"header",
         "layouts":[
            {
               "id":0,
               "name":"logo left"
            },
            {
               "id":1,
               "name":"logo right"
            }
         ]
      },{
         "name":"image",
         "layouts":''
      },{
         "name":"text",
         "layouts":''
      },{
         "name":"agent",
         "layouts":'',
         "content":[
            {
               "id":0,
               "name":"standard a"
            },
            {
               "id":1,
               "name":"standard b"
            }
         ]
      },{
         "name":"footer",
         "layouts":[
            {
               "id":0,
               "name":"centered"
            },
            {
               "id":1,
               "name":"left aligned"
            }
         ]
      },{
         "name":"theme",
         "layouts":[
            {
               "id":0,
               "name":"marine blue"
            },
            {
               "id":1,
               "name":"burgundy"
            },
            {
               "id":2,
               "name":"wine berry"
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
      me.addAgentData(agentData);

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

        if (agentData.IdWebsite == 525) {
          main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#000");
           main.find($(".js-footer js-font-bottom")).css("color","#000");
           main.find($(".js-broker-website")).css("color","#000");

         }
         else{
          main.find($(".js-content-section js-content-footer js-theme-modifier")).css("color","#fff");
          main.find($(".js-broker-website")).css("color","#FFF");
         }
      };

        //compare and check the agent to make the logged user 
        //add it last in the adddata
        me.checkAgentData(me.template.multipleagents);
        
   },
   generateTemplateContent : function(me){
      //for "Save as template" case
      var mainTable = $(".js-main-table:visible");
      var flyer = false;

      mainTable.after('<div class="js-final-template js-remove-main final-template">' + mainTable.parent().clone().html() + '</div>');
      var source = $(".js-final-template");

      this.handleLogo(source.find($(".js-header-logo img")));

      //change image dimensions and main containers size
      source.find(".js-content-section").attr("height", "auto");
      source.find(".js-main-container").attr("width", "640");
      source.find(".js-big-image").attr("height", "200");
      source.find(".js-big-image img").attr({"width": "390", "height": "200"});
      source.find(".js-small-image").attr("height", "120").css("padding-bottom", "12px");
      source.find(".js-small-image img, .js-small-image > table").attr({"height": "120", "width": "196"});

      //change font size
      source.find(".js-property-address, .js-property-price").css("font-size", "18px");
      source.find(".js-property-description, .js-property-details td, .js-font > div").css("font-size", "14px");
      source.find(".js-font-bottom span, .js-font-bottom div").css("font-size", "11px");
      source.find(".js-font-small").css("font-size", "8px");

      me.resizeAgentImage();
      me.templateContent = source.html();
   },
   handleLogo : function(el){
        //change svg to png, compatibility reasons
        if (el.attr("src")) {
            el.attr("src", el.attr("src").substr(0, el.attr("src").lastIndexOf(".")) + ".png");
        }
        //change logo width and height
        el.attr({
          "height": "auto",
          "width": "280px"
        });
        el.parent().parent().attr("height","auto");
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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="1124" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr class="js-content-section js-theme-modifier" height="135" modifier-type="background" bgcolor="#002B5E">'+
                    '<td valign="middle" style="padding: 30px 55px 5px;">'+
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
                              '<td style="padding-top:10px;">' +
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                  '<tr>' +
                                    '<td width="50%" style="text-align: right;" valign="top">' +
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                         
                                          '<td class="js-agent-photo" align="right"  height="102"></td>' +
                                        '</tr>' +
                                      '</table>' +
                                    '</td>' +
                                    '<td class="js-font" width="48%" style="text-align:left; padding-left:2%;">' +
                                      '<div style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 17px; color:#000;">LISTED BY</div>' +
                                      '<div class="js-agent-name" style="font-weight:bold; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color:#000;"></div>' +

                                       '<div class="js-agent-title js-hidden-empty" style="font-size: 18px; color: #000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; display: none;"></div>' +
                                       
                                      '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;"></div>' +
                                      '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000; word-break: break-word;"></div>' +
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
                      '<div style="padding-bottom:5px">' +
                      '<span style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;">WEBSITE: </span>' +
                      '<span class="js-broker-website" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;"><a target="_blank" style="text-decoration:none;" href=""></a></span>' +
                      /*'<span style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 16px;"> | Each Office is Independently Owned and Operated.</span>*/'</div>' +
                      '<div class="js-font-small" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 13px; font-style: italic;">The above information was gathered from sources deemed reliable but is not guaranteed by ' +
                        '<span class="js-broker-name"></span>' + 
                      ' or its agents. All square footage is approximate and may not match tax office records. </div>' + 
                    '</td>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
    '</tr>'+
'</table>'
}