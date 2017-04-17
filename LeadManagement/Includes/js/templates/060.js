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
        "active":false,
        "availableOnPage": 2,
        "layout":false,
 
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text":  'content2',
    "agent":  'content3'
    
  },
  //-------------render--------------
  render : function (me) {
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

    me.textEditorCollection = [{
      'id': 0,
       'height':'35px',
      'text': "SUCCESS STORY ",
      'type': "single-row",
      'mandatory': true
    },{
      'id': 1,
      'height':'35px',
      'text': "No 150",
      'type': "single-row",
      'mandatory': true
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': "After our initial marketing campaign we were able to attract multiple offers from both foreign and domestic buyers. The sellers ultimately went with a cash offer just 1% off the asking price and a 30 day closing. ",
      'type': "property-description",
      'mandatory': true
     },{
      'id': 5,
      'height':'50px',
      'width':795,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#A5A6A9",
      'mandatory': true
     }];
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.customTextLayout(me);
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
         me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
   var showImage = true;
    var options = {
      "logo": { "url": p.LogoURLDark},
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'agent': me.template.agentOptions(me, A1, true)
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;
    //var layoutoption="";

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
                var options = me.template.agentOptions(me, A1, A2, true);
                console.log(options)
            me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                var options = me.template.agentOptions(me, A1, A2, false);
                console.log(options)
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
                    'AgentPhoneOffice': A1.AgentPhoneOffice,
                    'AgentEmail': A1.AgentEmail,
                    'websiteURL': me.listingData.SeoURL, 
                    'AgentPhoto': me.generateImage(80, 102, A1.AgentPhoto, true)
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
        console.log(me.agentData.IdWebsite, layoutoption, "content", layout);
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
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
  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLDark},
      "text3": me.textEditorCollection[3]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },
  agentOptions: function(me, agent,listingdata, image){
    var imageWidth = 111,
        imageHeight = 140;
        console.log(image)
    modifier = function(agent){
      return (agent == false) ? false : {
        'AgentName' : agent.AgentName, 
        'AgentPhonePrimary': agent.AgentPhonePrimary, 
        'AgentPhoneMobile': agent.AgentPhoneMobile, 
        'AgentPhoneOffice': agent.AgentPhoneOffice, 
        'AgentTitle': agent.AgentTitle, 
        'AgentEmail': agent.AgentEmail, 
        'websiteURL': me.listingData.SeoURL, 
       'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true),
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}