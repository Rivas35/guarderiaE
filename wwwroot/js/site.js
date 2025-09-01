var unNino = () => {
    var ninoId = $("#NinoModelId").val();
    if (ninoId) {
        $.get(`/api/NinosApi/${ninoId}`, (unNino) => {
            document.getElementById("CodigoNino").value = unNino.codigo;
            document.getElementById("Edad").value = unNino.edad;
        }).fail(() => {
            console.error("Error al obtener datos del niño");
        });
    } else {
        document.getElementById("CodigoNino").value = "";
        document.getElementById("Edad").value = "";
    }
}

var unCuidador = () => {
    var cuidadorId = $("#CuidadorModelId").val();
    if (cuidadorId) {
        $.get(`/api/CuidadoresApi/${cuidadorId}`, (unCuidador) => {
            console.log("Cuidador seleccionado:", unCuidador.nombre);
        }).fail(() => {
            console.error("Error al obtener datos del cuidador");
        });
    }
}

var crearAsignacion = () => {
    var data = {
        NinoModelId: $("#NinoModelId").val(),
        CuidadorModelId: $("#CuidadorModelId").val(),
        FechaAsignacion: $("#FechaAsignacion").val(),
        Create_At: $("#Create_At").val(),
        Update_At: $("#Update_At").val(),
        isDelete: $("#isDelete").is(":checked")
    };

    $.ajax({
        url: '/Asignaciones/Create',
        type: 'POST',
        data: data,
        success: function (response) {
            alert('Asignación creada correctamente');
            location.reload();
        },
        error: function (err) {
            console.error(err);
            alert('Error al crear la asignación');
        }
    });
}

var Lista_Ninos = () => {
    $.get('/api/NinosApi', (l
