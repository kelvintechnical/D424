window.downloadFile = function (filename, base64Content, contentType) {
    const link = document.createElement('a');
    link.style.display = 'none';
    document.body.appendChild(link);
    
    try {
        const blob = base64ToBlob(base64Content, contentType);
        const url = window.URL.createObjectURL(blob);
        link.setAttribute('href', url);
        link.setAttribute('download', filename);
        link.click();
        window.URL.revokeObjectURL(url);
    } finally {
        document.body.removeChild(link);
    }
};

function base64ToBlob(base64, contentType) {
    const byteCharacters = atob(base64);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    return new Blob([byteArray], { type: contentType });
}

