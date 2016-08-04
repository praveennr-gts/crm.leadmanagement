var template = {
  "version": 2,
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts": false
           }
        ]
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//footer
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
     },
     {//themes
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ]
       },
       {//page
          "active":false,
          "subsections":[
             {
                "title":"floorplan",
                "layouts":false
             }
          ],
          "name": "page"
        }
  ],
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "image":  'content4',
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false;
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1
    }; 

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content
    var options = {
        logo: 'https://xcelerate-us.s3.amazonaws.com/logos/custom/bhhsnj/bhhsnj-sale-logogrey2.png'
      };
      me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), 
      p = me.currentTemplateParams,
      A1 = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    options = me.template.agentOptions(me, A1, true);      //generated JSON for the mustache template
    me.renderSection(section, "#agentlayout1", options, "agent");        //generate the HTML
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var l = me.currentTemplateParams.Listing, words = 200;
    
    var options = {
       text3: {'id': 0, 'text': (me.getEditorText({'id': 0, 'words': words}) != '') ? me.getEditorText({'id': 0, 'words': words}) : l.CommentsLong, 'words': words , 'wordsPerLine': 8 },
       text4: {'id': 4, 
               'bedroom': l.Bedroom,
               'baths':   l.BathsCombined,
               'price':   l.Price,
               'acres':  l.LotSizeDisplay,
               'type':    l.DecodePropertyType,
               'surface': l.SqFeetInteriorDisplay + ' sq. ft.',
               'mls':     l.IdMLS,
               'BuiltYear': l.BuiltYear,
               'SeoURL': l.SeoURL}
    };

    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-image:visible");
    var p = me.currentTemplateParams;
    
        var options = {
           text5: { 'id': 1, 
                    'Address1': p.Listing.Address,
                    'Address2': p.Listing.AddrCity + ', ' + p.Listing.AddrStateAbbr + ' ' + p.Listing.AddrZip,
                  },
           };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  
  agentOptions: function(me, A1, image){
    var imageWidth = 100,
        imageHeight = 120,
        FacebookUrl = me.currentTemplateParams.DefaultAgent.FacebookUrl,
        InstagramUrl = me.currentTemplateParams.DefaultAgent.InstagramUrl,
        LinkedInUrl = me.currentTemplateParams.DefaultAgent.LinkedInUrl,
        TwitterUrl = me.currentTemplateParams.DefaultAgent.TwitterUrl;
        AdvertiserName = me.currentTemplateParams.Listing.AdvertiserName;
    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentPhoneOffice': a.AgentPhoneOffice.replace(/\+1/g,""),
            'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
            'AgentUrl': a.AgentUrl,
            'AdvertiserName': AdvertiserName,
            'AgentAddress': a.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""),
            'imageWidth': imageWidth,
            'imageHeight': imageHeight,
            'FacebookUrl': (FacebookUrl) ? FacebookUrl : false,
            'InstagramUrl': (InstagramUrl) ? InstagramUrl : false,
            'LinkedInUrl': (LinkedInUrl) ? LinkedInUrl : false,
            'TwitterUrl': (TwitterUrl) ? TwitterUrl : false
      }
    };
    return { 'Agent1': modifier(A1) }
  },
  
  textEditor : function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var x = [], y = [], i;

    $.each($(".js-property-details tr"), function(index, value ) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
            '<div class="js-add-info add-info">Add new</div>' +
            '<div class="wrap-btn">' +
                '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
            '</div>' +
            '<div class="js-info-overlay info-overlay">'+
              '<div><input name="name" type="text" placeholder="Name"></div>' +
              '<div><input name="value" type="text" placeholder="Value"></div>' +
              '<div>' +
                '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
                '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
              '</div>' +
            '</div>'
        '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
        $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function () {
        $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function () {
        $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function () {
        var content = '',i = 0,j = 0,x = [],y = [],color;
        $.each($(".js-editing-textarea > div"), function(index, value ) {
          if ($(value).find('input').val() != ''){
            x[index] = $(value).find('input').val();
            y[index] = $(value).find('label').text().toUpperCase();
          };
        });
        $(".js-edit-box").remove();
        for ( i=0; i < x.length; i++) {
          color =  (i % 2 === 0)  ? '#796F6E' : '#958A88';
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="173" align="left" style="padding:12px 15px; letter-spacing: 1pt;">'+y[i]+'</td><td height="20" width="175" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 21px;">'+ x[i] +'</td></tr>' : '';
        };
        $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 10){
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function () {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +'</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function () {
      $(".js-info-overlay").hide();
    });
  }

}