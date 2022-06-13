
function filteration() {

    $('#overlay').show();
    $.ajax({
        type: 'GET',
        cache: false,
        url: '/Agent/FilterTransactionReport',
        dataType: 'json',
        data: {
            fromdate: $("#fromdate").val(),
            todate: $("#todate").val(),
            agent_code: $("#agentcode").val(),
            company_name: $("#companyname").val(),
            bank: $("#bank").val(),
           
        },
        contentType: 'application/json',
        success: function (result) {
            $("#example").dataTable().fnClearTable();
            $.each(result, function (status, data) {
                $.each(data, function (innerstatus, innerdata) {
                    var data = [];
                    data.push(innerdata.date);
                    data.push(innerdata.agent_code);
                    data.push(innerdata.companyname);
                    data.push(innerdata.bank);
                    data.push(innerdata.amount);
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