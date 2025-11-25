

<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    $(document).ready(function () {
        $.ajax({
            url: '/Home/GetColumnsForSearchBy', // Replace 'YourController' with your actual controller name
            type: 'GET',
            success: function (data) {
                var dropdown = $('#drpSearchBY');
                dropdown.empty(); // Clear existing options
                dropdown.append('<option value="">-- Select an Option --</option>'); // Default option

                $.each(data, function (index, item) {
                    dropdown.append('<option value="' + item.ColumnID + '">' + item.ColumnName + '</option>');
                });
            },
            error: function () {
                alert('Failed to load dropdown data.');
            }
        });
    });

