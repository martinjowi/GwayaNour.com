$(function () {
    $('.uiLoading').hide();
});

function f_reOrder(_ID, _OrderInc, _Table, _Where) {
    $('.uiLoading').show();

    var objAjax = $.ajax("../../Ajax/reOrder/?ID=" + _ID + "&Table=" + _Table + (_Where != null ? ("&Where=" + _Where) : "") + "&OrderInc=" + _OrderInc)
      .done(function () {
          $('.uiLoading').hide();
          var elm = $("#" + _ID);
          if (_OrderInc < 0) {
              if (!elm.is(':first-child')) {
                  // move up
                  if (elm.prev().hasClass("product-layout")) {
                      elm.clone().insertBefore(elm.prev());
                      elm.replaceWith(elm.prev());
                  }
                  else {
                      elm.clone().insertBefore(elm.prev().prev());
                      elm.replaceWith(elm.prev().prev());
                  }
              }
          }
          else {
              if (!elm.is(':last-child')) {
                  // move down
                  if (elm.next().hasClass("product-layout")) {
                      elm.clone().insertAfter(elm.next());
                      elm.replaceWith(elm.next());
                  }
                  else {
                      elm.clone().insertAfter(elm.next().next());
                      elm.replaceWith(elm.next().next());
                  }
              }
          }
      })
      .fail(function () {
      })
      .always(function () {
      });

}








//var objAjax = $.ajax("../../Ajax/reOrder/?ID=" + _ID + "&Table=Captures&Where=Type%3d" + getURLVar("Type") + "&OrderInc=" + _OrderInc)