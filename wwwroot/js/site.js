// ============================================================
// wwwroot/js/site.js
// Scripts del lado del cliente para TechHelpWeb.
// ============================================================

// Cerrar automáticamente las alertas de éxito/error después de 5 segundos
document.addEventListener('DOMContentLoaded', function () {
    const alerts = document.querySelectorAll('.alert-success, .alert-danger');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert.close();
        }, 5000);
    });
});
