document.addEventListener("DOMContentLoaded", function () {

    const cursor = document.querySelector(".cursor");

    if (!cursor) return;

    window.addEventListener("mousemove", function (e) {

        cursor.style.left = e.clientX + "px";
        cursor.style.top = e.clientY + "px";

    });

});
