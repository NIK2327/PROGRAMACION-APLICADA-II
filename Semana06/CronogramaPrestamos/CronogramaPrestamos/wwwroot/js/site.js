(function () {
    const form = document.getElementById("formPrestamo");
    if (!form) return;

    const btnCalcular = document.getElementById("btnCalcular");
    const btnLimpiar = document.getElementById("btnLimpiar");
    const resultado = document.getElementById("resultado");

    // Muestra el spinner solo si el formulario es válido
    form.addEventListener("submit", () => {
        const valido = window.jQuery && jQuery.fn.valid
            ? jQuery(form).valid()
            : form.checkValidity();

        if (!valido) return;

        btnCalcular.disabled = true;
        btnCalcular.querySelector(".spinner-border").classList.remove("d-none");
    });

    // Limpia campos, mensajes de error y el cronograma mostrado
    btnLimpiar.addEventListener("click", () => {
        form.querySelectorAll("input").forEach((input) => {
            if (input.type !== "hidden") input.value = "";
            input.classList.remove("input-validation-error");
        });
        form.querySelectorAll(".field-validation-error").forEach((span) => {
            span.textContent = "";
        });
        if (resultado) resultado.remove();
        form.querySelector("input").focus();
    });

    // Lleva la vista al cronograma recién calculado
    if (resultado) {
        resultado.scrollIntoView({ behavior: "smooth", block: "start" });
    }
})();
