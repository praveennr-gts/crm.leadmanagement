var template = {                   
  "version": 1.2,                  //version 1.2 (REVIEW NEEDED)
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",     //1449px
    "page-width" : "8.63in",       //1124px
    "page-count" : 1
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
   //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
  "sections":[
     {
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 pic"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 Full 2 Small pic"},
                 { "id":0, "active":false , "class":"js-activate-suboption", "type":"image", "name":"1 Full 3 Small pic"},
                 { "id":3, "active":true, "class":"js-activate-suboption", "type":"image", "name":"4 pic square"}
              ]
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {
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
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [550, 1124, 230, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '4px 0 0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [550, 1124, 230, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 0 0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            var size = [784, 1124, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            //          H  , W   , h  , w 
            var size = ['', '', 390, 560]; 
            var images = me.renderImage(size);
            var options = {
              top:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0 2px 2px 0'},
                               {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0 0 2px 2px'}]
              },
              bottom: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '2px 2px 0 0'},
                                 {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '2px 0 0 2px'}]
                     }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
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
                //'<div class="js-add-info add-info">Add new</div>' +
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
              content += (x[i] != '' && x[i] != null) ? '<tr><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; padding:3px 10px;" width="50%">'+ y[i] +'</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000;word-break: break-word; padding:3px 2%;" width="48%">'+ x[i] + '</td></tr>' : '';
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
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

     // me.template.addAgentData(me);
      me.addCustomDetails(listingData);
      me.companyLogo(me.agentData, ".js-header-logo", "black", "250", "90px");

      //add property details
      var content = '';
      var x = ['MLS Number:', 'Bedrooms:', 'Bathroom:', 'Approx. SqFt:', 'Property Type:', 'Offered at:'];
      var y = [listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, listingData.DecodePropertyType, listingData.Price];

      for ( i=0; i < x.length; i++) {
       
         content += (y[i] != '' && y[i] != null) ? '<tr><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; padding:3px 10px;" width="50%">'+ x[i] +':</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000;word-break: break-word; padding:3px 2%;" width="48%">'+ y[i] +'</td></tr>' : '';   

      };

      main.find(".js-property-details").html(content);
  },
 "html": '<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
        '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr bgcolor="#FFFFFF">'+
                '<td valign="middle" style="padding: 5px 20px;">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; border:none; text-align:center;">'+
                       '<tr>'+
                          '<td valign="middle" width="100%" align="center" style="font-size: 70pt; color:#A8A8A8;">NEW ON THE MARKET'+
                          '</td>'+
                        '</tr>'+
                        '<tr>'+
                          '<td valign="middle" width="100%" align="center" style="font-size: 20pt; color:#4DB9D5;">'+
                            '<div edit-align="left" class="js-header-address"></div>'+
                          '</td>'+
                        '</tr>'+
                    '</table>'+
                '</td>'+
            '</tr>'+

            '<tr class="js-images">'+
                '<td valign="top" width="100%">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                            '<td class="js-drop-zone" height="390" width="560" style="padding:2px;">'+
                                '<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD">'+
                                  '<tr>'+
                                   '<td class="js-big-image" height="100%" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; ">'+
                                     'Drop image here'+
                                    '</td>'+
                                  '</tr>'+  
                                '</table>'+
                              '</td>'+  
                            '<td class="js-drop-zone" height="390" width="560" style="padding:2px;">'+
                                '<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD">'+
                                  '<tr>'+
                                   '<td class="js-big-image" height="100%" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; ">'+
                                     'Drop image here'+
                                    '</td>'+
                                  '</tr>'+  
                                '</table>'+
                              '</td>'+  
                        '</tr>'+
                        '<tr>'+
                            '<td class="js-drop-zone" height="390" width="560" style="padding:2px;">'+
                                '<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD">'+
                                  '<tr>'+
                                   '<td class="js-big-image" height="100%" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; ">'+
                                     'Drop image here'+
                                    '</td>'+
                                  '</tr>'+  
                                '</table>'+
                              '</td>'+  
                            '<td class="js-drop-zone" height="390" width="560" style="padding:2px;">'+
                                '<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD">'+
                                  '<tr>'+
                                   '<td class="js-big-image" height="100%" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; ">'+
                                     'Drop image here'+
                                    '</td>'+
                                  '</tr>'+  
                                '</table>'+
                              '</td>'+  
                        '</tr>'+
                    '</table>'+
                '</td>'+
            '</tr>'+

            '<tr class="js-text">'+
              '<td width="100%" valign="top">'+
                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                  '<tr>'+ 
                    
                    '<td width="70%" valign="top" style="padding:15px 30px; line-height: 18pt; font-size: 13pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; text-align:left;">' + 
                      '<div style="height:160px;" data-id="2" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                    '</td>'+

                    '<td width="30%" style="padding:10px">' +
                      '<table class="js-property-details js-edit-text edit-text" type="custom" width="100%" border="0" cellpadding="0" cellspacing="0" style="word-break: break-all">' +
                        //content goes here
                      '</table>' +
                    '</td>' +

                  '</tr>' + 
                '</table>' +
              '</td>' +
            '</tr>' +

            '<tr>' +
              '<td width="100%" valign="top">'+
                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                  '<tr>' +

                    '<td width="40%">'+
                      '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                        '<tr>' +
                          '<td class="js-left-agent" width="100%" style="padding-left:10px">' +
                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                              '<tr>' +
                                '<td align="left" class="js-agent-photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                '<td class="left" align="left" valign="top" width="auto" style="padding-left:6px">' +
                                    '<div class="js-agent-name" style="color:#4DB9D5; font-weight:bold; font-size: 17px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                    '<div  class="js-agent-title js-hidden-empty"  style="color:#333; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                    '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                    '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                    '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                '</td>' +
                              '</tr>' +
                            '</table>' + 
                          '</td>' + 
                         '</tr>' + 
                         '<tr>' +
                            '<td class="js-right-agent" width="100%" style="padding-left:10px">' +
                              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td align="left" class="js-agent-photo" valign="top" width="80" height="102" style="padding-right:10px;"></td>' +
                                  '<td class="left" align="left" valign="top" width="auto" style="padding-left:6px">' +
                                      '<div class="js-agent-name" style="color:#4DB9D5; font-weight:bold; font-size: 17px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                      '<div  class="js-agent-title js-hidden-empty"  style="color:#333; font-weight:bold; font-size: 15px; ont-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;display: none;"></div>'+
                                      '<div class="js-agent-phoneM" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                      '<div class="js-agent-phoneO" style="color: #333; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                      '<div class="js-agent-email" style="color: #333; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                  '</td>' +
                                '</tr>' +
                              '</table>' + 
                            '</td>' + 
                           '</tr>' + 
                          '</table>' +  
                        '</td>' + 

                        '<td width="60%" valign="top" style="padding: 20px 25px; font-size:7.8pt; text-align:left; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                               '<tr>' +
                                 '<td width="100%" valign="top"><span style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#6F6F71; font-size: 60px; font-weight: bold;">ASK</span><span style="color:#4DB9D5; font-size: 60px; font-weight: bold;">ELLIMAN</span></td>'+
                              '</tr>'+

                              '<tr>' +
                               '<td width="100%" valign="top">'+
                                '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                                 '<tr>' +
                                   '<td width="50%" align="left" valign="top"><span style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#6F6F71; font-size:20px; font-weight: bold;">ASK</span><span style="color:#4DB9D5; font-size: 20px; font-weight: bold;">ELLIMAN.COM</span></td>'+
                                   '<td width="50%" valign="top" class="js-header-logo" align="right"><span style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#6F6F71; font-size:20px; font-weight: bold;">ASK</span><span style="color:#4DB9D5; font-size: 20px; font-weight: bold;">ELLIMAN.COM</span></td>'+
                                '</tr>'+
                               '</table>' +  
                              '</td>'+ 
                             '</tr>'+

                              '<tr>'+
                               '<td width="100%" valign="top" style="padding:2px 0;">'+
                                 '©2016 Douglas Elliman Real Estate. All materials presented herein is intended for information purposed only.While,this information is believed to be correct, it is represented subject to errors,Omissions, changes or withdrawl without notice. All property information, including, but not limited to square footage, room count, number of bedrooms and the school district in property listings are deemed reliable, but should be verified by your own attorney, architect or zoning expert. '+
                                 '<img style="height: 7px; vertical-align: top; display: inline;" src="https://mc.rltools.com/assets/client/bhhs/images/equalHousing.gif" alt="" height="7" />'+
                                 'Equal Housing Oppurtunity.'+
                              '</td>' +
                             '</tr>' +
                           '<table>'+
                        '</td>' +

                 '</tr>' + 
              '<table>'+
            '</td>' + 
           '</tr>'+ 

        '</table>'+
      '</td>'+ 
    '</tr>'+
  '</table>'
}