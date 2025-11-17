mergeInto(LibraryManager.library, {
    DownloadFile: function (filename, data, dataLength) {
        var buffer = new Uint8Array(dataLength);
        for (var i = 0; i < dataLength; i++) {
            buffer[i] = HEAPU8[data + i];
        }
        var blob = new Blob([buffer], { type: "application/octet-stream" });
        var url = window.URL.createObjectURL(blob);
        var a = document.createElement("a");
        a.href = url;
        a.download = UTF8ToString(filename);
        document.body.appendChild(a);
        a.click();
        window.URL.revokeObjectURL(url);
        document.body.removeChild(a);
    }
});
