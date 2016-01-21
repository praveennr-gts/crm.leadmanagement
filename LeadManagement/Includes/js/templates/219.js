var template = {
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
  "multipleagents": true,         // for layouts with multiple agents (value: true or false)
  "newtypemenu": true,            // use of another method to generate the menu
    //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
   "wordsnumber": 65,
  sections:[
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
             "layouts":[
            {
               "id":0,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Default Image"
            },
            {
               "id":1,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Using Shape - #1"
            },
            {
               "id":2,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Using Shape - #2"
            },
            {
               "id":3,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Using Shape - #3"
            },
            {
               "id":4,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Ultra Clean - #1"
            },
            {
               "id":5,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Ultra Clean - #2"
            },
            {
               "id":6,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Solid Color - Gray"
            },
            {
               "id":7,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Solid Color - Cyan"
            },
            {
               "id":8,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Solid Color - Magenta"
            },
            {
               "id":9,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Cutouts - Cyan"
            },
            {
               "id":10,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"Cutouts - Gray"
            },{
               "id":11,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"OpenHouse"
            },{
               "id":12,
                "class":"js-activate-suboption", 
                "type":"header",
               "name":"JustListed"
            }                                                                                       
         ],
           }
        ]
     },
     {
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true,  "class":"js-activate-suboption", "type":"image", "name":"1 pic"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 Full 2 Small img"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 Full 3 Small img"},
                 { "id":3, "active":false, "class":"js-activate-suboption", "type":"image", "name":"4 img square"}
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
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"one agent"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"2 agents"},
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
     {//theme
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     }
  ],
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            var size = [484, 560, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [306, 560, 174, 278]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[2], urlO: me.cachedImages[2], padding: '4px 0 0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            //          H  , W   , h  , w 
            var size = [370, 560, 110, 184]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3] , containerwidth: size[3] + 2, url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3] , containerwidth: size[3] + 4, url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3] , containerwidth: size[3] + 2, url: images[3], urlO: me.cachedImages[3], padding: '4px 0 0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            //          H , W , h  , w 
            var size = ['', '', 240, 278]; 
            var images = me.renderImage(size);
            var options = {
              top:  { images: [{height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[0], urlO: me.cachedImages[0], padding: '0 2px 2px 0'},
                               {height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[1], urlO: me.cachedImages[1], padding: '0 0 2px 2px'}]
              },
              bottom: { images: [{height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[2], urlO: me.cachedImages[2], padding: '2px 2px 0 0'},
                                 {height: size[2], width: size[3], containerwidth: size[3] + 2, url: images[3], urlO: me.cachedImages[3], padding: '2px 0 0 2px'}]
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
              content += (x[i] != '' && x[i] != null) ? '<tr><td style="text-align:left; color: #555555; font-family: Arial, Geneva, sans-serif; font-size:12px; padding:3px 10px 7px;" width="50%">'+ y[i] +'</td><td style="text-align:left; font-family: Arial, Geneva, sans-serif; font-size:12px; color: #555555; word-break: break-word; padding:3px 10px 7px;" width="48%">'+ x[i] + '</td></tr>' : '';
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

      me.addCustomDetails(listingData);
      me.newTextEditor(listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""), main.find($(".js-new-edit")));

      //add property details
      var content = '';
      var x = ['MLS Number:', 'Bedrooms:', 'Bathroom:', 'Approx. SqFt:', 'Property Type:', 'Offered at:'];
      var y = [listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, listingData.DecodePropertyType, listingData.Price];

      for ( i=0; i < x.length; i++) {
       
         content += (y[i] != '' && y[i] != null) ? '<tr><td style="text-align:left; color:#555555; font-family: Arial, Geneva, sans-serif; font-size: 12px; padding:3px 10px 7px; font-weight:bold;" width="50%">'+ x[i] +'</td><td style="text-align:left; font-family: Arial, Geneva, sans-serif; font-size: 12px; word-break: break-word; padding:3px 10px 7px; color:#555555;font-weight:bold;" width="48%">'+ y[i] +'</td></tr>' : '';   

      };

      main.find(".js-property-details").html(content);

      //compare and check the agent to make the logged user 
      //add it last in the adddata
      //me.checkAgentData(me.template.multipleagents);
      me.template.addAgentData(me);

     // me.template.changeImageLayout("2", me.template.documentType, me);
  },

    changeHeaderLayout: function(layout, documentType){
        var img = $(".js-header-logo:visible img");

        var headerImgs = [
          "https://s3.amazonaws.com/gtsmedia/[3f7ec1ce-343d-490a-80ff-aa1b877b7efb]newonthemarket_bhhsnj.png",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-2.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-3.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-UltraClean-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-UltraClean-2.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Gray.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Cyan.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Magenta.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Solid-Cutout-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Solid-Cutout-2.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/openhouse_header.png",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/justlisted_header.png",
        ];

        var src = headerImgs[0];

        try
        {
          src = headerImgs[parseInt(layout)];
        }catch(ex)
        {
          console.log("headerImgs index - out of bound");
        }

        img.attr("src", src);        
    },
    addAgentData : function (me) {
	    var section = me.modal.find(".js-agents:visible");
	    //use as default the listing agent data (if that is available)
	    //we should add options to let the user choose which agent info to select
	    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : [me.agentData];
	    var n = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? d.length *2 : d.length, i;

	    var el = me.modal.find(".js-activate-suboption[element='agent']");
	    //based on the number of agents we hide the unavailable options
	    for (i = 0; i < el.length; i++){
	      if (i >= n){
	        $(el[i]).hide();
	      }
	    };

		var w = 65, h = 73;
	    var options = {
	       sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
	                          image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(w, h, d[0].AgentPhoto, false, true), 
	                          containerwidth: "100%",
	                          imagecontainerheight: h,
	                          imagecontainerwidth: w,
	                          width: w }, 
	                  right: false }
	    }; 
	    me.renderSection(section, "#agentlayout1", options, "agent");
    },
    changeAgentLayout : function (layout, documentType, me) {
	    var section = me.modal.find(".js-agents:visible");
	    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : me.agentData;
	    var w = 65, h = 73;
	    switch (layout) {
	        case "0":
	          var options = {
	           sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
	                              image: me.generateImage(w, h, d[0].AgentPhoto, false, true),
	                              containerwidth: "100%",
	                              imagecontainerheight: h,
	                              imagecontainerwidth: w,
	                              width: w }, 
	                      right: false }
	          }; 
	          me.renderSection(section, "#agentlayout1", options, "agent");
	        break;
	        case "1":
	          var options = {
	               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, 
	                                  image: me.generateImage(w, h, d[0].AgentPhoto, false, true), 
	                                  containerwidth: "50%",
	                                  imagecontainerheight: h,
	                                  imagecontainerwidth: w,
	                                  width: w }, 
	                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
	                                  image: me.generateImage(w, h, d[1].AgentPhoto, false, true), 
	                                  containerwidth: "50%",
	                                  imagecontainerheight: h,
	                                  imagecontainerwidth: w,
	                                  width: w }}, 
	          }; 
	          me.renderSection(section, "#agentlayout1", options, "agent");
	        break;
	    }
  },
 "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
  '<tr>'+
    '<td>'+ 
      '<table bgcolor="#FFFFFF" border="0" cellspacing="0" cellpadding="0" width="600" align="center" style="background-color:#FFFFFF; margin:auto;">'+
        '<tr>' + 
          '<td style="padding:0 20px;">' +
            '<table border="0" cellspacing="0" cellpadding="0">' +
              '<tr>' +
                '<td>'+ 
                    '<table border="0" cellspacing="0" cellpadding="0" width="100%">'+

            					'<tr bgcolor="#FFFFFF">'+
            						'<td valign="middle" >'+
            							'<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family: Arial, Geneva, sans-serif; border:none; text-align:center;">'+
            								'<tr>'+
            									'<td class="js-header-logo" style="padding-top:15px;"><img src="https://s3.amazonaws.com/gtsmedia/[3f7ec1ce-343d-490a-80ff-aa1b877b7efb]newonthemarket_bhhsnj.png" alt="NewOnTheMarket.png" width="100%" />'+
            									'</td>'+
            								'</tr>'+
            								'<tr>'+
            									'<td valign="middle" width="100%" align="center" style="padding-top: 8px; padding-bottom: 15px; font-size: 14pt; color: #4DB9D5; text-transform: uppercase; font-weight: bold; font-family: Arial, Geneva, sans-serif;">'+
            										'<div class="js-header-address"></div>'+
            									'</td>'+
            								'</tr>'+
            							'</table>'+
            						'</td>'+
            					'</tr>'+

                      '<tr class="js-images">'+
                          '<td valign="top" width="100%">'+
                              '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                  '<tr>'+
            						'<td class="js-drop-zone js-big-image" height="464" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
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

                      '<td width="50%" valign="top" style="padding:15px 20px 5px 0px; color:#707070; font-size: 12px; font-family: Arial, Geneva, sans-serif; text-align:left;">' + 
                        '<div data-id="2" type="property-description" words="65" wpl="5" class="js-new-edit"></div>' + 
                      '</td>'+

                      '<td valign="top" width="50%" style="padding:15px 0px 5px 20px;">' +
                        '<table class="js-property-details js-edit-text edit-text" type="custom" width="100%" border="0" cellpadding="0" cellspacing="0" style="word-break: break-all">' +
                          //content goes here
                        '</table>' +
                      '</td>' +

                    '</tr>' + 
                  '</table>' +
                '</td>' +
              '</tr>' +

              '<tr class="js-agents"></tr>'+

              '<tr>'+
              	'<td width="100%" valign="top" style="padding:5px 0;">'+
              		'<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
              			'<tr>' +
              				'<td width="100%" valign="top" style="padding-bottom:20px;">'+
              					'<img src="https://xcelerate-us.s3.amazonaws.com/assets/douglaselliman/DE_footer.jpg" alt="footer-logo" width="100%" />'+
              				'</td>'+
              			'</tr>'+
              		'<table>'+
              	'</td>' +
              '</tr>'+ 
            '</table>' +
          '</td>' +
        '<tr>' +
      '</table>'+
    '</td>'+ 
  '</tr>'+
'</table>'
}