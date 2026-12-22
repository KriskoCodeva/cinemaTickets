// Shows the picture while its address is being typed.
// Example: <img data-preview-for="Logo"> shows the picture from the field with id "Logo".
document.querySelectorAll("img[data-preview-for]").forEach(function (image) {
    const input = document.getElementById(image.dataset.previewFor);

    function showPreview() {
        image.hidden = input.value === "";
        if (input.value !== "") {
            image.src = input.value;
        }
    }

    input.addEventListener("input", showPreview);
    showPreview();
});
