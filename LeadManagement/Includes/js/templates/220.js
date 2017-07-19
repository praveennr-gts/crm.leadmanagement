var template = {
  "version": 1.2,
  "documenttype": "newsletter",
  "templayouts": {
      "agent": 0,
      "text": 0
  },
  "imageasbackground": false,
  "multipleagents": false, // for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "wordsnumber": 200,
  "compatibleWithPM2": true, 
  "menu": {
      "header":{
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"logo right"},
            {"id":1, "active":false, "name":"logo left"}
          ]
        }
      },
      "image": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"2 images"},
          {"id":1, "active":false, "name":"4 images"}
        ]
      },
      "text": false,
      "agent": {
          "active": false,
          "layout": {
              "options": [{
                  "id": 0,
                  "active": true,
                  "name": "two agents"
              }, {
                  "id": 1,
                  "active": false,
                  "name": "one agent"
              }]
          },
          "content": {
              "options": [{
                  "id": 0,
                  "active": true,
                  "name": "Headshot"
              }, {
                  "id": 1,
                  "active": false,
                  "name": "Text-only"
              }]
          },
          "source": {
              "options": [{
                  "id": 0,
                  "active": true,
                  "name": "listing agent"
              }, {
                  "id": 1,
                  "active": false,
                  "name": "current agent"
              }]
          }
      },
      "footer": false,
      "theme": false,
      "page": false
  },
  changeHeaderLayout: function(layout, documentType, selector) {
      var title = $(".js-header-title:visible"),
        logo = $(".js-header-logonew:visible");
        var main = selector;

    switch (layout) {
        case "0":
            logo.before(title);
            logo.attr("align", "right");
            main.find($(".js-header-logonew")).css('text-align','center');
             main.find($(".js-header-title")).css('text-align','left');
            break;
        case "1":
            title.before(logo);
            logo.attr("align", "left");
            main.find($(".js-header-logonew")).css('text-align','center');
             main.find($(".js-header-title")).css('text-align','right');
            break;
      }
  },
  addData: function(generateBrochure, data, selector) {
      var me = generateBrochure;

      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = selector;
      var el = undefined;

      //add logo
      me.companyLogo(me.agentData, ".js-header-logo", "white", "350");

      //add title
      el = main.find(".js-empty-this");
      var html = '';
      var br = '<br><br><br>';
      var x = [listingData.AddrCity, listingData.AddrDisplay, listingData.BathsCombined, listingData.Bedroom];
      for (i = 0; i < x.length; i++) {
          if (x[i] != '' && x[i] != null) {
              if (i < 2) html += x[i] + br;
              if (i == 2) html += x[i + 1] + ' Bed / ' + x[i] + ' Bath';
          }
      }
      el.append(html);

      
      el = main.find(".Neighborhood");
      (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text(listingData.Neighborhood): el.remove();

      el = main.find(".city");
      (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity): el.remove();

      el = main.find(".state");
      (listingData.AddrState != '' && listingData.AddrState != null) ? el.html('&nbsp;&nbsp;' + listingData.AddrState ).css('border-left','1px solid #A2ABB2'): el.html('&nbsp;&nbsp;' +listingData.AddrStateAbbr).css('border-left','1px solid #A2ABB2');

      el = main.find(".address");
      (listingData.Address != '' && listingData.Address != null) ? el.html(listingData.Address).css('border-right','0px solid #A2ABB2'): el.remove();

      // el.text(listingData.AddrState): el.text(listingData.AddrStateAbbr);

      el = main.find(".js-property-price");
      if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price).css('font-size', '24px');

      el = main.find(".mls");
      (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS).css('font-size', '18px'): el.remove();

      el = main.find(".js-property-bath");
      if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.html(listingData.BathsCombined + '<br><span style="font-size:13px"> BATHS</span>');

      el = main.find(".js-property-bed");
      if (listingData.Bedroom != '' && listingData.Bedroom != null) el.html(listingData.Bedroom + '<br><span style="font-size:13px"> BEDS</span>');

      el = main.find(".sqft");
      var sqftvalue1 = listingData.SqFeetInteriorDisplay.split('.');
      var sqftvalue = sqftvalue1[0];
      sqftvalue = parseInt(sqftvalue).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
      (sqftvalue != '' && sqftvalue != null) ? el.html(sqftvalue + ' <br><span style="font-size:13px"> LIVING SQ FT</span>'): el.remove();
      

      el = main.find(".js-land-sqft");
      var LotSizeDisp = listingData.LotSizeDisplay;
      var lotSize = parseInt(LotSizeDisp).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
      var lotSize1 = parseInt(LotSizeDisp * 43560).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

      if (lotSize < 1) {

          (LotSizeDisp != '' && LotSizeDisp != null) ? el.html(lotSize1 + '<br><span style="font-size:13px">  LAND SQ FT</span>'): el.remove();

      } else {

          (LotSizeDisp != '' && LotSizeDisp != null) ? el.html(lotSize + '<br><span style="font-size:13px">  LAND SQ FT</span>'): el.remove();
      }

      //add property description
      if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
          var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
          me.flyerContent.propertyDetail = data;
          main.find($(".js-property-description")).html('<div>' + me.limitWords(data, me.template.wordsnumber) + '</div>');
      };

      me.template.addAgentData(me, 0, selector);
  },
  addAgentData: function(me, undefined, selector) {
      me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option

      var AD = me.newAgentData[0],
          A1 = (typeof me.newAgentData[1] != "undefined") ? me.newAgentData[1] : false,
          A2 = (typeof me.newAgentData[2] != "undefined") ? me.newAgentData[2] : false;

      //general parameters
      me.currentTemplateParams = {
          'DefaultAgent': AD,
          'Agent1': A1,
          'Agent2': A2
      };

      var section = selector.find(".js-agent:visible");
      // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
      var options = me.template.agentOptions(me, A1, A2, true);

      me.renderSection(section, "#agentlayout2", options, "agent");

      me.template.headerImageLayout("0",me.template.documentType, me, selector);

      me.template.changeImageLayout("0",me.template.documentType, me, selector);
  },
   headerImageLayout : function (layout, documentType, me, selector) {
    var section = selector.find(".js-headerimage:visible");

    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) { 
        case "0":
            //          H  , W   , h  , w 
            var size = [350, 651, "", ""]; 
            var images = me.renderImage(size);
            var options = {
            big: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[0]}] 
                      },
              SeoURL: me.listingData.SeoURL
            };
           me.renderSection(section, "#headerimagelayout1", options, "headerimage");
        break;
    }
  },
  changeImageLayout : function (layout, documentType, me, selector) {
    var section = selector.find(".js-images:visible");

    me.storeImages();
    me.storeSectionToKeep();
    switch (layout) { 
        case "0":
            //          H  , W   , h  , w 
            var size = [180, 323, 280, 372]; 
            var images = me.renderImage(size);
            var options = {
              small: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 2px 0px 0px'},
                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 0px 0px 2px'}] 
                      },
              SeoURL: me.listingData.SeoURL
            };

           console.log("layout 0"+ JSON.stringify(options));
           me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [180, 323, 280, 560]; 
            var images = me.renderImage(size);
            var options = {
              top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 2px 2px 0px'},
                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 0px 2px 2px'}] 
                      },
              bottom: { 'images': [{height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'2px 2px 0px 0px'},
                                {height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'2px 0px 0px 2px'}] 
                      },
              SeoURL: me.listingData.SeoURL
            };

            console.log("layout 1");
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
    }
  },
  changeAgentLayout: function(layout, documentType, me, add, action, selector) { //selectedAgentData comes from the 'modal' used to edit agent data
      var section = (add == true) ? true : selector.find(".js-agent:visible");
      var p = me.currentTemplateParams,name;
      
      switch (action) {
          //LAYOUT
          case "layout":
              me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
              switch (layout) {
                  case "0":
                      var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1] == 0);
                      me.renderSection(section, "#agentlayout2", options, "agent");
                      break;
                  case "1":
                      var options = me.template.agentOptions(me, A1, false, me.agentScheme[1] == 0);
                      me.renderSection(section, "#agentlayout1", options, "agent");
                      break;
              };
              me.agentScheme[0] = parseInt(layout);
              me.template.updateAgentMenu(me);
              break;
              //CONTENT
          case "content":
              me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
              A2 = (me.agentScheme[0] == 1) ? false : A2;
              name = (me.agentScheme[0] == 0) ? "#agentlayout2" :"#agentlayout1";
              switch (layout) {
                  case "0":
                      var options = me.template.agentOptions(me, A1, A2, true);
                      me.renderSection(section, name, options, "agent");
                      break;
                  case "1":
                      var options = me.template.agentOptions(me, A1, A2, false);
                      me.renderSection(section, name, options, "agent");
                      break;
              };
              me.agentScheme[1] = parseInt(layout);
              me.template.updateAgentMenu(me);
              break;
              //SOURCE
          case "source":
              me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
              name = (me.agentScheme[0] == 0) ? "#agentlayout2" :"#agentlayout1";
              var imageWidth = 134,
                  imageHeight = 172;

              switch (layout) {
                  case "0":
                      var options = {
                          'Agent1': (A1 == false) ? false : {
                              'AgentName': A1.AgentName,
                              'AgentTitle': A1.AgentTitle,
                              'AgentDesignation': A1.AgentDesignation,
                              'AgentEmail': A1.AgentEmail,
                              'AgentEmailmailto':A1.AgentEmail+'?subject=Inquiry on '+me.listingData.Address,
                              'AgentPhonePrimary': A1.AgentPhonePrimary,
                              'AgentPhoto': (me.agentScheme[1] == 0) ? me.generateImage(imageWidth, imageHeight, A1.AgentPhoto, true) : false,
                              'imageWidth': imageWidth,
                              'imageHeight': imageHeight
                          },
                          'Agent2': (A2 == false) ? false : {
                              'AgentName': A2.AgentName,
                              'AgentTitle': A2.AgentTitle,
                              'AgentDesignation': A2.AgentDesignation,
                              'AgentEmail': A2.AgentEmail,
                              'AgentEmailmailto': A2.AgentEmail+'?subject=Inquiry on '+me.listingData.Address,
                              'AgentPhonePrimary': A2.AgentPhonePrimary,
                              'AgentPhoto': (me.agentScheme[1] == 0) ? me.generateImage(imageWidth, imageHeight, A1.AgentPhoto, true) : false,
                              'imageWidth': imageWidth,
                              'imageHeight': imageHeight
                          },
                      };
                          console.log(options);
                      me.renderSection(section, name, options, "agent");
                      break;
                  case "1":
                      // if (p.DefaultAgent.AgentTitle == void 0) {
                      //     me.agentScheme[1] = 1
                      // }
                      me.agentScheme[0] = 1;
                      // var options = {
                      //     'Agent1': p.DefaultAgent,
                      //     'Agent2': false
                      // };
                      var options = me.template.agentOptions(me, p.DefaultAgent, A2, me.agentScheme[1] == 0);
                      me.renderSection(section, "#agentlayout1", options, "agent");
                      break;
              };
              me.agentScheme[2] = parseInt(layout);
              me.template.updateAgentMenu(me);
              break;
      }
      console.log(me.agentScheme);
  },
  //-------------helpers--------------
  updateAgentMenu: function(me) {
      modifier = function(action, layout, attribute, state){ 
        var selector = (me.template.compatibleWithPM2) ? me.modal.find('.js-activate-suboption option[action="'+action+'"][layout="'+layout+'"]') : me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]');
        selector.attr(attribute, state)
      };
      switch (JSON.stringify(me.agentScheme)) {
          case '[0,0,0]':
          case '[0,1,0]':
              modifier('source', 1, 'active', false);
              me.updateMenuSettings('agent', 0, 'source');
              break;
          case '[1,0,0]':
              modifier('layout', 0, 'available', true),
                  modifier('content', 0, 'available', true),
                  modifier('source', 1, 'available', true),
                  modifier('content', 0, 'active', true),
                  modifier('content', 1, 'active', false);
              me.updateMenuSettings('agent', 0, 'content');
              break;
          case '[1,0,1]':
              modifier('layout', 0, 'active', false);
              modifier('content', 0, 'available', true),
              me.updateMenuSettings('agent', 1, 'layout');
              break;
          case '[1,1,0]':
              modifier('layout', 0, 'available', true),
                  modifier('content', 0, 'available', true),
                  modifier('source', 1, 'available', true);
              break;
          case '[1,1,1]':
              modifier('layout', 0, 'available', false),
                  modifier('layout', 0, 'active', false),
                  modifier('layout', 1, 'active', true),
                  modifier('content', 0, 'available', true),
                  modifier('content', 1, 'active', true),
              me.updateMenuSettings('agent', 1, 'layout');
              me.updateMenuSettings('agent', 1, 'content');
              break;
      }
  },
  agentOptions: function(me, A1, A2, image) {
    var imageWidth = 134,
        imageHeight = 172;

      modifier = function(A) {
          return (A == false) ? false : {
              'AgentName': A.AgentName,
              'AgentTitle': A.AgentTitle,
              'AgentDesignation': A.AgentDesignation,
              'AgentEmail': A.AgentEmail,
              'AgentEmailmailto': A.AgentEmail+'?subject=Inquiry on '+me.listingData.Address,
              'AgentPhonePrimary': A.AgentPhonePrimary,
              'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, A.AgentPhoto, true) : false,
              'imageWidth': imageWidth,
              'imageHeight': imageHeight
          }
      }
      return {
          'Agent1': modifier(A1),
          'Agent2': modifier(A2)
      }
  },
  "html":'<table class="js-main-table main-table" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;; background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
   '<tr>'+
      '<td>'+
         '<table bgcolor="#FFF" class="js-main-container" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;background-color:#ffffff" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr>'+
              '<td>'+
                '<table bgcolor="#FFF" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;background-color:#ffffff" align="center" border="0" cellpadding="0" cellspacing="0">'+
                  '<tr style="background:#012466">'+
                    '<td style="padding:14px">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#012466">'+
                        '<tr>'+
                          '<td class="js-header-title" width="50%" style="font-family:trebuchet ms,helvetica,sans-serif;">'+
                           '<div style="font-size:15px;color:#ffffff"><span style="font-size:25px;">Featured Property</span><br>Portlock Classic</div>'+
                          '</td>'+
                          '<td class="js-header-logonew" width="270" height="79" style="border:none;color:#FFFFFF;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="230"></td>'+
                        '</tr>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                  '<tr>'+
                   '<td>'+
                      '<table  width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;">'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="6" style="font-size:16px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;">'+
                                  '<tr>'+
                                     '<td width="10%">&nbsp;</td>'+
                                     '<td>'+
                                        '<table border="0" cellpadding="0" cellspacing="0" style="font-size:15px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;" width="100%">'+
                                          '<tbody>'+
                                            '<tr>'+
                                              '<td style="text-align: center;font-size:18px;line-height:22px;padding:8px 0;color: #A2ABB2;"><span style="color: #A2ABB2;" class="address"></span>&nbsp;|&nbsp;<span style="color: #A2ABB2;" class="city"></span></td>'+
                                            '</tr>'+
                                          '</tbody>'+
                                        '</table>'+
                                      '</td>'+
                                     '<td width="10%">&nbsp;</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff;">'+
                                  '<tr class="js-headerimage">'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td style="padding-top:15px">'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                                  '<tr>'+
                                     '<td width="15%">&nbsp;</td>'+
                                     '<td width="70%">'+
                                        '<table  width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:center;font-size:18px">'+
                                           '<tr>'+
                                              '<td align="center" class="js-property-bed" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                              '<td align="center" class="js-property-bath" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                              '<td align="center" class="sqft" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                              '<td align="center" class="js-land-sqft" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                           '</tr>'+
                                        '</table>'+
                                     '</td>'+
                                     '<td width="15%">&nbsp;</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-size:19px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;">'+
                                 '<tr>'+
                                     '<td align="center" class="js-property-price" style="padding-bottom:0px;padding-top:15px;font-size: 24px;color: #A2ABB2;"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td align="center" class="mls" style="padding-top:0px;color: #A2ABB2;"></td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td style="padding:8px 0px">'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:center">'+
                                  '<tr>'+
                                     '<td align="center" class="js-property-description" style="font-size:13px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;;text-align: justify;padding:7px 0px"></td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr class="js-images">'+
                        '</tr>'+
                          '<tr>'+
                            '<td style="padding:2px 0px">'+
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+                          
                                  '<tr class="js-agent"></tr>'+
                            '</table>'+
                            '</td>'+
                        '</tr>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                  '<tr>'+
                      '<td class="js-footer-disclaimer">'+
                        '<table width="100%" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D">'+
                          '<tr>'+
                            '<td valign="center" style="padding:20px 0px;text-align:center">' + 
                              '<img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td style="font-size: 9px;color: #ffffff;text-align:center;">'+
                              '<div><span style="color: #FFFF00;">KAHALA OFFICE</span>:&nbsp;4211&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="http://www.listsothebysrealty.com" style="text-decoration:none"><span style="color:#ffffff;">www.listsothebysrealty.com</span></a></div>'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                              '<div><span style="color:#FFFF00;">ALA MOANA OFFICE:</span>&nbsp;677 Ala Moana Boulevard, Suite 111&nbsp;|&nbsp;Honolulu, HI 96814&nbsp;|&nbsp;t 808.439.8510&nbsp;|&nbsp;f 808.439.8539</div>'+
                            '</td>'+
                          '</tr>'+                          
                          '<tr>'+
                            '<td align="center" style="font-size: 9px;color: #ffffff; padding:10px 4px 10px 4px;word-break: break-word;">'+
                              '<br/><div>Each Office is independently Owned and Operated. The above information was gathered from sources deemed reliable but is not guaranteed by LIST Sotheby&#39;s International Realty or its agents. All square footage is approximate and may not match tax office records.</div>'+
                           '</td>'+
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
  '</table>'
}