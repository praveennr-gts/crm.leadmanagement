var template = {                   //Listing announcement
  "version": 1.2,                  //version 1.2
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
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
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"4 pic horiz."},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 pic horiz."},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"image", "name":"1 pic"},
               { "id":3, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 pic vert."},
               { "id":4, "active":false, "class":"js-activate-suboption", "type":"image", "name":"4 pic vert."},
               { "id":5, "active":false, "class":"js-activate-suboption", "type":"image", "name":"4 pic square"}
            ]
         }
      ]
   },
   {
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"full width column"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"column & bulleted list"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"text", "name":"bulleted list"}
            ]
         }
      ]
   },
   {
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"one agent"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent simple"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"2 agents"},
               { "id":3, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"2 agents simple"},
               { "id":4, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"3 agents"},
               { "id":5, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"3 agents simple"}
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
  changeTextLayout : function(layout, documentType, me) {
    var section = me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
            var options = {
               text0:  {id: 2, text: me.getEditorText({id: 2, words: 1000}), words: 1000, wordsPerLine: 20, }
            }; 
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
            var options = {
               text1: {id: 2, text: me.getEditorText({id: 2, words: 1000}), words: 1000 , wordsPerLine: 12},
               text2: {id: 4, text: me.getEditorText({id: 4, words: 1000}), words: 1000 , wordsPerLine: 3 }
            };
            me.renderSection(section, "#textlayout2", options, "text");
      break;
      case "2":
            var options = {
               text0: {id: 5, text: me.getEditorText({id: 5, words: 1000}), words: 1000 , wordsPerLine: 5 }
            };
            me.renderSection(section, "#textlayout3", options, "text");
      break;
    }
  },
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [450, 700, 200, 230]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3] + 1, url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3],     url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3] + 1, url: images[3], urlO: me.cachedImages[3], padding: '4px 0   0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [450, 700, 200, 348]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 0   0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            var size = [654, 700, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            var size = [654, 348, 325, 348]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 2px 4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '2px 0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "4":
            //          H  , W   , h  , w 
            var size = [654, 370, 214, 326]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2] + 1, width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 0   4px'},
                                {height: size[2] + 1, width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '5px 0 5px 4px'},
                                {height: size[2],     width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '0   0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "5":
            //          H  , W   , h  , w 
            var size = ['', '', 325, 348]; 
            var images = me.renderImage(size);
            var options = {
              left:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0   2px 2px   0'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '2px 2px 0     0'}]
                     },
              right: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '0   0   2px   2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '2px 0   0     2px'}]
                     }
            };
            me.renderSection(section, "#imagelayout3", options);
        break;
    }
  },
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

      //Todo this for CLM-2036
      el = main.find(".js-property-address1");
      el.text(listingData.Address+ ', ' +listingData.AddrCity+ ', '+ listingData.AddrStateAbbr + ' '+listingData.AddrZip);


      me.template.addAgentData(me);
      me.addCustomDetails(listingData);
      me.companyLogo(me.agentData, ".js-header-logo", "white", "224");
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

    var options = {
       sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                          image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(100, 112, d[0].AgentPhoto, false), 
                          containerwidth: "100%",
                          imagecontainerheight: 120,
                          imagecontainerwidth: 100,
                          width: 100 }, 
                  right: false }
    }; 
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-agents:visible");
    var d = (me.agentDataCustom != undefined && me.agentDataCustom!= '') ? me.agentDataCustom : me.agentData;
    switch (layout) {
        case "0":
          var options = {
           sections: {left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                              image: me.generateImage(100, 112, d[0].AgentPhoto, false) ,
                              containerwidth: "100%",
                              imagecontainerheight: 120,
                              imagecontainerwidth: 100,
                              width: 100 }, 
                      right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "1":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                                   image: false, 
                                   containerwidth: "100%"}, 
                           right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "2":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail, 
                                  image: me.generateImage(100, 112, d[0].AgentPhoto, false), 
                                  containerwidth: "50%",
                                  imagecontainerheight: 120,
                                  imagecontainerwidth: 100,
                                  width: 100 }, 
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                                  image: me.generateImage(100, 112, d[1].AgentPhoto, false), 
                                  containerwidth: "50%",
                                  imagecontainerheight: 120,
                                  imagecontainerwidth: 100,
                                  width: 100 }}, 
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "3":
          var options = {
               sections: { left: { name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                                  image: false, 
                                  containerwidth: "50%"}, 
                           right: { name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                                  image: false, 
                                  containerwidth: "50%"}}
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case "4":
          var options = {
           sections: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                       image: me.generateImage(80, 97, d[0].AgentPhoto, false), 
                       containerwidth: "33%",
                       imagecontainerheight: 100,
                       imagecontainerwidth: 80,
                       width: 80 },
                      {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                       image: me.generateImage(80, 97, d[1].AgentPhoto, false), 
                       containerwidth: "33%",
                       imagecontainerheight: 100,
                       imagecontainerwidth: 80,
                       width: 80 },
                      {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail,
                       image: me.generateImage(80, 97, d[2].AgentPhoto, false), 
                       containerwidth: "33%",
                       imagecontainerheight: 100,
                       imagecontainerwidth: 80,
                       width: 80 }]
          }; 
          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
        case "5":
          var options = {
           sections: { left: [{name:  d[0].AgentName, phone: d[0].AgentPhonePrimary.replace(/\+1/g,""), title: d[0].AgentTitle, email: d[0].AgentEmail,
                              image: false, 
                              containerwidth: "33%"},
                             {name:  d[1].AgentName, phone: d[1].AgentPhonePrimary.replace(/\+1/g,""), title: d[1].AgentTitle, email: d[1].AgentEmail,
                              image: false, 
                              containerwidth: "33%"},
                             {name:  d[2].AgentName, phone: d[2].AgentPhonePrimary.replace(/\+1/g,""), title: d[2].AgentTitle, email: d[2].AgentEmail,
                              image: false, 
                              containerwidth: "33%"}], 
                       right: false }
          }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
  },
  "html": '<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
        '<table bgcolor="#FFF" class="js-main-container" width="700" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                '<td valign="middle" style="padding: 20px 30px;">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr style="font-size:14px;">'+
                          '<td align="left" width="65%">'+
                            '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                              '<tr>'+
                                '<td valign="middle" width="100%" align="left" style="font-size: 18px; font-family: Verdana, Geneva, sans-serif; border:none;color:#FFFFFF;">'+
                                  '<div edit-align="left" data-id="6" words="14" wpl="7" type="other" class="js-property-address1 js-new-edit"></div>'+
                                '</td>' +
                              '</tr>'+
                             '</table>'+
                          '</td>'+
                          '<td class="js-header-logo" valign="middle" width="35%" align="right" style="border:none;color:#FFFFFF;">'+
                          '</td>'+
                        '</tr>'+
                    '</table>'+
                '</td>'+
            '</tr>'+

            '<tr class="js-images">'+
                '<td valign="top">'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                            '<td class="js-drop-zone js-big-image" height="450" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                'Drop image here'+
                            '</td>'+
                        '</tr>'+
                        '<tr>'+
                            '<td valign="top">'+
                                '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                    '<tr>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="200" width="100%">'+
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

            '<tr>'+ 
                '<td width="100%" style="vertical-align:top; padding:0 0px;">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="60%" style="color: #002B5E; font-weight:500; font-size: 18px; font-family: Verdana, Geneva, sans-serif; padding: 10px 0 0 0;" valign="right">'+ 
                        '<div data-id="0" edit-align="left" class="js-property-address1 js-new-edit"></div>' +

                      '</td>'+ 
                      '<td valign="top" width="40%" style="color: #002B5E; font-weight:500; font-size: 18px; font-family: Verdana, Geneva, sans-serif; padding: 10px 0 0 0;" valign="right" align="right">' + 
                        '<div data-id="1" edit-align="right" class="js-property-price js-new-edit"></div>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+

            '<tr class="js-text">'+
              '<td width="100%">'+
                '<table border="0" cellpadding="0" cellspacing="0">'+
                  '<tr>'+ 
                    '<td width="100%" valign="top" style="padding:15px 0px; line-height: 16px; font-size: 14px; font-family: Verdana, Geneva, sans-serif; color: rgb(0, 43, 94); text-align:left;">' + 
                      '<div data-id="2" type="property-description" words="1000" wpl="20" class="js-new-edit"></div>' + 
                    '</td>'+
                  '</tr>' + 
                '</table>' +
              '</td>' +
            '</tr>' +

            '<tr>' +
              '<td style="vertical-align:top; padding:0 0px;" width="100%">' +
                '<div data-id="3" edit-align="left" class="js-new-edit" style="color: #002B5E; font-size: 16px; font-family: Verdana, Geneva, sans-serif;">www.deckerbullocksir.com</div>' + 
              '</td>' +
            '</tr>' +

            '<tr class="js-agents"></tr>'+

            '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF;">'+
                '<td valign="top" style="padding: 20px 25px; font-size:10px; text-align:left; font-family: Verdana, Geneva, sans-serif;">This material is based upon information which we consider reliable, but ­because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. ©MMXVI Sotheby’s ­International Realty Affiliates LLC. An Equal Housing Opportunity Company. Each Office is Independently Owned and Operated.</td>' +
            '</tr>'+
          '</table>'+
      '</td>'+ 
    '</tr>'+
  '</table>'
}