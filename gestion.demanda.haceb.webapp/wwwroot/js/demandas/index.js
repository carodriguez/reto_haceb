// Definición de variables
var dataTableDemandas;

// Helper: obtiene token antiforgery si existe
function getAntiForgeryToken() {
    var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    if (tokenInput) return tokenInput.value;
    var meta = document.querySelector('meta[name="csrf-token"]');
    if (meta) return meta.getAttribute('content');
    return null;
}

// Al cargar la página
$(document).ready(function () {
    loadDatatable();

});

// Carga los datos a la tabla
function loadDatatable() {

    dataTableDemandas = $("#tblDemandas").DataTable({
        "processing": true,
        "responsive": true,
        "order": [[1, "asc"]],
        "columnDefs": [
            { "orderable": false, "targets": 7 },
            {
                "searchPanes": {
                    "show": true
                },
                "targets": [3, 4] // Tipo y Estado
            },
            {
                "searchPanes": {
                    "show": false
                },
                "targets": [0, 1, 2, 5, 6, 7]
            }
        ],
        'dom':
            "<'row'<'col-sm-12 col-md-6'l><'col-sm-12 col-md-6'<'float-md-right ml-2'B>f>>" +
            "<'row'<'col-sm-12'tr>>" +
            "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
        "ajax": {
            "url": "/Demandas/GetDemandas",
            "dataSrc": function (json) {
                if (!json) {
                    showNotification("Respuesta inválida del servidor", 'error');
                    return [];
                }
                if (json.isSuccess) {
                    return json.value;
                } else if (json.isWarning) {
                    showNotification(json.message, 'warning');
                    return [];
                } else {
                    showNotification(json.message, 'error');
                    return [];
                }
            },
            "type": "GET",
            "datatype": "json",
            "error": function () {
                showNotification("Ocurrió un error procesando la solicitud", 'error');
            }
        },
        'buttons': [
            {
                "extend": 'searchPanes',
                "className": 'btn btn-sm btn-primary mr-2',
                "text": '<i class="fas fa-filter"></i> Filtros',
                "attr": {
                    'title': 'Filtrar por Tipo y Estado',
                    "data-bs-toggle": "tooltip",
                    "data-placement": "bottom"
                },
                "config": {
                    "cascadePanes": true,
                    "viewTotal": true
                }
            },
            {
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
            }
        ],
        "columns": [
            { "data": "codigo", "className": "text-center" },
            { "data": "titulo", "className": "text-center" },
            { "data": "solicitanteNombre", "className": "text-center" },
            { "data": "tipoNombre", "className": "text-center" },
            { "data": "estadoNombre", "className": "text-center" },
            { "data": "prioridadNombre", "className": "text-center" },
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
                                <a onclick="VerDetalleDemanda('${row.demandaId}')" class="dropdown-item" style="cursor:pointer;">
                                    <i class='fas fa-eye'></i> Ver
                                </a>
                                <a href="/Demandas/Editar?demandaId=${row.demandaId}" class="dropdown-item">
                                    <i class='fas fa-edit'></i> Editar
                                </a>
                                <a onclick="CerrarDemanda('${row.demandaId}', '${(row.titulo||'').replace(/'/g, "\\'")}')" class="dropdown-item" style="cursor:pointer;">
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

    dataTableDemandas.on('draw', function () {
        $('[data-bs-toggle="tooltip"]').tooltip();
    });
}

// Ver detalle de demanda en modal
function VerDetalleDemanda(demandaId) {
    var modalContent = document.getElementById('modalDetalleDemandaContent');

    // Mostrar loading
    modalContent.innerHTML = `
        <div class="modal-header">
            <h4><i class="fa-solid fa-spinner fa-spin text-secondary"></i> Cargando...</h4>
            <a class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span>
            </a>
        </div>
        <div class="container-fluid">
            <div class="text-center py-5">
                <div class="spinner-border text-primary" role="status"></div>
                <p class="mt-2 text-muted">Cargando detalle...</p>
            </div>
        </div>`;

    $('#modalDetalleDemanda').modal('show');

    fetch(`/Demandas/GetDetallePartial?demandaId=${demandaId}`)
        .then(function(response) {
            if (!response.ok) {
                throw new Error('Error al cargar');
            }
            return response.text();
        })
        .then(function(html) {
            modalContent.innerHTML = html;
        })
        .catch(function(error) {
            modalContent.innerHTML = `
                <div class="modal-header">
                    <h4><i class="fa-solid fa-exclamation-triangle text-danger"></i> Error</h4>
                    <a class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </a>
                </div>
                <div class="container-fluid">
                    <div class="text-center py-4">
                        <i class="fas fa-exclamation-circle fa-3x text-danger mb-3"></i>
                        <p class="mb-0">Error al cargar el detalle de la demanda</p>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>`;
        });
}

// Cerrar Demanda -> /Demandas/CerrarDemanda?demandaId=...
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
        if (!result.isConfirmed) return;

        var token = getAntiForgeryToken();
        var url = `/Demandas/CerrarDemanda?demandaId=${encodeURIComponent(demandaId)}`;

        // Si existe apiModule.postFromQuery, usarlo (compatibilidad)
        if (window.apiModule && typeof apiModule.postFromQuery === 'function') {
            apiModule.postFromQuery(url)
                .then(function (response) {
                    if (response.isSuccess) {
                        showNotification(response.message, 'success');
                        dataTableDemandas.ajax.reload();
                    } else if (response.isWarning) {
                        showNotification(response.message, 'warning');
                    } else {
                        showNotification(response.message, 'error');
                    }
                })
                .catch(function () {
                    showNotification('Error al procesar la solicitud', 'error');
                });
            return;
        }

        fetch(url, {
            method: 'POST',
            credentials: 'same-origin',
            headers: token ? { 'RequestVerificationToken': token } : {}
        })
        .then(async function (response) {
            var json = await response.json().catch(() => null);
            if (response.ok) {
                showNotification((json && json.message) ? json.message : 'Demanda cerrada', 'success');
                dataTableDemandas.ajax.reload();
                return;
            }
            var message = (json && json.message) ? json.message : 'Error al cerrar la demanda';
            showNotification(message, 'error');
        })
        .catch(function () {
            showNotification('Error al procesar la solicitud', 'error');
        });
    });
}

// Inicializar tooltips estáticos
var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
tooltipTriggerList.map(function (el) {
    return new bootstrap.Tooltip(el);
});