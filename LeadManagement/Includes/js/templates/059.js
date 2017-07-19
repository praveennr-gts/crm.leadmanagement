var template = {
  "version": 2.1,    
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "pagesName": ["Front", "Inside - Left", "Inside - Right", "Back"],
  "pagesOrder": [2,3,4,1], 
  "imageasbackground": false,
  "multipleagents": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px changed to 1336 and 120px/in resolution 
    "page-width" : "17.13in",     //2230px changed to 2056 and 120px/in resolution (because of the "empty row issue")
    "page-count" : 2              
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 2,
  "fonts": [{name: 'HNBdCn', file: 'HelveticaNeueLTPro-BdCn.otf'},
            {name: 'HNCn',   file: 'HelveticaNeueLTPro-Cn.otf'},
            {name: 'HNLt', file: 'HelveticaNeueLTPro-Lt.otf'},
            {name: 'HNLtCn',   file: 'HelveticaNeueLTPro-LtCn.otf'},
            {name: 'HNMdCn', file: 'HelveticaNeueLTPro-MdCn.otf'},
            {name: 'Sentinel-Book',   file: 'Sentinel-Book.otf'}],
  "menu": {
    "header": false,
    "image": false,
    "text":false,
    "agent": {
      "active":true,
      "availableOnPage": 1,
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
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "textpageoneone":  'content6',
    "textonepagetwo": 'content5',
    "textonepagethree": 'content7'
  },

  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent
    // me.headerScheme = [0];
    // console.log(me);
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    var bedroomText =  (me.listingData.Bedroom>1) ? ' BEDS / ' : ' BED / ',
        bathText = (me.listingData.BathsFull>1) ? ' BATHS' : ' BATH',
        SqFeetInteriorDisplay = (me.listingData.SqFeetInteriorDisplay != '') ? Math.round(me.listingData.SqFeetInteriorDisplay) + ' SF' : ' ',
        tax = (me.listingData.RealEstateTaxMonthly != '') ? 'RET: ' + me.listingData.RealEstateTaxMonthly + '/ MO' : '';

    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 1,
      'height':'50px',
      'width':795,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#CECED0",
      'mandatory': false
    }, {
      'id': 2,
      'height':'74px',
      'width':795,
      'text':  me.listingData.Neighborhood,
      'type': "single-row",
      'color':"#CECED0",
      'mandatory': false
    }, {
      'id': 3, 
      'bedroom': me.listingData.Bedroom,
      'baths':   me.listingData.BathsFull,
      'price':   me.listingData.Price,
      'address': me.listingData.Address + '<br />' + me.listingData.AddrCity + ', ' + me.listingData.AddrStateAbbr + ' ' + me.listingData.AddrZip,
      'propertyType':    me.listingData.DecodePropertyType,
      'surface': (me.listingData.SqFeetInteriorDisplay != '') ? me.listingData.SqFeetInteriorDisplay + ' SF' : '',
      'mls':     me.listingData.IdMLS,
      'rooms': parseInt(me.listingData.Bedroom) + parseInt(me.listingData.BathsFull),
      'amenities': me.listingData.Inclusions.split(",").join(";<br>") ,
      'tax': me.listingData.RealEstateTaxMonthly,
      'bedroomText': ((me.listingData.Bedroom)>1) ? 'BEDS' : 'BED',
      'roomText': ((parseInt(me.listingData.Bedroom) + parseInt(me.listingData.BathsFull))>1) ? 'ROOMS' : 'ROOM',
      'bathText': ((me.listingData.BathsFull)>1) ? 'BATHS' : 'BATH',
      'type': "property-description",
    }, {
      'id': 4,
      'text': me.listingData.Address + '<br />' + me.listingData.AddrCity + ', ' + me.listingData.AddrStateAbbr + ' ' + me.listingData.AddrZip,
      'type': "property-description",
      'mandatory': false,
      'width': 425
    }, {
      'id': 5,
      'text': me.listingData.Price,
      'type': 'single-row',
      'mandatory': false
    }, {
      'id': 6,
      'text': me.listingData.DecodePropertyType + '<br />' + me.listingData.Bedroom + bedroomText + me.listingData.BathsFull + bathText + '<br />' + SqFeetInteriorDisplay.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + '<br/>' + tax,
      'type': 'property-description'
    }];

    console.log(me.textEditorCollection[6])
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout"); 
  },

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    var size = [1026, 635]; 
    var images = me.renderImage(size);
    var options = {
      text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      logo : "https://xcelerate-us.s3.amazonaws.com/logos/custom/core/CORE-logo.png",
      IMAGE: { height : size[0]}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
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
    var options = {
      text0: me.textEditorCollection[0],
      text3: me.textEditorCollection[3],
      text4: me.textEditorCollection[4],
      text5: me.textEditorCollection[5],
      text6: me.textEditorCollection[6]
    };
    me.renderSection(section, "#textlayout1", options, "text");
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
        modifier('layout',  1, 'active', false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  2, 'active', false ),
        modifier('layout',  2, 'available', false ),
        modifier('layout',  0, 'active', true);
        me.updateMenuSettings('agent', 0, 'layout');
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[2,0,0]':
      case '[2,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'available', true );
        modifier('layout',  0, 'active', false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
    }
  },

  agentOptions: function(me, A1, A2, A3, image){
    var imageWidth = 130,
        imageHeight = 100;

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
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2), 'Agent3': modifier(A3)  }
  },

  changeData: function(me, schemeNumber, layout, section, conditions){
    p = me.currentTemplateParams,
    A1   = conditions[0] ? p.DefaultAgent : (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    A2   = conditions[1] ? p.Agent2 : conditions[4] ? p.Agent2 : false;
    A3   = conditions[4] ? p.Agent3 : false;
    img  = conditions[2] ? true : false;
    name = conditions[3] ? "#agentlayout1" : conditions[4] ? "#agentlayout1" : "#agentlayout1"; //layout1 for single agent (image on the left and text on the right); layout2 - two agents (image on top and text below)
    
    options = me.template.agentOptions(me, A1, A2, A3, img);      //generated JSON for the mustache template
    me.renderSection(section, name, options, "agent");        //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);          //update scheme
    me.template.updateAgentMenu(me);                          //update UI
  }
}