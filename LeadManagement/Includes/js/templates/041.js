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
    "page-count" : 6            
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "menu": false
  ,
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    "textpagethree": 'content3',
     "textpagesix": 'content4'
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
      'text':me.listingData.AddressDisplay,
      'type': "single-row"
     },{
      'id': 1,
      'height':'1075px',
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }, {
      'id': 2,
      'Bedroom': me.listingData.Bedroom,
      'Bathroom': me.listingData.BathsCombined,
      'AddrZip': me.listingData.AddrZip,
      'Channel': me.listingData.Channel,
      'AdvertiserName': me.listingData.AdvertiserName
     }, {
      'id':3,
      'height':'500px',
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     },{
      'id': 4,   
      'AdvertiserName': me.listingData.AdvertiserName,
      'Address': me.listingData.Address,
      'AddrCity': me.listingData.AddrCity,
      'AddrZip': me.listingData.AddrZip,
      'ContactPhone': me.listingData.ContactPhone,
      'ContactEmail': me.listingData.ContactEmail
     }];

   //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    me.template.textPageThree(me); 
    me.template.textPageSix(me); 

  },//-------------sections--------------
  changeHeaderLayout : function(layout, me, add){    
    var section = (add == true) ? true : me.modal.find(".js-header:visible");       
    var options = {
      "text0": me.textEditorCollection[0]
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  }, 

  textPageThree : function(me){
    var p = me.currentTemplateParams;

    var options = {
          "text1": me.textEditorCollection[3],
          "text2": me.textEditorCollection[2]
        };

    me.renderSection(true, null, options, "textpagethree") 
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

  textPageSix : function(me){
    var p = me.currentTemplateParams;

      var options = {
      "text3": me.textEditorCollection[4]
    };

    me.renderSection(true, null, options, "textpagesix") 
  }
  
}