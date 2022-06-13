
function filteration() {

    $('#overlay').show();
    $.ajax({
        type: 'GET',
        cache: false,
        url: '/Agent/FilterScheduleStartDate',
        dataType: 'json',
        data: {
            date: $("#fromdate").val(),
            Group: $("#group").val(),
            Period: $("#period").val()
        },
        contentType: 'application/json',
        success: function (result) {
            $("#example").dataTable().fnClearTable();
            $.each(result, function (status, data) {
                $.each(data, function (innerstatus, innerdata) {
                    var data = [];
                    
                    data.push(innerdata.id);
                    data.push(innerdata.insert_date);
                    data.push(innerdata.group_id);
                    data.push(innerdata.period);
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