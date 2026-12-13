function flipTimer_callBack(_ID) {

    $("#QuizForm_" + _ID)[0].submit();

}
function Quiz_Done(_ID) {

    if (parseInt($('#config_LangID').val()) == 2) {
        if (!confirm(' √ﬂÌœ  ”·Ì„ «·«Œ »«—'))
            return;
    }
    else {
        if (!confirm('Confirm Quiz is DONE'))
            return;
    }

    $("#QuizForm_"+_ID)[0].submit();
}
function Quiz_Cancel(_ID,_retURL) {

    if (parseInt($('#config_LangID').val()) == 2) {
        if (!confirm(' √ﬂÌœ ≈·€«¡ «·«Œ »«—'))
            return;
    }
    else {
        if (!confirm('Confirm Quiz Canceling'))
            return;
    }

    document.location = "../../Control/Quiz/Cancel/?ID=" + _ID + "&retURL=" + _retURL
}