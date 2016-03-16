//SIR Terrace Print Brouchure 2 Page
var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": true,
   "multipleagents": true,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "17.25in",   // resolution 130.2 px/in 2246 px x 1465 px
      "page-width" : "11.25in",
      "page-count" : 2
   },
   "wordsnumber": 225, 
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
                 { "id":0, "active":true, "class":"js-activate-suboption", "type":"image", "name":"2 pictures"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 picture"},
              ]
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
              "title":"source",
              "layouts":[
                 { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent 1"},
                 { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"listing agent 2"},
                 { "id":2, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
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

  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [490, 717, , ]; 
            var images = me.renderImage(size);
            var options = {
              images: [{ height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0],padding: '0 10px 0 0', containerwidth: '717' },
                       { height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1] + 1,padding: '0 0 0 10px', containerwidth: '718' }],
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [490, 1455, , ]; 
            var images = me.renderImage(size);
            var options = {
              images: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0],padding: '0', containerwidth: size[1] },
            };
            me.renderSection(section, "#imagelayout1", options, "image");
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
      me.companyLogo(me.agentData, ".js-header-logo", "white", "450px");

      //add title
      el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null)
       el.text(listingData.Address);

      //short desc
      el = main.find(".js-address-display");
      if (listingData.Address != '' && listingData.Address != null)
      el.text(listingData.AddrDisplay);

      //full address display
      el = main.find(".js-full-address");
      if (listingData.Address != '' && listingData.Address != null)
      el.text(listingData.AddressDisplay);
    
      el = main.find(".SqFeetInterior");
      if (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)
       el.text(listingData.SqFeetInteriorDisplay)
 
      el = main.find(".RealEstateTaxMonthly");
      if (listingData.tmk_data != '' && listingData.tmk_data != null)
      el.text(listingData.tmk_data)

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
      };

      //add property details
      var content = '';
      var x = ['Interior Sq. Footage', 'Property Size', 'Taxes', 'FHG Maintenance'];
      var y = [listingData.SqFeetInteriorDisplay, listingData.BathsCombined, listingData.TaxRollNumber, ""];

      for ( i=0; i < x.length; i++) {
        switch(x[i]) {
          case 'Interior Sq. Footage':
            units = 'sq. ft.';
          break;
          case 'Property Size':
            units = 'acres';
          break;
          default:
            units = '';
        };

         content += (y[i] != '' && y[i] != null) ? '<tr><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="30%">'+ x[i] +':</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;word-break: break-word;" width="68%">'+ y[i] + ' ' + units +'</td></tr>' : '';   

      };
      var html = '<table class="js-property-details js-edit-text edit-text" type="custom" width="100%" border="0" cellpadding="0" cellspacing="0" style="word-break: break-all">' +
                    content + '</table>';

      main.find(".js-property-details").replaceWith(html);
      me.newTextEditor(listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""), main.find($(".js-new-edit")));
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
              content += (x[i] != '' && x[i] != null) ? '<tr><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="30%">'+ y[i] +'</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;word-break: break-word;" width="68%">'+ x[i] + '</td></tr>' : '';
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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
    '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" align="center" width="1465" border="0" cellpadding="0" cellspacing="0">'+
                '<tr>'+
                    '<td>'+
                        //<!--1st page-->
                        '<table  class="js-multiple-page multiple-page"  page-number="0" active="true" width="1465" height="2246" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td valign="top">'+
                                    '<table align="center" border="0" cellpadding="0" cellspacing="0" width="1465" height="2246" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                        '<tr>'+
                                            '<td valign="top" height="550" style="padding:5px;">'+
                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                  '<tr class="js-images">'+
                                                      '<td class="js-small-image" width="727" style="padding: 0 10px 0 0;">'+
                                                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="490" width="100%">'+
                                                              '<tr>'+
                                                                  '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="717" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                                              '</tr>'+
                                                          '</table>'+
                                                      '</td>'+
                                                      '<td class="js-small-image" width="728" style="padding: 0 0 0 10px;">'+
                                                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="490" width="100%">'+
                                                              '<tr>'+
                                                                  '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="718" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                                              '</tr>'+
                                                          '</table>'+
                                                      '</td>'+
                                                  '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                      
                                        '<tr>'+
                                            '<td valign="top" height="80">'+
                                                '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                    '<tr>'+
                                                        '<td width="100%" valign="top" style="text-align: center; font-size: 26px; color: #626EA3; text-transform: uppercase; padding:0 10px; color:#626EA3">'+
                                                          '<div data-id="0" edit-align="center" class="js-address-display js-new-edit" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:1445px;"></div>' +
                                                        '</td>'+ 
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+

                                        '<tr>'+
                                            '<td valign="top" height="323" style="padding:0 70px;">'+
                                                '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                                                    '<tr>'+
                                                        '<td width="50%" valign="top" style="padding:0 10px 0 20px; color: #000; text-align:justify; font-size:15px;">'+
                                                          '<div data-id="1" edit-align="center" type="property-description" words="120" wpl="11" class="js-new-edit"></div>' + 
                                                        '</td>'+
                                                        '<td width="50%" valign="top" style="padding:0 20px 0 10px; color: #000; text-align:justify; font-size:15px;">'+
                                                          '<div data-id="2" edit-align="center" type="property-description" words="120" wpl="11" class="js-new-edit"></div>' + 
                                                        '</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                      
                                        '<tr>'+
                                            '<td valign="top" height="170" style="padding:40px 0">'+
                                                '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                    '<tr>'+
                                                        '<td width="100%" valign="top" style="text-align: center; font-size: 26px; color: #626EA3; padding:0 10px; color:#626EA3; font-family:&#39;Palatino Linotype&#39;, &#39;Book Antiqua&#39;, Palatino, serif; font-style: italic;">'+
                                                          '<div data-id="3" edit-align="center" class="js-property-address js-new-edit" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:1445px;"></div>' +
                                                        '</td>'+ 
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+

                                        '<tr>'+
                                            '<td valign="top" height="450">'+
                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="">'+
                                                  '<tr>'+
                                                      '<td valign="top">'+
                                                          '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                                              '<tr>'+
                                                                  '<td class="js-small-image" width="492" style="padding: 0;">'+
                                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="450" width="100%">'+
                                                                          '<tr>'+
                                                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="482" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                                                          '</tr>'+
                                                                      '</table>'+
                                                                  '</td>'+
                                                                  '<td class="js-small-image" width="481" style="padding: 0 10px;">'+
                                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="450" width="100%">'+
                                                                          '<tr>'+
                                                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="481" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                                                          '</tr>'+
                                                                      '</table>'+
                                                                  '</td>'+
                                                                  '<td class="js-small-image" width="492" style="padding: 0;">'+
                                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="450" width="100%">'+
                                                                          '<tr>'+
                                                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="482" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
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
                                          '<td valign="top" height="150" style="padding: 80px 0 20px">'+
                                            '<table width="100%" bgcolor="#FFF" align="center" border="0" cellpadding="0" cellspacing="0" style="font-size:22px;color:#626EA3;margin-bottom:3px; margin-top:5px;">'+
                                              '<tr>'+
                                                '<td width="100%" valign="top" style="text-align:center;padding:0 10px;color:#626EA3">'+
                                                  '<div data-id="4" edit-align="center" class="js-new-edit" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:1445px;">FOREST HILLS GARDENS</div>' +
                                                '</td>'+ 
                                              '</tr>'+
                                            '</table>'+
                                          '</td>'+
                                        '</tr>'+

                                        '<tr>'+
                                          '<td valign="top" style="padding:0 30px;">'+
                                            '<table align="left" border="0" cellpadding="10" cellspacing="10" width="100%" style="color:#000; text-align:justify">'+
                                              '<tr>'+
                                                '<td valign="top" width="442" style="color: #000; padding:0px 40px 0; font-size:16px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                                  '<div data-id="5" edit-align="center" words="140" wpl="8" type="other" class="js-new-edit">When entering through the arches in Station Square you walk across cobbled stone streets into a turn of the century village, known as Forest Hills Gardens, with old English styled lamp posts, well kept gardens and English Tudor and Colonial homes. Architecturally, these homes have a distinctive charm, which has been preserved by covenants agreed upon by residents of the community. These guidelines are designed to preserve the beauty and uniqueness of the area. As a result, Forest Hills Gardens and its surrounding neighborhoods have continued to be one of the most stable and beautiful communities in the United States with homes of full masonry construction and red tile roofs, planned to combine a timeless beauty with structural integrity &amp; stability.</div>' + 
                                                '</td>'+
                                                '<td valign="top" width="441" style="color: #000; padding: 0; font-size:16px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                                  '<div data-id="6" edit-align="center" words="140" wpl="8" type="other" class="js-new-edit">Forest Hills Gardens is a unique historic community of curving streets and private parks with gracious homes built according to strict architectural standards in classic Tudor and Colonial style. Designed by architect, Grosvenor Atterbury, and landscape architect, Frederick Law Olmsted, Jr., the community was built by the Russell Sage Foundation as a bold experiment in city planning and one of the country’s first planned communities. Embraced by an arc of forested parkland, it is replete with golf courses, horseback riding and other recreational opportunities. As home to the renowned West Side Tennis Club, Forest Hills offers its residents a country club setting complete with world class tennis facilities, an Olympic sized pool &amp; dining overlooking grass courts and the iconic West Side Tennis Club Stadium.</div>' + 
                                                '</td>'+
                                                '<td valign="top" width="442" style="color: #000; padding:0 0 0 40px; font-size:16px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                                  '<div data-id="7" edit-align="center" words="80" wpl="8" type="other" class="js-new-edit">Forest Hills Gardens combines the best of urban &amp; suburban living! Situated only thirteen minutes by commuter rail from mid-town Manhattan it remains today a privately incorporated village and the only residential area within New York City offering estate quality homes within a verdant, suburban-like setting. The combination of these two factors is what makes Forest Hills Gardens an ideal community in which to live and raise a family.</div>' + 
                                                  '<div data-id="8" edit-align="center" words="30" wpl="5" type="other" class="js-new-edit" style="text-align:center; color:#626EA3; font-size:25px; margin-top:40px; font-family:&#39;Palatino Linotype&#39;, &#39;Book Antiqua&#39;, Palatino, serif; font-style: italic;">Terrace Sotheby&#8217;s International Realty, located in Station Square, has a long established family tradition serving our community and its real estate needs</div>' + 
                                                '</td>'+
                                              '</tr>'+
                                            '</table>'+
                                          '</td>'+
                                        '</tr>'+
                                      '</table>'+
                                  '</td>'+
                               '</tr>'+

                            '</table>'+

                        //<!--2nd page-->
                        '<table  class="js-multiple-page multiple-page"  page-number="1" width="1465" height="2246" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr width="100%">'+
                                '<td width="100%" valign="top">'+
                                //3rd section - height should be 1123px
                                  '<table align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0" class="rotate" style=" background-color:#FFF; width:100%; -moz-transform: rotate(180deg); -webkit-transform: rotate(180deg); -ms-transform: rotate(180deg);-o-transform: rotate(180deg); transform: rotate(180deg);">' + 
                                      '<tr height="953" width="100%" >'+
                                        '<td valign="top" width="100%">'+
                                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                '<tr>'+
                                                  '<td valign="top" width="733" style="padding:40px;">'+
                                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+

                                                        '<tr>' +
                                                          '<td style="padding-bottom:40px; font-size:22px; color:#626EA3; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' + 
                                                            '<div data-id="9" edit-align="left" class="js-address-display js-new-edit" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:600px;"></div>' +
                                                          '</td>' +
                                                        '</tr>' +

                                                        '<tr>' +
                                                          '<td width="100%" valign="top" style="padding-bottom:60px; font-size: 17px; line-height: 22px; color:#000;">'+
                                                            '<div data-id="10" edit-align="center" type="property-description" words="70" wpl="11" class="js-new-edit"></div>' + 
                                                          '</td>'+
                                                        '</tr>'+

                                                        '<tr>' +
                                                          '<td class="js-full-address" style="text-transform:uppercase; padding-bottom:40px; font-size:25px; color:#000; font-family:&#39;Palatino Linotype&#39;, &#39;Book Antiqua&#39;, Palatino, serif;"></td>' +
                                                        '</tr>' +
 
                                                        '<tr><td style="padding:40px 0; border-top:1px solid #000; border-bottom:1px solid #000;">' +
                                                          '<table class="js-property-details" width="100%" border="0" cellpadding="0" cellspacing="0" style="word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">' +
                                                            //content goes here
                                                          '</table>' +
                                                        '</tr></td>' +

                                                        //agent information
                                                        '<tr>' +
                                                          '<td style="padding-top:40px;">' +
                                                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                              '<tr>'+
                                                                '<td style="padding-right:5px;" class="js-agent-photo"></td>' +
                                                                '<td>'+
                                                                  '<div class="js-agent-name" valign="top" style="padding-top:10px; color:#000; font-size:18px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                                                  '<div class="js-agent-address" valign="top" style="color:#000; font-size:18px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                                                  '<div class="js-agent-url" valign="top" style="color:#626EA3; font-size:18px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                                                  '<div class="js-agent-phoneO" valign="top" style="padding-top:10px; color:#626EA3; font-size:18px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                                                '</td>'+
                                                              '</tr>'+
                                                            '</table>'+
                                                          '</td>' +
                                                        '</tr>' +
                                                      '</table>' +
                                                  '</td>'+
                                                  //right image 
                                                  '<td class="js-small-image" width="732" height="953" style="padding: 0;">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="953" width="100%">'+
                                                          '<tr>'+
                                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="732" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                                          '</tr>'+
                                                      '</table>'+
                                                  '</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                      '</tr>'+

                                      '<tr height="170" width="100%" class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                                        '<td valign="middle" style="padding: 0px 25px;">'+
                                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                                '<tr style="font-size:15px;">'+
                                                  '<td align="left" width="50%">'+
                                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                                      '<tr>'+
                                                        '<td valign="middle" width="100%" align="left" style="font-size:12px; border:none; color:#FFFFFF; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">Sotheby’s International Realty and the Sotheby’s International Realty logo are registered (or unregistered) service marks used with permission. Sotheby’s International Realty Affiliates LLC fully supports the principles of the Fair Housing Act and the Equal Opportunity Act. Each Office Is Independently Owned And Operated. If your property is listed with a real estate broker, please disregard. It is not our intention to solicit the offerings of other real estate brokers. We are happy to work with them and cooperate fully.</td>'+
                                                      '</tr>'+
                                                     '</table>'+
                                                   '</td>'+

                                                    '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                                    '</td>'+

                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                    '</tr>'+

                                  '</table>'+
                                //4th section - height should be 725px
                                '<table style="background-color:#FFF" align="center" bgcolor="#FFF" width="1465" border="0" cellpadding="0" cellspacing="0">' + 
                                  '<tr>'+
                                    '<td class="js-small-image" width="1465" height="973" style="padding: 0;">'+
                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="973" width="100%">'+
                                        '<tr>'+
                                          '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="973" width="100%" style="color:#FFFFFF; font-size:19px;">Drop image here</td>'+
                                        '</tr>'+
                                      '</table>'+
                                    '</td>'+
                                  '</tr>'+

                                  '<tr height="150" width="100%" class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                                    '<td valign="middle" style="padding: 0px 25px;">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                        '<tr style="font-size:15px;">'+
                                          '<td align="left" width="60%">'+
                                            '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                                '<tr>' +
                                                  '<td valign="middle" width="100%" align="left" style="font-size:30px;border:none;color:#FFFFFF; text-transform: uppercase;">' +
                                                    '<div data-id="12" edit-align="left" class="js-new-edit js-address-display" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:800px;"></div>' +
                                                  '</td>' +
                                                '</tr>' +
                                                '<tr>' +
                                                  '<td valign="middle" width="100%" align="left" style="font-size:30px;border:none; color: rgba(255, 255, 255, 0.5);">' +
                                                    '<div data-id="13" edit-align="left" class="js-new-edit js-property-address" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:800px;"></div>' +
                                                  '</td>' +
                                                '</tr>' +
                                             '</table>'+
                                           '</td>'+
                                            '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                            '</td>'+
                                        '</tr>'+
                                      '</table>'+
                                    '</td>'+
                                  '</tr>'+

                                '</table>'+
                                //<!--2.2-->
                              '</td>'+
                          '</tr>'+
                      '</table>'+
                       //<!--2st page-->

                    '</td>'+
                '</tr>'+
            '</table>'+
        '</td>'+
    '</tr>'+
'</table>'
}