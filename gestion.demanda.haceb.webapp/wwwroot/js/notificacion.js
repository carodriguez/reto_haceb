//  Función para mostrar notificaciones con SweetAlert2
function showNotification(message, type) {

    var title = null;
    switch (type) {
        case "success":
            title = "&#161;Ok!";
            break;
        case "warning":
        case "question":
            title = "&#161;Atenci&oacute;n!"; //Titulo Atención sweet alert 2 tiene problemas en las tildes 
            break;
        case "info":
            title = "&#161;Informaci&oacute;n!";//Titulo información sweet alert 2 tiene problemas en las tildes 
            break;
        default:
            title = "&#161;Error!";
    }

    // Determinar la posición del mensaje según la resolución de la pantalla
    var position = window.innerWidth <= 768 ? "top" : "bottom";

    Swal.fire({
        toast: true,
        position: position,
        icon: type,
        title: title,
        text: message,
        color: "white",
        background: "#292b2c",
        showConfirmButton: false,
        timer: type === "success" ? 1500 : type === "warning" ? 5000 : 5000,
        timerProgressBar: true

    });

}


// Función para mostrar mensaje grande con SweetAlert2 y loader 
function showNotificationBigWithLoader(message, type) {

    var title = null;
    switch (type) {
        case "success":
            title = "&#161;Ok!";
            break;
        case "warning":
        case "question":
            title = "&#161;Atenci&oacute;n!"; //Titulo Atención sweet alert 2 tiene problemas en las tildes 
            break;
        case "info":
            title = "&#161;Informaci&oacute;n!";//Titulo información sweet alert 2 tiene problemas en las tildes 
            break;
        default:
            title = "&#161;Error!";
    }

    Swal.fire({
        icon: type,
        //posicion en la parte superior derecha
        position: "center",
        title: title,
        text: message,
        color: "white",
        background: "#292b2c",
        showConfirmButton: false,

        allowOutsideClick: false,
        allowEscapeKey: false,
        didOpen: () => {
            Swal.showLoading();

        },
    });

}


// Función para mostrar mensaje grande con SweetAlert2 sin loader
function showNotificationBigWithMessageHtml(message, type) {

    var title = null;
    switch (type) {
        case "success":
            title = "&#161;Ok!";
            break;
        case "warning":
        case "question":
            title = "&#161;Atenci&oacute;n!"; //Titulo Atención sweet alert 2 tiene problemas en las tildes 
            break;
        case "info":
            title = "&#161;Informaci&oacute;n!";//Titulo información sweet alert 2 tiene problemas en las tildes 
            break;
        default:
            title = "&#161;Error!";
    }

    Swal.fire({
        icon: type,
        title: title,
        html: `
                <p> ${message}</p> 
              `,
        color: "white",
        showCancelButton: false,
        confirmButtonColor: '#0275d8',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Ok!',
        cancelButtonText: 'Cancelar',
        background: "#292b2c",
        allowOutsideClick: false,
        allowEscapeKey: false,
    });

}

