var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in"       //1124px
  },
  "logocolor": 'white',
  "fonts": [{name: 'FreigDisProMed', file: 'FreigDisProMed.otf'},
            {name: 'GillSansLight',   file: 'GillSansLight.ttf'},
            {name: 'FreightDispProMedItlc', file: 'FreightDispProMedItlc.otf'}
            ],
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "layout":{
        "options":[
          { "id":0, "active":true , "name":"one agent"},
          { "id":1, "active":false, "name":"two agents"}
        ]
      },
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "image": 'content1',
    "agent":  'content2',
    "text":   'content3'
    // "image":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1];
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, 'black'), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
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

    var l = me.currentTemplateParams.Listing;
    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(l.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 1,
      'text': l.AddrDisplay,
      'width': 450,
      'type': "single-row"
    }, {
      'id': 2,
      'text': l.AddressFormatted,
      'type': "single-row",
      'height': '50px'
    }, {
      'id': 3,
      'text': l.AddrCity + ', ' + l.AddrState + ' ' + l.AddrZip,
      'type': "single-row"
    }, {
      'id': 4,
      'text': parseInt(l.SqFeetInteriorDisplay).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' sf &nbsp; &nbsp;| &nbsp;' + l.Bedroom + " " + (((l.Bedroom)>1) ? ' &nbsp;bedrooms' : ' &nbsp;bedroom') + "  &nbsp;|  &nbsp;"+l.BathsFull+" "+(((l.BathsFull)>1) ? ' &nbsp;bathrooms' : ' &nbsp;bathroom'),
      'type': "single-row",
      'mandatory': true,
      'height': '35px'
    }, {
      'id': 5,
      'text': l.Price + ' &nbsp;| &nbsp;' + 'MLS #&nbsp;' + l.IdMLS,
      'type': "single-row",
      'mandatory': true,
      'height': '35px'
    }];

    //load each section
    // me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);

    //keep track of the changes done to the agent menu
    me.template.updateAgentMenu(me);
  },

  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    me.storeImages();
    switch (layout) {
      case "0":
        //          H  , W   , h  , w 
        var size = [445, 1124, 280, 372]; 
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
        var size = [445, 1124, 280, 560]; 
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
    console.log(me.agentScheme);
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {  
        text0: me.textEditorCollection[0],
        text1: me.textEditorCollection[1],
        text2: me.textEditorCollection[2],
        text3: me.textEditorCollection[3],
        text4: me.textEditorCollection[4],
        text5: me.textEditorCollection[5],
        agent: me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL)
      };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions;
    var p = me.currentTemplateParams;
    switch (action){
      case "layout":
        conditions = [ me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0, me.agentScheme[1] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
      break;
      case "content":
        conditions = [ me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0]; 
        me.template.changeData(me, 1, layout, section, conditions);
      break;
      case "source":
        conditions = [ layout == 1, me.agentScheme[0] == 1 && layout == 0, me.agentScheme[1] == 0]; 
        me.template.changeData(me, 2, layout, section, conditions);
      break;
    }
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('layout',  1, 'available', true );
      break;
      case '[0,0,1]':
      case '[1,0,1]':
      case '[0,1,1]':
      case '[1,1,1]':
        modifier('layout',  1, 'active', false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  0, 'active', true);
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  0, 'active', false );
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  0, 'active', false )
      break;
    }
    
  },

  agentOptions: function(me, A1, A2, Logo){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': 'c ' + A.AgentPhonePrimary,
            'AgentPhoneOffice': 'o ' + A.AgentPhoneOffice,
            'AgentPhoto': me.generateImage(80, 102, A.AgentPhoto, true)
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        'Logo': Logo
    }
  },

  changeData: function(me, schemeNumber, layout, section, conditions){
    var p = me.currentTemplateParams,

        A1   = conditions[0] || p.Agent1 == false ? p.DefaultAgent : p.Agent1,
        A2   = conditions[1] ? p.Agent2 : false,
        img  = p.LogoURL,
        name = "#agentlayout1";

        options = me.template.agentOptions(me, A1, A2, img);      //generated JSON for the mustache template

    me.renderSection(section, name, options, "agent");            //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);              //update scheme
    me.template.updateAgentMenu(me);                              //update UI
  },
}