// Function to open the modal and load the video
function openTrailer(url, title) {
    const modalTitle = document.getElementById('trailerModalTitle');
    const iframe = document.getElementById('trailerFrame');

    // Set the title of the modal
    if (modalTitle) modalTitle.innerText = title + " - Official Trailer";

    // Set the source of the iframe (adding autoplay)
    if (iframe) iframe.src = url + "?autoplay=1";

    // Initialize and show the Bootstrap Modal
    const trailerModal = new bootstrap.Modal(document.getElementById('trailerModal'));
    trailerModal.show();
}

// Function to stop the video (prevents audio from playing in background)
function closeTrailer() {
    const iframe = document.getElementById('trailerFrame');
    if (iframe) iframe.src = "";
}

// Event listener to catch when the modal is closed (via ESC key or clicking outside)
document.addEventListener('DOMContentLoaded', function () {
    const modalElement = document.getElementById('trailerModal');
    if (modalElement) {
        modalElement.addEventListener('hidden.bs.modal', function () {
            closeTrailer();
        });
    }
});