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
    "page-count" : 4            
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
   "fonts": [{name: 'MinionProRegular', file: 'MinionProRegular.otf'},
            ],
  "menu": false
  ,
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    // "textonepagetwo": 'content3',
    // "imagepagethree":  'content3',
    "textonepagefour"  :  'content4' 
  },  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0,0,0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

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
     },      {
      'id': 1,
      'height':'500px',
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }, {
      'id': 2,
      'Bedroom': me.listingData.Bedroom,
      'Bathroom': me.listingData.BathsCombined,
      'AddrZip': me.listingData.AddrZip,
      'Channel': me.listingData.Channel,
      'AdvertiserName': me.listingData.AdvertiserName,
      'text': "• "+me.listingData.Bedroom+" Bedrooms <br>• "+me.listingData.BathsCombined+" Bathrooms",
      'type': "bulleted-list",
     }, {
      'id': 3,   
      'AdvertiserName': me.listingData.AdvertiserName,
      'Address': AD.AgentAddressHTML.replace(/,/g, ''),
      'AgentPhonePrimary': AD.AgentPhonePrimary,
      'AgentEmail': AD.AgentEmail
     }];
     console.log(AD.AgentAddressHTML)

   //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    // me.template.textOnePageTwo(me); 
    me.template.textOnePageFour(me);

  },//-------------sections--------------
  changeHeaderLayout : function(layout, me, add){    
    var section = (add == true) ? true : me.modal.find(".js-header:visible");       
    var options = {
      "text0": me.textEditorCollection[0]
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  }, 

  textPageFour : function(me){
    var p = me.currentTemplateParams;

    var options = {
        'listingComments': me.textEditorCollection[1],
        'Bedroom':me.listingData.Bedroom,
        'Bathroom':me.listingData.BathsCombined,
        'AddrZip':me.listingData.AddrZip,
        'Channel':me.listingData.Channel,
        'AdvertiserName':me.listingData.AdvertiserName
      };
    console.log(p.Listing);
    me.renderSection(true, null, options, "textpagefour") 
  },

  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

      var options = {
          "text1": me.textEditorCollection[1],
          "text2": me.textEditorCollection[2]
        };
        // console.log(p.Listing);
    me.renderSection(section, "#textlayout1", options, "text");
  },

  textOnePageFour : function(me){
    var options = {
      "text3": me.textEditorCollection[3]
    };
    me.renderSection(true, null, options, "textonepagefour");
  }
}