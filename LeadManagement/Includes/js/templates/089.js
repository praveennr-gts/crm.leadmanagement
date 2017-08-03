//Today TriFold
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px changed to 1336 and 120px/in resolution 
    "page-width" : "25.63in",     //3337px changed to 3076 and 120px/in resolution (because of the "empty row issue") -0.084
    "page-count" : 2
  },
  "custompreview": true, 
  "pageperview": 3,
  "fontFamily" : 0,   // 0: "Didot-Bold", 1: "Gotham-Light"
  "fonts": [{name: 'Gotham-Bold', file: 'Gotham-Bold.otf'},
            {name: 'Gotham-BoldItalic', file: 'Gotham-BoldItalic.otf'},
            {name: 'Gotham-Light', file: 'Gotham-Light.otf'},
            {name: 'Didot-Bold', file: 'Didot-Bold.ttf'}],
  "menu": {
    "header":{
      "active":true,
      "availableOnPage": 3,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"white logo"},
          {"id":1, "active":false, "name":"black logo"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true, "name":"DIDOT Font"},
          {"id":1, "active":false, "name":"GOTHAM Font"}
        ]
      }
    },
    "image":false,
    "text":false,
    "agent": {
      "active":false,
      "availableOnPage": 2,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true , "name":"Headshot"},
          {"id":1, "active":false, "name":"Text-Only"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    "imagetextpagetwo": 'content3',
    // "imagetextpagefour": 'content4',
    "agent": 'content4'
  },

  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {      
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
     }, {
      'id': 1,
      'text': me.listingData.AddrCity,
      'type': "single-row"
     }, {
      'id': 2,
      'text': me.listingData.Address,
      'type': "single-row"
     }, {
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }];
    
    //load each section
    // me.template.pageOneImageTextLayout(me);
    me.template.pageTwoTextImageLayout(me);
    me.template.changeHeaderLayout("0", me, true, "layout");
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
    // me.template.pageFourImageTextLayout(me);
    // me.template.pageFourImageLayout(me);
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add, action){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
        me.storeImages();
    //          H  , W   
    var size = [1335, 1025]; 
    var images = me.renderImage(size); 
    //for this type of layout we don't have any options available so we only need to load the default content
    var headerLayout = ($('.js-activate-suboption[element="header"][active="true"]').attr("layout"));
    // console.log(layoutName);
    switch (action) {
      case "layout":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': p.LogoURLWhite},
               color: "#FFFFFF",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': p.LogoURLDark},
               color: "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
      break;
      case "content":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Didot-Bold"
            };
            me.template.fontFamily = 0;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Gotham-Bold"
            };
            me.template.fontFamily = 1;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
    }
  },
  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible"),
      options ={
        "text2": me.textEditorCollection[2],
        "text3": me.textEditorCollection[3]
      };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  //imagetextpagetwo
  pageTwoTextImageLayout: function(me) {
    var options = {
      "text2": me.textEditorCollection[2]
    };
    me.renderSection(true, null, options, "imagetextpagetwo");
  },
  changeAgentLayout : function (layout, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout);

    if (action == "layout") me.selectedAgentLayout = layout;
    if (action == "content") me.selectedAgentContent = layout;
    
    var showImage = (me.selectedAgentContent == 0) ? true : false;
    console.log(agentData[0])
    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = { 
          left: { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "50%") 
            },
          right: false
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
      case 1:
        options = {
            left: { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "40%") 
            },
            right: { 
              "agent": me.template.agentOptions(me, agentData[1], showImage, 120, 145, 1, "40%") 
            }
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
    }
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'office': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'designation': agent.AgentDesignation,
        'address': agent.AgentAddressHTML.replace(' <br/>', ', '), 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}