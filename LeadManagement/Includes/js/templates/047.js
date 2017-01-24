//Warburg Listing Showsheet
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": { //resolution 130.2
    "page-height" : "5.13in",    //1059px
    "page-width" : "8.13in",      //668px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts": [{name: 'FreigDisProMed',    file: 'FreigDisProMed.otf'},
            {name: 'FreigTexProBook',   file: 'FreigTexProBook.otf'},
            {name: 'FreigTexProBookIt', file: 'FreigTexProBookIt.otf'},
            {name: 'FreigSanMedSC',     file: 'FreigSanMedSC.otf'},
            {name: 'FreigSanMed',       file: 'FreigSanMed.otf'}],
  "menu": {
      "cover":{
        "active":true,
        "layouts":[
          {"id":0, "active":true , "name":"image, logo & text"},
          {"id":1, "active":false, "name":"logo & text 1"},
          {"id":2, "active":false, "name":"logo & text 2"}
        ]
      },
      "text":{
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"big font"},
          {"id":1, "active":false, "name":"small font"}
        ]
      },
      "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"one agent"},
            {"id":1, "active":false, "name":"two agents"},
            {"id":2, "active":false, "name":"three agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-Only"}
          ]
        },
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      }
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "cover":          'content1',
    "text":           'content2',
    "textAboveAgent": 'content3',
    "agent":          'content4',
    "textUnderLogo":  'content5'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
        //console.log('AD: '+AD+' A1: '+A1.AgentName+' A2 ' +A2.AgentName+'A3: '+me.newAgentData[3]);
    //general parameters
    me.currentTemplateParams = {
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'width': 680,
      'text': 'Just Sold.',
      'type': "single-row"
    }, {
      'id': 1,
      'width': 680,
      'text': me.listingData.Address,
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'words': 250,
      'wordsPerLine': 8,
      'fontSize': 23
    }, {
      'id': 3,
      'width': 400,
      'text': "Meet Your Warburg Representative:",
      'type': "single-row"
    }, {
      'id': 4,
      'width': 480,
      'height': 200,
      'fontSize': 76,
      'text': "We brought you new neighbors.",
      'type': "multiple-row"
    }, {
      'id': 5,
      'width': 480,
      'height': 200,
      'fontSize': 76,
      'text': "We think you’ll like them.",
      'type': "multiple-row"
    }, {
      'id': 6,
      'width': 300,
      'height': 468,
      'fontSize': 116,
      'text': "Know Your Value.",
      'type': "multiple-row"
    }, {
      'id': 7,
      'text': "654 Madison Avenue, 5th Flr New York, NY 10065",
      'type': "multiple-row"
    }];
    //load each section
    me.template.changeCoverLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.textAboveAgent(me);
    me.template.textUnderLogo(me);
  },
  //-------------sections--------------

  changeCoverLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-cover:visible"),
        p = me.currentTemplateParams;

    switch (layout) {
      case "0":
        var options = {
          text0: me.textEditorCollection[0],
          text1: me.textEditorCollection[1]
        };
        me.renderSection(section, "#coverlayout1", options, "cover");
      break;
      case "1":
        var options = {
           text4: me.textEditorCollection[4],
           text5: me.textEditorCollection[5]
        };
        me.renderSection(section, "#coverlayout2", options, "cover");        
      break;
      case "2":
        var options = {
           text6: me.textEditorCollection[6]
        };
        me.renderSection(section, "#coverlayout3", options, "cover");        
      break;
    }
  },
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions; 

    switch (action){
      case "layout":
        conditions = [ me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0,  me.agentScheme[1] == 0, layout == 0 , layout == 2 && me.agentScheme[2] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
      break;
      case "content":
        conditions = [ me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0, me.agentScheme[0] == 0, me.agentScheme[0] == 2 && me.agentScheme[2] == 0 ]; 
        me.template.changeData(me, 1, layout, section, conditions);
      break;
      case "source":
        conditions = [ layout == 1, me.agentScheme[0] == 1 && me.agentScheme[1] == 0, me.agentScheme[1] == 0, me.agentScheme[0] == 0 || layout == 1, me.agentScheme[0] == 2];
        me.template.changeData(me, 2, layout, section, conditions);       
      break;
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var l = me.currentTemplateParams.Listing, words = 250;

    me.textEditorCollection[2].fontSize = (layout == 0) ? 23 : 20;
    var options = {
      text3: me.textEditorCollection[2] 
    };

    me.renderSection(section, "#textlayout1", options, "text");
  },
  textAboveAgent : function(me){
    var options = {
      text3: me.textEditorCollection[3]
    };
    me.renderSection(true, null, options, "textAboveAgent");
  },
  textUnderLogo : function(me) {
    var options = {
      text7: me.textEditorCollection[7]
    };
    me.renderSection(true, null, options, "textUnderLogo");
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'available', true );
      break;
      case '[0,0,1]':
      case '[1,0,1]':
      case '[2,0,1]':
      case '[0,1,1]':
      case '[1,1,1]':
      case '[2,1,1]':
        modifier('layout',  1, 'active',    false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  2, 'active',    false ),
        modifier('layout',  2, 'available', false ),
        modifier('layout',  0, 'active',    true);
        me.updateMenuSettings('agent', 0, 'layout');
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[2,0,0]':
      case '[2,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 2, 'layout');
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'available', true );
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
    }
  },
  agentOptions: function(me, A1, A2, A3, image){
    var imageWidth = 100,
        imageHeight = 120;

    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
            'imageWidth': imageWidth,
            'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2), 'Agent3': modifier(A3)}
  },
  changeData: function(me, schemeNumber, layout, section, conditions){
    p = me.currentTemplateParams,

    A1   = conditions[0] ? p.DefaultAgent : p.Agent1;
    A2   = conditions[1] ? p.Agent2 : conditions[4] ? p.Agent2 : false;
    A3   = conditions[4] ? p.Agent3 : false;
    img  = conditions[2] ? true : false;
    name = conditions[3] ? "#agentlayout1" : conditions[4] ? "#agentlayout3" : "#agentlayout2"; //layout1 for single agent (image on the left and text on the right); layout2 - two agents (image on top and text below)

    //custom layout for 3 agents & no photo
    if (name == "#agentlayout3" && !img) {
      name = "#agentlayout4";
    };
    
    options = me.template.agentOptions(me, A1, A2, A3, img);      //generated JSON for the mustache template
    me.renderSection(section, name, options, "agent");        //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);          //update scheme
    me.template.updateAgentMenu(me);                          //update UI
  }
}