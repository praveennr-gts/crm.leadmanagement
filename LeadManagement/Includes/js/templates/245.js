var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                  //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,       //for layouts with multiple agents(value: true or false)
  "logocolor": 'black',        
  "hasLayoutsInComponentsFolder": true,
  "compatibleWithPM2": true, 
  "menu": {
    "header": false,
    "image": false,
    "text":false,
    "agent": {
      "active":true,
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false,
  },

  "config": { //each section is inserted inside the base html at a specific position
    "header":   'content1',
    "text": 'content2',
    "textonepageone": 'content3',
    "agent":  'content4',
    "footer":  'content5',
    "image": 'content6'

  },
  //-------------render--------------
  render : function (me, selector) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'broker': me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    };

    var l = me.currentTemplateParams.Listing, date1="", date2="", time1="",
    OpenHouseDate, SqFeetInteriorDisplay;
    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    var days = ['Sunday','Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'];
    if(l.OpenHouseDate != '' && l.OpenHouseDate != null) {
        date1 = l.OpenHouseDate;
        var date1_split = date1.split("/");
        date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1];
      }
    if(l.OpenHouseDate2 != '' && l.OpenHouseDate2 != null) {
        date2 = l.OpenHouseDate2;
        var date2_split = date2.split("/");
        date2 = "- "+date2_split[1];
      }
    if(l.OpenHouseTime != '' && l.OpenHouseTime != null) {
        time1 = " | "+l.OpenHouseTime;
      }

    SqFeetInteriorDisplay = Math.round(l.SqFeetInteriorDisplay); //l.;
    console.log(SqFeetInteriorDisplay);
    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(l.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 1,
      'text': l.AdvertiserName,
      'width': 450,
      'type': "single-row"
    }, {
      'id': 2,
      'text': l.AddressFormatted + ', ' + l.AddrCity + ', ' + l.AddrState,
      'type': "single-row"
    }, {
      'id': 3, 
      'price':   l.Price,
      'charges': l.MonthlyCCMaintainence,
      'propertyType':    l.DecodePropertyType,
      'mls':     l.IdMLS,
      'amenities': l.Inclusions.replace(/,/g, ", "),
      'bedroom': l.Bedroom,
      'fullbath':   l.BathsFull,
      'halfbath': (l.BathsPartial != '') ? l.BathsPartial : '-',
      'interior': (l.SqFeetInteriorDisplay != '') ? SqFeetInteriorDisplay.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") : '-',
      'exterior': (l.LotSizeDisplay != '') ? parseFloat(l.LotSizeDisplay) + ' Acres' : '',
      'builtYear': l.BuiltYear,
      'SeoURL': l.SeoURL
    }, {
      'id': 4,
      'AdvertiserName': l.AdvertiserName,
      'AgentAddressHTML': me.currentTemplateParams.Agent1.AgentAddressHTML
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textOnePageOne(me);
  },

  changeHeaderLayout : function(layout, me, add, selector) {
    var section = (add == true) ? true : selector.find(".js-header:visible");
    var p = me.currentTemplateParams;

    var options = {  
        text1: me.textEditorCollection[1],
        text2: me.textEditorCollection[2],
        text3: me.textEditorCollection[3],
        'LogoURL': p.LogoURL,
        IMAGE: { 'height': 400, 'width': 600, 'SeoURL': me.listingData.SeoURL}
      };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeTextLayout : function(layout, me, add, selector) {
    var section = (add == true) ? true : selector.find(".js-text:visible");
    var p = me.currentTemplateParams;

    var options = {  
        text0: me.textEditorCollection[0],
        text1: me.textEditorCollection[1],
        text2: me.textEditorCollection[2],
        text3: me.textEditorCollection[3]
      };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  textOnePageOne : function(me) {
    var options = {
      "text3": me.textEditorCollection[3],
      "text1": me.textEditorCollection[1]
    };
    me.renderSection(true, null, options, "textonepageone");
  },

  changeAgentLayout : function (layout, me, add, action, selector) {
    var section = (add == true) ? true : selector.find(".js-agent:visible"), conditions,conditions1; 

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

  changeFooterLayout: function(layout, me, add, selector) {
    var section = (add == true) ? true : selector.find(".js-footer:visible");
    var options = {
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },

  changeImageLayout: function(layout, me, add, selector) {
    var section = (add == true) ? true : selector.find(".js-image:visible");
        p = me.currentTemplateParams;
    var options = {
      IMAGE: { 'height': 200, 'width': 200, 'SeoURL': me.listingData.SeoURL}
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },

  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ 
      var selector = (me.template.compatibleWithPM2) ? me.modal.find('.js-activate-suboption option[action="'+action+'"][layout="'+layout+'"]') : me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]');
      selector.attr(attribute, state)
    };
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
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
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
      break;
    }
    // console.log(me.agentScheme);
  },

  agentOptions: function(me, A1, A2, A3, image){
    var imageWidth = 150,
        imageHeight = 180;

    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentUrl': a.AgentUrl,
            'AgentId': a.AgentId,
            'AgentPhonePrimary': a.AgentPhonePrimary,
            'AgentPhoneOffice': a.AgentPhoneOffice,
            'AgentAddressHTML': a.AgentAddressHTML,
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
    console.log(A1,A2,A3);
    options = me.template.agentOptions(me, A1, A2, A3, img);      //generated JSON for the mustache template
    me.renderSection(section, name, options, "agent");        //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);          //update scheme
    me.template.updateAgentMenu(me);                          //update UI
  }
}