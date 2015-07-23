var template = {
   "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
   "multipleagents": false,         // for layouts with multiple agents (value: true or false)
   "pdfsettings": {
      "page-height" : "11.13in",
      "page-width" : "8.63in",
      "page-count" : 1
   },
   "layouts":[
      {
         "name":"header",
         "layouts":[
            {
               "id":0,
               "name":"logo right"
            },
            {
               "id":1,
               "name":"logo left"
            }
         ]
      },{
         "name":"image",
         "layouts":[
            {
               "id":0,
               "name":"4 images"
            },
            {
               "id":1,
               "name":"3 images"
            }
         ]
      },{
         "name":"text",
         "layouts":[
            {
               "id":0,
               "name":"wide",
               "wordsnumber":120
            },
            {
               "id":1,
               "name":"narrow",
               "wordsnumber":75
            }
         ]
      },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"default",
               "wordsnumber":70
            },
            {
               "id":1,
               "name":"custom",
               "wordsnumber":50
            }
         ]
      },{
         "name":"footer",
         "layouts":[
            {
               "id":0,
               "name":"centered"
            },
            {
               "id":1,
               "name":"left aligned"
            }
         ]
      },{
         "name":"theme",
         "layouts":[
            {
               "id":0,
               "name":"marine blue"
            },
            {
               "id":1,
               "name":"burgundy"
            },
            {
               "id":2,
               "name":"wine berry"
            }
         ]
      }
   ],
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="1124" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                    '<td valign="middle" style="padding: 20px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr style="font-size:14px;">'+
                                '<td class="js-header-address" valign="middle" width="50%" align="left" style="border:none;color:#FFFFFF;"></td>'+
                                '<td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;">'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-images">'+
                    '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td class="js-drop-zone js-big-image" height="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                    'Drop image here'+
                                '</td>'+
                            '</tr>'+
                            '<tr>'+
                                '<td valign="top">'+
                                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                        '<tr>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="280" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                    '</table>'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-agent">'+
                    '<td valign="top" style="padding:10px 20px 20px; font-size:16px; color: #333">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td width="50%" valign="top" style="padding:10px">'+
                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                        '<tr>' +
                                            '<td style="padding:10px 0; font-size:14px; color:#222"></td>' +
                                            '<a style="color:#002B5E; font-weight:bold; text-decoration:none;" class="js-agent-name js-theme-modifier" modifier-type="text" target="_blank"></a>' +
                                        '</tr>' +

                                        '<tr>' +
                                            '<td>' +
                                                '<table class="js-agent-layout" width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                    '<tr>' +
                                                        '<td class="js-agent-photo" width="80" height="102" style="padding:0 10px 0 0" valign="top"></td>' +
                                                        '<td class="js-agent-details" valign="top" align="left">' +
                                                            '<table border="0" cellpadding="0" cellspacing="0">' +
                                                                '<tr>'+
                                                                    '<td style="padding-top:5px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-email"></td>' +
                                                                '</tr>'+
                                                                '<tr>'+
                                                                    '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneM"></td>' +
                                                                '</tr>'+
                                                                '<tr>'+
                                                                    '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-phoneO"></td>' +
                                                                '</tr>'+
                                                                '<tr>'+
                                                                    '<td style="padding-top:2px; padding-left:3px; font-size:15px; color:#333;" class="js-agent-description"></td>' +
                                                                '</tr>'+
                                                            '</table>'+
                                                        '</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                    '</table>'+
                                '</td>' +
                                '<td width="50%" valign="top" style="padding:10px">' +
                                    '<table class="js-text" width="100%" align="right" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                            '<td class="js-property-price js-theme-modifier" modifier-type="text" align="right" style="color:#002B5E; font-weight:bold; padding:0 0 10px"></td>' +
                                        '</tr>'+
                                        '<tr>'+
                                            '<td align="right" class="js-property-description" style="font-size:15px"></td>' +
                                        '</tr>'+
                                    '</table>'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr bgcolor="#002B5E" class="js-theme-modifier" modifier-type="background" style="color:#FFFFFF;">'+
                    '<td class="js-footer" valign="top" style="padding: 20px 20px 25px; font-size:15px; text-align:center"></td>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
    '</tr>'+
'</table>'
}