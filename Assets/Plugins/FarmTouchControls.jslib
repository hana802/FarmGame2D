mergeInto(LibraryManager.library, {
    FarmBrowserHasTouch: function () {
        var platform = document.documentElement.dataset.farmPlatform;
        if (platform === 'mobile') return 1;
        if (platform === 'pc') return 0;
        return navigator.maxTouchPoints > 0 ? 1 : 0;
    }
});
