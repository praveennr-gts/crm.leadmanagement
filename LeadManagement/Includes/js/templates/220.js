var template = {
  "version": 1.2,
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
    "imageasbackground": false,
    "multipleagents": false, // for layouts with multiple agents (value: true or false)
    "hasLayoutsInComponentsFolder": true,
    "wordsnumber": 200,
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
          {"id":0, "active":true , "name":"two agents"},
          {"id":1, "active":false, "name":"one agent"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true , "name":"standard a"},
          {"id":1, "active":false, "name":"standard b"}
        ]
      },
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false
  },
       changeHeaderLayout : function (layout, documentType) {
        var title = $(".js-header-title:visible"),
            logo = $(".js-header-logo:visible");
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
   addData: function(generateBrochure, data) {
        var me = generateBrochure;

        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;

        //add logo
        me.companyLogo(me.agentData, ".js-header-logo", "white", "400px");
        
        //add title
        el = main.find(".js-empty-this");
        var html = '';
        var br = '<br><br><br>';
        var x = [listingData.AddrCity, listingData.AddrDisplay, listingData.BathsCombined, listingData.Bedroom];
        for (i=0; i<x.length; i++){
            if (x[i]!= '' && x[i]!= null){
                if (i < 2) html += x[i] + br;
                if (i == 2) html += x[i+1] + ' Bed / ' + x[i] + ' Bath';
            }
        }
        el.append(html);

        el = main.find(".address");
        (listingData.Address != '' && listingData.Address != null) ? el.text(listingData.Address) : el.remove();

        el = main.find(".Neighborhood");
        (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text(listingData.Neighborhood) : el.remove();

        el = main.find(".city");
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.remove();

        el = main.find(".state");
        (listingData.AddrState != '' && listingData.AddrState != null) ? el.text(listingData.AddrState) : el.text(listingData.AddrStateAbbr) ; 

        el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price).css('font-size','24px');

        el = main.find(".mls");
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS).css('font-size','18px') : el.remove();

        el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.html(listingData.BathsCombined + '<br><span style="font-size:13px"> BATHS</span>');

        el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.html(listingData.Bedroom + '<br><span style="font-size:13px"> BEDS</span>');

        el = main.find(".sqft");
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.html(listingData.SqFeetInteriorDisplay+' <br><span style="font-size:13px"> LIVING SQ FT</span>'): el.remove(); 

          el = main.find(".js-land-sqft");
          if (listingData.LotSizeDisplay < 1){

          el.html(listingData.LotSizeDisplay * 43560+ '<br><span style="font-size:13px">  LAND SQ FT</span>' );

          }else{

          (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null)? el.html(listingData.LotSizeDisplay+ '<br><span style="font-size:13px">  LAND SQ FT</span>'): el.remove(); 
        }

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div>' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };

       me.template.addAgentData(me, 0);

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

    var section = me.modal.find(".js-agent:visible");
    // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
    var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);

    me.renderSection(section, "#agentlayout1", options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1": 
                var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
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
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, false);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                var options = me.template.agentOptions(me, A1, A2, true);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[1] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
      //SOURCE
      case "source":
        me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
        switch (layout) {
          case "0":
                var options = {
                   'Agent1': (A1 == false) ? false :{
                    'AgentName': A1.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                    'AgentEmail': A1.AgentEmail,
                    'AgentPhonePrimary': A1.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(100, 130, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(100, 130, A2.AgentPhoto, true)
                   },
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                me.agentScheme[0] = 1;
                var options = {
                   'Agent1': p.DefaultAgent,
                   'Agent2': false
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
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
    }
  },
  agentOptions: function(me, A1, A2, title){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? false : A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentPhoto': me.generateImage(100, 130, A.AgentPhoto, true)
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  },
"html":'<table class="js-main-table main-table" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif; background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
   '<tr>'+
      '<td>'+
         '<table bgcolor="#FFF" class="js-main-container" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr>'+
              '<td>'+
                '<table bgcolor="#FFF" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" align="center" border="0" cellpadding="0" cellspacing="0">'+
                  '<tr style="background:#012B5D">'+
                    '<td style="padding:14px">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D">'+
                        '<tr>'+
                          '<td class="js-header-title" width="50%" align="left" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                           '<div style="font-size:13px;color:#ffffff"><span style="font-size:25px;">Featured Property</span><br>Portlock Classic</div>'+
                          '</td>'+
                          '<td class="js-header-logo" align="right" width="270" height="50" style="border:none;color:#FFFFFF;"></td>'+
                        '</tr>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                  '<tr>'+
                   '<td>'+
                      '<table  width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="color:#A2ABB2;font-size:16px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                                  '<tr>'+
                                     '<td width="10%">&nbsp;</td>'+
                                     '<td>'+
                                        '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="color:#A2ABB2;font-size:15px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                                           '<tr>'+
                                              '<td width="25%" align="center" class="address" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                              '<td width="25%" align="center" class="Neighborhood" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                              '<td width="25%" align="center" class="state" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                           '</tr>'+
                                        '</table>'+
                                     '</td>'+
                                     '<td width="10%">&nbsp;</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                                  '<tr>'+
                                     '<td align="center" class="js-drop-zone js-big-image" height="350" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td style="padding-top:7px">'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                                  '<tr>'+
                                     '<td width="15%">&nbsp;</td>'+
                                     '<td>'+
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
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-size:19px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;color:#A2ABB2;">'+
                                  '<tr>'+
                                     '<td align="center" class="js-property-price" style="padding-bottom:5px;padding-top:10px"></td>'+
                                  '</tr>'+
                                  '<tr>'+
                                     '<td align="center" class="mls" style="padding-top:10px"></td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td style="padding:8px 0px">'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:center">'+
                                  '<tr>'+
                                     '<td align="center" class="js-property-description" style="font-size:13px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;padding:7px 0px"></td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#ffffff;">'+
                                  '<tr>'+
                                    '<td height="180" width="50%" style="padding-right:2px">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                        '<tr>'+
                                          '<td align="center" class="js-drop-zone js-small-image" height="180" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                                        '</tr>'+
                                      '</table>'+
                                      '</td>'+                                
                                    '<td height="180" width="50%" style="padding-left:2px">'+
                                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                        '<tr>'+
                                          '<td align="center" class="js-drop-zone js-small-image" height="180" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                                        '</tr>'+
                                      '</table>'+
                                      '</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                            '<td>'+
                               '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                                  '<tr>'+
                                     '<td align="center" style="font-size:12px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;padding-top:8px">'+
                                        '<div style="font-size:20px"><b>Explore Communities:Hawaii Kai</b></div>'+
                                        '<p style="text-align:center;font-size:12px">Hawaii Kai is Consistently one of Honolulu&#39;s most preferref address. It is home to designer estates, marina and excutive residences, and luxury high-rise condominiums and townhouse.</p>'+
                                        '<p style="text-align:center">Located on that island of Oahu, Hawaii Kai is the largest of several communities at the eastern end of the island the are was largely developed in the 1950s by Henry J.Kaiser who dreamt of crating a community where quality of life was reflected in every home and open space. Upscale and vibrant, Hawaii Kai includes the notable neighbothoods of mariners Ridge, Kalama valley,Queens Gate , Hahaione Valley, and the renowned Portlock.</p>'+
                                        '<p style="text-align:center">Hawaii Kai&#39;s residents enjoy a peaceful quiet, yet energetic place, with wide waterways and gently curving roads the lead to awe-inspiring vistas. Homes are built around a series of lagoons and canals lined with rock walls, and the community also ectends back into the several valleys and up their majestic riders.</p>'+
                                        '<p style="text-align:center">With its location on serene Maunalua Bay, activities such ad jet and water-skiling,boating, parasailing kayaking and fishing are plentiful. Some of Hawaii&#39;s most famous water spots are nearby: Hanauma Bay Nature Preserve, Halona Blowhole Lookout, Makapu&#39;s and Sandy Beach. There are also two golf courses. The valleys above Hawaii Kai invite hiking or a leisurely trek to the Koko Head Botanical Garden. Koko Head Crater offers magnificient views of surf breaks and the coastline  from its 646-foot summit as well as glimpses of the neighboring islands of Molokai and Lanai.</p>'+
                                        '<p style="text-align:center">The Koko Marina Center, Hawaii Kai Shopping Center and Hawaii Kai Towne Center provide the Hawaii Kai community with unique eateries, entertainment, waterfront dining, quaint boutique, gifr shops, national chain stores, financial institution, and convenience stores.</p>'+
                                     '</td>'+
                                  '</tr>'+
                               '</table>'+
                            '</td>'+
                         '</tr>'+
                         '<tr>'+
                         '<td>'+
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+                          
                            '<tr class="js-agent"></tr>'+
                          '</table>'+
                          '</td>'+
                        '</tr>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                   '<tr>'+
                      '<td class="js-footer-disclaimer" style="padding-top:10px">'+
                        '<table width="100%" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D">'+
                          '<tr>'+
                            '<td valign="center" style="padding:10px 0px;text-align:center">' + 
                              '<img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                              '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px 10px 4px;word-break: break-word;">'+
                              '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div>'+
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