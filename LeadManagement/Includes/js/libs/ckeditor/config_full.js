/**
 * @license Copyright (c) 2003-2014, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see LICENSE.md or http://ckeditor.com/license
 */

CKEDITOR.editorConfig = function (config) {
    // Define changes to default configuration here. 
    config.height = 400;
    config.allowedContent = true; /* disable Advanced Content Filter so that input data will not be filtered. */
    config.enterMode = CKEDITOR.ENTER_BR; /* Set the behavior of the Enter key, lines are broken with <br> elements. */
    config.removePlugins = "image, flash, preview, about, save, newpage, print";
    config.extraPlugins = "addmedia"; /* Add additional plugin. */
    config.disableNativeSpellChecker = false;
    config.fillEmptyBlocks = false;
    config.readOnly = false;

    //  CLM-1442 CKEditor - Font Collection Change 
    var temp = config.font_names;
    var arrFonts = temp.split(";");
    var newArrFonts = arrFonts.filter(function (ele) {
        return ele.indexOf("Comic Sans MS") == -1 && ele.indexOf("Courier New") == -1;
    });
    newArrFonts.push("News Gothic");
    newArrFonts.push("Helvetica Neue");
    newArrFonts.push("Helvetica Neue Light");
    config.font_names = newArrFonts.join(";");
};


