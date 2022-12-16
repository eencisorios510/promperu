
$("#searcher-workers").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkers != null) {
        modelWorkers.idModal(modalId);
        modelWorkers.callDiferida(true);
        modelWorkers.loadDiferida();
        $('#searcher-workers').modal('show');
    }
    else {
        LoadSearcherWorkers(modalId);
    }
});
$("#searcher-workers").on('hide.bs.modal', function () {
    modelWorkers.callDiferida(false);
    modelWorkers.clear();
});

$("#searcher-transports").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelTransports != null) {
        modelTransports.idModal(modalId);
        modelTransports.callDiferida(true);
        modelTransports.loadDiferida()
        $('#searcher-transports').modal('show');
    }
    else {
        LoadSearcherTransports(modalId);
    }
});
$("#searcher-transports").on('hide.bs.modal', function () {
    modelTransports.callDiferida(false);
    modelTransports.clear();
});

$("#searcher-enterprisectta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    var modalIdDynamic = $(e.relatedTarget).data('id-dynamic');

    if (modelEnterpriseCtta != null) {
        modelEnterpriseCtta.idModal(modalId);
        modelEnterpriseCtta.idDynamic(modalIdDynamic);
        modelEnterpriseCtta.callDiferida(true);
        modelEnterpriseCtta.loadDiferida()
        $('#searcher-enterprisectta').modal('show');
    }
    else {
        LoadSearcherEnterprisesCtta(modalId, modalIdDynamic);
    }
});
$("#searcher-enterprisectta").on('hide.bs.modal', function () {
    modelEnterpriseCtta.callDiferida(false);
    modelEnterpriseCtta.clear();
});


$("#searcher-enterprisemdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelEnterprisesMdte != null) {
        modelEnterprisesMdte.callDiferida(true);
        modelEnterprisesMdte.loadDiferida()
        $('#searcher-enterprisemdte').modal('show');
    }
    else {
        LoadSearcherEnterprises(modalId);
    }
});
$("#searcher-enterprisemdte").on('hide.bs.modal', function () {
    modelEnterprisesMdte.callDiferida(false);
    modelEnterprisesMdte.clear();
});

$("#searcher-workersctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    var modalIdDynamic = $(e.relatedTarget).data('id-dynamic');

    if (modelWorkersCtta != null) {
        modelWorkersCtta.idModal(modalId);
        modelWorkersCtta.idDynamic(modalIdDynamic);
        modelWorkersCtta.callDiferida(true);
        modelWorkersCtta.loadDiferida()
        $('#searcher-workersctta').modal('show');
    }
    else {
        LoadSearcherWorkersCtta(modalId, modalIdDynamic);
    }
});
$("#searcher-workersctta").on('hide.bs.modal', function () {
    modelWorkersCtta.callDiferida(false);
    modelWorkersCtta.clear();
});

$("#searcher-workersmdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkesMdte != null) {
        modelWorkesMdte.callDiferida(true);
        modelWorkesMdte.loadDiferida()
        $('#searcher-workersmdte').modal('show');
    }
    else {
        LoadSearcherWorkersMdte(modalId);
    }
});
$("#searcher-workersmdte").on('hide.bs.modal', function () {
    modelWorkesMdte.callDiferida(false);
    modelWorkesMdte.clear();
});

$("#searcherOstMadre").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkersOSTContratista != null) {
        modelWorkersOSTContratista.callDiferida(true);
        modelWorkersOSTContratista.loadDiferida()
        $('#searcherOstMadre').modal('show');
    }
    else {
        LoadSearcherWorkersOSTContratista(modalId);
    }
});
$("#searcherOstMadre").on('hide.bs.modal', function () {
    modelWorkersOSTContratista.callDiferida(false);
    modelWorkersOSTContratista.clear();
});

$("#searcherOstEmpresa").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkersOSTEmpresa != null) {
        modelWorkersOSTEmpresa.callDiferida(true);
        modelWorkersOSTEmpresa.loadDiferida()
        $('#searcherOstEmpresa').modal('show');
    }
    else {
        LoadSearcherWorkersOSTEmpresa(modalId);
    }
});
$("#searcherOstEmpresa").on('hide.bs.modal', function () {
    modelWorkersOSTEmpresa.callDiferida(false);
    modelWorkersOSTEmpresa.clear();
});


$("#searcher-cursos-mdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelCursosMdte != null) {
        modelCursosMdte.callDiferida(true);
        modelCursosMdte.loadDiferida()
        $('#searcher-cursos-mdte').modal('show');
    }
    else {
        LoadSearcherCursos(modalId);
    }
});
$("#searcher-cursos-mdte").on('hide.bs.modal', function () {
    modelCursosMdte.callDiferida(false);
    modelCursosMdte.clear();
});

$("#searcher-salas-mdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelSalasMdte != null) {
        modelSalasMdte.callDiferida(true);
        modelSalasMdte.loadDiferida()
        $('#searcher-salas-mdte').modal('show');
    }
    else {
        LoadSearcherSalas(modalId);
    }
});
$("#searcher-salas-mdte").on('hide.bs.modal', function () {
    modelSalasMdte.callDiferida(false);
    modelSalasMdte.clear();
});

