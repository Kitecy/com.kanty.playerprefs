mergeInto(LibraryManager.library, {

    KantyWebExists: function (keyPtr) {
        var key = UTF8ToString(keyPtr);

        try {
            return window.localStorage.getItem(key) !== null ? 1 : 0;
        } catch (e) {
            console.error("Kanty PlayerPrefs: localStorage is not available: " + e);
            return 0;
        }
    },

    KantyWebWrite: function (keyPtr, dataPtr) {
        var key = UTF8ToString(keyPtr);
        var data = UTF8ToString(dataPtr);

        try {
            window.localStorage.setItem(key, data);
        } catch (e) {
            console.error("Kanty PlayerPrefs: failed to write '" + key + "' to localStorage: " + e);
        }
    },

    KantyWebRead: function (keyPtr) {
        var key = UTF8ToString(keyPtr);
        var value = "";

        try {
            var stored = window.localStorage.getItem(key);

            if (stored !== null) {
                value = stored;
            }
        } catch (e) {
            console.error("Kanty PlayerPrefs: failed to read '" + key + "' from localStorage: " + e);
        }

        var size = lengthBytesUTF8(value) + 1;
        var buffer = _malloc(size);
        stringToUTF8(value, buffer, size);

        return buffer;
    },

    KantyWebDelete: function (keyPtr) {
        var key = UTF8ToString(keyPtr);

        try {
            window.localStorage.removeItem(key);
        } catch (e) {
            console.error("Kanty PlayerPrefs: failed to delete '" + key + "' from localStorage: " + e);
        }
    }
});
