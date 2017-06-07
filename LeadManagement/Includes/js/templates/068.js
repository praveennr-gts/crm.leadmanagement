var template = {
  "version": 2.1,               
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": {
    "page-height" : "6.00in",
    "page-width" : "8.50in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'HNBdCn', file: 'HelveticaNeueLTPro-BdCn.otf'},
            {name: 'HNCn',   file: 'HelveticaNeueLTPro-Cn.otf'},
            {name: 'HNLt', file: 'HelveticaNeueLTPro-Lt.otf'},
            {name: 'HNLtCn',   file: 'HelveticaNeueLTPro-LtCn.otf'},
            {name: 'HNMdCn', file: 'HelveticaNeueLTPro-MdCn.otf'},
            {name: 'Sentinel-Book',   file: 'Sentinel-Book.otf'}],
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": {
        "active":true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            { "id":0, "active":true, "name":"1 agent"},
            { "id":1, "active":false, "name":"2 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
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
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text":  'content2',
    "agent":  'content3',
    "image":  'content4'
    
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme=[0,0,0];

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

     var date1="", date2="", time1="", p = me.currentTemplateParams, OpenHouse;
       
    if(p.Listing.OpenHouseTime != '' && p.Listing.OpenHouseTime != null)
    {
      time1 = ""+p.Listing.OpenHouseTime;
    }
    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    if(p.Listing.OpenHouseDate != '' && p.Listing.OpenHouseDate != null)
      {
        date1 = p.Listing.OpenHouseDate;
        var date1_split = date1.split("/");
        date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+", "+date1_split[2];
      }
    if(date1 != '' && time1 != '')   
      OpenHouse ='Open House: '+ date1 +', '+ time1;

    me.textEditorCollection = [{
      'id': 0,
      'height':'25px',
      'text': "SUCCESS STORY ",
      'type': "single-row"
    },{
      'id': 1,
      'height':'95px',
      'width': 800,
      'text' : "SNEAK PEAK",
      'type': "single-row",
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
       'text': me.listingData.Bedroom + " BEDS  / " + me.listingData.BathsCombined + " BATH " ,
      'type': "single-row"
    },{
      'id': 4,
      'text': me.listingData.SqFeetInteriorDisplay,
      'type': "single-row"
     },{
      'id': 5,
      'height':'50px',
      'width':795,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#A5A6A9"
     },{
      'id': 6,
      'text': me.listingData.MonthlyCCMaintainence,
      'type': "single-row"
    },{
      'id': 7,
      'text':'RET: '+ me.listingData.RealEstateTaxMonthly,
      'type': "single-row"
    },{
      'id': 8,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 9,
      'text': me.listingData.SqFeetExteriorDisplay,
      'type': "single-row"
    },{
      'id': 10,
      'text': OpenHouse,
      'type': "single-row"
    }];
   console.log(me.listingData.MonthlyCCMaintainence);
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeImageLayout("0", me, true); 
    //me.template.customTextLayout(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'text3': me.textEditorCollection[3],
      'logo': { 'url': p.LogoURLDark}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeTextLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    var p = me.currentTemplateParams;
    var options = {
      "logo": { "url": p.LogoURLDark},
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text7': me.textEditorCollection[7],
      'text8': me.textEditorCollection[8],
      'text9': me.textEditorCollection[9],
      'text10': me.textEditorCollection[10],
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action) {
      //layout 
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        var image = me.agentScheme[1] == 1 ? false : true;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, false, image),
            };
            console.log(options);
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, image),
            };
            console.log(options);
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
        //CONTENT
      case "content":
        me.agentScheme[2] == 0 ? (A1 = (p.Agent1 == false) ? p.DefaultAgent : p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A2 = (me.agentScheme[0] == 1) ? A2 : false;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, true),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, false),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[1] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
        // SOURCE
      case "source":
        me.agentScheme[0] == 1 ? (A1 = (p.Agent1 == true) ? p.DefaultAgent : p.Agent1, A2 = (me.agentScheme[0] == 1) ? p.Agent2 : false) : (A1 = p.Agent1, A2 = false);
        console.log(me.agentScheme[0]);
        var image = me.agentScheme[1] == 1 ? false : true;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, image),
            };
            console.log(options)
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            // if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
            // me.agentScheme[2] = 1;
            
            var photo = (me.agentScheme[1] == 1) ? false : true;
            var options = {
              "agent": me.template.agentOptions(me, p.DefaultAgent, false, image)
            };
            console.log(options)
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
    }
  },
  changeImageLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
      p = me.currentTemplateParams;

    //          H  , W   
    var size = [585, 1074];
    var images = me.renderImage(size);
    var options = {
      'image': {
        'height': size[0],
        width: size[1],
        url: images[0],
        urlO: me.cachedImages[0]
      }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  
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
          modifier('content', 0, 'available', false),
          modifier('content', 0, 'active', false),
          modifier('content', 1, 'active', true);
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('agent', 1, 'content');
        break;
    }
  },

  agentOptions: function(me, A1, A2, image) {
    var imageWidth = 140,
      imageHeight = 160;
    // console.log(image)
    modifier = function(agent) {
      return (agent == false) ? false : {
        'AgentName': agent.AgentName,
        'AgentPhonePrimary': agent.AgentPhonePrimary,
        'AgentPhoneMobile': agent.AgentPhoneMobile,
        'AgentPhoneOffice': "212-612-9609",
        'AgentTitle': agent.AgentTitle,
        'AgentEmail': agent.AgentEmail,
        'websiteURL': me.listingData.SeoURL,
        'image': image != false ? me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, false) : false,
        'width': imageWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
      'Agent1': modifier(A1),
      'Agent2': modifier(A2),
      //'Logo': Logo
    }
  }
}