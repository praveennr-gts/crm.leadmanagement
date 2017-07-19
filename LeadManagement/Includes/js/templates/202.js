var template = {                   
  "version": 1.2,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "agentLayout" : "#agentlayout1",
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header":{
      "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"logo left"},
            {"id":1, "active":false, "name":"logo right"}
          ]
        }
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
        {"id":0, "active":true , "name":"logo right"},
        {"id":1, "active":false, "name":"logo left"}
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
        var me = generateBrochure, el;

        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");

        //adding header logo
        me.companyLogo(me.agentData, ".js-header-logo", "white",250,null);

        //adding listing data
         el = main.find(".js-property-addrdisplay");
          (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay) : el.remove();
        el = main.find(".js-city");
          (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity) : el.remove();
        el = main.find(".js-property-price");
          (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price) : el.remove();
        el = main.find(".js-short-address");
          (listingData.Address != '' &&  listingData.Address != null) ? el.html(listingData.Address + ' - ') : el.remove();
           el = main.find($(".js-advertiser-name"));
        el.empty();
        if (listingData.AdvertiserName != '' && el != undefined && listingData.AdvertiserName != null) {
            el.append(listingData.AdvertiserName.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };
        main.find($(".js-property-description")).html(listingData.CommentsLong);
        
        el = main.find(".js-property-description");
          if (agentData.IdWebsite == 242) {
            var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 

         if (agentData.IdWebsite == 525) {
          main.find($(".js-address-price")).html(listingData.AddressDisplay +", Belize"+ '<br>' + text);
         }

         if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-modifier")).css("background-color","rgb(22, 115, 120)");
           
         }

        //adding agent data
        me.template.addAgentData(me);   

        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

         if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666");
           main.find($(".js-advertiser-name")).css("color","#666");
         }
        

    if (agentData.IdWebsite == 479) {
        html = '<td>'+
                '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                '</td>'+
                '</tr><tr>'+
                  '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                  '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                  '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                 '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

        el = main.find(".js-footer-list");
        el.replaceWith(html);
    };
   },
    changeFooterLayout : function (layout, documentType) {
        var info = $(".js-footer-information:visible");
        var logo = $(".js-footer-logo:visible");

        switch (layout) {
            case "0":
                logo.before(info);
                logo.css("text-align","right");
                info.css("text-align","left");
                break;
            case "1":
                info.before(logo);
                logo.css("text-align","left");
                info.css("text-align","right");
                break;
        }
   },
   addAgentData : function (me) {
      me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

      var AD =  me.newAgentData[0],
          A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
          A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

      //general parameters
      me.currentTemplateParams = {
        'DefaultAgent': AD,
        'Agent1': A1,
        'Agent2': A2
      }; 

      //load agentScheme array with the initial settings - this should be custom for every theme 
      if (A2 != false) { 
        me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
        A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
        me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
      } else {
        if (A1!=false){
          A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
          me.agentScheme[2] = 0;
        } else {
          AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
          me.agentScheme[2] = 1;
        }
      };

      console.log("A1:>> "+JSON.stringify(A1));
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
                              'AgentUrl': agentUrl,
                              'AgentWebsite':A1.AgentUrl,
                              'AgentPhoto': me.generateImage(80, 120, A1.AgentPhoto, true)
                          },
                          'Agent2': (A2 == false) ? false : {
                              'AgentName': A2.AgentName,
                              'AgentTitle': A2.AgentTitle,
                              'AgentDesignation': A2.AgentDesignation,
                              'agentemail':agentemail,
                              'AgentEmail': A2.AgentEmail,
                              'AgentPhonePrimary': A2.AgentPhonePrimary,
                              'AgentPhoneOffice': A2.AgentPhoneOffice,
                              'AgentUrl': agentUrl,
                              'AgentWebsite':A2.AgentUrl,
                              'AgentPhoto': me.generateImage(80, 120, A2.AgentPhoto, true)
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
    updateAgentMenu: function(me){
      modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
      switch(JSON.stringify(me.agentScheme)){
        case '[0,0,0]':
        case '[0,1,0]':
          modifier('source',  1, 'active',    false);
          me.updateMenuSettings('agent', 0, 'source');
        break;
        case '[1,0,0]':
          modifier('layout',  0, 'available', true ),
          modifier('content', 0, 'available', true ),
          modifier('source',  1, 'available', true ),
          modifier('content', 0, 'active',    true ),
          modifier('content', 1, 'active',    false);
          me.updateMenuSettings('agent', 0, 'content');
        break;
        case '[1,0,1]':
          modifier('layout',  0, 'active',    false);
          me.updateMenuSettings('agent', 1, 'layout');
        break;
        case '[1,1,0]':
          modifier('layout',  0, 'available', true ),
          modifier('content', 0, 'available', true ),
          modifier('source',  1, 'available', true );
        break;
        case '[1,1,1]':
          modifier('layout',  0, 'available', false),
          modifier('layout',  0, 'active',    false),
          modifier('layout',  1, 'active',    true ),
          modifier('content', 0, 'available', false),
          modifier('content', 0, 'active',    false),
          modifier('content', 1, 'active',    true );
          me.updateMenuSettings('agent', 1, 'layout');
          me.updateMenuSettings('agent', 1, 'content');
        break;
        console.log(me.agentScheme);
      }
    },
    agentOptions: function(me, A1, A2, title){
      modifier = function(A){
        var agentemail = A1.AgentEmail;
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
              'AgentTitle': title ? false : A.AgentTitle,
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
   "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
            '<tr> <td>'+ 
            '<table align="center" width="600" cellpadding="0" cellspacing="0">'+
            '<tr>'+
              '<td>'+
                '<table class="js-header js-theme-modifier" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#002349">'+
                      '<tr>' +
                          '<td>' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                  '<tr width="100%">' +
                                      '<td class="js-header-logo" style="border:none;margin: 5px; padding: 15px; width:290px;" align="left">' +
                                      '</td>' +
                                      '<td class="js-header-title" align="center" style="margin:0; padding:10px; width:310px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                                          'NEW REAL ESTATE LISTING' +
                                      '</td>' +
                                  '</tr>' +
                              '</table>' +
                          '</td>' +
                      '</tr>' +
                '</table>' +
              '</td>'+
            '</tr>'+
     '<tr> <td style="padding: 0 0 10px"> <div align="center"> <table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> '+
     '<tr> <td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td></tr>'+
     '</table></td></tr>'+

     '<tr>'+
       '<td style="margin: 0 0 5px">' +
          '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF">' +
                  '<tr>'+
                  '<td valign="top" width="56%" style="padding-right:5px" height="304">' +
                    '<div class="js-property-addrdisplay" style="text-transform:uppercase; color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; text-align: center; font-size: 20px;"></div>' +
                    '<div style="text-align: center; font-size: 16px;"><span style="color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;;" class="js-short-address"></span><span style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-weight:bold" class="js-property-price"></span></div>' +
                    '<div class="js-property-description" style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:14px; border-top: 1px solid #B7BCD0; border-bottom: 1px solid #B7BCD0; margin:15px 10px 5px 5px; padding-top: 5px; padding-bottom: 5px; line-height: 20px;"></div>' +
                    
                  '</td>' +

                  '<td valign="top" width="34%" align="right">' +

                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +

                        '<tr>'+
                          '<td  align="right" class="js-small-image" width="100%" style="padding: 2px 0;" valign="top">' +
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="200" style="background-color:#DDD">' +
                                  '<tr>' +
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                  '</tr>' +
                              '</table>' +
                           '</td>' +
                        '</tr>'+

                        '<tr>'+
                          '<td align="right" class="js-small-image" width="100%" style="padding: 2px 0;" valign="top">' +
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="200" style="background-color:#DDD">' +
                                  '<tr>' +
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                  '</tr>' +
                              '</table>' +
                           '</td>' +
                        '</tr>' +
                    '</table>' +

                  '</td>' +
                  '</tr>'+
          '</table>' +
       '</td>' +
     '</tr>'+
     '<tr>'+
        '<td>'+
          '<table border="0" cellpadding="0" cellspacing="0" width="600">' +
           //agent section
           '<tr class="js-agent"><td>&nbsp;</td></tr>'+
          '</table>' +
        '</td>'+
      '</tr>'+

     '<tr> <td style="padding: 10px 0 0" class="js-footer-list"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
        '<tr>' + 
          '<td style="border:none; padding:10px 20px">' + 
            '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                '<tr>' +
                  '<td width="60%" valign="middle" class="js-footer-information" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;" class="js-advertiser-name"></div>' +
                  '</td>' +
                  '<td width="40%" valign="top" class="js-footer-logo" style="color: #002B5E; text-align:right"></td>' +
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+
        '<tr>'+
          '<td valign="top">' +
              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%" style="background-color:#FFF">' +  
                  '<tr class="js-footer2" valign="middle" >' +
                  '</tr>' +
              '</table>' +
          '</td>' +
        '</tr>'+
     '</table> </div></td>'+
     '</tr>'+
     '</table>'+
     '</tr>'+
    '</td>'+

'</table>'
}