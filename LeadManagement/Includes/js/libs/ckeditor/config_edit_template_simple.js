/**
 * @license Copyright (c) 2003-2014, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see LICENSE.md or http://ckeditor.com/license
 */

CKEDITOR.editorConfig = function (config) {
    // Define changes to default configuration here. 
    config.height = 400;
    config.allowedContent = true; /* disable Advanced Content Filter so that input data will not be filtered. */
    config.enterMode = CKEDITOR.ENTER_BR; /* Set the behavior of the Enter key, lines are broken with <br> elements. */
    config.toolbar = [         
         { name: 'clipboard', items: ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
         { name: 'editing', items: ['Find', 'Replace', 'Select' , '-', 'Scayt']},
         { name: 'links', items: ['Link', 'Unlink', 'Anchor'] },
    ];
    config.disableNativeSpellChecker = false;

};