$("#searcher-workers-buses-mdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    let IDEMPRESA = $('#txtIdEmpresa').val();
    if (modelWorkesMasivoMdte != null) {
        modelWorkesMasivoMdte.callDiferida(true);
        modelWorkesMasivoMdte.loadDiferida([IDEMPRESA]);
        $('#searcher-workers-buses-mdte').modal('show');
    }
    else {
        LoadSearcherWorkersMasivoMdte(modalId);
    }
});
$("#searcher-workers-buses-mdte").on('hide.bs.modal', function () {
    modelWorkesMasivoMdte.callDiferida(false);
    modelWorkesMasivoMdte.clear();
});

$("#searcher-workers-pases-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkersPasesCtta != null) {
        modelWorkersPasesCtta.idModal(modalId);
        modelWorkersPasesCtta.callDiferida(true);
        modelWorkersPasesCtta.loadDiferida();
        $('#searcher-workers-pases-ctta').modal('show');
    }
    else {
        LoadSearcherWorkersPases(modalId);
    }
});
$("#searcher-workers-pases-ctta").on('hide.bs.modal', function () {
    modelWorkersPasesCtta.clear();
});


$("#searcher-transport-pases-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelTransportPasesCtta != null) {
        modelTransportPasesCtta.idModal(modalId);
        modelTransportPasesCtta.callDiferida(true);
        modelTransportPasesCtta.loadDiferida();
        $('#searcher-transport-pases-ctta').modal('show');
    }
    else {
        LoadSearcherTransportPases(modalId);
    }
});
$("#searcher-transport-pases-ctta").on('hide.bs.modal', function () {
    modelTransportPasesCtta.clear();
});

$("#searcher-enterprisefordivmdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    var DIVCOD = $('#ddl-division').val();
    if (modelEnterprisesPorDivMdte != null) {
        modelEnterprisesPorDivMdte.idModal(modalId);
        modelEnterprisesPorDivMdte.callDiferida(true);
        modelEnterprisesPorDivMdte.loadDiferida([DIVCOD]);
        $('#searcher-enterprisefordivmdte').modal('show');
    }
    else {
        LoadSearcherEnterprisesForDiv(modalId);
    }
});
$("#searcher-enterprisefordivmdte").on('hide.bs.modal', function () {
    modelEnterprisesPorDivMdte.clear();
});

$("#searcher-workers-buses-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelWorkesBusesCtta != null) {
        modelWorkesBusesCtta.callDiferida(true);
        modelWorkesBusesCtta.loadDiferida();
        $('#searcher-workers-buses-ctta').modal('show');
    }
    else {
        LoadSearcherWorkersBusesCtta(modalId);
    }
});
$("#searcher-workers-buses-ctta").on('hide.bs.modal', function () {
    modelWorkesBusesCtta.clear();
    modelWorkesBusesCtta.callDiferida(false);
});

$("#searcher-ost-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelOSTCtta != null) {
        modelOSTCtta.callDiferida(true);
        modelOSTCtta.loadDiferida();
        $('#searcher-ost-ctta').modal('show');

    }
    else {
        LoadSearcherOST(modalId);
    }
});
$("#searcher-ost-ctta").on('hide.bs.modal', function () {
    modelOSTCtta.clear();
});

$("#searcher-cargos-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelCargosCtta != null) {
        modelCargosCtta.callDiferida(true);
        modelCargosCtta.loadDiferida();
        $('#searcher-cargos-ctta').modal('show');
    }
    else {
        LoadSearcherCargos(modalId);
    }
});
$("#searcher-cargos-ctta").on('hide.bs.modal', function () {
    modelCargosCtta.clear();
});

$("#searcher-all-ost").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelAllOst != null) {
        modelAllOst.idModal(modalId);
        modelAllOst.callDiferida(true);
        modelAllOst.loadDiferida()
        $('#searcher-all-ost').modal('show');
    }
    else {
        LoadSearcherAllOst(modalId);
    }
});
$("#searcher-all-ost").on('hide.bs.modal', function () {
    modelAllOst.callDiferida(false);
    modelAllOst.clear();
});
$("#searcher-transports-ctta").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelTransports != null) {
        modelTransports.callDiferida(true);
        modelTransports.loadDiferida()
        $('#searcher-transports-ctta').modal('show');
    }
    else {
        LoadSearcherTransports(modalId);
    }
});
$("#searcher-transports-ctta").on('hide.bs.modal', function () {
    modelTransports.callDiferida(false);
    modelTransports.clear();
});

$("#searcher-enterpriseCertificacionMdte").on("shown.bs.modal", function (e) {
    var modalId = $(e.relatedTarget).data('modal-id');
    if (modelEnterprisesCertificacionMdte != null) {
        modelEnterprisesCertificacionMdte.callDiferida(true);
        modelEnterprisesCertificacionMdte.loadDiferida()
        $('#searcher-enterpriseCertificacionMdte').modal('show');
    }
    else {
        LoadSearcherEnterprisesCertificacion(modalId);
    }
});
$("#searcher-enterpriseCertificacionMdte").on('hide.bs.modal', function () {
    modelEnterprisesCertificacionMdte.callDiferida(false);
    modelEnterprisesCertificacionMdte.clear();
});