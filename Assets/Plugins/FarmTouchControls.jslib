mergeInto(LibraryManager.library, {
    FarmBrowserHasTouch: function () {
        return navigator.maxTouchPoints > 0 ? 1 : 0;
    }
});
