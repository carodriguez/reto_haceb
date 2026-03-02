//Definición de variables
var dataTableDemandas;
var modalCrearDemanda = new bootstrap.Modal(document.getElementById('modalCrearDemanda'), {});

//Al cargar la pagina
$(document).ready(function () {
    loadDatatable();

    // Botones globales
    $('#BtnRecargar').on('click', function () {
        if (dataTableDemandas) dataTableDemandas.ajax.reload();
    });

    $('#BtnCrearDemanda').on('click', function () {
        // limpiar formulario
        document.getElementById('formCrearDemanda').reset();
        modalCrearDemanda.show();
    });

    // Manejar submit de crear demanda
    $('#formCrearDemanda').submit(function (evt) {
        evt.preventDefault();
        createDemanda();
    });
});

//Carga los datos a la tabla
function loadDatatable() {

    dataTableDemandas = $("#tblDemandas").DataTable({
        "processing": true,
        "responsive": true,
        "order": [[1, "asc"]], // ordenar por Título
        "columnDefs": [
            { "orderable": false, "targets": 6 }, // desactivar orden para Opciones
        ],
        'dom':
            "<'row'<'col-sm-12 col-md-6'l><'col-sm-12 col-md-6'<'float-md-right ml-2'B>f>>" +
            "<'row'<'col-sm-12'tr>>" +
            "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
        "ajax": {
            "url": "/api/Demandas",
            "dataSrc": "", // la API devuelve una colección directa en 200 OK
            "type": "GET",
            "datatype": "json",
            "error": function (xhr, textStatus, errorThrown) {
                showNotification("Ocurrió un error procesando la solicitud", 'error');
            }
        },
        'buttons': [{
            'text': '<i class="fa-solid fa-rotate" aria-hidden="true"></i>',
            'action': function (e, dt, node) {
                dataTableDemandas.ajax.reload();
            },
            'className': 'btn btn-sm btn-success',
            'attr': {
                'title': 'Recargar datos',
                'data-bs-toggle': 'tooltip',
                'data-bs-placement': 'bottom'
            }
        }],
        "columns": [
            { "data": "codigo", "className": "text-center" },
            { "data": "titulo", "className": "text-center" },
            { "data": "solicitanteNombre", "className": "text-center" },
            { "data": "estadoDescripcion", "className": "text-center" },
            { "data": "prioridad", "className": "text-center" },
            {
                "data": "fechaCreacion",
                "className": "text-center",
                "render": function (data) {
                    if (!data) return "";
                    var d = new Date(data);
                    return d.toLocaleString();
                }
            },
            {
                "data": "demandaId", "className": "text-center",
                "render": function (data, type, row) {
                    return `
                        <div class="text-center">
                            <button type="button" class="btn btn-secondary btn-sm dropdown-toggle" 
                                    data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                                    data-bs-toggle="tooltip" title="Opciones">
                                <i class="fas fa-cog"></i>
                            </button>
                            <div class="dropdown-menu shadow animated--grow-in">
                                <a href="/Demandas/Details?demandaId=${row.demandaId}" class="dropdown-item">
                                    <i class='fas fa-eye'></i> Ver
                                </a>
                                <a href="/Demandas/Editar?demandaId=${row.demandaId}" class="dropdown-item">
                                    <i class='fas fa-edit'></i> Editar
                                </a>
                                <a onclick="CerrarDemanda('${row.demandaId}', '${row.titulo ?? ''}')" class="dropdown-item">
                                    <i class="fa-solid fa-lock"></i> Cerrar
                                </a>
                            </div>
                        </div>`;
                }, "width": "12%"
            }
        ],
        "language": {
            "url": '/lib/DataTables/language.json'
        },
        "width": "100%"
    });

    // inicializar tooltips
    dataTableDemandas.on('draw', function () {
        $('[data-bs-toggle="tooltip"]').tooltip();
    });
}

// Crear Demanda (POST /api/Demandas)
function createDemanda() {
    var dto = {
        // Ajustar nombres de propiedad según DemandaRequestDto en backend
        Codigo: $('#Codigo').val(),
        Titulo: $('#Titulo').val(),
        Descripcion: $('#Descripcion').val()
    };

    var btn = document.getElementById('BtnGuardarDemanda');
    btn.disabled = true;
    var originalHtml = btn.innerHTML;
    btn.innerHTML = `<span class="spinner-border spinner-border-sm" role="status"></span> Guardando...`;

    fetch('/api/Demandas', {
        method: 'POST',
        credentials: 'same-origin',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(dto)
    })
    .then(async function (response) {
        btn.disabled = false;
        btn.innerHTML = originalHtml;

        if (response.ok) {
            var json = await response.json().catch(() => null);
            showNotification('Demanda creada correctamente', 'success');
            modalCrearDemanda.hide();
            dataTableDemandas.ajax.reload();
            return;
        }

        // intentar leer mensaje de error
        var err = await response.json().catch(() => null);
        var message = (err && err.message) ? err.message : 'Error al crear la demanda';
        showNotification(message, 'error');
    })
    .catch(function (error) {
        btn.disabled = false;
        btn.innerHTML = originalHtml;
        showNotification('Error al procesar la solicitud', 'error');
    });
}

// Cerrar Demanda (PATCH /api/Demandas/{id}/cerrar)
function CerrarDemanda(demandaId, titulo) {
    Swal.fire({
        title: '¡Atención!',
        text: `¿Está seguro de cerrar la demanda "${titulo}"?`,
        icon: 'warning',
        showCancelButton: true,
        color: "white",
        background: "#292b2c",
        confirmButtonColor: '#0d6efd',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Sí, cerrar',
        cancelButtonText: 'Cancelar'
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(`/api/Demandas/${demandaId}/cerrar`, {
                method: 'PATCH',
                credentials: 'same-origin',
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(async function (response) {
                if (response.ok) {
                    var data = await response.json().catch(() => null);
                    var msg = (data && data.message) ? data.message : 'Demanda cerrada';
                    showNotification(msg, 'success');
                    dataTableDemandas.ajax.reload();
                    return;
                }

                var err = await response.json().catch(() => null);
                var message = (err && err.message) ? err.message : 'Error al cerrar la demanda';
                showNotification(message, 'error');
            })
            .catch(function () {
                showNotification('Error al procesar la solicitud', 'error');
            });
        }
    });
}

// Inicializar tooltips fuera del draw (por si hay elementos estáticos)
var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
tooltipTriggerList.map(function (el) {
    return new bootstrap.Tooltip(el);
});