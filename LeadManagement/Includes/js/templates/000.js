var template = {
  "version": 2,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },                              //agent images are used as div image background because of the reason below
  "imageasbackground": false,     //we have a weird behaviour when images are used in the bottom of the page (PDF) so we use them as background to avoid the content going on two pages
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in",      //1124px
    "page-count" : 2            
  },
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'white',
  "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "header"
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"image", "name":"4 images"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"image", "name":"3 images"}
              ]
           }
        ],
        "name": "image"
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"one column"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"two column"}
              ]
           }
        ],
        "name": "text"
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 //these options should be showing only if we have more than 3 agents available
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"two agents", "action":"layout"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent", "action":"layout"}
              ]
           },
           {
              "title":"content",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"standard a", "action":"content"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"standard b", "action":"content"}
              ]
           },
           {
              "title":"source",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"listing agent", "action":"source"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"current agent", "action":"source"}
              ]
           }
        ],
        "name": "agent"
     },
     {//footer
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "footer"
     },
     {//theme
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
        ],
        "name": "theme"
     },
     {//page
        "active":false,
        "subsections":[
           {
              "title":"floorplan",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"page", "name":"active"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"page", "name":"inactive"}
              ]
           }
        ],
        "name": "page"
     }
  ],
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content',
    "image":  'content',
    "text":   'content',
    "footer": 'content'
  },
  //-------------render--------------
  render : function (me) {
    //Layout option 'Two Agents' is available only with Source set to 'Listing Agent'

    //[layout,content,source] Example: [-1, 0, 1], we do not have any layouts available, content is set to 'Standard A' and 'Current Agent' is selected as source
    // -1: not available, 0: option #0, 1: option #1
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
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

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); //agent is added within changeTextLayout
    me.template.changeFooterLayout("0", me, true);


    //keep track of the changes done to the agent menu
    me.template.updateAgentMenu(me);

    // (me.agentData.IdWebsite == 514) ? '<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="600"><tbody><tr><td style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;">&copy;2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.<img style="height:7px; vertical-align:top; display:inline;padding-right: 5px;" idfile="4191" src="https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif" title="equalHousing.gif" height="7"/><img style="height:7px; vertical-align:top; display:inline;" idfile="4192" src="https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png" title="Realtor_logo.png" height="7"/></td></tr></tbody></table></div>'



  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content
    var width = "";
    
    switch (layout) {
      case "0":
      if (me.agentData.IdWebsite == 328 || me.agentData.IdWebsite == 531) {
        var options = {
           text1: { 'id': 1, 'text': p.Listing.Address, 'width': 650},
           text2: { 'id': 2, 'text': p.Listing.AddrCity+', '+p.Listing.AddrStateAbbr+','+p.Listing.AddrZip, 'width': 650},
           agent: { 'WebsiteURL': p.DefaultAgent.WebsiteURL, 'LogoURL': p.LogoURL ,'width':435}
        };
        me.renderSection(section, "#headerlayout1", options, "header");
        break;
      }else{

        var options = {
           text1: { 'id': 1, 'text': p.Listing.Address, 'width': 650},
           text2: { 'id': 2, 'text': p.Listing.AddrCity+', '+p.Listing.AddrStateAbbr+','+p.Listing.AddrZip, 'width': 650},
           agent: { 'WebsiteURL': p.DefaultAgent.WebsiteURL, 'LogoURL': p.LogoURL }
        };
        me.renderSection(section, "#headerlayout1", options, "header");        
      break;
      }
    }
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [600, 1124, 280, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { 'images': [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth:size[3]+2, padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], containerwidth:size[3]+4, padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], containerwidth:size[3]+2, padding: '4px 0   0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [600, 1124, 280, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { 'images': [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth:size[3]+2, padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], containerwidth:size[3]+2, padding: '4px 0   0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {
       text3: {'id': 3, 'text': p.Listing.AddrDisplay, 'width': 745},
       text4: {'id': 4, 'text': p.Listing.Price, 'width': 319},
       text0: {'id': 0, 'text': (me.getEditorText({id: 0, words: 100}) != '') ? me.getEditorText({id: 0, words: 100}) : p.Listing.CommentsLong, 
               'words': 100 , 'wordsPerLine': 18 },
       agent: me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1)
    };
    switch (layout) {
      case "0":
            me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
            me.renderSection(section, "#textlayout2", options, "text");
      break;
    }
  },
  changeAgentLayout : function(layout, me, add, action) {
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
                    'AgentPhoto': me.generateImage(80, 102, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(80, 102, A2.AgentPhoto, true)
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
  changeFooterLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;

    switch (layout) {
      case "0":
        if(me.agentData.IdWebsite == 514){
          var options = {};
        }else{ 
          var options = {
             text: (p.Listing.AdvertiserName != '') ? p.Listing.AdvertiserName : false
          };
       }
        me.renderSection(section, "#footerlayout1", options, "footer");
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
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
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
      break;
    }
    console.log(me.agentScheme);
  },
  agentOptions: function(me, A1, A2, title){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? false : A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentPhoto': me.generateImage(80, 102, A.AgentPhoto, true)
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  }
}