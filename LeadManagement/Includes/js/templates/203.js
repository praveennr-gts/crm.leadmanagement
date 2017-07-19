var template = {                   
  "version": 1.2,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header":{
      "active":true,
      "layouts":[
        {"id":0, "active":true , "name":"logo right"},
        {"id":1, "active":false, "name":"logo left"}
      ]
    },
    "image":false,
    "text":false,
    "agent": {
      "active":false,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"2 agents"},
          {"id":1, "active":false, "name":"1 agent"}
        ]
      },
      "content":false,
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
  "footer":{
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"center"},
        {"id":1, "active":false, "name":"left aligned"}
      ]
    },
    "theme": {
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"marine blue"},
        {"id":1, "active":false, "name":"burgundy"},
        {"id":2, "active":false, "name":"wine berry"}
      ]
    },
    "page": false
  },
   addData : function (generateBrochure, data) {
        var me = generateBrochure;
        var listingData = generateBrochure.listingData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var agentData = (data != undefined) ? data : me.agentData;

         main.find($(".js-property-description")).html(listingData.CommentsLong);
        
        el = main.find(".js-property-description");
          if (agentData.IdWebsite == 242) {
            var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 

        // me.addAgentData(agentData);
        me.template.addAgentData(me);

        //add logo
        me.companyLogo(me.agentData, ".js-header-logo", "white", "200",null);

        var details = main.find(".js-property-details");
        el = details.find(".address");
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();
        el = details.find(".price");
        (listingData.Price != '' && listingData.Price != null) ? el.text("Price: " + listingData.Price) : el.remove();
        el = details.find(".mls");
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        el = details.find(".bedrooms");
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        el = details.find(".baths");
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Baths: " + listingData.BathsCombined) : el.remove();
        el = details.find(".exterior");
        (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null) ? el.text("Land Area: " + listingData.LotSizeDisplay + " Acres") : el.remove();
        el = details.find(".interior");
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null) ? el.text("Living Area: " + listingData.SqFeetInteriorDisplay + ' Sq Ft.') : el.remove();
        el = details.find(".built");
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        el = main.find(".js-more");
        (listingData.SeoURL != '' && listingData.SeoURL != null) ? el.find('a').attr("href", listingData.SeoURL) : el.remove();
        
         el = main.find($(".js-advertiser-name"));
        el.empty();
        if (listingData.AdvertiserName != '' && el != undefined && listingData.AdvertiserName != null) {
            el.append(listingData.AdvertiserName.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };
     
        if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#888");
           main.find($(".js-theme-modifier")).css("color","#000");
           main.find($(".js-website")).css("color","#000");
         }
         else{
          main.find($(".js-theme-modifier")).css("color","#FFF");
         }
        
          //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

         if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666");
           main.find($(".js-advertiser-name")).css("color","#666");
         }

         if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-modifier")).css("background-color","rgb(22, 115, 120)");
           main.find($(".js-footer-list")).css("background-color","rgb(22, 115, 120)");
           
         }

         if (agentData.IdWebsite == 346){
            main.find($(".js-header-logo")).css("padding","20px");
            main.find($(".js-header-title")).css("padding","20px");
            main.find($(".js-property-description")).css({"font-family":"&#39;Segoe UI&#39;,&#39;sans-serif&#39;","color":"rgb(0, 43, 94)","font-size":"13px"});
          }

        if (agentData.IdWebsite == 479) {
        html = '<td>'+
                '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                '</td>'+
                '</tr><tr>'+
                  '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                  '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp; <a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                  '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                 '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

        el = main.find(".js-footer-list");
        el.replaceWith(html);
    };

   },
   
   changeHeaderLayout : function (layout, documentType) {
        var title = $(".js-header-title:visible"),
            logo = $(".js-header-logo:visible");
          console.clear();
          console.log('layout',layout);
        switch (layout) {
            case "0":
                logo.before(title);
                logo.attr("align", "right");
                title.attr("align", "left");
                break;
            case "1":
                title.before(logo);
                logo.attr("align", "left");
                title.attr("align", "right");
                break;
        }
   },
   addAgentData : function (me) {
       me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option

      var AD = me.newAgentData[0],
          A1 = (me.newAgentData[1] != undefined) ? me.newAgentData[1] : false,
          A2 = (me.newAgentData[2] != undefined) ? me.newAgentData[2] : false;

      //general parameters
      me.currentTemplateParams = {
          'DefaultAgent': AD,
          'Agent1': A1,
          'Agent2': A2
      };

      var section = me.modal.find(".js-agent:visible");
      // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
      var options = me.template.agentOptions(me, A1, A2, true);

      me.renderSection(section, "#agentlayout2", options, "agent");

    },
    changeAgentLayout: function(layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
      var section = (add == true) ? true : me.modal.find(".js-agent:visible");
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
              var imageWidth = 80,
                  imageHeight = 120;

              switch (layout) {
                  case "0":
                      var agentemail = A1.AgentEmail;
                      if(A2){
                            var length=30;
                           if (agentemail != undefined && agentemail.length > length){

                              agentemail = agentemail.substring(0, length)+"<br>"+agentemail.substring(length,agentemail.length);
                              
                            }else{
                              agentemail = agentemail;
                            }
                          }


                        var agentUrl = A1.AgentUrl;
                        if(A2){
                            var length=30;
                           if (agentUrl != undefined && agentUrl.length > length){

                              agentUrl = agentUrl.substring(0, length)+"<br>"+agentUrl.substring(length,agentUrl.length);
                              
                            }else{
                              agentUrl = agentUrl;
                            }
                          }

                          var agentemail1 = A2.AgentEmail;
                      if(A2){
                            var length=30;
                           if (agentemail1 != undefined && agentemail1.length > length){

                              var agentemail = agentemail1.substring(0, length)+"<br>"+agentemail1.substring(length,agentemail1.length);
                              
                            }else{
                              var agentemail = agentemail1;
                            }
                          }


                        var agentUrl1 = A2.AgentUrl;
                        if(A2){
                            var length=30;
                           if (agentUrl1 != undefined && agentUrl1.length > length){

                              var agentUrl = agentUrl1.substring(0, length)+"<br>"+agentUrl1.substring(length,agentUrl1.length);
                              
                            }else{
                             var agentUrl = agentUrl1;
                            }
                          }

                      var options = {
                          'Agent1': (A1 == false) ? false : {
                              'AgentName': A1.AgentName,
                              'AgentTitle': A1.AgentTitle,
                              'AgentDesignation': A1.AgentDesignation,
                              'agentemail':agentemail,
                              'AgentEmail': A1.AgentEmail,
                              'AgentPhonePrimary': A1.AgentPhonePrimary,
                              'AgentPhoneOffice': A1.AgentPhoneOffice,
                              'agenturl': agentUrl,
                              'AgentWebsite': A1.AgentUrl,
                              'AgentPhoto': (me.agentScheme[1] == 0) ? me.generateImage(imageWidth, imageHeight, A1.AgentPhoto, true) : false,
                              'imageWidth': imageWidth,
                              'imageHeight': imageHeight
                          },
                          'Agent2': (A2 == false) ? false : {
                              'AgentName': A2.AgentName,
                              'AgentTitle': A2.AgentTitle,
                              'AgentDesignation': A2.AgentDesignation,
                              'agentemail':agentemail,
                              'AgentEmail': A2.AgentEmail,
                              'AgentPhonePrimary': A2.AgentPhonePrimary,
                              'AgentPhoneOffice': A2.AgentPhoneOffice,
                              'agenturl': agentUrl,
                              'AgentWebsite': A2.AgentUrl,
                              'AgentPhoto': (me.agentScheme[1] == 0) ? me.generateImage(imageWidth, imageHeight, A2.AgentPhoto, true) : false,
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
      modifier = function(action, layout, attribute, state) {
          me.modal.find('.js-activate-suboption[action="' + action + '"][layout="' + layout + '"]').attr(attribute, state)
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
    agentOptions: function(me, A1, A2, title){
      modifier = function(A){

         var agentemail = A.AgentEmail;
            if(A2){
                  var length=30;
                 if (agentemail != undefined && agentemail.length > length){

                    agentemail = agentemail.substring(0, length)+"<br>"+agentemail.substring(length,agentemail.length);
                    
                  }else{
                    agentemail = agentemail;
                  }
                }


              var agentUrl = A.AgentUrl;
              if(A2){
                  var length=30;
                 if (agentUrl != undefined && agentUrl.length > length){

                    agentUrl = agentUrl.substring(0, length)+"<br>"+agentUrl.substring(length,agentUrl.length);
                    
                  }else{
                    agentUrl = agentUrl;
                  }
                }

        return (A == false) ? false : {
              'AgentName': A.AgentName,
              'AgentName': A.AgentName,
              'AgentTitle': A.AgentTitle,
              'agentemail':agentemail,
              'AgentEmail': A.AgentEmail,
              'AgentPhonePrimary': A.AgentPhonePrimary,
              'AgentPhoneOffice': A.AgentPhoneOffice,
              'agenturl': agentUrl,
              'AgentWebsite': A.AgentUrl,
              'AgentAddressHTML': A.AgentAddressHTML,
              'AgentPhoto': me.generateImage(80, 120, A.AgentPhoto, true)
        }
      }
      return {
          'Agent1': modifier(A1),
          'Agent2': modifier(A2)
      }
    },
   "html": '<table class="js-main-table main-table" align="center" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
      '<tr>'+
        '<td>'+ 
          '<table class="js-main-container js-theme-modifier" align="center" bgcolor="#FFFFFF" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#FFFFFF">'+
              '<tr >'+
                '<td valign="top">' +
                    '<table class="js-theme-modifier" modifier-type="background" border="0" cellpadding="0" cellspacing="0" width="100%" style="background-color:#002349">' +
                      '<tr>' +
                        '<td width="50%" class="js-header-title" align="left" style="border:none;margin:0; padding:10px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                            '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:22px;color:#FFFFFE">PRICE REDUCTION</div>' +
                            '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #888; font-size: 15px;">Shown by Appointment Only</div>' +
                        '</td>' + 
                        '<td width="50%" class="js-header-logo" style="border:none;margin: 0; padding: 10px;" align="right">' +
                        '</td>' +
                      '</tr>' +
                    '</table>' +
                '</td>' +
              '</tr>' +
              '<tr class="js-images">'+
                '<td width="100%" valign="top">'+
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%"> '+
                    '<tr>'+
                      '<td class="js-drop-zone js-big-image" height="400" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr>'+ //text
                '<td align="center" valign="top">'+
                  '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%" style="background-color:#fff"> '+
                    '<tr>'+
                      '<td valign="top" style="border: 1px solid #EEE;">'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%"> '+
                          '<tr>'+
                            '<td valign="top" style="padding:10px 10px 5px;color: #000;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%" class="js-property-details"> '+
                                '<tr>'+
                                  '<td style="padding-bottom:5px">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="left" class="address" width="60%" valign="top" style="font-weight: 600; font-size: 15px; color: #002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                                        '<td align="right" class="price" width="40%" valign="top" style="font-weight: 600; font-size: 15px; color: #002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                                      '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td style="padding-bottom:5px">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="left" width="50%" valign="top">' +
                                          '<div class="mls" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="bedrooms" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="baths" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                        '<td align="right" width="50%" valign="top">' +
                                          '<div class="exterior" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="interior" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="built" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                      '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                              '</table>'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td  align="center" class="js-property-description" style="padding:10px 10px 5px; text-align: justify; color: #000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                          '</tr>'+
                          '<tr class="js-more">'+
                            '<td align="center" style="padding:5px 0 15px">' + 
                              '<table class="js-theme-modifier" align="center" width="22%" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellspacing="0" style="background-color: #002349">' +
                                '<tr>'+
                                  '<td align="center" style="padding:5px 10px 5px 10px;"><a target="_blank" style="text-decoration:none; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#FFFFFE"><span style="color:#FFFFFE">View more info</span></a></td>'+
                                '</tr>' + 
                              '</table>' +
                            '</td>'+
                          '</tr>' +
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr bgcolor="#E9E9E9">'+
                '<td style="margin: 0 0 10px">'+
                '<div align="center">'+
                '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> <tr> <td valign="top" style="border:none; border-top:dotted #DDDDDD 1px; padding:0"> <table border="0" cellspacing="0" cellspacing="0" width="100%">'+
                '<tr>'+
                '<td width="100%" style="padding:20px">'+
                '<table width="100%" border="0" cellspacing="0" cellspacing="0">'+
                  //agent section
                  '<tr class="js-agent"><td>&#nbsp;</td></tr>'+
                '</table>'+
                '</td>'+
                '</tr>'+
                '</table>'+
                '</td>'+
                '</tr>'+
                '</table>'+
                '</div>'+
                '</td>'+
            '</tr>'+
              '<tr> <td style="padding: 0px 0 0" class="js-footer-list"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
        '<tr>' + 
          '<td style="border:none; padding:10px 20px">' + 
            '<div align="center" style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                '<tr>' +
                  '<td width="60%" align="center" class="js-footer-information js-footer" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;" class="js-advertiser-name"></div>' +
                  '</td>' +
                 
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+
       
     '</table> </div></td>'+
     '</tr>'+
    '</table>'
}