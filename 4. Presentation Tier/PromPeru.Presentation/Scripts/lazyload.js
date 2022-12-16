function LazyLoadViewModel() {
    var self = this;
    self.url = ko.observable();
    self.count = ko.observable(0);
    self.registros = ko.observable(0);
    self.data = ko.observableArray();
    self.pagination = ko.observable(0);
    self.classOrder = ko.observable('pull-right fa fa-sort-alpha-asc');
    self.listLength = ko.observableArray([10, 25, 50, 100]);
    self.isLoading = ko.observable(false);
    self.id_pagination = ko.observable();

    self.bindingData = function (data) { for (var key in data) { self.data.push(ko.toJS(data[key])); } };

    self.form = {
        START: ko.observable(0),
        LENGTH: ko.observable(10),
        COLUMN: ko.observable('0').extend({ notify: 'always' }),
        SORT: ko.observable('asc')
    }
    for (var i = 0; i <= 10; i++) {
        self.form['COL' + i] = ko.observable().extend({ throttle: 1000 });
        self.form['COL' + i].subscribe(function (value) { if (value != undefined && value != null) { self.reset() } });
    }
    for (var i = 0; i <= 10; i++) {
        self.form['SEL' + i] = ko.observable();
        self.form['SEL' + i].subscribe(function () { self.reset() });
    }

    self.form.COLUMN.subscribe(function (value) {
        if (value != undefined && value != null) {
            self.form.SORT() == 'asc' ? self.form.SORT('desc') : self.form.SORT('asc');
            self.classOrder('pull-right fa fa-sort-alpha-' + self.form.SORT());
            self.reset();
        }
    });

    self.form.LENGTH.subscribe(function () {
        self.reset();
    });

    self.counter = function (value) {
        self.registros(value * self.form.LENGTH());
        self.form.START((value * self.form.LENGTH()) - self.form.LENGTH());
    };

    self.reset = function () {
        self.form.START(0);
        self.counter(1);
        self.pagination(0);
        self.lazyload();
    };

    self.lazyload = function () {
        self.isLoading(true);
        if (self.data() && self.data().length > 0) {
            self.data.removeAll();
        }
        $.ajax({
            type: 'GET',
            contentType: 'application/json',
            url: self.url(),
            data: ko.toJS(self.form),
            success: function (response) {
                self.isLoading(false);
                self.bindingData(response.data);
                self.count(response.data.length > 0 ? response.data[0].COUNT : 0);
                if (self.pagination() < 1) {
                    $('#'+self.id_pagination()).pagination({
                        total: response.data.length > 0 ? response.data[0].COUNT : 0,
                        current: 1,
                        length: self.form.LENGTH(),
                        size: 3,
                        prev: "Ant",
                        next: "Sig",
                        click: function (e) {
                            self.pagination(e.current);
                            self.counter(e.current);
                            self.lazyload();
                        }
                    });
                }
            }
        });
    };

    self.counter(1);
}