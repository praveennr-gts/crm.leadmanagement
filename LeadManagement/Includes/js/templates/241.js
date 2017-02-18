var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"newsletter",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,               //for layouts with multiple agents(value: true or false)
  "logocolor": 'black',        
  "hasLayoutsInComponentsFolder": true,
  "menu": {
      "header":false,
      "agent": {
        "active":true, 
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      }
  },
  "config": { //each section is inserted inside the base html at a specific position
    "text":   'content1',
    "footer":  'content2',
    "agent":  'content3',
    "header":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'broker':me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
    }; 

    var l = me.currentTemplateParams.Listing, date1="", date2="", time1="",
    OpenHouseDate;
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

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address+''+(( l.Subdivision == '') ? '' : ' | ' + me.listingData.Subdivision)+''+(( l.AddrCity == '') ? '' : ' | ' + me.listingData.AddrCity),
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.SeoURL,
      'type': "single-row"
    },{
      'id': 2,
       'text':' TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE TAGLINE ',
      'type': "multiple-row"
    },{
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 4,
      'text':me.agentData.BrokerName,
      'type': "single-row"
    },{
      'id': 5,
      'text':'OPEN HOUSE . '+ date1 + time1,
      'type': "single-row"
    },{
      'id': 6,
      'text':me.listingData.Bedroom+' BEDROOMS '+ ' • '+me.listingData.BathsCombined+' BATHS '+ ' • '+me.listingData.SqFeetInteriorDisplay+' SQ FT '+' • '+me.listingData.Price+'  • '+' MLS '+me.listingData.IdMLS,
      'type': "single-row"
    },{
      'id': 7,
      'text':' SUBJECT SUBJECT SUBJECT SUBJECT SUBJECT SUBJECT ',
      'type': "multiple-row"
    }];

    //load each section
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true,'layout');
    me.template.changeHeaderLayout("0", me, true);
   
   
  },
  //-------------sections--------------

  changeHeaderLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    
    var options = {         
      "text7": me.textEditorCollection[7],
        logo: "https://xcelerate-us.s3.amazonaws.com/logos/dark/kuper_horz.png"
      };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
 

  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3],
      "text4": me.textEditorCollection[4],
      "text5": me.textEditorCollection[5],
      "text6": me.textEditorCollection[6],
      "text7": me.textEditorCollection[7],
      
       "agent": me.template.agentOptions(me, A1, A2, me.agentScheme[0]==1)
    };
    me.renderSection(section,"#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions; 
    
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
  agentOptions: function(me, A1, A2, image){
    var imageWidth = 111,
        imageHeight = 140;

    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentAddressHTML': a.AgentAddressHTML,
            'AgentPhoto': image && a.AgentPhoto != '' ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
            'imageWidth': imageWidth,
            'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2) }
  },
  changeData: function(me, schemeNumber, layout, section, conditions){
    var p = me.currentTemplateParams,

        A1   = conditions[0] || p.Agent1 == false ? p.DefaultAgent : p.Agent1,
        A2   = conditions[1] ? p.Agent2 : false,
        img  = conditions[2] ? true : false,
        name = "#agentlayout1";

        options = me.template.agentOptions(me, A1, A2, img);      //generated JSON for the mustache template
        console.log(options);
    me.renderSection(section, name, options, "agent");            //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);              //update scheme
    me.template.updateAgentMenu(me);                              //update UI
  },
}