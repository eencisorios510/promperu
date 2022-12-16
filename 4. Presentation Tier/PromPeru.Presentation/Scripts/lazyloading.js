

var myApp = (function (myApp) {

    myApp.LazyLoadingViewModel = function (url, tab = 0, model = null, columns = 13, filtros = null) {
        var self = this;
        self.callDiferida = ko.observable(true);
        self.start = ko.observable(0);
        self.count = ko.observable(0);
        self.sort = ko.observable('0');
        self.length = ko.observable(10);
        self.registros = ko.observable();
        self.pagination = ko.observable(0);
        self.ordering = ko.observable('asc');
        self.arrayList = ko.observableArray();
        self.listLength = ko.observableArray([10, 25, 50, 100]);
        self.classOrder = ko.observable('pull-right fa fa-sort-alpha-asc');
        self.tab = ko.observable(tab);
        self.fnclear = ko.observable(0);

        for (var i = 0; i <= columns; i++) {
            this['col' + i] = ko.observable().extend({ throttle: 1000 });
            this['col' + i].subscribe(function (value) { if (value != undefined && value != null) { self.reset() } });
        }

        if (filtros != null) {
            for (var e = 0; e < filtros.length; e++) {
                this['param' + e] = ko.observable(filtros[e]);
            }
        }

        if (model != null) {
            self.bindingData = function (data) { for (var key in data) { self.arrayList.push(new model(ko.toJS(data[key]))); } };
        }
        else {
            self.bindingData = function (data) { for (var key in data) { self.arrayList.push(ko.toJS(data[key])); } };
        }

        self.counter = function (value) {
            self.registros(value * self.length());
            self.start((value * self.length()) - self.length());
        };

        self.reset = function () {
            self.start(0);
            self.counter(1);
            self.pagination(0);
            self.loadDiferida();
        };

        self.reload = function () {
            var pagina = (Math.floor(self.count() / self.length()) * self.length())
            if (self.count() - 1 < pagina + 1) {
                self.start(pagina - self.length());
                self.pagination(0);
            }
        }

        self.order = function (value) {
            self.sort(value);
            self.pagination(0);
            self.start(0);
            self.ordering() == 'asc' ? self.ordering('desc') : self.ordering('asc');
            self.classOrder('pull-right fa fa-sort-alpha-' + self.ordering());
        };

        self.length.subscribe(function () { self.reset() });
        self.start.subscribe(function () { self.loadDiferida() });
        self.ordering.subscribe(function () { self.loadDiferida() });

        self.loadDiferida = function (item = null, col = null) {
            if (self.callDiferida()) {
                var data = {};
                data[("START")] = self.start();
                data[("LENGTH")] = self.length();
                data[("COLUMN")] = self.sort();
                data[("DIRECTION")] = self.ordering();
                data[("TAB")] = self.tab();
                for (var i = 0; i <= columns; i++) {
                    data['COL' + i] = this['col' + i]();
                }
                if (item != null)
                    filtros = item;
                if (filtros != null) {
                    for (var i = 0; i <= filtros.length; i++) {
                        data['PARAM' + i] = ko.observable(filtros[i]);
                    }
                }

                $.ajax({
                    type: "GET",
                    url: url,
                    dataType: 'json',
                    global: false,
                    data: data,
                    success: function (response) {
                        self.arrayList.removeAll();
                        self.bindingData(response.data);
                        self.count(response.data.length > 0 ? response.data[0].COUNT : 0);
                        if (self.pagination() < 1) {
                            $(self.tab() != 0 ? '#pagination-' + self.tab() : '#pagination').pagination({
                                total: self.count(),
                                current: 1,//self.start() == 0 ? 0 : Math.ceil(self.count() / self.length()),
                                length: self.length(),
                                size: 3,
                                prev: "Ant",
                                next: "Sig",
                                click: function (e) {
                                    self.pagination(e.current);
                                    self.counter(e.current);
                                }
                            });
                        }
                    },
                    //error: function (error) {
                    //    window.location = '~/Error/Error';
                    //}
                });
            }
        }

        self.clear = function () {
            self.start(0);
            self.length(10);
            self.pagination(0);
            self.ordering('asc');
            for (var i = 0; i <= columns; i++) {

                if (this['col' + i]() != null) {
                    this['col' + i]('');
                }
                else
                    this['col' + i]();
            }

            if (filtros != null) {
                for (var i = 0; i <= filtros.length; i++) {
                    if (this['param' + i] != null) {
                        this['param' + i] = '';
                    }
                    else
                        this['param' + i];
                }
            }
        }
        self.loadDiferida();
        self.counter(1);
    }

    return myApp;

}(myApp || {}));