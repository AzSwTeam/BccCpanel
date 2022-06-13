
function filteration() {
   
        $('#overlay').show();
        $.ajax({
            type: 'GET',
            cache: false,
            url: '/Agent/FilterAgentGroup',
            dataType: 'json',
            data: {
               Name: $("#name").val(),
                Quantity: $("#quantity").val()
              
            },
            contentType: 'application/json',
            success: function (result) {
                $("#example").dataTable().fnClearTable();
                $.each(result, function (status, data) {
                    $.each(data, function (innerstatus, innerdata) {
                        var data = [];
                        data.push(innerdata.Name);
                        data.push(innerdata.Quantity);
                        data.push(innerdata.create_date);
                        data.push(innerdata.Operator); 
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





}