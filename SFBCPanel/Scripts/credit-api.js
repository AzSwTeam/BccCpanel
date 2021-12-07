var pageCounter = 0;
function filteration() {
    //$("#filtercard").on("click", function () {
    if ($("#fromdate1").val() == "" || $("#todate1").val() == "") {
        alert("Please select date filter");
    } else {
        $('#overlay').show();
        $.ajax({
            type: 'GET',
            cache: false,
            url: '/CustomerReport/FilterCreditAPIReport',
            dataType: 'json',
            data: {
                branch_code: $("#branchfilter1").val(),
                status: $("#statusfilter1").val(),
                fromdate: $("#fromdate1").val(),
                todate: $("#todate1").val(),
                pageNumber: pageCounter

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
    }
    //});
}



setInterval(function () { $("#overflow").hide(); }, 10000);

var value = parseInt(document.getElementById('number').value, 10);
value = isNaN(value) ? 0 : value;
value++;
document.getElementById('number').value = value;



function increment() {
    pageCounter++;
    // updatedTextField();
    // alert(pageCounter);
    filteration();
}

function decrement() {

    if (pageCounter > 0) {
        pageCounter--;
        filteration();
    }

    // alert(pageCounter);
    // updatedTextField();


}

function updatedTextField() {
    var element = document.getElementById('inc');

    var divElementCounter = document.getElementById('showPageCounter');
    divElementCounter.innerHTML = pageCounter;
    element.value = pageCounter;


}