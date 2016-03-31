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
   "wordsnumber": 130, 
   sections:[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo right"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo left"}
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
      me.companyLogo(me.agentData, ".js-header-logo", "black", "550px");

      //add title
      el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address );
      el = main.find(".js-property-price");
      if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);
         
         el = main.find(".js-property-bedroom");
      if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom);
        el = main.find(".js-property-bathroom");
      if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined);
       el = main.find(".js-property-taxes");
       (tmk_data != '' && tmk_data != null)? el.text('TAXES : ' + tmk_data) : el.remove();
      el = main.find(".js-property-commonCharges");
       (listingData.MonthlyCCMaintainence != '' && listingData.MonthlyCCMaintainence != null) ? el.text('Common Charges : ' + listingData.MonthlyCCMaintainence) : el.remove();
       el = main.find(".js-property-decodepropertytype");
       (listingData.DecodePropertyType != '' && listingData.DecodePropertyType != null) ? el.text('Type : ' + listingData.DecodePropertyType) : el.remove();
       el = main.find(".js-property-neighborhood");
       (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text('Neighborhood : ' + listingData.Neighborhood) : el.remove();


      //add property description
      if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
        me.flyerContent.propertyDetail = data;
        main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
      };

      //add property details
      var content = '',x=[],y=[];
       x = ['Price', 'Common Charges', 'Taxes', 'Size'];
       y = [listingData.Price, listingData.MonthlyCCMaintainence,tmk_data, listingData.Bedroom+'Beds/'+listingData.BathsCombined+'Baths',listingData.DecodePropertyType,listingData.Neighborhood];

      for ( i=0; i < x.length; i++) {
       content += (y[i] != '' && y[i] != null) ? '<td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#000000;font-size: 21px;">'+ x[i] +':</td><td style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 21px;font-weight:bold;color:#000000; padding-left:2px;word-break: break-word;">'+ y[i] +'</td>' : '';   

      };

      main.find(".js-property-details").empty().html(content);
       var content1 = '',x=[],y=[];
       x = ['Type','Neighborhood'];
       y = [listingData.DecodePropertyType,listingData.Neighborhood];

      for ( i=0; i < x.length; i++) {
       content1 += (y[i] != '' && y[i] != null) ? '<td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#000000;font-size: 21px;">'+ x[i] +':</td><td style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 21px;font-weight:bold;color:#000000; padding-left:2px;word-break: break-word;">'+ y[i] +'</td>' : '';   

      };
      main.find(".js-property-details1").empty().html(content1);

      //add agent details
       // me.addAgentData(agentData);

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

      me.template.addAgentData(me, 0);
   },
   
    textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '',
            listingData = me.listingData;
        var x = [], y = [], i = 0, j = 0;



var class_name = $(".js-property-details td:visible");
  var el_class =  $(".js-property-details1");


