(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    function paraNumero(valor) {
        return parseFloat(valor.replace(/\./g, "").replace(",", "."));
    }

    $.validator.methods.number = function (valor, elemento) {
        return this.optional(elemento) ||
            /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(valor);
    };

    $.validator.methods.range = function (valor, elemento, limites) {
        var n = paraNumero(valor);
        return this.optional(elemento) || (n >= limites[0] && n <= limites[1]);
    };
})(window.jQuery);