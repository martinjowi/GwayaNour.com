function f_LoadSubOptions(_FieldID,_Level) {

    if ($("#" + _FieldID + "_input" + (parseInt(_Level) - 1)).val() == null ||
        $("#" + _FieldID + "_input" + (parseInt(_Level) - 1)).val() == "" ||
        $("#" + _FieldID + "_input" + (parseInt(_Level) - 1)).val() == "_")
    {
        $("#_" + _FieldID + "_input" + _Level).html('');
        return;
    }

    $("#_"+_FieldID+"_input"+_Level).load("../../ajax/DDL-Sub/?FieldID="+_FieldID+"&Level="+_Level+"&ParentID="+$("#"+_FieldID+"_input"+(parseInt(_Level)-1)).val(), function () {
        
    });

}

function f_ClientsData_File_Delete(_Obj, _ClientID, _FieldID) {

    $('.uiLoading').show();
    $('#' + _FieldID + '_link').hide();
    var objAjax = $.ajax("../../Ajax/Clients-FileField-Delete/?ClientID=" + _ClientID + "&FieldID=" + _FieldID)
      .done(function () {
          $('#' + _FieldID + '_link_ui').hide();          
      })
      .fail(function () {
      })
      .always(function () {
      });

}