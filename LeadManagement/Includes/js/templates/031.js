var template = {                   
  "version": 2.1,                 //version 2.1; 
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,             //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "8.27in",     //1075px
    "page-width" : "11.69in",     //1520px
    "page-count" : 2            
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
   "fonts": [{name: 'MinionProRegular', file: 'MinionProRegular.otf'},
            ],
  "menu": {
      "header":false,
      "image":false,
      "text":{
        "active":false,
        "layouts":[
          {"id":0, "active":true ,  "name":"Description with images"},
          {"id":1, "active":false , "name":"Description with floor plan"}         
        ]
      },
      "agent": false,
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "textpageoneone": 'content2'   
  },  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        console.log(AD)
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 
    me.textEditorCollection = [{
      'id': 0,
      'text':me.listingData.AddrDisplay+" "+me.listingData.AddrZip,
      'type': "single-row"
     },
     {
      'id': 1,
      'height':'500px',
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     },
     {
      'id': 2,
      'height':'500px',
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }];
   //load each section
    me.template.changeHeaderLayout("0", me, true);  
    me.template.changeTextLayout("0", me, true);  
  },//-------------sections--------------
  changeHeaderLayout : function(layout, me, add){    
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
       //for this type of layout we don't have any options available so we only need to load the default content
    var options = {
      "text": me.textEditorCollection[0]
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  }, 
  changeTextLayout : function(layout, me, add){
    var sectionOne = (add == true) ? true : me.modal.find(".js-one:visible");
    console.log("Section: "+sectionOne);
   // var sectionTwo = (add == true) ? true : me.modal.find(".js-two:visible");
    var p = me.currentTemplateParams, 
    A = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    console.log(p.DefaultAgent);
  switch (layout) {
    case "0":
     console.log("layout>>"+layout);
        var options = {
            'listingComments': me.textEditorCollection[1],
            'Bedroom':p.Listing.Bedroom,
            'Bathroom':p.Listing.BathsCombined,
            'Price':p.Listing.Price,
            'AddrZip':p.Listing.AddrZip,
            'Channel':p.Listing.Channel,
            'AdvertiserName':p.Listing.AdvertiserName

        };
        console.log(p.Listing);
        me.renderSection(sectionOne, "#textpageoneonelayout1", options, "textpageoneone");          
    break;
    case "1": 
      console.log("layout>>"+layout);     

      var options = {
            'listingComments': me.textEditorCollection[2],          
            'AdvertiserName':p.Listing.AdvertiserName,
            'Address':p.DefaultAgent.AgentAddressHTML.replace(/,/g, ''),
            'ContactPhone':p.DefaultAgent.AgentPhonePrimary,
            'ContactEmail':p.DefaultAgent.AgentEmail
        };
        me.renderSection(sectionOne, "#textpageonetwolayout1", options, "textpageoneone");          
    break; 
  }   
  }
}