if(el.attr('id') == "edit1"){
  class_name = $(".js-property-details td:visible");
  el_class =  $(".js-property-details");
}
  else if(el.attr('id') == "edit2"){
     class_name = $(".js-property-details1 td:visible");
      el_class =  $(".js-property-details1");
   }

        $.each(class_name, function(index, value ) {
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
              content += (x[i] != '' && x[i] != null) ? '<td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#000000;font-size: 21px;">'+ y[i] +'</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 21px;font-weight:bold;color:#000000; padding-left:2%;word-break: break-word;">'+ x[i] +'</td>' : '';   
            }
           el_class.empty().html(content);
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
        el = mainEl.find(".js-agent-photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
      };
      
   },
   changeHeaderLayout : function (layout, documentType) {
        var title = $(".js-header-title:visible"),
            logo = $(".js-header-logo:visible");

        switch (layout) {
            case "0":
                logo.before(title);
                title.attr("align", "left");
                break;
            case "1":
                title.before(logo).attr("align", "right");
                break;
        }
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
   '<tr>' +
    '<td>' +
     '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
       '<tr>'+
         '<td>' +
         // <!--1st page-->
           '<table class="js-multiple-page multiple-page" page-number="0"  active="true" width="1124" height="1449" border="0" cellpadding="0" cellspacing="0" >' + 
'   <tr>' +
'      <td valign="top" style="padding-top:39px;">' +
'         <table align="center" border="0" cellpadding="0" cellspacing="0" width="1124" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' +
'            <tr>' +
'               <td style="padding:0 30px">' +
'                  <table width="100%" border="0" cellpadding="0" cellspacing="0">' +
'                     <tr>' +
'                        <td align="left" width="60%" class="js-header-logo">' +
'                        </td>' +
'                        <td width="40%" style="font-size: 30px;font-family: Georgia, Times, serif;font-weight: bolder;color:#000000;padding-left: 74px;padding-top: 67px;" class="js-property-address"></td>' +
'                     </tr>' +
'                  </table>' +
'               </td>' +
'            </tr>' +
'           <tr>' +
 '                      <td>' +
'                         <table width="100%" height="20" border="0" cellpadding="0" cellspacing="0">' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                         </table>' +
'                      </td>' +
'                   </tr>' +
'            <tr>' +
'               <td style="padding:0 30px;padding-top:20px">' +
'                  <table width="100%" border="0" cellpadding="0" cellspacing="0">' +
'                     <tr>' +
'                        <td width="705" height="520" style="background:#ccc" class="js-big-image js-drop-zone"></td>' +
'                        <td width="359" style="padding-left:7px;">' +
'                           <table width="100%" border="0" cellpadding="0" cellspacing="0">' +
'                              <tr>' +
'                                 <td height="260">' +
'                                  <table  width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">' +
'                                   <tr>' +
'                                     <td class="js-small-image js-drop-zone" width="100%" height="100%" style="background:#ccc;"></td>'+
'                                   </tr>' +
'                                  </table>' +
'                                </td>' +
'                              </tr>' +
'                              <tr>' +
'                                 <td height="260" style="padding-top: 7px;">' +
'                                  <table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">' +
'                                   <tr>' +
'                                     <td class="js-small-image js-drop-zone" width="100%" height="100%" style="background:#ccc;"></td>'+
'                                   </tr>' +
'                                  </table>' +
'                                </td>' +
'                              </tr>' +
'                           </table>' +
'                        </td>' +
'                     </tr>' +
'                  </table>' +
'               </td>' +
'            </tr>' +
'                   <tr>' +
  '                      <td>' +
  '                         <table width="100%" border="0" cellpadding="0" cellspacing="0">' +
  '                            <tr>' +
  '                               <td>&nbsp;</td>' +
  '                            </tr>' +
  '                         </table>' +
  '                      </td>' +
  '                   </tr>' +
'            <tr>' +
'               <td valign="top"  style="padding:0 30px;padding-top:10px">' +
'                  <table  valign="top" width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:justify;font-size:20px">' +
'                     <tr>' +
'                        <td style="line-height: 26px; font-size: 36px; color: #858585; font-family: &#39;Helvetica Neue&#39;,&#39;Helvetica, Arial, sans-serif&#39;; font: normal 22px &#39;Open Sans&#39;, HelveticaNeue, Helvetica, Arial;" valign="top" class="js-property-description">' +
'                        </td>' +
'                     </tr>' +
'                  </table>' +
'               </td>' +
'            </tr>' +
'                   <tr>' +
'                      <td>' +
'                         <table  width="100%"  valign="top" border="0" cellpadding="0" cellspacing="0">' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                         </table>' +
'                      </td>' +
'                   </tr>' +
'            <tr>' +
'               <td  style="padding:0 30px">' +
      '            <table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
      '               <tr>' +
      '                  <td>' +
'                     <table class="js-edit-text edit-text" type="custom" id="edit1" valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                      '<tr class="js-property-details">'+
                      '</tr>'+
                      ' </table>'+
            '</td>' +
  '                   </tr>' +
                          ' <tr>' +
          '                  <td style="padding-top:46px">' +
    '                         <table class="js-edit-text edit-text" type="custom" id="edit2" valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                             ' <tr>' +
          '                  <td style="padding-left:182px;">' +
    '                         <table  width="100%" border="0" cellpadding="0" cellspacing="0">' +
                          
                          '<tr class="js-property-details1" style="padding-left:70px">'+
                          '</tr>'+
                          ' </table>'+
                          
                '</td>' +
      '                   </tr>' +

                          ' </table>'+
                          
                '</td>' +
      '                   </tr>' +
  '                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
'                            <tr>' +
'                               <td>&nbsp;</td>' +
'                            </tr>' +
                       
  '                 <tr>' +
  '                      <td style="padding-top:10px">' +
  '                         <table  width="100%"  valign="top" border="0" cellpadding="0" cellspacing="0">' +
  '                            <tr>' +
  '                               <td style="border-top: 2px solid #4F81BD;">&nbsp;</td>' +
  '                            </tr>' +
  '                         </table>' +
  '                      </td>' +
  '                   </tr>' +
  '                   <tr>' +
  '                      <td valign="top" style="padding-top:5px">' +
 '                          <table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                              '<tr>' +
                                            '<td valign="top" width="100%" >' +
                                              '<table class="js-left-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0" >' +
                                                  '<tr>' +
                                                      '<td width="20%" align="left" valign="top">' +
                                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="position:absolute">' +
                                                              '<tr>' +
                                                                  '<td valign="top" class="js-agent-photo" align="left"></td>' +
                                                              '</tr>' +
                                                          '</table>' +
                                                      '</td>' +
                                                      '<td class="js-font" align="left" style="text-align:left;" valign="top">' +
                                                          '<div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 19px; color:#000000;"></div>' +

                                                           '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 19px; color: #000000;display: none;"></div>' +

                                                          '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 19px; color: #000000;"></div>' +
                                                          '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:19px; color: #000000; word-break: break-word;"></div>' +
                                                      '</td>' +
                                                  '</tr>' +
                                              '</table>' +

                                               '<table class="js-right-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                  '<tr>' +
                                                      '<td width="35%" align="left" valign="top" style="padding-left:110px">' +
                                                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                              '<tr>' +
                                                                  '<td valign="top" class="js-agent-photo" align="right" style="position:absolute;"></td>' +
                                                              '</tr>' +
                                                          '</table>' +
                                                      '</td>' +
                                                      '<td class="js-font" align="left" style="padding-left:30px" valign="top">' +
                                                          '<div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; font-size: 19px; color:#000000;"></div>' +

                                                           '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 19px; color: #000000;display: none;"></div>' +

                                                          '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 19px; color: #000000;"></div>' +
                                                          '<div class="js-agent-email" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:19px; color: #000000; word-break: break-word;"></div>' +
                                                      '</td>' +
                                                  '</tr>' +
                                              '</table>' +
                                          '</td>' +
                                          '</tr>'+
 '                          </table>' +
 '                       </td>' +
 '                    </tr>' +
 '                 </table>' +
 '              </td>' +
 '           </tr>' +
'         </table>' +
 '       </td>' +
 '      </tr>' +
'    </table>' +
         // <!-- 2nd Page -->
    '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" align="center" bgcolor="#FFF" width="100%" height="1449" border="0" cellpadding="0" cellspacing="0">' + 
                    '<tr>'+
                      '<td align="center" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;padding-top:60px">'+
                          '<table border="0" cellpadding="0" cellspacing="0" height="1449" width="1124">'+
                              '<tr>'+
                                  '<td valign="middle" class="js-big-image js-drop-zone js-floor-plan" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                              '</tr>'+
                          '</table>'+
                        '</td>'+
                     '</tr>' +
                  '</table>' + 
// <!--2nd page end-->

      '</td>' +
        '</tr>' +
      '</table>' + 
    '</td>' +
  '</tr>' +
'</table>'
}