function DownloadExcelWithFetch(url, filename) {
    document.getElementById("loading-screen").style.display = "flex";
    fetch(url)
        .then(function (response) {
            return response.blob();
        })
        .then(function (blob) {
            var downloadLink = document.createElement('a');
            var url = window.URL.createObjectURL(blob);
            downloadLink.href = url;
            downloadLink.download = filename;
            downloadLink.click();
            window.URL.revokeObjectURL(url);
            document.getElementById("loading-screen").style.display = "none";
        })
        .catch(function (error) {
            alert(error);
            document.getElementById("loading-screen").style.display = "none";
        });
}

