var template = {
  "version": 2.1,               
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": false,
  "pdfsettings": {
    "page-height" : "5.63in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'},
            {name: 'FreigDisProMed',  file: 'FreigDisProMed.otf'}],
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "agent":  'content1',    
    "customtextonelayout": 'content2',
    "customtexttwolayout": 'content3'
  },
  
  render : function (me) {
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': 'Please join me and your fellow neighbors for a gathering in Apartment ______.',
      'type': "single-row"
    }, {
      'id': 1,
      'text': 'This two-bedroom, two-bathroom apartment with north, south and west exposures is on the market for an amazing value of $830,000 at best price per square foot. Come and see what a truly great deal this is!',
      'type': "property-description"
    }, {
      'id': 2,
      'text': '<b>When:</b> Day, Date from 5pm – 7pm',
      'type': "single-row"
    }, {
      'id': 3,
      'text': '<b>Where:</b> Address, Apartment ___',
      'type': "single-row"
    }, {
      'id': 4,
      'text': 'Sponsored by Warburg Realty and Bank of America.',
      'type': "single-row"
    }, {
      'id': 5,
      'text': 'Please RSVP to events@warburgrealty.com by ______.',
      'type': "single-row"
    }, {
      'id': 6,
      'text': (A1.AgentAddressHTML == '') ? AD.AgentAddressHTML : A1.AgentAddressHTML,
      'type': "single-row"
    }];
    console.log(me)
    // //load each section
    // me.template.changeHeaderLayout("0", me, true); 
    // me.template.changeImageLayout("0", me, true); 
    // me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), img = true,
    p = me.currentTemplateParams,
    A1   = (p.Agent1 == '') ? p.DefaultAgent : p.Agent1;
    options = me.template.agentOptions(me, A1, img);      //generated JSON for the mustache template
    me.renderSection(section,  "#agentlayout1", options, "agent");        //generate the HTML
  },
  customTextLayout: function(me) {
    var options = {
      text0: me.textEditorCollection[0],
      text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      text3: me.textEditorCollection[3],
      text4: me.textEditorCollection[4],
      text5: me.textEditorCollection[5],
      text6: me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "customtextonelayout");
    me.renderSection(true, null, options, "customtexttwolayout");
  },
  agentOptions: function(me, A1, image){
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
    return { 'Agent1': modifier(A1)  }
  }
}