var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"newsletter",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'white',
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Light.ttf'},
            {name: 'MercuryDisplayBoldItalic',   file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'}],
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "pageoneimageone":'content1',
    "pagetwoimageone":'content2'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      //'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.Subdivision+' | '+me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 290
      },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsCombined,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.IdMLS,
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': "Offered for " +me.listingData.Price,
        'type': "single-row",
        'height': 47
      },{
        'id': 7,
        'text': me.listingData.BathsFull,
        'type': "single-row",
        'height': 47
      },{
        'id': 8,
        'text': me.listingData.BathsPartial,
        'type': "single-row",
        'height': 47
      }
      ,{
        'id': 9,
        'text1': me.listingData.OpenHouseTime,
        'text2':me.listingData.OpenHouseDate,
        'type': "single-row",
        'height': 47
      },{
        'id': 10,
        'text':"*CASH GRAB BAG*",
        'type': "single-row",
        'height': 47
      }];
    //load each section
    me.template.PageOneImageOne(me);
    me.template.changeAgentLayout("0", me, true, "layout");
  },
  //-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],                        
      "text9": me.textEditorCollection[9],                              
      "text10": me.textEditorCollection[10]
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },
  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-one:visible"),
        p = me.currentTemplateParams;

        me.storeImages();

        switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;
        switch (layout) {
          case "0":
                 var options = {
                          "agent": me.template.agentOptions(me, A1, A2),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "text7": me.textEditorCollection[7],
                          "text8": me.textEditorCollection[8] 
                          //"Logo": { "url": p.LogoURL, "width": 359, "height" : 70 }
                        };
                console.log(".."+JSON.stringify(options));
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
          case "1": 
                 var options = {
                          "agent": me.template.agentOptions(me, A1, false),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5]
                        };
                        console.log(options);
                me.renderSection(section, "#pagetwoimageonelayout1", options, "pagetwoimageone");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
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
 
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
       

    modifier = function(agent){

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'phone': agent.AgentPhonePrimary,
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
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