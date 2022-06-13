var pageCounter = 0;
function filteration() {
        $('#overlay').show();
        $.ajax({
            type: 'GET',
            cache: false,
            url: '/Agent/FilterCreateAgent',
            dataType: 'json',
            data: {
               Agent_Type: $("#agenttype").val(),
               Agent_Group: $("#agentgroup").val(),
               Agent_Code: $("#agentcode").val(),
               Name: $("#name").val(),
               Phone: $("#phone").val(),
               Delegator: $("#delegator").val()
                          
            },
            contentType: 'application/json',
            success: function (result) {
                $("#example").dataTable().fnClearTable();
                $.each(result, function (status, data) {
                    $.each(data, function (innerstatus, innerdata) {
                        var data = [];
                        data.push(innerdata.TranFromAccount);
                        data.push(innerdata.PAN);
                        let tranAmount = Number.parseFloat(innerdata.TranReqAmount).toLocaleString();
                        data.push(tranAmount);
                        data.push(innerdata.ResponseStatus);
                        data.push(innerdata.RRN);
                        data.push(innerdata.FT);
                        data.push(innerdata.TranDate);
                        $("#example").dataTable().fnAddData(data);
                    });
                });
                $('#overlay').hide();
            }
        });
    //}
    //});
//}



setInterval(function () { $("#overflow").hide(); }, 10000);

var value = parseInt(document.getElementById('number').value, 10);
value = isNaN(value) ? 0 : value;
value++;
document.getElementById('number').value = value;



//function increment() {
//    pageCounter++;
//    // updatedTextField();
//    // alert(pageCounter);
//    filteration();
//}

//function decrement() {

//    if (pageCounter > 0) {
//        pageCounter--;
//        filteration();
//    }

//    // alert(pageCounter);
//    // updatedTextField();


//}

//function updatedTextField() {



    $('#agenttype').change(function () {
        if ($(this).val() == "Corporate") {
            $('#delegator').prop("disabled", false);
        } else {
            $('#delegator').prop("disabled", true);
        }
    });

}