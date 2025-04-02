<script>
    $(document).ready(function () {$("#familyForm").Submit(function (event) {
        event.preventDefault();

        var formData = new FormData(this);

        $.ajax({
            url: "/Home/AddParivar",
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                alert("Data Saved Successfully!");
                window.location.href = "/AddParivar/Success";
            },
            error: function (error) {
                alert("Error Saving Data!");
                console.log(error);
            }
        });
    })};
    &rbrace;);
</script>;
